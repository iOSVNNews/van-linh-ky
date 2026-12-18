"""Check the C# look table against the server catalog and current rig limits.
Run with Python 3: python unity_project/tools/check_npc_looks.py
"""
import re
import sys
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
STORY = {"story_tan_mien", "story_ba_tan", "story_du_hoai"}
COLORS = set("sk hc ec oc tc pc bc hac mc auc wc".split())


def table(source, name):
    pattern = r"\b" + name + r"\s*=\s*new\s+Dictionary<[^>]+>\s*(?:\(\))?\s*\{(.*?)\};"
    match = re.search(pattern, source, re.S)
    if not match:
        raise ValueError("Cannot read " + name)
    return re.sub(r"//[^\n]*|/\*.*?\*/", "", match[1], flags=re.S)


def check(root):
    core = root / "unity_project/Assets/Scripts/Core"
    catalog = (root / "ipa_core/catalog.js").read_text(encoding="utf-8-sig")
    catalog = re.sub(r"(?m)^\s*//[^\n]*|/\*.*?\*/", "", catalog, flags=re.S)
    ids = re.findall(r'''\bid\s*:\s*['"]((?:npc|demon)_\w+)['"]''', catalog)
    if not ids:
        raise ValueError("No NPC IDs found in ipa_core/catalog.js")
    looks = table((core / "HeroSprites.cs").read_text(encoding="utf-8-sig"), "DesignedNpcLooks")
    rows = re.findall(r'\{\s*"([^"]+)"\s*,\s*"([^"]*)"\s*\}', looks)
    if not rows or len(rows) != looks.count("{"):
        raise ValueError("Malformed entry in DesignedNpcLooks")
    counts = {}
    for file, field in [("AvatarComposer.cs", "Counts"), ("CultivatorFigure2D.cs", "StyleCounts")]:
        data = table((core / file).read_text(encoding="utf-8-sig"), field)
        pairs = re.findall(r'\{\s*"(\w+)"\s*,\s*(\d+)\s*\}', data)
        if not pairs:
            raise ValueError("Cannot read " + field)
        for key, cap in pairs:
            # Shared options must be safe for both the composer and the animated rig.
            counts[key] = min(int(cap), counts.get(key, int(cap)))

    errors = []
    actual = [name for name, _ in rows]
    for label, keys in [("catalog", ids), ("DesignedNpcLooks", actual)]:
        for key, n in Counter(keys).items():
            if n > 1:
                errors.append(f"{label}: duplicate {key} ({n})")
    required = set(ids) | STORY
    for key in sorted(required - set(actual)):
        errors.append("missing look: " + key)
    for key in sorted(set(actual) - required):
        errors.append("unknown ID: " + key)
    for name, spec in rows:
        seen = set()
        for item in spec.split(";"):
            if not item.strip() and seen:
                continue
            key, _, value = item.partition("=")
            key, value = key.strip(), value.strip()
            if key in seen:
                errors.append(f"{name}: duplicate field {key}")
            seen.add(key)
            if key in COLORS:
                if not re.fullmatch(r"#[0-9a-fA-F]{6}", value):
                    errors.append(f"{name}: invalid hex {item}")
            elif key in counts:
                if not re.fullmatch(r"[0-9]+", value) or not 0 <= int(value) < counts[key]:
                    errors.append(f"{name}: {item} outside 0..{counts[key]-1}")
            else:
                errors.append(f"{name}: unrecognized field {item!r}")
    print(f"{len(set(ids))} catalog NPCs/demons, {len(STORY)} story characters, {len(rows)} looks")
    return errors


if __name__ == "__main__":
    try:
        issues = check(ROOT)
    except (OSError, ValueError) as exc:
        sys.exit(str(exc))
    if issues:
        sys.exit("\n".join(issues))
    print("OK")
