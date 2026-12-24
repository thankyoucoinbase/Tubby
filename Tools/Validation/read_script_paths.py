"""Decode Unity's generated MonoScript table (FilePathsData, TypesData) from a shipped assembly.

python -I Tools/Validation/read_script_paths.py <Assembly-CSharp.dll> <out.json>
FilePathsData: per file, int32 BE type count, int32 BE path length, UTF-8 path.
TypesData: per type, flag byte, int32 BE length, UTF-8 "Namespace|Name". Both are field-RVA blobs in the DLL;
they are found by walking candidate starts until the records parse cleanly to the end of a run of valid records.
"""
import json, re, struct, sys

data = open(sys.argv[1], "rb").read()


def walk_files(i):
    out = []
    while i + 8 <= len(data):
        n, ln = struct.unpack(">ii", data[i:i + 8])
        if not (0 < n < 64 and 8 < ln < 400):
            break
        p = data[i + 8:i + 8 + ln]
        if not re.fullmatch(rb"\\?Assets\\[^\x00-\x1f]+\.cs", p):
            break
        out.append((n, p.decode("utf-8").lstrip("\\").replace("\\", "/")))
        i += 8 + ln
    return out


def walk_types(i):
    out = []
    while i + 5 <= len(data):
        ln = struct.unpack(">i", data[i + 1:i + 5])[0]
        if data[i] > 1 or not (1 < ln < 300):
            break
        s = data[i + 5:i + 5 + ln]
        if b"|" not in s or re.search(rb"[\x00-\x1f]", s):
            break
        out.append(s.decode("utf-8"))
        i += 5 + ln
    return out


files, pos = [], 0
while not files:
    pos = data.index(b"Assets\\", pos + 1)  # ValueError: no table in this assembly
    files = walk_files(pos - 8) or walk_files(pos - 9)
total = sum(n for n, _ in files)
# TypesData: the run of type records whose length matches the files' type count.
types = []
for m in re.finditer(rb"[\x00\x01]\x00\x00\x00[\x02-\xff][^\x00-\x1f|]*\|", data):
    t = walk_types(m.start())
    if len(t) == total:
        types = t
        break
assert files and len(types) == total, (len(files), total, len(types))
plan, k = [], 0
for n, p in files:
    plan.append({"path": p, "types": types[k:k + n]})
    k += n
json.dump(plan, open(sys.argv[2], "w", encoding="utf-8"), indent=1)
print(len(files), "files,", total, "types")
