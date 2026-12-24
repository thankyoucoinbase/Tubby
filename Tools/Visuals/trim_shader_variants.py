"""Trim a ported shader to the variants the project's materials can select, so Unity can import it.

A port keeps every shipped variant: per pass, a selector chain maps keyword combinations to PORT_VS / PORT_FS /
PORT_IO, then one `#if PORT_VS == n` block per vertex body (likewise FS and IO). Doge_Doge_Master shipped 2,322
variants per pass and the 91 MB file ran Unity out of memory. Keywords the engine sets at runtime (fog, instancing,
lightmaps, stereo) are kept in every combination; only material-controlled keywords are filtered: the pass's
shader_feature keywords plus any keyword some material of this shader lists. A selector branch is kept when its
material-controlled keywords equal some material's; a material with no exact branch keeps the branches that are a
subset of it (the port's "largest shipped subset" fallback). Bodies no kept branch uses are dropped.
--drop KW removes every branch that needs KW, for keywords the project can never enable (DOTS_INSTANCING_ON
without the Entities package).

usage: python -I trim_shader_variants.py <ported.shader> <out.shader> <Assets dir> [--drop KW ...] [--self-test]
"""
import os
import re
import sys

SEL = re.compile(r"^\s*#(if|elif)\s+(defined\(.*)$")
DEF = re.compile(r"defined\((\w+)\)")
PORTDEF = re.compile(r"^\s*#define (PORT_VS|PORT_FS|PORT_IO) (\d+)\s*$")
BODY = re.compile(r"^#(if|elif) (PORT_VS|PORT_FS|PORT_IO) == (\d+)\s*$")
PRAGMA = re.compile(r"^\s*#pragma (multi_compile|shader_feature_local|shader_feature)\s+(.*)$")
OPEN = re.compile(r"^\s*#\s*(if|ifdef|ifndef)\b")
CLOSE = re.compile(r"^\s*#\s*endif\b")


def material_keyword_sets(assets, guid):
    sets = []
    for root, _, files in os.walk(assets):
        for f in files:
            if not f.endswith(".mat"):
                continue
            text = open(os.path.join(root, f), encoding="utf-8", errors="replace").read()
            if f"guid: {guid}" not in text:
                continue
            kws = set()
            for m in re.finditer(r"m_(?:Valid|Invalid)Keywords:((?:\n\s*- .*)*)", text):
                kws |= {k.strip() for k in re.findall(r"- (.*)", m.group(1))}
            m = re.search(r"m_ShaderKeywords: (.*)", text)
            if m:
                kws |= set(m.group(1).split())
            sets.append(frozenset(kws))
    return sets


def trim_pass(lines, mats, drop=frozenset()):
    """lines: one HLSLPROGRAM block. Returns the trimmed lines and (kept, total) branch counts."""
    feature, every = set(), set()
    for l in lines:
        m = PRAGMA.match(l)
        if m:
            kws = {k for k in m.group(2).split() if k != "_"}
            every |= kws
            if m.group(1) != "multi_compile":
                feature |= kws
    mat_kw = set().union(*mats) if mats else set()
    ctrl = feature | (mat_kw & every)
    wanted = {m & ctrl for m in mats}

    # Selector chain: '#if defined(...)' ... '#else' ... '#endif' with PORT_* defines.
    start = next(i for i, l in enumerate(lines) if SEL.match(l))
    end = next(i for i in range(start, len(lines)) if CLOSE.match(lines[i]))
    branches, cur = [], None
    for i in range(start, end):
        l = lines[i]
        m = SEL.match(l)
        if m:
            cur = {"kw": frozenset(DEF.findall(m.group(2))), "defs": [], "else": False}
            branches.append(cur)
        elif l.strip() == "#else":
            cur = {"kw": frozenset(), "defs": [], "else": True}
            branches.append(cur)
        elif PORTDEF.match(l):
            cur["defs"].append(l)
    have = {b["kw"] & ctrl for b in branches if not b["else"]}
    fallback = [w for w in wanted if w not in have]
    keep = [b for b in branches if b["else"] or (not (b["kw"] & drop) and ((b["kw"] & ctrl) in wanted
            or any((b["kw"] & ctrl) <= w for w in fallback)))]
    used = {(m.group(1), m.group(2)) for b in keep for m in map(PORTDEF.match, b["defs"])}
    ind = lines[start][:len(lines[start]) - len(lines[start].lstrip())]
    sel = []
    for b in keep:
        if b["else"]:
            sel.append(ind + "#else")
        else:
            sel.append(ind + ("#if " if not sel else "#elif ") + " && ".join(f"defined({k})" for k in sorted(b["kw"])))
        sel += b["defs"]
    sel.append(lines[end])
    lines = lines[:start] + sel + lines[end + 1:]

    # Body chains: drop '#if/#elif PORT_X == n' blocks no kept branch uses.
    out, i = [], 0
    while i < len(lines):
        m = BODY.match(lines[i])
        if not (m and m.group(1) == "if"):
            out.append(lines[i])
            i += 1
            continue
        kind, chain, depth, j = m.group(2), [], 0, i
        while True:
            mm = BODY.match(lines[j])
            if depth == 0 and mm and mm.group(2) == kind:
                chain.append([mm.group(3), []])
            elif depth == 0 and CLOSE.match(lines[j]):
                break
            else:
                if OPEN.match(lines[j]):
                    depth += 1
                elif CLOSE.match(lines[j]):
                    depth -= 1
                chain[-1][1].append(lines[j])
            j += 1
        kept = [c for c in chain if (kind, c[0]) in used]
        for n, (num, body) in enumerate(kept):
            out.append(f"#{'if' if n == 0 else 'elif'} {kind} == {num}")
            out += body
        if kept:
            out.append(lines[j])
        i = j + 1
    return out, (len(keep), len(branches))


def trim(text, mats, drop=frozenset()):
    nl = "\r\n" if "\r\n" in text else "\n"
    lines = text.split(nl)
    out, i, stats = [], 0, []
    while i < len(lines):
        if lines[i].strip() == "HLSLPROGRAM":
            j = next(k for k in range(i, len(lines)) if lines[k].strip() == "ENDHLSL")
            block, s = trim_pass(lines[i:j + 1], mats, drop)
            out += block
            stats.append(s)
            i = j + 1
        else:
            out.append(lines[i])
            i += 1
    return nl.join(out), stats


def self_test():
    src = "\n".join([
        "HLSLPROGRAM",
        "#pragma multi_compile _ FOG_LINEAR",
        "#pragma shader_feature_local _ _A _B",
        "#if defined(FOG_LINEAR) && defined(_A)", "#define PORT_VS 1", "#define PORT_FS 1", "#define PORT_IO 0",
        "#elif defined(FOG_LINEAR) && defined(_B)", "#define PORT_VS 2", "#define PORT_FS 2", "#define PORT_IO 0",
        "#elif defined(_A)", "#define PORT_VS 1", "#define PORT_FS 3", "#define PORT_IO 0",
        "#else", "#define PORT_VS 0", "#define PORT_FS 0", "#define PORT_IO 0",
        "#endif",
        "#if PORT_VS == 0", "v0", "#elif PORT_VS == 1", "#ifndef X", "#define X 1", "#endif", "v1",
        "#elif PORT_VS == 2", "v2", "#endif",
        "#if PORT_FS == 0", "f0", "#elif PORT_FS == 1", "f1", "#elif PORT_FS == 2", "f2", "#elif PORT_FS == 3", "f3", "#endif",
        "#if PORT_IO == 0", "io0", "#endif",
        "ENDHLSL"])
    out, stats = trim(src, [frozenset({"_A"})])
    assert stats == [(3, 4)], stats
    assert "v2" not in out and "f2" not in out and "_B)" not in out, out
    assert "v1" in out and "#ifndef X" in out and "f3" in out and "f0" in out and "io0" in out, out
    assert out.count("#if PORT_VS == ") == 1 and "#elif PORT_VS == 1" in out, out
    out, stats = trim(src, [frozenset({"_A"})], frozenset({"FOG_LINEAR"}))
    assert stats == [(2, 4)] and "f1" not in out and "f3" in out, out
    print("self-test ok")


if __name__ == "__main__":
    if "--self-test" in sys.argv:
        self_test()
        sys.exit(0)
    src, dst, assets = sys.argv[1:4]
    drop = frozenset(sys.argv[sys.argv.index("--drop") + 1:]) if "--drop" in sys.argv else frozenset()
    guid = next(l.split()[1] for l in open(os.path.join(assets, "Shaders", os.path.basename(dst) + ".meta"))
                if l.startswith("guid:"))
    mats = material_keyword_sets(assets, guid)
    text, stats = trim(open(src, encoding="utf-8-sig").read(), mats, drop)
    open(dst, "w", encoding="utf-8", newline="").write(text)
    print(f"{os.path.basename(dst)}: {len(mats)} materials, {len(set(mats))} keyword sets, "
          f"branches kept per pass {stats}, {os.path.getsize(src) / 1e6:.1f} MB -> {len(text.encode()) / 1e6:.1f} MB")
