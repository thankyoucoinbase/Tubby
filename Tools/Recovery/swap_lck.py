"""Swap the ripped LIV LCK assemblies for the real LCK 1.4.7 packages (run with Unity closed).

The game ships LCK 1.4.7 (LckSettings.Version); the real 1.4.7 is C:\\Users\\jacob\\Downloads\\lck-v1_4_7 (1).zip, unpacked
to D:\\Work\\Tubby\\pk\\lck147. Adapted from the Lethal Ape 2.1.21 project. Its tv.liv.lck and tv.liv.lck-streaming packages are copied in as embedded packages; ripped
script GUIDs are mapped to theirs (guid-fixing skill: relative path, then unique file name) and every asset reference is
rewritten. Ripped copies move to Recovered/RemovedFromAssets/Scripts.
Usage: python -I Tools/Recovery/swap_lck.py [--dry-run]
"""
import os
import re
import shutil
import sys

sys.path.insert(0, os.path.expanduser(r"~\.claude\skills\guid-fixing\scripts"))
import fix_guids as fg  # noqa: E402

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
P = os.path.join(ROOT, "Tubby")
A = os.path.join(P, "Assets")
RM = os.path.join(ROOT, "Recovered", "RemovedFromAssets", "Scripts")
SRC = r"D:\Work\Tubby\pk\lck147"
L = "\\\\?\\"
dry = "--dry-run" in sys.argv

LCK = os.path.join(P, "Packages", "tv.liv.lck")
STREAM = os.path.join(P, "Packages", "tv.liv.lck-streaming")
PAIRS = [
    ("LIV.LCK", os.path.join(SRC, "tv.liv.lck", "Runtime")),
    ("LIV.LCKCore", os.path.join(SRC, "tv.liv.lck", "Runtime", "Scripts", "LckCore")),
    ("LIV.LCKCore.ThirdParty.MessagePack", os.path.join(SRC, "tv.liv.lck", "Runtime", "Scripts", "LckCore", "ThirdParty", "MessagePack")),
    ("LIV.NativeAudioBridge", os.path.join(SRC, "tv.liv.lck", "Runtime", "Plugins", "NativeAudioBridge")),
    ("NativeGallery", os.path.join(SRC, "tv.liv.lck", "Runtime", "Plugins", "NativeGalleryBridge")),
    ("LIV.LCK.Streaming", os.path.join(SRC, "tv.liv.lck-streaming", "Runtime")),
]

gm = {}
for asm, correct in PAIRS:
    ripped = os.path.join(A, "Scripts", asm)
    if not os.path.isdir(L + ripped):
        ripped = os.path.join(RM, asm)
    m, n, un, amb = fg.build_map(L + ripped, L + correct, False)
    print(f"{asm}: {len(m)} mapped / {n} metas, {len(un)} unmatched, {len(amb)} ambiguous")
    gm.update(m)
if dry:
    sys.exit()

for name, dst in (("tv.liv.lck", LCK), ("tv.liv.lck-streaming", STREAM)):
    if not os.path.exists(L + dst):
        shutil.copytree(L + os.path.join(SRC, name), L + dst)
        print("installed Packages/" + name)
os.makedirs(L + RM, exist_ok=True)
for asm, _ in PAIRS:
    src = os.path.join(A, "Scripts", asm)
    if os.path.isdir(L + src):
        shutil.move(L + src, L + os.path.join(RM, asm))
        if os.path.exists(L + src + ".meta"):
            shutil.move(L + src + ".meta", L + os.path.join(RM, asm + ".meta"))

any_guid = re.compile(rb"\b[0-9a-f]{32}\b")
lookup = {k.encode(): v.encode() for k, v in gm.items()}
changed = 0
for dp, dn, fn in os.walk(L + A):
    for f in fn:
        if os.path.splitext(f)[1] not in fg.TEXT_EXTS:
            continue
        p = os.path.join(dp, f)
        data = open(p, "rb").read()
        if b"\x00" in data[:8192]:
            continue
        new = any_guid.sub(lambda m: lookup.get(m.group(0), m.group(0)), data)
        if new != data:
            open(p, "wb").write(new)
            changed += 1
print("files rewritten", changed)
