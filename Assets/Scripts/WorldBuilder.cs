using UnityEngine;

public class WorldBuilder : MonoBehaviour
{
    private void Start()
    {
        RenderSettings.ambientLight = new Color(0.62f, 0.68f, 0.78f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.72f, 0.78f, 0.86f);
        RenderSettings.fogDensity = 0.008f;

        CreateLighting();
        CreateGround();
        CreateRoads();
        CreateBuildings();
        CreateProps();
        CreatePlayer();
        CreateVehicles();
        CreateNpcs();
        CreateMissionMarkers();
        CreateCamera();
    }

    private static void CreateLighting()
    {
        var lightObject = new GameObject("Sun");
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(1f, 0.94f, 0.78f);
        light.intensity = 1.15f;
        light.shadows = LightShadows.Soft;
        lightObject.transform.rotation = Quaternion.Euler(52f, -28f, 0f);

        RenderSettings.skybox = null;
    }

    private static void CreateGround()
    {
        var ground = CreatePrimitive("Ground", PrimitiveType.Cube, new Vector3(0f, -0.5f, 0f),
            new Vector3(180f, 1f, 180f), new Color(0.35f, 0.55f, 0.31f));
        ground.GetComponent<Renderer>().material.color = new Color(0.35f, 0.55f, 0.31f);
    }

    private static void CreateRoads()
    {
        CreateRoad("MainRoadX", new Vector3(0f, 0.02f, 0f), new Vector3(170f, 0.04f, 16f));
        CreateRoad("MainRoadZ", new Vector3(0f, 0.02f, 0f), new Vector3(16f, 0.04f, 170f));

        for (int z = -70; z <= 70; z += 35)
        {
            if (Mathf.Abs(z) < 12) continue;
            CreateRoad("CrossRoad_" + z, new Vector3(0f, 0.025f, z), new Vector3(170f, 0.04f, 5f));
        }
        for (int x = -70; x <= 70; x += 35)
        {
            if (Mathf.Abs(x) < 12) continue;
            CreateRoad("CrossRoad_" + x, new Vector3(x, 0.025f, 0f), new Vector3(5f, 0.04f, 170f));
        }
    }

    private static void CreateRoad(string name, Vector3 position, Vector3 scale)
    {
        var road = CreatePrimitive(name, PrimitiveType.Cube, position, scale, new Color(0.16f, 0.17f, 0.19f));
        road.GetComponent<Renderer>().material.color = new Color(0.16f, 0.17f, 0.19f);
    }

    private static void CreateBuildings()
    {
        var colors = new[]
        {
            new Color(0.78f, 0.58f, 0.42f),
            new Color(0.55f, 0.62f, 0.70f),
            new Color(0.82f, 0.78f, 0.62f),
            new Color(0.62f, 0.45f, 0.54f)
        };

        int index = 0;
        for (int x = -65; x <= 65; x += 26)
        {
            for (int z = -65; z <= 65; z += 26)
            {
                if (Mathf.Abs(x) < 13 || Mathf.Abs(z) < 13) continue;
                float height = 8f + (index % 5) * 3f;
                var building = CreatePrimitive("Building_" + index++, PrimitiveType.Cube,
                    new Vector3(x + (index % 2), height * 0.5f, z),
                    new Vector3(15f, height, 15f), colors[index % colors.Length]);
                building.GetComponent<Renderer>().material.color = colors[index % colors.Length];

                var roof = CreatePrimitive("Roof_" + index, PrimitiveType.Cube,
                    building.transform.position + Vector3.up * (height * 0.5f + 0.35f),
                    new Vector3(15.4f, 0.7f, 15.4f), new Color(0.22f, 0.24f, 0.27f));
                roof.GetComponent<Renderer>().material.color = new Color(0.22f, 0.24f, 0.27f);
            }
        }
    }

    private static void CreateProps()
    {
        for (int i = -60; i <= 60; i += 20)
        {
            CreateStreetLamp(new Vector3(i, 0f, 8f));
            CreateStreetLamp(new Vector3(i, 0f, -8f));
        }

        var fountain = CreatePrimitive("Fountain", PrimitiveType.Cylinder, new Vector3(42f, 0.65f, -42f),
            new Vector3(5f, 0.65f, 5f), new Color(0.25f, 0.65f, 0.75f));
        fountain.GetComponent<Renderer>().material.color = new Color(0.25f, 0.65f, 0.75f);
    }

    private static void CreateStreetLamp(Vector3 position)
    {
        var pole = CreatePrimitive("LampPole", PrimitiveType.Cylinder, position + Vector3.up * 2.5f,
            new Vector3(0.12f, 2.5f, 0.12f), new Color(0.18f, 0.18f, 0.20f));
        pole.GetComponent<Renderer>().material.color = new Color(0.18f, 0.18f, 0.20f);
        var bulb = CreatePrimitive("Lamp", PrimitiveType.Sphere, position + Vector3.up * 5f,
            new Vector3(0.7f, 0.7f, 0.7f), new Color(1f, 0.86f, 0.5f));
        bulb.GetComponent<Renderer>().material.color = new Color(1f, 0.86f, 0.5f);
    }

    private static void CreatePlayer()
    {
        var player = CreatePrimitive("Player", PrimitiveType.Capsule, new Vector3(0f, 1f, 18f),
            new Vector3(0.8f, 1f, 0.8f), new Color(0.18f, 0.45f, 0.88f));
        player.GetComponent<Renderer>().material.color = new Color(0.18f, 0.45f, 0.88f);

        var controller = player.AddComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.45f;
        controller.center = Vector3.zero;
        var playerController = player.AddComponent<PlayerController>();
        playerController.Initialize();
    }

    private static void CreateVehicles()
    {
        Vector3[] positions =
        {
            new Vector3(8f, 0.8f, 18f),
            new Vector3(-8f, 0.8f, 18f),
            new Vector3(18f, 0.8f, 8f),
            new Vector3(-18f, 0.8f, -8f),
            new Vector3(42f, 0.8f, 0f)
        };

        foreach (var position in positions)
            CreateVehicle("Car", position, position.x > 30f);
    }

    private static void CreateVehicle(string name, Vector3 position, bool isTaxi)
    {
        var car = new GameObject(name);
        car.transform.position = position;

        var body = CreatePrimitive("Body", PrimitiveType.Cube, Vector3.zero,
            new Vector3(3.8f, 0.8f, 1.8f),
            isTaxi ? new Color(1f, 0.78f, 0.08f) : new Color(0.75f, 0.15f, 0.12f));
        body.transform.SetParent(car.transform);
        body.transform.localPosition = Vector3.up * 0.35f;
        body.GetComponent<Renderer>().material.color =
            isTaxi ? new Color(1f, 0.78f, 0.08f) : new Color(0.75f, 0.15f, 0.12f);

        var cabin = CreatePrimitive("Cabin", PrimitiveType.Cube, Vector3.zero,
            new Vector3(2f, 0.75f, 1.65f), new Color(0.25f, 0.45f, 0.55f));
        cabin.transform.SetParent(car.transform);
        cabin.transform.localPosition = new Vector3(-0.2f, 1.05f, 0f);
        cabin.GetComponent<Renderer>().material.color = new Color(0.25f, 0.45f, 0.55f);

        foreach (var wheelPosition in new[] {
            new Vector3(-1.2f, -0.15f, 1f), new Vector3(1.2f, -0.15f, 1f),
            new Vector3(-1.2f, -0.15f, -1f), new Vector3(1.2f, -0.15f, -1f)})
        {
            var wheel = CreatePrimitive("Wheel", PrimitiveType.Cylinder, car.transform.position + wheelPosition,
                new Vector3(0.55f, 0.18f, 0.55f), new Color(0.08f, 0.08f, 0.08f));
            wheel.transform.SetParent(car.transform);
            wheel.transform.localPosition = wheelPosition;
            wheel.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            wheel.GetComponent<Renderer>().material.color = new Color(0.08f, 0.08f, 0.08f);
        }

        var rb = car.AddComponent<Rigidbody>();
        rb.mass = 900f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.FreezeRotationZ;
        car.AddComponent<BoxCollider>().size = new Vector3(3.8f, 1.8f, 1.8f);
        car.AddComponent<VehicleController>();
    }

    private static void CreateNpcs()
    {
        Vector3[] positions =
        {
            new Vector3(5f, 1f, 28f), new Vector3(-25f, 1f, 5f),
            new Vector3(35f, 1f, 28f), new Vector3(-35f, 1f, -28f),
            new Vector3(28f, 1f, -35f), new Vector3(-5f, 1f, 42f)
        };
        for (int i = 0; i < positions.Length; i++)
        {
            var npc = CreatePrimitive("NPC_" + i, PrimitiveType.Capsule, positions[i],
                new Vector3(0.7f, 1f, 0.7f),
                i % 2 == 0 ? new Color(0.7f, 0.38f, 0.55f) : new Color(0.25f, 0.65f, 0.42f));
            npc.GetComponent<Renderer>().material.color =
                i % 2 == 0 ? new Color(0.7f, 0.38f, 0.55f) : new Color(0.25f, 0.65f, 0.42f);
            npc.AddComponent<NpcController>();
        }
    }

    private static void CreateMissionMarkers()
    {
        MissionManager.MarkerPositions = new[]
        {
            new Vector3(42f, 0.2f, -42f),
            new Vector3(42f, 0.2f, 0f),
            new Vector3(-42f, 0.2f, -42f)
        };
    }

    private static void CreateCamera()
    {
        var player = GameObject.Find("Player");
        var cameraObject = new GameObject("Main Camera");
        var camera = cameraObject.AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.fieldOfView = 60f;
        cameraObject.transform.position = new Vector3(0f, 14f, 10f);
        cameraObject.AddComponent<CameraFollow>().target = player.transform;
    }

    private static GameObject CreatePrimitive(string name, PrimitiveType type, Vector3 position,
        Vector3 scale, Color color)
    {
        var primitive = GameObject.CreatePrimitive(type);
        primitive.name = name;
        primitive.transform.position = position;
        primitive.transform.localScale = scale;
        var renderer = primitive.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = color;
        return primitive;
    }
}
