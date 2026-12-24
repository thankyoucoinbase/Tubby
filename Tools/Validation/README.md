# Validation

- `validate_repo.py`: root layout, required docs, READMEs, links, `.meta` pairs, original script paths, blank
  developer IDs. 0 errors expected; the pre-commit hook runs it.
- `read_script_paths.py`: decodes Unity's generated script path table from a shipped `Assembly-CSharp.dll`
  (wrote `Docs/Reference/Script-Paths.json`).
