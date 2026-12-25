# Known issues

- **Shader tiers:** the rewritten shaders reproduce the shipped graphics tier 2/3 programs; Tubby Fur, Present and
  Window Glass do not reproduce the tier-1 (simpler mobile lighting) copies the build also ships.
- **AnotherWaterShader under an orthographic camera** computes real depth; the shipped program read NaN there.
- **BAKERY_TRIPLESH**: one material uses a keyword the public Bakery shader lacks (the game's Bakery is newer).
- **TextMeshPro text draws as blocks in batchmode renders**; font asset, atlas and material look right. Check in a
  real editor view.
- **No game screenshots yet**: the visual match is unverified.
- **Code TODO(recon)**: `GrahamVRBtmGoreBody.Free` (parent argument), `GrahamVRAdminPanel.FindModuleTypes` (vtable
  slot 0x298), `GrahamVRFreeHatBoard` constructor (store URL blanked on purpose).
