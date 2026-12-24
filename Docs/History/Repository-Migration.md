# Repository migration

## 2026-12-24: organized layout

Old commit: `961f124b`. Old to new:

| Old | New |
|---|---|
| `ExportedProject/` | `Tubby/` |
| `Recovery/` | `Recovered/Export/` |
| `AuxiliaryFiles/GameAssemblies/` | `Recovered/GameAssemblies/` |
| `AuxiliaryFiles/path_id_map.json` | `Recovered/Export/path_id_map.json` |
| `removed-from-assets/` | `Recovered/RemovedFromAssets/` |
| `Renders/` | `Docs/Reports/Visuals/Renders/` |
| `Tubby/Assets/Scripts/Assembly-CSharp/<namespace>/X.cs` | the recorded original path (see [Original-Structure.md](../Reference/Original-Structure.md)) |
