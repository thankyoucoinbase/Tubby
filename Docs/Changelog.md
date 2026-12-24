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
