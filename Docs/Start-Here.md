# Start here

**Tubby VR** by Graham, Meta Quest (`com.Graham.TubbyVR`, version code 15). Shipped with Unity 6000.0.77,
IL2CPP, Built-in render pipeline, Vulkan. Source: the store APK plus its 787 MB OBB.

## Stack

- Networking: PUN 2.56 with Photon Voice 2.64 (Photon lib 4.1.8.23); PlayFab 2.242.260805; Meta Platform SDK.
- Meta XR SDK, LIV LCK 1.4.7 (camera/streaming), Bakery lightmapping (a newer build than any public package),
  OPS Obfuscator.
- Scenes (`Tubby/Assets/TUBBY_PROJECT/Scenes`): Loading, Main Scene, BTM, SandBox.

## Open and check

1. Open `Tubby/` with Unity 6000.0.72f1 (Android build target).
2. Batch compile check:
   `Unity.exe -batchmode -nographics -quit -buildTarget Android -projectPath Tubby -logFile compile.log`, then look for
   `error CS` in the log (expected: none).
3. Repository check: `python -I Tools/Validation/validate_repo.py`.
4. Renders of each scene: `-executeMethod SceneRender.Run -renderScene "<scene>"` writes to
   `Docs/Reports/Visuals/Renders/`.

## How it was made

Recovered from the APK and OBB, developer IDs blanked, offline guard, one-to-one
rebuild of every stub method against the native code, real Photon/PlayFab/LCK SDKs swapped in by GUID, real Bakery
shaders, static batches decombined, scripts moved to the developer's original paths. Details per step:
[Changelog.md](Changelog.md).
