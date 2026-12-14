using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Events;

namespace QuyCocBatHoang.Patching
{
    /// <summary>
    /// Downloads versioned AssetBundles after startup so the initial iOS install
    /// stays small. The CDN is optional until a content host is configured.
    /// </summary>
    public sealed class AssetDownloadManager : MonoBehaviour
    {
        private static readonly Regex SafeBundleName = new Regex(@"^[A-Za-z0-9][A-Za-z0-9._-]{0,127}$", RegexOptions.Compiled);

        public static AssetDownloadManager Instance { get; private set; }

        [Header("Update Configuration")]
        [SerializeField] private string cdnBaseUrl = "";
        [SerializeField] private string apiBaseUrl = "";
        [SerializeField] private string versionManifestFile = "version_manifest.json";

        [Header("UI Events")]
        public UnityEvent<float, string> OnDownloadProgress = new UnityEvent<float, string>();
        public UnityEvent<string> OnStatusMessage = new UnityEvent<string>();
        public UnityEvent OnDownloadComplete = new UnityEvent();
        public UnityEvent<string> OnDownloadFailed = new UnityEvent<string>();
        public UnityEvent<MajorUpdateInfo> OnMajorUpdateRequired = new UnityEvent<MajorUpdateInfo>();

        [Serializable]
        public sealed class MajorUpdateInfo
        {
            public string appVersion;
            public string minAppVersion;
            public bool isMajorUpdate;
            public string updateTitle;
            public string updateNotes;
            public string packageUrl;
            public bool forceUpdate;
        }

        [Serializable]
        public sealed class AssetManifest
        {
            public int version;
            public string appVersion;
            public string minAppVersion;
            public bool isMajorUpdate;
            public string updateTitle;
            public string updateNotes;
            public string packageUrl;
            public bool forceUpdate;
            public long totalBytes;
            public string assetSet;
            public List<BundleInfo> bundles = new List<BundleInfo>();
        }

        [Serializable]
        public sealed class BundleInfo
        {
            public string bundleName;
            public string sha256;
            public long size;
            public bool isRequired;
        }

        private readonly Dictionary<string, AssetBundle> loadedBundles = new Dictionary<string, AssetBundle>(StringComparer.OrdinalIgnoreCase);
        private string localSavePath;
        private bool isDownloading;
        private bool patchCheckStarted;
        private bool requireCompletePack;
        private AssetManifest activeManifest;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            localSavePath = Path.Combine(Application.persistentDataPath, "AssetBundles");
            Directory.CreateDirectory(localSavePath);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            foreach (var bundle in loadedBundles.Values)
                if (bundle != null) bundle.Unload(false);
            loadedBundles.Clear();
        }

        public void Configure(string assetCdnBaseUrl, string gameApiBaseUrl = null, bool required = false)
        {
            cdnBaseUrl = string.IsNullOrWhiteSpace(assetCdnBaseUrl) ? "" : assetCdnBaseUrl.Trim().TrimEnd('/') + "/";
            apiBaseUrl = string.IsNullOrWhiteSpace(gameApiBaseUrl) ? "" : gameApiBaseUrl.Trim().TrimEnd('/');
            requireCompletePack = required;
        }

        public void StartPatchCheck(Action<bool, string> finished = null)
        {
            if (patchCheckStarted || isDownloading)
            {
                finished?.Invoke(false, "Đang kiểm tra tài nguyên.");
                return;
            }
            patchCheckStarted = true;
            StartCoroutine(RunPatchCheck(finished));
        }

        private IEnumerator RunPatchCheck(Action<bool, string> finished)
        {
            var succeeded = false;
            string message = null;
            using (var routine = (IDisposable)CheckVersionAndDownloadRoutine((ok, text) => { succeeded = ok; message = text; }))
            {
                var iterator = (IEnumerator)routine;
                while (true)
                {
                    object next = null;
                    bool pending;
                    try
                    {
                        pending = iterator.MoveNext();
                        if (pending) next = iterator.Current;
                    }
                    catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                    {
                        Debug.LogWarning("Content storage: " + ex.Message);
                        message = "Không lưu được dữ liệu. Kiểm tra dung lượng trống rồi thử lại.";
                        OnDownloadFailed.Invoke(message);
                        break;
                    }
                    if (!pending) break;
                    yield return next;
                }
            }
            patchCheckStarted = false;
            isDownloading = false;
            finished?.Invoke(succeeded, message);
        }

        private static bool IsVersionOlder(string current, string required)
        {
            if (string.IsNullOrEmpty(current) || string.IsNullOrEmpty(required)) return false;
            try
            {
                var vCur = new Version(current.Trim().TrimStart('v', 'V'));
                var vReq = new Version(required.Trim().TrimStart('v', 'V'));
                return vCur < vReq;
            }
            catch { return false; }
        }

        private IEnumerator CheckVersionAndDownloadRoutine(Action<bool, string> finished)
        {
            AssetManifest manifest = null;
            TryGetCdnUri(cdnBaseUrl, out var cdnUri);
            if (requireCompletePack && cdnUri == null)
            {
                Fail("Chưa có máy chủ tải dữ liệu hợp lệ cho bản này.", finished);
                yield break;
            }

            // 1. Check API endpoint if configured
            if (!requireCompletePack && !string.IsNullOrWhiteSpace(apiBaseUrl))
            {
                OnStatusMessage.Invoke("Đang kiểm tra phiên bản từ máy chủ...");
                using (var apiReq = UnityWebRequest.Get(apiBaseUrl + "/version?t=" + DateTime.UtcNow.Ticks))
                {
                    apiReq.timeout = 10;
                    yield return apiReq.SendWebRequest();
                    if (apiReq.result == UnityWebRequest.Result.Success)
                    {
                        try { manifest = JsonUtility.FromJson<AssetManifest>(apiReq.downloadHandler.text); }
                        catch { /* fallback to CDN */ }
                    }
                }
            }

            // 2. Check CDN if manifest not loaded yet
            if (manifest == null && cdnUri != null)
            {
                OnStatusMessage.Invoke("Đang kiểm tra phiên bản tài nguyên...");
                var manifestUrl = BuildUrl(cdnUri, versionManifestFile) + "?t=" + DateTime.UtcNow.Ticks;
                using (var request = UnityWebRequest.Get(manifestUrl))
                {
                    request.timeout = 15;
                    request.redirectLimit = 0;
                    yield return request.SendWebRequest();
                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        try { manifest = JsonUtility.FromJson<AssetManifest>(request.downloadHandler.text); }
                        catch (ArgumentException) { /* invalid manifest */ }
                        if (manifest == null && requireCompletePack)
                        {
                            Fail("Danh sách dữ liệu từ máy chủ không hợp lệ.", finished);
                            yield break;
                        }
                    }
                }
            }

            if (manifest == null)
            {
                if (requireCompletePack)
                {
                    if (HasVerifiedCachedPack())
                    {
                        OnStatusMessage.Invoke("Đã có đủ dữ liệu trên máy.");
                        OnDownloadProgress.Invoke(1f, "100%");
                        OnDownloadComplete.Invoke();
                        finished?.Invoke(true, "Đã có đủ dữ liệu trên máy.");
                    }
                    else Fail("Chưa tải được danh sách dữ liệu. Kiểm tra mạng rồi thử lại.", finished);
                    yield break;
                }
                const string fallbackMsg = "Tiếp tục với nội dung trong bản cài.";
                OnStatusMessage.Invoke(fallbackMsg);
                OnDownloadProgress.Invoke(1f, "Bản thử nghiệm");
                OnDownloadComplete.Invoke();
                finished?.Invoke(true, fallbackMsg);
                yield break;
            }

            // 3. Check Major update (bản cập nhật lớn / tệp tin mới)
            var currentAppVer = Application.version;
            var isMajor = manifest.isMajorUpdate || (!string.IsNullOrEmpty(manifest.minAppVersion) && IsVersionOlder(currentAppVer, manifest.minAppVersion));
            if (isMajor)
            {
                var majorInfo = new MajorUpdateInfo
                {
                    appVersion = string.IsNullOrEmpty(manifest.appVersion) ? "Mới nhất" : manifest.appVersion,
                    minAppVersion = manifest.minAppVersion,
                    isMajorUpdate = true,
                    updateTitle = string.IsNullOrEmpty(manifest.updateTitle) ? "Phát hiện bản cập nhật mới!" : manifest.updateTitle,
                    updateNotes = string.IsNullOrEmpty(manifest.updateNotes) ? "Vui lòng tải tệp cài đặt mới để tiếp tục tu tiên." : manifest.updateNotes,
                    packageUrl = string.IsNullOrEmpty(manifest.packageUrl) ? "https://tutien.iosvn.com.vn/download/TuTienGioi.ipa" : manifest.packageUrl,
                    forceUpdate = manifest.forceUpdate
                };

                OnMajorUpdateRequired.Invoke(majorInfo);
                if (majorInfo.forceUpdate)
                {
                    OnStatusMessage.Invoke($"Yêu cầu cập nhật bản cài {majorInfo.appVersion}!");
                    finished?.Invoke(false, "Cần cập nhật bản cài mới: " + majorInfo.appVersion);
                    yield break;
                }
            }

            // 4. Minor update (update nhỏ / auto patch bundles)
            if (manifest.bundles == null || manifest.bundles.Count == 0)
            {
                if (requireCompletePack)
                {
                    Fail("Máy chủ chưa có gói dữ liệu của bản này.", finished);
                    yield break;
                }
                const string upToDateMessage = "Tài nguyên đã là bản mới nhất.";
                OnStatusMessage.Invoke(upToDateMessage);
                OnDownloadProgress.Invoke(1f, "Đã cập nhật");
                OnDownloadComplete.Invoke();
                finished?.Invoke(true, upToDateMessage);
                yield break;
            }

            if (cdnUri == null)
            {
                Fail("Chưa cấu hình nơi tải các gói dữ liệu.", finished);
                yield break;
            }
            if (!ValidateManifest(manifest, out var validationError))
            {
                OnDownloadFailed.Invoke(validationError);
                finished?.Invoke(false, validationError);
                yield break;
            }

            var queue = new List<BundleInfo>();
            long totalBytes = 0;
            foreach (var bundle in manifest.bundles)
            {
                var localFile = Path.Combine(localSavePath, bundle.bundleName);
                if (VerifiedFile(localFile, bundle))
                    continue;
                queue.Add(bundle);
                totalBytes += bundle.size;
            }

            if (queue.Count == 0)
            {
                RememberCompletePack(manifest);
                PruneObsoleteBundles(manifest);
                const string upToDateMessage = "Tài nguyên đã là bản mới nhất.";
                OnStatusMessage.Invoke(upToDateMessage);
                OnDownloadProgress.Invoke(1f, "Đã cập nhật");
                OnDownloadComplete.Invoke();
                finished?.Invoke(true, upToDateMessage);
                yield break;
            }

            isDownloading = true;
            long completedBytes = 0;
            var startedAt = Time.realtimeSinceStartup;
            OnStatusMessage.Invoke($"Đang tải tài nguyên bản {manifest.version} ({totalBytes / (1024f * 1024f):F1} MB)...");

            foreach (var bundle in queue)
            {
                var destination = Path.Combine(localSavePath, bundle.bundleName);
                // SHA-addressed partials avoid appending a second hash to already versioned names.
                var temporary = Path.Combine(localSavePath, "part." + bundle.sha256.ToLowerInvariant() + ".tmp");
                var bundleUrl = BuildUrl(cdnUri, bundle.bundleName);
                var attempt = 0;
                var bundleReady = false;

                while (!bundleReady && attempt < 2)
                {
                    var existingBytes = File.Exists(temporary) ? new FileInfo(temporary).Length : 0;
                    if (existingBytes == bundle.size && VerifiedFile(temporary, bundle))
                    {
                        if (File.Exists(destination)) File.Delete(destination);
                        File.Move(temporary, destination);
                        completedBytes += bundle.size;
                        bundleReady = true;
                        break;
                    }
                    if (existingBytes >= bundle.size)
                    {
                        File.Delete(temporary);
                        existingBytes = 0;
                    }

                    using (var request = UnityWebRequest.Get(bundleUrl))
                    {
                        request.timeout = 120;
                        request.redirectLimit = 0;
                        request.downloadHandler = new DownloadHandlerFile(temporary, existingBytes > 0);
                        if (existingBytes > 0) request.SetRequestHeader("Range", "bytes=" + existingBytes + "-");
                        var operation = request.SendWebRequest();

                        while (!operation.isDone)
                        {
                            var currentPart = existingBytes + (long)(request.downloadProgress * Math.Max(0, bundle.size - existingBytes));
                            var currentTotal = completedBytes + currentPart;
                            var elapsed = Mathf.Max(0.1f, Time.realtimeSinceStartup - startedAt);
                            var speed = currentTotal / (1024f * 1024f) / elapsed;
                            var progress = totalBytes == 0 ? 1f : Mathf.Clamp01((float)currentTotal / totalBytes);
                            OnDownloadProgress.Invoke(progress, $"{currentTotal / (1024 * 1024)} / {totalBytes / (1024 * 1024)} MB ({speed:F1} MB/s)");
                            yield return null;
                        }

                        if (existingBytes > 0 && request.responseCode == 416)
                        {
                            request.Dispose();
                            File.Delete(temporary);
                            attempt++;
                            continue;
                        }
                        if (request.result != UnityWebRequest.Result.Success)
                        {
                            isDownloading = false;
                            var message = $"Tải gói {bundle.bundleName} thất bại: {request.error}";
                            OnDownloadFailed.Invoke(message);
                            finished?.Invoke(false, message);
                            yield break;
                        }

                        // Some CDNs ignore Range and return the complete file (200). Restart once
                        // without append so a resumed partial file cannot become corrupted.
                        if (existingBytes > 0 && request.responseCode != 206)
                        {
                            request.Dispose();
                            File.Delete(temporary);
                            attempt++;
                            continue;
                        }
                    }

                    if (!VerifiedFile(temporary, bundle))
                    {
                        File.Delete(temporary);
                        isDownloading = false;
                        var message = $"Gói {bundle.bundleName} sai kích thước hoặc SHA-256; đã xóa bản tải lỗi.";
                        OnDownloadFailed.Invoke(message);
                        finished?.Invoke(false, message);
                        yield break;
                    }

                    if (File.Exists(destination)) File.Delete(destination);
                    File.Move(temporary, destination);
                    completedBytes += bundle.size;
                    bundleReady = true;
                }

                if (!bundleReady)
                {
                    isDownloading = false;
                    const string rangeError = "Máy chủ không hỗ trợ tiếp tục tải gói tài nguyên.";
                    OnDownloadFailed.Invoke(rangeError);
                    finished?.Invoke(false, rangeError);
                    yield break;
                }
            }

            isDownloading = false;
            RememberCompletePack(manifest);
            PruneObsoleteBundles(manifest);
            const string completeMessage = "Đã tải và xác thực tài nguyên.";
            OnStatusMessage.Invoke(completeMessage);
            OnDownloadProgress.Invoke(1f, "100% Hoàn tất");
            OnDownloadComplete.Invoke();
            finished?.Invoke(true, completeMessage);
        }

        public void LoadBundleAsync(string bundleName, Action<AssetBundle, string> finished)
        {
            StartCoroutine(LoadBundleRoutine(bundleName, finished));
        }

        public void LoadAssetAsync<T>(string bundleName, string assetName, Action<T, string> finished) where T : UnityEngine.Object
        {
            StartCoroutine(LoadAssetRoutine<T>(bundleName, assetName, finished));
        }

        private IEnumerator LoadBundleRoutine(string bundleName, Action<AssetBundle, string> finished)
        {
            if (!IsSafeBundleName(bundleName))
            {
                finished?.Invoke(null, "Tên gói tài nguyên không hợp lệ.");
                yield break;
            }
            if (loadedBundles.TryGetValue(bundleName, out var loaded) && loaded != null)
            {
                finished?.Invoke(loaded, null);
                yield break;
            }

            var path = Path.Combine(localSavePath, bundleName);
            if (!File.Exists(path))
            {
                finished?.Invoke(null, "Chưa có gói tài nguyên " + bundleName + ".");
                yield break;
            }
            var request = AssetBundle.LoadFromFileAsync(path);
            yield return request;
            if (request.assetBundle == null)
            {
                finished?.Invoke(null, "Không thể mở gói tài nguyên " + bundleName + ".");
                yield break;
            }
            loadedBundles[bundleName] = request.assetBundle;
            finished?.Invoke(request.assetBundle, null);
        }

        private IEnumerator LoadAssetRoutine<T>(string bundleName, string assetName, Action<T, string> finished) where T : UnityEngine.Object
        {
            AssetBundle bundle = null;
            string error = null;
            yield return LoadBundleRoutine(bundleName, (loaded, message) => { bundle = loaded; error = message; });
            if (bundle == null)
            {
                finished?.Invoke(null, error);
                yield break;
            }
            var request = bundle.LoadAssetAsync<T>(assetName);
            yield return request;
            var asset = request.asset as T;
            finished?.Invoke(asset, asset == null ? "Không tìm thấy tài nguyên " + assetName + "." : null);
        }

        private bool ValidateManifest(AssetManifest manifest, out string error)
        {
            error = null;
            if (manifest == null || manifest.version < 1 || manifest.bundles == null)
            {
                error = "Manifest thiếu phiên bản hoặc danh sách gói.";
                return false;
            }
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            long total = 0;
            foreach (var bundle in manifest.bundles)
            {
                if (bundle == null || !IsSafeBundleName(bundle.bundleName) || bundle.size <= 0 ||
                    bundle.bundleName.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase) ||
                    string.IsNullOrWhiteSpace(bundle.sha256) || bundle.sha256.Length != 64 ||
                    !Regex.IsMatch(bundle.sha256, @"\A[0-9a-fA-F]{64}\z") || !names.Add(bundle.bundleName))
                {
                    error = "Manifest chứa tên gói, kích thước, SHA-256 không hợp lệ hoặc gói trùng tên.";
                    return false;
                }
                if (long.MaxValue - total < bundle.size)
                {
                    error = "Tổng dung lượng gói dữ liệu không hợp lệ.";
                    return false;
                }
                total += bundle.size;
            }
            if (manifest.totalBytes > 0 && manifest.totalBytes != total)
            {
                error = "Tổng dung lượng trong danh sách tải không khớp.";
                return false;
            }
            var requireArenaSet = manifest.assetSet == "realm-battle-art-v1";
#if !UNITY_EDITOR
            requireArenaSet |= requireCompletePack;
#endif
            if (requireArenaSet && (manifest.assetSet != "realm-battle-art-v1" || !HasCompleteBattleArt(manifest)))
            {
                error = "Danh sách tải thiếu địa hình hoặc tranh chiến trường.";
                return false;
            }
            return true;
        }

        [Serializable] private sealed class BattleArtCatalog { public string[] files; }

        private static bool HasCompleteBattleArt(AssetManifest manifest)
        {
            var data = Resources.Load<TextAsset>("VlkBattleArtCatalog");
            if (data == null) return false;
            var catalog = JsonUtility.FromJson<BattleArtCatalog>(data.text);
            if (catalog?.files == null || catalog.files.Length == 0) return false;
            var expected = new HashSet<string>(StringComparer.Ordinal) { "world_pham.png", "world_tien.png" };
            foreach (var file in catalog.files) if (!expected.Add("battle." + file)) return false;
            var covered = new HashSet<string>(StringComparer.Ordinal);
            foreach (var bundle in manifest.bundles)
            {
                if (!bundle.isRequired) continue;
                var extension = Path.GetExtension(bundle.bundleName);
                var suffix = "." + bundle.sha256.ToLowerInvariant() + extension;
                if (!bundle.bundleName.EndsWith(suffix, StringComparison.Ordinal)) continue;
                var key = bundle.bundleName.Substring(0, bundle.bundleName.Length - suffix.Length) + extension;
                if (expected.Contains(key) && !covered.Add(key)) return false;
            }
            return covered.SetEquals(expected);
        }

        internal static bool TryGetCdnUri(string url, out Uri uri)
        {
            if (Uri.TryCreate(url, UriKind.Absolute, out uri) && string.IsNullOrEmpty(uri.UserInfo) &&
                string.IsNullOrEmpty(uri.Query) && string.IsNullOrEmpty(uri.Fragment))
            {
                if (uri.Scheme == Uri.UriSchemeHttps) return true;
#if UNITY_EDITOR
                if (uri.IsLoopback && uri.Scheme == Uri.UriSchemeHttp) return true;
#endif
            }
            uri = null;
            return false;
        }

        private void Fail(string message, Action<bool, string> finished)
        {
            OnDownloadFailed.Invoke(message);
            finished?.Invoke(false, message);
        }

        [Serializable] private sealed class VerifiedPack
        {
            public string source;
            public AssetManifest manifest;
        }

        private string CacheManifestPath => Path.Combine(Application.persistentDataPath, "verified-content-pack.json");

        private void RememberCompletePack(AssetManifest manifest)
        {
            activeManifest = manifest;
            if (!requireCompletePack) return;
            try
            {
                File.WriteAllText(CacheManifestPath, JsonUtility.ToJson(new VerifiedPack
                {
                    source = cdnBaseUrl,
                    manifest = manifest
                }));
            }
            catch (IOException ex) { Debug.LogWarning("Could not save the verified content manifest: " + ex.Message); }
            catch (UnauthorizedAccessException ex) { Debug.LogWarning("Cannot write the verified content manifest: " + ex.Message); }
        }

        private bool HasVerifiedCachedPack()
        {
            try
            {
                if (!File.Exists(CacheManifestPath)) return false;
                var entry = JsonUtility.FromJson<VerifiedPack>(File.ReadAllText(CacheManifestPath));
                if (entry == null || entry.source != cdnBaseUrl || !ValidateManifest(entry.manifest, out _) ||
                    entry.manifest.bundles.Count == 0 || IsVersionOlder(Application.version, entry.manifest.minAppVersion)) return false;
                foreach (var bundle in entry.manifest.bundles)
                    if (!VerifiedFile(Path.Combine(localSavePath, bundle.bundleName), bundle)) return false;
                activeManifest = entry.manifest;
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
            {
                return false;
            }
        }

        internal byte[] ReadVerifiedRealmTerrain(string realmId)
        {
            if (realmId != "world_pham" && realmId != "world_tien") return null;
            return ReadVerifiedPicture(realmId, false);
        }

        internal byte[] ReadVerifiedBattleArt(string artKey)
        {
            if (string.IsNullOrEmpty(artKey) || !Regex.IsMatch(artKey, @"\A[A-Za-z0-9_-]{1,48}\z")) return null;
            return ReadVerifiedPicture("battle." + artKey, true);
        }

        private byte[] ReadVerifiedPicture(string key, bool battle)
        {
            if (activeManifest?.bundles == null) return null;
            foreach (var entry in activeManifest.bundles)
            {
                var extension = Path.GetExtension(entry.bundleName);
                if (extension != ".png" && !(battle && extension == ".jpg")) continue;
                if (!string.Equals(entry.bundleName, key + "." + entry.sha256.ToLowerInvariant() + extension, StringComparison.Ordinal))
                    continue;
                if (battle && entry.size > 20_000_000) return null;
                try { return File.ReadAllBytes(Path.Combine(localSavePath, entry.bundleName)); }
                catch (IOException) { return null; }
                catch (UnauthorizedAccessException) { return null; }
            }
            return null;
        }

        private static bool VerifiedFile(string path, BundleInfo info)
        {
            try
            {
                return File.Exists(path) && new FileInfo(path).Length == info.size &&
                    string.Equals(ComputeSha256(path), info.sha256, StringComparison.OrdinalIgnoreCase);
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        private static bool IsSafeBundleName(string value) =>
            !string.IsNullOrWhiteSpace(value) && SafeBundleName.IsMatch(value) && value != "." && value != "..";

        private static string BuildUrl(Uri baseUri, string relativePath) =>
            new Uri(baseUri, Uri.EscapeDataString(relativePath)).AbsoluteUri;

        private static string ComputeSha256(string path)
        {
            using (var sha = SHA256.Create())
            using (var stream = File.OpenRead(path))
            {
                var hash = sha.ComputeHash(stream);
                var result = new StringBuilder(hash.Length * 2);
                foreach (var value in hash) result.Append(value.ToString("x2"));
                return result.ToString();
            }
        }

        private void PruneObsoleteBundles(AssetManifest manifest)
        {
            var currentNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var bundle in manifest.bundles) currentNames.Add(bundle.bundleName);
            foreach (var path in Directory.GetFiles(localSavePath))
            {
                var name = Path.GetFileName(path);
                if (name.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase) || !currentNames.Contains(name))
                    File.Delete(path);
            }
        }

        /// <summary>Tải file cài đặt mới (IPA / APK / Zip) khi có bản cập nhật lớn.</summary>
        public void DownloadPackageFile(string packageUrl, string fileName, Action<float, string> onProgress, Action<bool, string> onComplete)
        {
            StartCoroutine(DownloadPackageRoutine(packageUrl, fileName, onProgress, onComplete));
        }

        private IEnumerator DownloadPackageRoutine(string packageUrl, string fileName, Action<float, string> onProgress, Action<bool, string> onComplete)
        {
            if (string.IsNullOrWhiteSpace(packageUrl))
            {
                onComplete?.Invoke(false, "Đường dẫn tải tệp không hợp lệ.");
                yield break;
            }

            var dest = Path.Combine(Application.persistentDataPath, string.IsNullOrEmpty(fileName) ? "TuTienGioi_Update.ipa" : fileName);
            using (var request = UnityWebRequest.Get(packageUrl))
            {
                request.downloadHandler = new DownloadHandlerFile(dest);
                var op = request.SendWebRequest();
                var start = Time.realtimeSinceStartup;
                while (!op.isDone)
                {
                    var p = request.downloadProgress;
                    var elapsed = Mathf.Max(0.1f, Time.realtimeSinceStartup - start);
                    var downloaded = (long)(request.downloadedBytes);
                    var speed = downloaded / (1024f * 1024f) / elapsed;
                    onProgress?.Invoke(p, $"{downloaded / (1024 * 1024):F1} MB ({speed:F1} MB/s)");
                    yield return null;
                }

                if (request.result != UnityWebRequest.Result.Success)
                {
                    onComplete?.Invoke(false, request.error);
                }
                else
                {
                    onProgress?.Invoke(1f, "100% Hoàn tất");
                    onComplete?.Invoke(true, dest);
                }
            }
        }
    }
}
