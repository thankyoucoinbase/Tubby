# Network

- `add_offline_guard.py`: adds an editor-only guard (`TUBBY_ALLOW_ONLINE=1` lifts it) to the PUN/Realtime connect
  methods and PlayFab HTTP calls. Idempotent; re-run after reinstalling an SDK.
