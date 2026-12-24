# Directory structure

```
Tubby/                      Unity project (open in Unity 6000.0.72f1)
  Assets/TUBBY_PROJECT/       the developer's game folder: Scenes, Scripts, GrahamAdminPanel, ChristmasLightString
  Assets/TubbyBoards, EasyInputs   developer folders from the recorded script paths
  Assets/Photon, PlayFabSDK, Bakery, Oculus, ...   SDKs (real packages; Bakery runtime is the game's own)
  Assets/Editor/Recovery/     editor-only helpers, not in the shipped game (SceneRender, StaticBatchDecombiner)
  Assets/Materials, Textures, Meshes, Audio, Prefabs, Shaders, ...   exporter layout (no source paths in the build)
Docs/                       every document (index: Docs/README.md)
  Reference/                  layout, original structure, decoded script path table
  History/                    reorganization record
  Reports/Visuals/Renders/    scene renders from SceneRender
Tools/                      scripts by purpose
  Network/                    offline guard
  Recovery/                   SDK and shader swaps
  Validation/                 repository checks, script path decoder
  Visuals/                    shader variant trimming
Recovered/                  evidence from the shipped build, on disk only (READMEs tracked)
  Export/                     recovery output (reports, method bodies, shipped shaders, settings)
  GameAssemblies/             managed assemblies generated from the game's metadata
  RemovedFromAssets/          ripped copies replaced by real packages
README.md  AGENTS.md  CLAUDE.md  .gitignore  .gitattributes  .editorconfig  .githooks/  .github/
```
