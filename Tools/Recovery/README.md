# Recovery

- `swap_sdks.py`: replaces the ripped Photon (PUN 2.56, Voice 2.64) and PlayFab (2.242.260805) folders with the real
  packages and remaps script GUIDs in every text asset; ripped copies go to `Recovered/RemovedFromAssets/Scripts`.
  `swap_sdks.guid_map.json` is the map it applied.
- `swap_lck.py`: the same for LIV LCK 1.4.7 (and its NativeGallery).
- `use_package_voice_demos.py`: moves the Voice demo scripts the game compiled into Assembly-CSharp out in favour of
  the package copies.
- `install_bakery_shaders.py`: installs the real Bakery shaders by GUID; the Bakery runtime stays the game's own.
