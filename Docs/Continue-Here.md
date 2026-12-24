# Tubby VR: continue here (2026-12-24)

Game: **Tubby VR** by Graham (`com.Graham.TubbyVR`, version code 15). Unity 6000.0.77, open `Tubby/` with
6000.0.72f1 (Built-in RP, Android). Stack: PUN 2.56 + Photon Voice 2.64, PlayFab 2.242.260805, Meta Platform, LIV
LCK 1.4.7, Bakery (newer than any package), OPS Obfuscator. Input: `C:\Users\jacob\Downloads\Quest Builds\com.Graham.TubbyVR-15\`.

## Where things are
- Unity project `Tubby/`; local git in this folder (not pushed, no GitHub repo yet).
- Evidence `Recovered/` (on disk only): recovery output `Recovered/Export`, game assemblies, replaced ripped copies.
  Pipeline output (metadata, libil2cpp.so, IDA bundle): `D:\Work\Tubby\recovery`.
- Layout: `Docs/Reference/Directory-Structure.md`; original paths: `Docs/Reference/Original-Structure.md`.

## Works
- Export clean against the build; developer IDs blanked (validator checks them); editor-only offline guard
  (`TUBBY_ALLOW_ONLINE=1` to allow).
- One-to-one rebuild of every stub (1,890 methods); real Photon/PlayFab/LCK SDKs; real Bakery shaders. 0 compile errors
  (last check after the SDK swap; rerun after the reorganization below).
- Static batches decombined in place (BTM, Main Scene); BTM before/after renders match.
- Organized 2026-12-24: project folder renamed `Tubby`, evidence under `Recovered/`, 327 scripts at the developer's
  original paths (from the build's script path table), `Tools/Validation/validate_repo.py` 0 errors, pre-commit hook.

## In progress
- Clean-source rewrites of the shaders that fail to compile, GPU-verified with the shadercheck harness (brief
  `D:\Work\Tubby\SHADER-BRIEF.md`, scratch `D:\Work\Tubby\sc-*`, heavy runs serialized by `D:\Work\Tubby\unity_lock.py`):
  Tubby Fur; Present + Glass + Window Glass; Merry Minty + AnotherWaterShader. Present/Window Glass edits are in the
  working tree, not committed until verified.

## Next
- Install and commit the shader rewrites, re-render all 4 scenes, check the BAKERY_TRIPLESH material.
- Open issues: `Docs/Known-Issues.md` (TMP blocks in renders, no game screenshots yet, code TODO(recon)s).
- Unity refills `DevAgentSettings.accessToken` on every open: blank it before each commit (the validator blocks it). It is in the local-only `pre-github` history
  branch, which must never be pushed. GitHub: private thankyoucoinbase/Tubby (main).
