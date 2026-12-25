# Known issues

- **Shaders that do not compile yet** (Merry Minty, AnotherWaterShader; Tubby Fur, Glass, Window Glass and Present are done): the
  shipped-program ports are too large for the shader compiler; clean rewrites are in progress. Until then 120 of Main Scene's
  825 renderers draw without a shader.
- **BAKERY_TRIPLESH**: one material uses a keyword the public Bakery shader lacks (the game's Bakery is newer).
- **TextMeshPro text draws as blocks in batchmode renders**; font asset, atlas and material look right. Check in a
  real editor view.
- **No game screenshots yet**: the visual match is unverified.
- **Code TODO(recon)**: `GrahamVRBtmGoreBody.Free` (parent argument), `GrahamVRAdminPanel.FindModuleTypes` (vtable
  slot 0x298), `GrahamVRFreeHatBoard` constructor (store URL blanked on purpose).
