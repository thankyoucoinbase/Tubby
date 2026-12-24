"""Repository checks for Tubby VR. Read-only: it reports, it never changes a file.

Usage (from any folder):
    python -I Tools/Validation/validate_repo.py            full check of the working tree
    python -I Tools/Validation/validate_repo.py --staged   also check the staged change (pre-commit hook)

Checks:
  structure   required root files and folders exist; no stray files in the repository root
  links       every relative Markdown link outside Tubby/ and Recovered/Export/ points at an existing file
  paths       no reference to the old project folder name outside the files that record history
  meta        every asset under Tubby/Assets has a .meta file and every .meta has its asset
  tracked     nothing from Library/, Temp/, Logs/, UserSettings/ or obj/ is tracked by git
  secrets     credentials that must stay blank are blank; no private keys or keystores are tracked
  docs        (--staged) a change to scripts, tools or settings comes with an update to Continue-Here.md or Changelog.md

Exit code: 0 = no errors (warnings allowed), 1 = errors found.
"""
import json
import os
import re
import subprocess
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
PROJECT = os.path.join(ROOT, "Tubby")
OLD_NAME = "Exported" + "Project"  # split so this file does not match its own check

# The root holds only the entry files and five folders; every other document lives in Docs/.
REQUIRED_ROOT = ["README.md", "AGENTS.md", "CLAUDE.md", ".gitignore", ".gitattributes", ".editorconfig"]
REQUIRED_DOCS = ["Docs/README.md", "Docs/Start-Here.md", "Docs/Continue-Here.md", "Docs/Changelog.md",
                 "Docs/Known-Issues.md", "Docs/Reference/Directory-Structure.md", "Docs/Reference/Original-Structure.md",
                 "Docs/Reference/Script-Paths.json"]
REQUIRED_DIRS = ["Tubby/Assets", "Tubby/Packages", "Tubby/ProjectSettings", "Docs", "Tools", "Recovered"]
# Logs/ and Scratch/ are local and git-ignored.
ALLOWED_ROOT = set(REQUIRED_ROOT) | {".git", ".github", ".githooks", "Tubby", "Docs", "Tools", "Recovered",
                                     "Scratch", "Logs"}
# Files that record history may name the old folder.
HISTORY_OK = ("Docs/History/", "Docs/Reports/", "Docs/Changelog.md", "Recovered/")
UNITY_GENERATED = ("Library/", "Temp/", "Logs/", "UserSettings/", "obj/")

errors, warnings = [], []


def git(*args):
    r = subprocess.run(["git", "-C", ROOT, *args], capture_output=True, text=True, encoding="utf-8")
    return r.stdout.splitlines() if r.returncode == 0 else []


def rel(p):
    return os.path.relpath(p, ROOT).replace("\\", "/")


def check_structure():
    for f in REQUIRED_ROOT:
        if not os.path.isfile(os.path.join(ROOT, f)):
            errors.append(f"structure: missing root file {f}")
    for f in REQUIRED_DOCS:
        if not os.path.isfile(os.path.join(ROOT, f)):
            errors.append(f"structure: missing {f}")
    for d in REQUIRED_DIRS:
        if not os.path.isdir(os.path.join(ROOT, d)):
            errors.append(f"structure: missing folder {d}")
    for name in os.listdir(ROOT):
        if name not in ALLOWED_ROOT:
            errors.append(f"structure: unexpected item in the repository root: {name} (see Docs/Reference/Directory-Structure.md)")


LINK = re.compile(r"\[[^\]]*\]\(([^)\s]+)(?:\s+\"[^\"]*\")?\)")


def check_links():
    for dp, dn, fn in os.walk(ROOT):
        r = rel(dp)
        dn[:] = [d for d in dn if not (d.startswith(".git") or (r == "." and d in ("Tubby", "Scratch")) or (r == "Recovered" and d == "Export"))]
        for f in fn:
            if not f.endswith(".md"):
                continue
            path = os.path.join(dp, f)
            text = open(path, encoding="utf-8", errors="replace").read()
            text = re.sub(r"```.*?```", "", text, flags=re.S)
            for m in LINK.finditer(text):
                target = m.group(1)
                if re.match(r"^[a-z]+:|^#", target):
                    continue
                target = target.split("#")[0].split(":")[0] if not re.match(r"^[A-Za-z]:", target) else target
                target = target.replace("%20", " ")
                if not target:
                    continue
                full = os.path.normpath(os.path.join(dp, target))
                if not os.path.exists(full):
                    errors.append(f"links: {rel(path)} -> {m.group(1)} (not found)")


def check_paths():
    files = git("ls-files")
    for f in files:
        if f.startswith(HISTORY_OK) or f.startswith("Tubby/") or f.endswith(("validate_repo.py",)):
            continue
        if not f.endswith((".md", ".py", ".ps1", ".sh", ".json", ".txt", ".yml", ".yaml", ".tsv")):
            continue
        p = os.path.join(ROOT, f)
        if not os.path.isfile(p):
            continue
        for n, line in enumerate(open(p, encoding="utf-8", errors="replace"), 1):
            if OLD_NAME in line:
                warnings.append(f"paths: {f}:{n} names the old folder {OLD_NAME}")


def check_meta():
    """Every tracked asset and folder under Tubby/Assets has a tracked .meta, and every tracked .meta has its asset.
    Reads what Git tracks (staged state included), not the disk, so a clean clone (CI) and this machine agree:
    a folder whose only contents are git-ignored files is empty on a clone and its .meta an orphan."""
    files = [f for f in git("-c", "core.quotepath=off", "ls-files", "--cached", "Tubby/Assets") if f]
    tracked = set(files)
    dirs = set()
    for f in files:
        parts = f.split("/")
        for k in range(3, len(parts)):
            dirs.add("/".join(parts[:k]))
    for f in files:
        name = f.rsplit("/", 1)[-1]
        if name.startswith("."):
            continue
        if f.endswith(".meta"):
            if f[:-5] not in tracked and f[:-5] not in dirs:
                errors.append(f"meta: orphan {f}")
        elif f + ".meta" not in tracked:
            errors.append(f"meta: no .meta for {f}")
    for d in dirs:
        if d != "Tubby/Assets" and not d.rsplit("/", 1)[-1].startswith(".") and d + ".meta" not in tracked:
            errors.append(f"meta: no .meta for folder {d}")


def check_tracked():
    for f in git("ls-files", "Tubby"):
        sub = f[len("Tubby/"):]
        if sub.startswith(UNITY_GENERATED):
            errors.append(f"tracked: generated Unity file is tracked: {f}")


BLANK_FIELDS = [
    ("Tubby/Assets/Resources/PhotonServerSettings.asset", "AppIdRealtime"),
    ("Tubby/Assets/Resources/PhotonServerSettings.asset", "AppIdVoice"),
    ("Tubby/Assets/Resources/PlayFabSharedSettings.asset", "TitleId"),
    ("Tubby/Assets/Resources/OculusPlatformSettings.asset", "ovrAppID"),
    ("Tubby/Assets/Resources/OculusPlatformSettings.asset", "ovrMobileAppID"),
    ("Tubby/Assets/Resources/LckSettings.asset", "TrackingId"),
    ("Tubby/Assets/Resources/DevAgentSettings.asset", "accessToken"),
    ("Tubby/Assets/Resources/SecureLogin.asset", "WorkerUrl"),
    ("Tubby/ProjectSettings/ProjectSettings.asset", "cloudProjectId"),
    ("Tubby/ProjectSettings/ProjectSettings.asset", "organizationId"),
]
PRIVATE_KEY = re.compile(r"-----BEGIN (RSA |EC |OPENSSH |DSA )?PRIVATE KEY-----")


def check_secrets(paths=None):
    for f, field in BLANK_FIELDS:
        p = os.path.join(ROOT, f)
        if os.path.isfile(p):
            m = re.search(r"^\s*" + re.escape(field) + r":[ \t]*(\S*)", open(p, encoding="utf-8", errors="replace").read(), re.M)
            if m and m.group(1):
                errors.append(f"secrets: {f} field {field} is not blank (the developer's IDs must not be used; see AGENTS.md)")
    for f in (paths if paths is not None else git("ls-files")):
        if f.lower().endswith((".keystore", ".jks", ".p12", ".pfx", ".pem", ".env")):
            errors.append(f"secrets: key or environment file is tracked: {f}")
            continue
        if f.endswith((".md", ".py", ".cs", ".json", ".txt", ".asset", ".yml")):
            p = os.path.join(ROOT, f)
            if os.path.isfile(p) and os.path.getsize(p) < 2_000_000:
                if PRIVATE_KEY.search(open(p, encoding="utf-8", errors="replace").read()):
                    errors.append(f"secrets: private key block in {f}")


def check_docs_staged():
    staged = git("diff", "--cached", "--name-only")
    if not staged:
        return staged
    code = [f for f in staged if f.startswith(("Tubby/Assets/Scripts/", "Tubby/ProjectSettings/", "Tubby/Packages/", "Tools/"))]
    docs = [f for f in staged if f in ("Docs/Continue-Here.md", "Docs/Changelog.md")]
    if code and not docs:
        errors.append(f"docs: {len(code)} staged code/settings/tool file(s) but no update to Docs/Continue-Here.md or Docs/Changelog.md "
                      "(AGENTS.md: documentation is part of done). Bypass only for pure formatting with --no-verify and say so in the message.")
    return staged


def check_readmes():
    """Every tracked folder outside the Unity project has a README.md (generated render folders excepted)."""
    dirs = set()
    for f in git("-c", "core.quotepath=off", "ls-files"):
        if f.startswith(("Tubby/", ".git")) or f.startswith("Docs/Reports/Visuals/Renders/"):
            continue
        parts = f.split("/")[:-1]
        for k in range(1, len(parts) + 1):
            dirs.add("/".join(parts[:k]))
    for d in sorted(dirs):
        if not d.startswith(".") and not os.path.isfile(os.path.join(ROOT, d, "README.md")):
            errors.append(f"readme: folder {d} has no README.md")


# Recorded files whose types sit elsewhere on purpose (Docs/Reference/Original-Structure.md, "Not one-to-one").
ORIGINAL_EXCEPTIONS = {
    "Assets/TUBBY_PROJECT/Scripts/Sandbox/GrahamVRSandboxNpcMoves.cs",
    "Assets/TUBBY_PROJECT/Scripts/Sandbox/GrahamVRSandboxCombatForces.cs",
} | {f"Assets/TUBBY_PROJECT/GrahamAdminPanel/Scripts/Modules/GrahamVR{n}.cs" for n in (
    "DebugTab", "ExperimentalTab", "FunTab", "MovementTab", "NetworkTab", "PlayerTab", "PlayersTab", "SettingsTab",
    "StyleTab", "UtilityTools", "VisualsTab", "WorldTab")}


def check_original():
    """Every script path recorded in the shipped build exists in the project, apart from the documented exceptions."""
    table = os.path.join(ROOT, "Docs", "Reference", "Script-Paths.json")
    if not os.path.isfile(table):
        return
    for e in json.load(open(table, encoding="utf-8")):
        p = e["path"]
        if p not in ORIGINAL_EXCEPTIONS and not os.path.isfile(os.path.join(PROJECT, p)):
            errors.append(f"original: {p} is recorded by the build but missing from Tubby/ (Docs/Reference/Original-Structure.md)")


def main():
    staged_mode = "--staged" in sys.argv
    check_structure()
    check_links()
    check_paths()
    check_meta()
    check_readmes()
    check_original()
    check_tracked()
    if staged_mode:
        staged = check_docs_staged()
        check_secrets([f for f in staged if os.path.isfile(os.path.join(ROOT, f))])
    else:
        check_secrets()
    for w in warnings:
        print("WARN ", w)
    for e in errors:
        print("ERROR", e)
    print(f"validate_repo: {len(errors)} error(s), {len(warnings)} warning(s)")
    return 1 if errors else 0


if __name__ == "__main__":
    sys.exit(main())
