"""Editor-only network guard at the SDK chokepoints (adapted from the Capuchin project).
In the editor nothing connects unless the environment variable TUBBY_ALLOW_ONLINE=1 is set before Unity starts; player
builds compile the guard out (#if UNITY_EDITOR). The original developer's Photon, Meta and Unity Cloud IDs are also
blanked, so even an allowed connect has no app to reach until your own IDs are filled in.
Chokepoints: Photon Realtime LoadBalancingClient connect methods (PUN and Voice both go through them) and PlayFab's
request sender. Idempotent; rerun after replacing the SDKs.
Usage: python -I Tools/Network/add_offline_guard.py"""
import os

A = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Tubby", "Assets")
MARK = "TUBBY_ALLOW_ONLINE"


def guard(indent, what, ret):
    return [
        "#if UNITY_EDITOR",
        f'{indent}if (System.Environment.GetEnvironmentVariable("{MARK}") != "1")',
        f"{indent}{{",
        f'{indent}    UnityEngine.Debug.LogWarning("[OfflineGuard] blocked {what} (set {MARK}=1 to allow)");',
        f"{indent}    {ret}",
        f"{indent}}}",
        "#endif",
    ]


def patch(rel, sites):
    p = os.path.join(A, rel)
    raw = open(p, encoding="utf-8-sig", newline="").read()
    bom = open(p, "rb").read(3) == b"\xef\xbb\xbf"
    nl = "\r\n" if "\r\n" in raw else "\n"
    lines = raw.split(nl)
    for signature, what, ret in sites:
        at = next(i for i, l in enumerate(lines) if signature in l)
        if MARK in nl.join(lines[at:at + 12]):
            continue
        brace = next(i for i in range(at, at + 8) if lines[i].strip() == "{")
        indent = lines[brace][:len(lines[brace]) - len(lines[brace].lstrip())] + "    "
        lines[brace + 1:brace + 1] = guard(indent, what, ret)
        print("guarded", rel, what)
    open(p, "w", encoding="utf-8-sig" if bom else "utf-8", newline="").write(nl.join(lines))


patch(os.path.join("Photon", "PhotonRealtime", "Code", "LoadBalancingClient.cs"), [
    ("public virtual bool ConnectUsingSettings(AppSettings appSettings)", "Photon ConnectUsingSettings", "return false;"),
    ("public virtual bool ConnectToMasterServer()", "Photon ConnectToMasterServer", "return false;"),
    ("public bool ConnectToNameServer()", "Photon ConnectToNameServer", "return false;"),
    ("public bool ConnectToRegionMaster(string region)", "Photon ConnectToRegionMaster", "return false;"),
    ("private bool Connect(string serverAddress, string proxyServerAddress, ServerConnection serverType)", "Photon Connect", "return false;"),
])
patch(os.path.join("PlayFabSDK", "Shared", "Internal", "PlayFabHttp", "PlayFabHTTP.cs"), [
    ("public static void SimplePostCall(string fullUrl", "PlayFab SimplePostCall", "return;"),
    ("private static void _MakeApiCall<TResult>(string apiEndpoint", "PlayFab API call", "return;"),
])
