# Changelog

## 2026-12-24

- Project recovered from the APK and OBB; checked clean against the shipped build. Developer IDs blanked; editor-only offline guard.
- Oversized shader ports trimmed; real Bakery shaders installed by GUID (runtime scripts stay the game's own).
- One-to-one rebuild of 1,890 stub methods (Assembly-CSharp, BakeryRuntimeAssembly); 0 compile errors.
- Real SDKs: Photon Voice 2.64 (PUN 2.56), PlayFab 2.242.260805, LIV LCK 1.4.7; the ripped Voice demo scripts the
  game compiled into Assembly-CSharp replaced by the package copies.
- Static batches decombined in place: BTM 266 renderers, Main Scene 495; BTM renders match before/after.
- Repository organized: project folder `ExportedProject` renamed `Tubby`, evidence under `Recovered/`, 327 scripts
  moved to the developer's original paths, validator and pre-commit hook.
- Main Scene lightmaps `LM0_L0` and `LMA1_L0` stored in Unity's binary format (67 MB instead of 134 MB as text,
  pixel data byte-identical, same GUID) so they fit in plain git (`Tubby/Assets/Editor/Recovery/BinaryAssetWriter.cs`).
- `Graham Company/Tubby Fur` rewritten as clean source on the real BakeryStandard (`TubbyFur.cginc`); all 353 sampled
  shipped programs GPU-identical, render state identical.
- `GrahamVR/Glass`, `Window Glass` and `Present` rewritten as clean source (Present on the real Bakery.cginc):
  0.16/0.68/11.5 MB -> 6/18/15 KB; Vulkan and D3D compile, GPU-equivalent to the shipped tier-2 programs, render state
  identical. Tier-1 programs (simpler mobile lighting) are not reproduced by this project's tier settings.
- `GrahamVR/Merry Minty` (9.1 MB -> 8 KB, Standard surface shader) and `Graham Company/AnotherWaterShader` (3.6 MB ->
  21 KB, built-in Lit on UnityCG) rewritten as clean source; Minty SAME on all 296 shipped programs on both tiers, Water
  SAME or within harness noise; render state identical. All shaders that failed to compile are now replaced.
- BAKERY_TRIPLESH checked: only `BackroomsCeilling` (BTM) enables it (145 others just store `_BAKERY_TRIPLESH: 0`),
  every scene has `tripleSH: 0`, and in the shipped Bakery/Standard all 1,152 TRIPLESH keyword sets of that material
  share their program with the set without it (no other pass declares it). The real Bakery shader, which lacks the
  keyword, therefore runs the shipped code. `BAKERY_MODE_*` keywords on 4 materials are not in the shipped shader at all.
