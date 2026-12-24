# Tubby VR: start here (for people and AIs)

1. Read [Docs/Continue-Here.md](Docs/Continue-Here.md): current state, what is unfinished, the next step.
2. Layout and evidence: [Docs/Reference/Directory-Structure.md](Docs/Reference/Directory-Structure.md),
   [Docs/Reference/Original-Structure.md](Docs/Reference/Original-Structure.md).

## Rules

- **Offline only.** Never put the original developer's Photon, PlayFab, Meta or Unity IDs back. Use the owner's own
  IDs only when she asks.
- **One-to-one.** Game code matches the shipped binary (provenance comments `// Rebuilt from native code (token, RVA)`).
  Shaders built on Bakery use the real Bakery source in `Tubby/Assets/Bakery/shader`, never a decompiled port.
- **Memory.** No process over 4 GB, one heavy process (Unity, exports) at a time; run heavy jobs under a 4 GB memory
  cap.
- **Unity.** Use your own batchmode instance; never force a refresh in an editor the owner has open. Close Unity before
  running anything in `Tools/` that moves or rewrites assets.
- **Moving assets.** Always move a file together with its `.meta`. Scripts sit at their original paths
  (`Tools/Validation/validate_repo.py` checks it).
- **Before each commit** run `python -I Tools/Validation/validate_repo.py` (the pre-commit hook does it:
  `git config core.hooksPath .githooks`) and keep [Docs/Continue-Here.md](Docs/Continue-Here.md) current.
  Plain commit messages.
