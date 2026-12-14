import { appendFileSync, readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

export function cleanHttps(value) {
  const input = value?.trim() ?? '';
  if (!/^https:\/\/[A-Za-z0-9.-]+(?:\/[A-Za-z0-9_./-]*)?$/.test(input)) throw Error('Expected a plain HTTPS URL.');
  const url = new URL(input);
  if (url.hostname === 'localhost' || /^\d+(?:\.\d+)+$/.test(url.hostname)) throw Error('Use a named HTTPS host.');
  return url;
}

export function validateManifest(data, catalog) {
  if (data?.assetSet !== 'realm-battle-art-v1' || !Number.isInteger(data.version) || data.version < 1 ||
      !Array.isArray(data.bundles) || !Array.isArray(catalog?.files) || catalog.files.length === 0)
    throw Error('The AWS directory does not expose the required battle art manifest.');
  const required = new Set(['world_pham.png', 'world_tien.png', ...catalog.files.map(x => 'battle.' + x)]);
  let size = 0;
  const names = new Set();
  for (const f of data.bundles) {
    if (!f || !/^[A-Za-z0-9][A-Za-z0-9._-]{0,127}$/.test(f.bundleName) || !/^[0-9a-f]{64}$/.test(f.sha256) ||
        !Number.isSafeInteger(f.size) || f.size < 1 || names.has(f.bundleName))
      throw Error('Unexpected or repeated file details in the AWS manifest.');
    names.add(f.bundleName);
    size += f.size;
    const key = f.bundleName.replace('.' + f.sha256 + '.', '.');
    if (f.isRequired) required.delete(key);
  }
  if (required.size || size !== data.totalBytes) throw Error('The AWS manifest is missing required files or has mismatched sizes.');
  return data.bundles;
}

async function main() {
  const output = process.env.GITHUB_OUTPUT;
  if (!process.env.VLK_QA_ASSET_CDN_URL?.trim()) {
    console.log('::notice::QA IPA is waiting for the AWS HTTPS asset directory (VLK_QA_ASSET_CDN_URL). No IPA was produced.');
    if (output) appendFileSync(output, 'ready=false\n');
    return;
  }
  cleanHttps(process.env.IPA_SERVER_URL);
  const url = cleanHttps(process.env.VLK_QA_ASSET_CDN_URL);
  if (!url.pathname.endsWith('/')) url.pathname += '/';
  const catalog = JSON.parse(readFileSync('unity_project/Assets/Resources/VlkBattleArtCatalog.json', 'utf8'));
  const request = (name, options = {}) => fetch(new URL(name, url), {
    ...options, redirect: 'error', signal: AbortSignal.timeout(15000)
  });
  const response = await request('version_manifest.json');
  if (!response.ok) throw Error('AWS asset manifest HTTP ' + response.status);
  const files = validateManifest(await response.json(), catalog);
  for (let i = 0; i < files.length; i += 6) {
    await Promise.all(files.slice(i, i + 6).map(async (f) => {
      const head = await request(f.bundleName, {method:'HEAD'});
      if (!head.ok || Number(head.headers.get('content-length')) !== f.size)
        throw Error('Missing or incomplete AWS object: ' + f.bundleName);
    }));
  }
  console.log('Checked download readiness for ' + files.length + ' AWS files. Unity still verifies SHA-256 during download.');
  if (output) appendFileSync(output, 'ready=true\n');
}

if (process.argv[1] && fileURLToPath(import.meta.url) === process.argv[1])
  main().catch(err => { console.error(err.message); process.exitCode = 1; });
