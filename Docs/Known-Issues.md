# Known issues

- **Shaders that do not compile yet** (Tubby Fur, Present, Glass, Window Glass, Merry Minty, AnotherWaterShader): the
  shipped-program ports are too large for the shader compiler; clean rewrites are in progress. Until then 120 of Main Scene's
  825 renderers draw without a shader.
- **BAKERY_TRIPLESH**: one material uses a keyword the public Bakery shader lacks (the game's Bakery is newer).
- **TextMeshPro text draws as blocks in batchmode renders**; font asset, atlas and material look right. Check in a
  real editor view.
- **No game screenshots yet**: the visual match is unverified.
- **Code TODO(recon)**: `GrahamVRBtmGoreBody.Free` (parent argument), `GrahamVRAdminPanel.FindModuleTypes` (vtable
  slot 0x298), `GrahamVRFreeHatBoard` constructor (store URL blanked on purpose).
- **Two Main Scene lightmaps are not in git** (`Main Scene_LM0_L0.texture2D`, `Main Scene_LMA1_L0.texture2D`, 134 MB
  each, over GitHub's 100 MB limit; no LFS budget). They are on the original PC only; a fresh clone opens Main Scene
  without those two lightmaps until they are copied into `Tubby/Assets/TUBBY_PROJECT/Scenes/Main Scene/`.
