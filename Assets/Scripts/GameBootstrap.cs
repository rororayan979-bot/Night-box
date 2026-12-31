using UnityEngine;

public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        var root = new GameObject("CityGame");
        root.AddComponent<WorldBuilder>();
        root.AddComponent<MissionManager>();
        root.AddComponent<MobileControls>();
    }
}
