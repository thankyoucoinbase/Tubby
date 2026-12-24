"""Install only the real Bakery runtime shaders (Assets/Bakery, no examples) and point the ripped ports at them.

python -I install_bakery_shaders.py <Bakery.unitypackage>

Tubby ships a Bakery runtime newer than any package on hand (ftLightmapsStorage.tripleSH, multiVolumes,
BakeryVolume.bakedTexture0-3, RefreshScene(forceManual)), so the ripped runtime scripts stay and only the
shaders come from the package: each project shader whose `Shader "name"` matches a package shader is moved to
Recovered/RemovedFromAssets/bakery-shaders-replaced/ and its GUID rewritten to the package GUID in every text asset.
Run with Unity closed.
"""
import os, re, shutil, sys, tarfile

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
PROJECT = os.path.join(ROOT, "Tubby")
ASSETS = os.path.join(PROJECT, "Assets")
REMOVED = os.path.join(ROOT, "Recovered", "RemovedFromAssets", "bakery-shaders-replaced")
TEXT_EXT = {".unity", ".prefab", ".mat", ".asset", ".controller", ".anim", ".playable", ".lighting",
            ".shadervariants", ".preset"}
GUID_RE = re.compile(r"guid: ([0-9a-f]{32})")


def shader_name(data):
    m = re.search(r'^\s*Shader\s+"([^"]+)"', data.decode("utf-8", "replace").lstrip("\ufeff"), re.M)
    return m.group(1) if m else None


def main():
    files = {}
    with tarfile.open(sys.argv[1], "r:gz") as tar:
        parts = {}
        for m in tar:
            if m.isfile():
                g, _, part = m.name.lstrip("./").partition("/")
                parts.setdefault(g, {})[part] = tar.extractfile(m).read()
    for g, p in parts.items():
        path = p.get("pathname", b"").decode("utf-8").splitlines()[0].strip() if "pathname" in p else ""
        if (path.startswith("Assets/Bakery/") and "/examples/" not in path and "asset" in p
                and path.endswith((".shader", ".cginc"))):
            files[path] = (g, p["asset"], p.get("asset.meta"))
    by_name = {shader_name(d): g for path, (g, d, _) in files.items() if path.endswith(".shader")}
    remap = {}
    for r, _, fs in os.walk(ASSETS):
        for f in fs:
            full = os.path.join(r, f)
            if f.endswith(".shader") and not full.startswith(os.path.join(ASSETS, "Bakery")):
                n = shader_name(open(full, "rb").read())
                if n in by_name:
                    remap[GUID_RE.search(open(full + ".meta").read()).group(1)] = by_name[n]
                    dst = os.path.join(REMOVED, os.path.relpath(full, ASSETS))
                    os.makedirs(os.path.dirname(dst), exist_ok=True)
                    shutil.move(full, dst)
                    shutil.move(full + ".meta", dst + ".meta")
                    print("replaced", n)
    for path, (g, data, meta) in files.items():
        dst = os.path.join(PROJECT, *path.split("/"))
        os.makedirs(os.path.dirname(dst), exist_ok=True)
        open(dst, "wb").write(data)
        open(dst + ".meta", "wb").write(meta)
    pat = re.compile("|".join(remap))
    changed = 0
    for r, _, fs in os.walk(ASSETS):
        for f in fs:
            if os.path.splitext(f)[1] in TEXT_EXT:
                full = os.path.join(r, f)
                raw = open(full, "rb").read()
                new = pat.sub(lambda m: remap[m.group(0)], raw.decode("utf-8", "surrogateescape"))
                if new != raw.decode("utf-8", "surrogateescape"):
                    open(full, "wb").write(new.encode("utf-8", "surrogateescape"))
                    changed += 1
    print(f"installed {len(files)} shader files, {len(remap)} GUIDs remapped in {changed} assets")


if __name__ == "__main__":
    main()
