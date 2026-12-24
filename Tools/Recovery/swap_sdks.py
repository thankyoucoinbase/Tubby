r"""Swap the ripped Photon and PlayFab SDKs for the real ones, keeping every reference (run with Unity closed).

Adapted from the Lethal Ape 2.1.21 project. Versions match the game exactly:
  - Photon Voice 2.64 (bundles PUN 2.56, Realtime/Chat/lib 4.1.8.23): the game reports PunVersion 2.56 and
    Photon3Unity3D 4.1.8.23. The game also shipped the PUN and Voice demo assemblies: the Voice demos map to the package; the PUN
    demos are not in the Voice package, so the ripped PhotonUnityNetworking.Demos stays.
  - PlayFab UnitySDK 2.242.260805 (github.com/PlayFab/UnitySDK, Packages/UnitySDK.unitypackage at that tag).
Matching: guid-fixing skill (relative path, then unique file name), then namespace + class name. Ripped copies move to
Recovered/RemovedFromAssets/Scripts. Photon3Unity3D is a DLL in the SDK; its scripts are not MonoBehaviours.
Usage: python -I Tools/Recovery/swap_sdks.py [--dry-run]
"""
import json
import os
import re
import shutil
import sys
import tarfile

sys.path.insert(0, os.path.expanduser(r"~\.claude\skills\guid-fixing\scripts"))
import fix_guids as fg  # noqa: E402

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
A = os.path.join(ROOT, "Tubby", "Assets")
RM = os.path.join(ROOT, "Recovered", "RemovedFromAssets", "Scripts")
PK = r"D:\Work\Tubby\pk"
VOICE = r"C:\Users\jacob\Downloads\photon-voice-sdk_v2.64.unitypackage"
PLAYFAB = r"D:\Work\Tubby\pk\UnitySDK-2.242.260805.unitypackage"
L = "\\\\?\\"
GUID = re.compile(r"guid: ([0-9a-f]{32})")
dry = "--dry-run" in sys.argv

# ripped assembly folder in Assets/Scripts -> (source key, folder inside that source)
PAIRS = [
    ("PhotonUnityNetworking", "photon", "Assets/Photon/PhotonUnityNetworking"),
    ("PhotonUnityNetworking.Utilities", "photon", "Assets/Photon/PhotonUnityNetworking/UtilityScripts"),
    ("PhotonRealtime", "photon", "Assets/Photon/PhotonRealtime"),
    ("PhotonChat", "photon", "Assets/Photon/PhotonChat"),
    ("PhotonVoice", "photon", "Assets/Photon/PhotonVoice"),
    ("PhotonVoice.API", "photon", "Assets/Photon/PhotonVoice"),
    ("PhotonVoice.PUN", "photon", "Assets/Photon/PhotonVoice"),
    ("PhotonVoice.Unity", "photon", "Assets/Photon/PhotonVoice"),
    ("PhotonVoice.PermissionsRequester", "photon", "Assets/Photon/PhotonVoice"),
    ("Demo.PhotonVoice.Pun", "photon", "Assets/Photon/PhotonVoice/Demos"),
    ("Demo.PhotonVoice.ProximityChat", "photon", "Assets/Photon/PhotonVoice/Demos"),
    ("PlayFab", "playfab", "Assets/PlayFabSDK"),
]
DLLS = ["Photon3Unity3D"]
# source key -> (root holding the files, folders installed into Assets: (source rel, Assets rel))
INSTALL = {
    "photon": [("Assets/Photon", "Photon")],
    "playfab": [("Assets/PlayFabSDK", "PlayFabSDK")],
}


def unpack_unitypackage(pkg, root):
    """Files of a .unitypackage under root, by their pathname, with their .meta (cached)."""
    if os.path.isdir(root):
        return root
    work = root + ".x"
    with tarfile.open(pkg) as t:
        t.extractall(work, filter="data")
    for e in os.listdir(work):
        d = os.path.join(work, e)
        name = os.path.join(d, "pathname")
        if not os.path.exists(name):
            continue
        path = open(name, encoding="utf-8").read().splitlines()[0].strip()
        out = os.path.join(root, *path.split("/"))
        if os.path.exists(os.path.join(d, "asset")):
            os.makedirs(os.path.dirname(L + out), exist_ok=True)
            shutil.copyfile(os.path.join(d, "asset"), L + out)
        else:
            os.makedirs(L + out, exist_ok=True)
        if os.path.exists(os.path.join(d, "asset.meta")):
            os.makedirs(os.path.dirname(L + out), exist_ok=True)
            shutil.copyfile(os.path.join(d, "asset.meta"), L + out + ".meta")
    shutil.rmtree(work)
    return root



SOURCES = {
    "photon": unpack_unitypackage(VOICE, os.path.join(PK, "photon")),
    "playfab": unpack_unitypackage(PLAYFAB, os.path.join(PK, "playfab-2.242")),
}


def key(path):
    src = open(path, encoding="utf-8-sig", errors="ignore").read()
    ns = re.search(r"^\s*namespace\s+([\w.]+)", src, re.M)
    return (ns.group(1) if ns else "", os.path.basename(path)[:-3])


def class_index(root):
    index = {}
    for dp, _, fn in os.walk(L + root):
        if os.sep + "Demos" in dp or os.sep + "Tests" in dp:
            continue
        for f in fn:
            if f.endswith(".cs") and os.path.exists(os.path.join(dp, f + ".meta")):
                p = os.path.join(dp, f)
                g = GUID.search(open(p + ".meta", encoding="utf-8", errors="ignore").read())
                if g:
                    index.setdefault(key(p), set()).add(g.group(1))
    return index


def by_class(ripped, index, mapped):
    out = {}
    for dp, _, fn in os.walk(L + ripped):
        for f in fn:
            if f.endswith(".cs") and os.path.exists(os.path.join(dp, f + ".meta")):
                p = os.path.join(dp, f)
                g = GUID.search(open(p + ".meta", encoding="utf-8", errors="ignore").read())
                if not g or g.group(1) in mapped:
                    continue
                c = index.get(key(p), ())
                if len(c) == 1:
                    out[g.group(1)] = next(iter(c))
    return out


def move_out(asm):
    src = os.path.join(A, "Scripts", asm)
    dst = os.path.join(RM, asm)
    if not dry and os.path.isdir(L + src):
        os.makedirs(RM, exist_ok=True)
        shutil.move(L + src, L + dst)
        if os.path.exists(L + src + ".meta"):
            shutil.move(L + src + ".meta", L + dst + ".meta")
    return dst if os.path.isdir(L + dst) else src


gm, total = {}, 0
for asm, source, sub in PAIRS:
    correct = os.path.join(SOURCES[source], *sub.split("/")) if sub else SOURCES[source]
    ripped = move_out(asm)
    if not os.path.isdir(L + ripped):
        print("missing", asm)
        continue
    m, n, unmatched, ambiguous = fg.build_map(L + ripped, L + correct, False)
    extra = by_class(ripped, class_index(correct), m)
    m.update(extra)
    total += n
    print(f"{asm}: {len(m)} mapped / {n} metas ({len(extra)} by class), {len(unmatched)} unmatched, {len(ambiguous)} ambiguous")
    gm.update(m)
for asm in DLLS:
    move_out(asm)
print("total mapped", len(gm), "of", total)
if dry:
    json.dump(gm, open(os.path.join(PK, "dry_map.json"), "w"))
    sys.exit()

installed = []
for source, folders in INSTALL.items():
    for rel, target in folders:
        src = os.path.join(SOURCES[source], *rel.split("/")) if rel else SOURCES[source]
        dst = os.path.join(A, *target.split("/"))
        installed.append(L + dst)
        if os.path.exists(L + dst):
            continue
        os.makedirs(os.path.dirname(L + dst), exist_ok=True)
        shutil.copytree(L + src, L + dst)
        if os.path.exists(L + src + ".meta"):
            shutil.copy2(L + src + ".meta", L + dst + ".meta")
        print("installed", target)

def md4(data):
    """MD4 (RFC 1320); hashlib's is missing from OpenSSL 3 builds."""
    def rol(x, n):
        return ((x << n) | (x >> (32 - n))) & 0xFFFFFFFF
    msg = bytearray(data) + b"\x80"
    while len(msg) % 64 != 56:
        msg += b"\x00"
    msg += (len(data) * 8).to_bytes(8, "little")
    h = [0x67452301, 0xEFCDAB89, 0x98BADCFE, 0x10325476]
    for off in range(0, len(msg), 64):
        x = [int.from_bytes(msg[off + i:off + i + 4], "little") for i in range(0, 64, 4)]
        a, b, c, d = h
        for i in range(16):
            k, s = i, (3, 7, 11, 19)[i % 4]
            a, b, c, d = d, rol((a + ((b & c) | (~b & d)) + x[k]) & 0xFFFFFFFF, s), b, c
        for i in range(16):
            k, s = (i % 4) * 4 + i // 4, (3, 5, 9, 13)[i % 4]
            a, b, c, d = d, rol((a + ((b & c) | (b & d) | (c & d)) + x[k] + 0x5A827999) & 0xFFFFFFFF, s), b, c
        for i in range(16):
            k, s = (0, 8, 4, 12, 2, 10, 6, 14, 1, 9, 5, 13, 3, 11, 7, 15)[i], (3, 9, 11, 15)[i % 4]
            a, b, c, d = d, rol((a + (b ^ c ^ d) + x[k] + 0x6ED9EBA1) & 0xFFFFFFFF, s), b, c
        h = [(v + w) & 0xFFFFFFFF for v, w in zip(h, (a, b, c, d))]
    return b"".join(v.to_bytes(4, "little") for v in h)


def dll_file_id(namespace, name):
    """Unity's fileID for a MonoScript class inside a managed DLL."""
    return int.from_bytes(md4(b"s\0\0\0" + (namespace + name).encode("utf-8"))[:4], "little", signed=True)


# Classes that live in a real SDK's DLL: (ripped assembly, class, namespace, DLL path in the source)
DLL_CLASSES = []
dll_refs = {}
for asm, cls, namespace, (source, rel) in DLL_CLASSES:
    meta = os.path.join(SOURCES[source], *rel.split("/")) + ".meta"
    dll_guid = GUID.search(open(L + meta, encoding="utf-8").read()).group(1)
    for dp, _, fn in os.walk(L + os.path.join(RM, asm)):
        for f in fn:
            if f == cls + ".cs.meta":
                ripped_guid = GUID.search(open(os.path.join(dp, f), encoding="utf-8").read()).group(1)
                dll_refs[ripped_guid] = (dll_guid, dll_file_id(namespace, cls))
for ripped_guid, (dll_guid, file_id) in dll_refs.items():
    print(f"DLL class map {ripped_guid[:8]}... -> {dll_guid[:8]}... fileID {file_id}")

json.dump(gm, open(os.path.join(ROOT, "Tools", "Recovery", "swap_sdks.guid_map.json"), "w"), indent=0)
script_ref = re.compile(rb"\{fileID: 11500000, guid: ([0-9a-f]{32}), type: 3\}")


def to_dll(m):
    target = dll_refs.get(m.group(1).decode())
    return m.group(0) if not target else b"{fileID: %d, guid: %s, type: 3}" % (target[1], target[0].encode())
any_guid = re.compile(rb"\b[0-9a-f]{32}\b")
lookup = {k.encode(): v.encode() for k, v in gm.items()}
changed = 0
for dp, dn, fn in os.walk(L + A):
    if any(dp.startswith(s) for s in installed):
        dn[:] = []
        continue
    for f in fn:
        if os.path.splitext(f)[1] not in fg.TEXT_EXTS:
            continue
        p = os.path.join(dp, f)
        data = open(p, "rb").read()
        if b"\x00" in data[:8192]:
            continue
        new = script_ref.sub(to_dll, data) if dll_refs else data
        new = any_guid.sub(lambda m: lookup.get(m.group(0), m.group(0)), new)
        if new != data:
            open(p, "wb").write(new)
            changed += 1
print("files rewritten", changed)
