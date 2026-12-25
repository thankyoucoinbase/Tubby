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
  (rechecked after the reorganization: 0 errors).
- Static batches decombined in place (BTM, Main Scene); BTM before/after renders match.
- Organized 2026-12-24: project folder renamed `Tubby`, evidence under `Recovered/`, 327 scripts at the developer's
  original paths (from the build's script path table), `Tools/Validation/validate_repo.py` 0 errors, pre-commit hook.

## Visuals
- All six shaders that failed to compile are rewritten as clean source and GPU-verified (Tubby Fur, Glass, Window
  Glass, Present on real Bakery source; Merry Minty; AnotherWaterShader). All 4 scenes render with 0 broken shaders
  (`Docs/Reports/Visuals/Renders/`; BTM and Main Scene need `-mipLimit 1`/`2` to stay under the 4 GB cap).

## Next
- Check the BAKERY_TRIPLESH material; compare renders with game screenshots once the owner sends some.
- Open issues: `Docs/Known-Issues.md` (TMP blocks in renders, no game screenshots yet, code TODO(recon)s).
- Unity refills `DevAgentSettings.accessToken` on every open: blank it before each commit (the validator blocks it). It is in the local-only `pre-github` history
  branch, which must never be pushed. GitHub: private thankyoucoinbase/Tubby (main).
