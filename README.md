# Tubby VR

Unity project rebuilt from the Quest build of **Tubby VR** by Graham (`com.Graham.TubbyVR`, version code 15).
Game Unity 6000.0.77; open `Tubby/` with **Unity 6000.0.72f1** (Built-in render pipeline, Android target).

| Folder | What it holds |
|---|---|
| [`Tubby/`](Tubby/) | The Unity project. Open this folder in Unity. |
| [`Docs/`](Docs/README.md) | Every document. Start with [Docs/Start-Here.md](Docs/Start-Here.md); progress in [Docs/Continue-Here.md](Docs/Continue-Here.md). |
| [`Tools/`](Tools/README.md) | Scripts used to rebuild and check the project, by purpose. |
| [`Recovered/`](Recovered/README.md) | Read-only evidence from the shipped build (recovery output, game assemblies, replaced ripped copies). Kept on disk, not in git. |

Offline by default: the original developer's Photon, PlayFab, Meta and Unity IDs are blanked, and an editor-only
guard blocks Photon connects and PlayFab requests unless `TUBBY_ALLOW_ONLINE=1` is set.
