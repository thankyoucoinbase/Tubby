# Recovered

Read-only evidence from the shipped build. Kept on disk, not in git (only these READMEs are tracked). Never edit.

| Folder | What it holds |
|---|---|
| Export/ | Recovery output: reports (`*.md`, `*.log`), `method-bodies/` (lifted code), `shaders/` (shipped GPU programs), settings, backups. |
| GameAssemblies/ | Managed assemblies generated from the game's metadata (the script path table comes from `Assembly-CSharp.dll`). |
| RemovedFromAssets/ | Ripped copies replaced by real packages (SDK scripts, Bakery shader ports, Voice demos, settings duplicates). |
