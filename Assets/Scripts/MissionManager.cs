using UnityEngine;
using UnityEngine.UI;

public class MissionManager : MonoBehaviour
{
    public static Vector3[] MarkerPositions;

    private int missionIndex;
    private GameObject marker;
    private Text objectiveText;
    private Text moneyText;
    private int money;

    private void Start()
    {
        CreateHud();
        if (MarkerPositions == null || MarkerPositions.Length == 0)
        {
            MarkerPositions = new[]
            {
                new Vector3(42f, 0.2f, -42f),
                new Vector3(42f, 0.2f, 0f),
                new Vector3(-42f, 0.2f, -42f)
            };
        }
        CreateMarker(0);
        UpdateHud();
    }

    private void Update()
    {
        if (marker == null) return;

        var player = GameObject.Find("Player");
        if (player == null) return;

        Vector3 checkPosition = player.transform.position;
        bool playerIsDriving = !player.activeInHierarchy;

        if (playerIsDriving)
            checkPosition = GetCurrentVehiclePosition();

        if (missionIndex == 1 && !playerIsDriving)
            return;

        if (missionIndex == 2 && !playerIsDriving)
            return;

        if (Vector3.Distance(checkPosition, marker.transform.position) < 5f)
            CompleteMission();
    }

    private Vector3 GetCurrentVehiclePosition()
    {
        foreach (var vehicle in FindObjectsOfType<VehicleController>())
        {
            if (vehicle.IsOccupied)
                return vehicle.transform.position;
        }
        return Vector3.zero;
    }

    private void CompleteMission()
    {
        money += 100;
        missionIndex++;
        Destroy(marker);

        if (missionIndex >= 3)
        {
            objectiveText.text = "Mission complete!\nReward: $" + money;
            UpdateHud();
            return;
        }

        CreateMarker(missionIndex);
        UpdateHud();
    }

    private void CreateMarker(int index)
    {
        marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.name = "MissionMarker";
        marker.transform.position = MarkerPositions[index];
        marker.transform.localScale = new Vector3(3f, 0.15f, 3f);
        var renderer = marker.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = index == 1 ? Color.yellow : new Color(0.15f, 0.85f, 1f);
        Destroy(marker.GetComponent<Collider>());
    }

    private void UpdateHud()
    {
        if (objectiveText == null) return;
        string[] objectives =
        {
            "Objective: Explore the city",
            "Objective: Find a vehicle",
            "Objective: Return to the garage"
        };

        objectiveText.text = missionIndex < objectives.Length
            ? objectives[missionIndex]
            : "Mission complete!";
        moneyText.text = "Cash: $" + money;
    }

    private void CreateHud()
    {
        var canvasObject = new GameObject("HUD");
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.AddComponent<GraphicRaycaster>();

        objectiveText = CreateText(canvasObject.transform, "Objective", new Vector2(20f, -20f),
            TextAnchor.UpperLeft, 22);
        moneyText = CreateText(canvasObject.transform, "Cash", new Vector2(-20f, -20f),
            TextAnchor.UpperRight, 22);
    }

    private static Text CreateText(Transform parent, string name, Vector2 anchoredPosition,
        TextAnchor anchor, int fontSize)
    {
        var textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);
        var text = textObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = anchor;
        text.raycastTarget = false;

        var rect = text.GetComponent<RectTransform>();
        rect.anchorMin = anchor == TextAnchor.UpperRight ? Vector2.one : Vector2.zero;
        rect.anchorMax = rect.anchorMin;
        rect.pivot = rect.anchorMin;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = new Vector2(430f, 70f);
        return text;
    }
}
