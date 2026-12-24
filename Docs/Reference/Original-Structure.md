# Original structure

What in `Tubby/Assets` is the developer's own layout, and the evidence. Checked by
`Tools/Validation/validate_repo.py` (section `original`).

| Part | State | Evidence |
|---|---|---|
| Game scripts (Assembly-CSharp) | **Verified original** for 262 of 276 recorded files | Unity's generated `UnitySourceGeneratedAssemblyMonoScriptTypes_v1` table (FilePathsData/TypesData) in the shipped `Assembly-CSharp.dll`, decoded by `Tools/Validation/read_script_paths.py` into [Script-Paths.json](Script-Paths.json). Each type was matched to the exported file declaring it in its recorded namespace. |
| Scenes | Verified original | Build settings: `Assets/TUBBY_PROJECT/Scenes/{Loading, Main Scene, BTM, SandBox}.unity`. |
| SDK and package folders (Photon, PlayFabSDK, Bakery, Oculus, ...) | Package layout | Installed from the real packages; their paths match the recorded Photon paths. |
| Materials, textures, meshes, audio, prefabs | Exporter layout | A packed build keeps no source paths for these (`Recovered/Export/layout.md`). |

## Not one-to-one, and why

- **Grouping files** (12): the developer kept several admin-panel modules in one file each
  (`GrahamVRDebugTab.cs`, `GrahamVRFunTab.cs`, ...). The modules sit as separate files in the recorded folder
  `Assets/TUBBY_PROJECT/GrahamAdminPanel/Scripts/Modules/`; the grouping file names are not used.
- **Partial classes split across two files** (2): `GrahamVRSandboxNpc` (+ `GrahamVRSandboxNpcMoves.cs`) and
  `GrahamVRSandboxCombat` (+ `GrahamVRSandboxCombatForces.cs`). Nothing in the build shows which members were in
  which file, so each class stays whole in its main file.
- **Several types in one file** (48 files): where the developer declared several top-level types in one file, the
  main type has the original file name and the others sit beside it as separate files.
- **Types the table does not name** (9, left in `Assets/Scripts/Assembly-CSharp`): `EasyHand`, `GrahamAdminAnchor`,
  `GrahamAdminButton`, `GrahamAdminHand`, `GrahamAdminIcon`, `GrahamAdminModAction`, `KillStyle`, `ConnectionState`,
  `CosmeticType`, plus `Properties/AssemblyInfo.cs`.
