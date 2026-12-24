"""The game shipped the Photon Voice demo scripts (DemoVoiceUI, DemoDataStream) inside Assembly-CSharp. The real Voice
2.64 package brings the same scripts, so the ripped copies move to Recovered/RemovedFromAssets/Scripts/voice-demos and every
reference to a ripped script GUID is pointed at the package file of the same name (files without a package file of
their own, like MicRef and MicType, are types inside MicrophoneSelector.cs and nothing references them by GUID).
Usage: python -I Tools/Recovery/use_package_voice_demos.py   (Unity closed)
"""
import os, re, shutil

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
A = os.path.join(ROOT, "Tubby", "Assets")
RIPPED = [os.path.join(A, "Scripts", "Assembly-CSharp", "Photon", "Voice", "Unity", "Demos"),
          os.path.join(A, "Scripts", "Assembly-CSharp", "DataStreamDemo")]
PKG = os.path.join(A, "Photon", "PhotonVoice", "Demos")
RM = os.path.join(ROOT, "Recovered", "RemovedFromAssets", "Scripts", "voice-demos")
GUID = re.compile(r"guid: ([0-9a-f]{32})")
TEXT = (".unity", ".prefab", ".asset", ".mat", ".controller", ".anim", ".playable")

pkg = {}
for dp, _, fn in os.walk(PKG):
    for f in fn:
        if f.endswith(".cs"):
            pkg.setdefault(f, []).append(GUID.search(open(os.path.join(dp, f + ".meta")).read()).group(1))
remap = {}
for d in RIPPED:
    for dp, _, fn in os.walk(d):
        for f in fn:
            if f.endswith(".cs") and len(pkg.get(f, [])) == 1:
                remap[GUID.search(open(os.path.join(dp, f + ".meta")).read()).group(1)] = pkg[f][0]
print("remapped", len(remap), "script GUIDs")
pat = re.compile("|".join(remap))
n = 0
for dp, _, fn in os.walk(A):
    for f in fn:
        if f.endswith(TEXT):
            p = os.path.join(dp, f)
            s = open(p, encoding="utf-8", errors="surrogateescape", newline="").read()
            t = pat.sub(lambda m: remap[m.group(0)], s)
            if t != s:
                open(p, "w", encoding="utf-8", errors="surrogateescape", newline="").write(t)
                n += 1
print("assets rewritten", n)
for d in RIPPED:
    dst = os.path.join(RM, os.path.relpath(d, A))
    os.makedirs(os.path.dirname(dst), exist_ok=True)
    shutil.move(d, dst)
    if os.path.exists(d + ".meta"):
        shutil.move(d + ".meta", dst + ".meta")
