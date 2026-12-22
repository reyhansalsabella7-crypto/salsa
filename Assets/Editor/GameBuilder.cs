using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Menu: Racing Car 3D > Build Game
public static class GameBuilder
{
    [MenuItem("Racing Car 3D/Build Game")]
    static void Build()
    {
        if (!Resources.Load("TMP Settings"))
        {
            EditorUtility.DisplayDialog("TextMeshPro", "Jalankan dulu: Window > TextMeshPro > Import TMP Essential Resources", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        foreach (string d in new[] { "Scenes", "Prefabs", "Generated" }) Directory.CreateDirectory("Assets/" + d);
        AssetDatabase.Refresh();

        MakeCar(0, "Falcon (Seimbang)", Color.red, 150, 900, 30, 1.6f, new Vector3(1.8f, 0.5f, 4f));
        MakeCar(1, "Thunder (Cepat)", new Color(1f, 0.75f, 0f), 190, 1200, 25, 1.3f, new Vector3(1.9f, 0.4f, 4.4f));
        MakeCar(2, "Viper (Lincah)", new Color(0f, 0.4f, 1f), 135, 1050, 36, 2f, new Vector3(1.7f, 0.6f, 3.6f));

        MainMenu(); Selection(); GamePlay(); Result();

        string[] names = { "MainMenu", "CarSelection", "GamePlay", "Result" };
        var list = new EditorBuildSettingsScene[4];
        for (int i = 0; i < 4; i++) list[i] = new EditorBuildSettingsScene(Path(names[i]), true);
        EditorBuildSettings.scenes = list;
        EditorSceneManager.OpenScene(Path("MainMenu"));
        EditorUtility.DisplayDialog("Selesai", "Game siap. Tekan Play.", "OK");
    }

    static string Path(string scene) { return "Assets/Scenes/" + scene + ".unity"; }

    static Material Mat(Color c)
    {
        string p = "Assets/Generated/m_" + ColorUtility.ToHtmlStringRGB(c) + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(p);
        if (!m) { m = new Material(Shader.Find(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline ? "Universal Render Pipeline/Lit" : "Standard")) { color = c }; AssetDatabase.CreateAsset(m, p); }
        return m;
    }

    static GameObject Shape(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Color c, bool solid = false)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        if (!solid) Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = Mat(c);
        return g;
    }

    static void MakeCar(int id, string name, Color color, float speed, float torque, float angle, float grip, Vector3 size)
    {
        GameObject car = new GameObject(name);
        Rigidbody rb = car.AddComponent<Rigidbody>();
        rb.mass = 1200; rb.linearDamping = 0.05f; rb.angularDamping = 0.5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        BoxCollider box = car.AddComponent<BoxCollider>();
        box.center = new Vector3(0, 0.8f, 0); box.size = size;
        Transform t = car.transform;
        Shape(PrimitiveType.Cube, t, box.center, size, color);
        Shape(PrimitiveType.Cube, t, new Vector3(0, 1.25f, -0.3f), new Vector3(size.x * 0.8f, 0.45f, size.z * 0.4f), new Color(0.1f, 0.15f, 0.2f));
        Shape(PrimitiveType.Cube, t, new Vector3(0, 1.2f, -size.z / 2), new Vector3(size.x, 0.1f, 0.3f), color);
        CarController c = car.AddComponent<CarController>();
        c.carName = name; c.maxSpeed = speed; c.motorTorque = torque; c.steerAngle = angle; c.grip = grip;
        c.wheels = new WheelCollider[4]; c.visuals = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            Vector3 pos = new Vector3((i % 2 == 0 ? -1 : 1) * size.x / 2, 0.5f, (i < 2 ? 1 : -1) * size.z * 0.33f);
            GameObject w = new GameObject("Wheel" + i);
            w.transform.SetParent(t, false); w.transform.localPosition = pos;
            WheelCollider wc = w.AddComponent<WheelCollider>();
            wc.radius = 0.4f; wc.mass = 25; wc.suspensionDistance = 0.2f;
            wc.suspensionSpring = new JointSpring { spring = 35000, damper = 4500, targetPosition = 0.5f };
            c.wheels[i] = wc;
            Transform v = new GameObject("Visual" + i).transform;
            v.SetParent(t, false); v.localPosition = pos;
            GameObject tyre = Shape(PrimitiveType.Cylinder, v, Vector3.zero, new Vector3(0.8f, 0.18f, 0.8f), new Color(0.05f, 0.05f, 0.05f));
            tyre.transform.localRotation = Quaternion.Euler(0, 0, 90);
            c.visuals[i] = v;
        }
        PrefabUtility.SaveAsPrefabAsset(car, "Assets/Prefabs/Car" + id + ".prefab");
        Object.DestroyImmediate(car);
    }

    static GameObject[] Cars()
    {
        var a = new GameObject[3];
        for (int i = 0; i < 3; i++) a[i] = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Car" + i + ".prefab");
        return a;
    }

    // ---------- UI ----------
    static Camera NewScene(out Transform canvas, out UIManager ui)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Camera cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
        cam.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.5f, 0.72f, 0.92f);
        cam.fieldOfView = 65;
        Light sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional; sun.shadows = LightShadows.Soft; sun.intensity = 1.1f;
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);
        GameObject cv = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        cv.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler s = cv.GetComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 0.5f;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        canvas = cv.transform;
        ui = new GameObject("UIManager").AddComponent<UIManager>();
        return cam;
    }

    static TMP_Text Text(Transform p, string text, float x, float y, float size)
    {
        var t = new GameObject("Text", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        t.transform.SetParent(p, false);
        t.rectTransform.anchoredPosition = new Vector2(x, y);
        t.rectTransform.sizeDelta = new Vector2(900, size * 6);
        t.text = text; t.fontSize = size; t.alignment = TextAlignmentOptions.Center;
        t.fontStyle = FontStyles.Bold; t.raycastTarget = false;
        return t;
    }

    static GameObject Button(Transform p, string label, float x, float y, UnityAction action)
    {
        GameObject g = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
        g.transform.SetParent(p, false);
        RectTransform r = g.GetComponent<RectTransform>();
        r.anchoredPosition = new Vector2(x, y); r.sizeDelta = new Vector2(320, 80);
        g.GetComponent<Image>().color = new Color(0.85f, 0.2f, 0.15f);
        Text(g.transform, label, 0, 0, 34).rectTransform.sizeDelta = r.sizeDelta;
        UnityEventTools.AddPersistentListener(g.GetComponent<Button>().onClick, action);
        return g;
    }

    static GameObject Panel(Transform p, string name)
    {
        GameObject g = new GameObject(name, typeof(RectTransform), typeof(Image));
        g.transform.SetParent(p, false);
        g.GetComponent<RectTransform>().sizeDelta = new Vector2(800, 700);
        g.GetComponent<Image>().color = new Color(0.05f, 0.07f, 0.1f, 0.96f);
        return g;
    }

    static void Save(string name) { EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), Path(name)); }

    // ---------- SCENE ----------
    static void MainMenu()
    {
        Transform c; UIManager ui; NewScene(out c, out ui);
        Text(c, "RACING CAR 3D", 0, 350, 100);
        Button(c, "Play", 0, 150, ui.Play);
        Button(c, "Select Car", 0, 50, ui.SelectCar);
        Button(c, "Settings", 0, -50, ui.ToggleSettings);
        Button(c, "Quit", 0, -150, ui.Quit);
        GameObject s = Panel(c, "SettingsPanel");
        ui.settingsPanel = s;
        ui.volumeText = Text(s.transform, "Volume", 0, 150, 50);
        Button(s.transform, "Volume -", -180, 0, ui.VolumeDown);
        Button(s.transform, "Volume +", 180, 0, ui.VolumeUp);
        Button(s.transform, "Close", 0, -180, ui.ToggleSettings);
        s.SetActive(false);
        Save("MainMenu");
    }

    static void Selection()
    {
        Transform c; UIManager ui; Camera cam = NewScene(out c, out ui);
        cam.transform.position = new Vector3(0, 3, -8);
        cam.transform.rotation = Quaternion.Euler(12, 0, 0);
        Shape(PrimitiveType.Cylinder, null, new Vector3(0, -0.1f, 0), new Vector3(7, 0.1f, 7), Color.gray);
        var m = new GameObject("CarSelectionManager").AddComponent<CarSelectionManager>();
        m.carPrefabs = Cars();
        m.previewPoint = new GameObject("PreviewPoint").transform;
        m.statText = Text(c, "", 0, 330, 40);
        Button(c, "Previous", -400, -400, m.Previous);
        Button(c, "Select", 0, -400, m.Select);
        Button(c, "Next", 400, -400, m.Next);
        Save("CarSelection");
    }

    static void Result()
    {
        Transform c; UIManager ui; NewScene(out c, out ui);
        Text(c, "HASIL BALAPAN", 0, 320, 80);
        ui.resultText = Text(c, "", 0, 80, 52);
        Button(c, "Play Again", -200, -250, ui.Play);
        Button(c, "Main Menu", 200, -250, ui.MainMenu);
        Save("Result");
    }

    static void GamePlay()
    {
        Transform c; UIManager ui; Camera cam = NewScene(out c, out ui);
        RenderSettings.fog = true; RenderSettings.fogColor = cam.backgroundColor;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 80; RenderSettings.fogEndDistance = 300;
        Transform world = new GameObject("Environment").transform;
        Shape(PrimitiveType.Cube, world, new Vector3(60, -0.5f, 35), new Vector3(400, 1, 400), new Color(0.25f, 0.5f, 0.2f), true);

        // Lintasan: kurva Catmull-Rom tertutup
        Vector2[] k = { new Vector2(0,0), new Vector2(0,80), new Vector2(20,130), new Vector2(80,140), new Vector2(120,100),
            new Vector2(80,60), new Vector2(130,20), new Vector2(120,-50), new Vector2(50,-70), new Vector2(10,-50) };
        int n = k.Length * 16;
        var pts = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            int s = i / 16; float t = i % 16 / 16f;
            Vector2 a = k[(s + k.Length - 1) % k.Length], b = k[s], d = k[(s + 1) % k.Length], e = k[(s + 2) % k.Length];
            Vector2 p = 0.5f * (2 * b + (d - a) * t + (2 * a - 5 * b + 4 * d - e) * t * t + (3 * b - a - 3 * d + e) * t * t * t);
            pts[i] = new Vector3(p.x, 0, p.y);
        }
        var v = new Vector3[n * 2]; var tri = new int[n * 6];
        for (int i = 0; i < n; i++)
        {
            Vector3 side = Vector3.Cross(Vector3.up, Dir(pts, i)) * 7f;
            v[i * 2] = pts[i] - side + Vector3.up * 0.03f;
            v[i * 2 + 1] = pts[i] + side + Vector3.up * 0.03f;
            int a = i * 2, b = (i + 1) % n * 2;
            new[] { a, b, a + 1, a + 1, b, b + 1 }.CopyTo(tri, i * 6);
        }
        Mesh mesh = new Mesh { vertices = v, triangles = tri };
        mesh.RecalculateNormals();
        AssetDatabase.CreateAsset(mesh, "Assets/Generated/Road.asset");
        GameObject road = new GameObject("Road", typeof(MeshFilter), typeof(MeshRenderer));
        road.GetComponent<MeshFilter>().sharedMesh = mesh;
        road.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.18f, 0.18f, 0.2f));

        for (int i = 0; i < n; i++) // pembatas jalan
            for (int s = 0; s < 2; s++)
            {
                Vector3 a = v[i * 2 + s], b = v[(i + 1) % n * 2 + s];
                GameObject w = Shape(PrimitiveType.Cube, world, (a + b) / 2 + Vector3.up * 0.5f,
                    new Vector3(0.5f, 1, Vector3.Distance(a, b) + 0.2f), i % 4 < 2 ? Color.red : Color.white, true);
                w.transform.rotation = Quaternion.LookRotation(b - a);
            }

        Random.InitState(7);
        for (int i = 0; i < n; i += 4) // pohon, gedung, lampu
        {
            Vector3 side = Vector3.Cross(Vector3.up, Dir(pts, i));
            Vector3 p = pts[i] + side * (i % 8 == 0 ? 18 : -18);
            if (Clear(pts, p, 12))
            {
                if (i % 24 == 0)
                {
                    float h = Random.Range(8f, 20f);
                    Shape(PrimitiveType.Cube, world, p + Vector3.up * h / 2, new Vector3(8, h, 8), new Color(0.65f, 0.6f, 0.55f), true);
                }
                else
                {
                    Shape(PrimitiveType.Cylinder, world, p + Vector3.up * 1.5f, new Vector3(0.8f, 1.5f, 0.8f), new Color(0.4f, 0.25f, 0.1f), true);
                    Shape(PrimitiveType.Sphere, world, p + Vector3.up * 4.5f, Vector3.one * 4, new Color(0.1f, 0.38f, 0.12f));
                }
            }
            Vector3 l = pts[i] + side * 8.5f;
            if (i % 16 == 4)
            {
                Shape(PrimitiveType.Cylinder, world, l + Vector3.up * 3, new Vector3(0.25f, 3, 0.25f), Color.gray);
                Shape(PrimitiveType.Sphere, world, l + Vector3.up * 6, Vector3.one * 0.8f, Color.yellow);
            }
        }

        var race = new GameObject("RaceManager").AddComponent<RaceManager>();
        var cm = new GameObject("CheckpointManager").AddComponent<CheckpointManager>();
        cm.race = race; cm.checkpoints = new Checkpoint[5];
        for (int i = 0; i < 5; i++) cm.checkpoints[i] = Gate(cm, pts, (i + 1) * n / 6, "Checkpoint" + (i + 1), Color.red);
        cm.finish = Gate(cm, pts, 0, "Finish", Color.white);

        Transform spawn = new GameObject("SpawnPoint").transform;
        spawn.position = pts[n - 4] + Vector3.up * 0.2f;
        spawn.rotation = Quaternion.LookRotation(Dir(pts, n - 4));
        cam.transform.position = spawn.position - spawn.forward * 8 + Vector3.up * 3.5f;

        race.carPrefabs = Cars(); race.spawnPoint = spawn;
        race.cameraFollow = cam.gameObject.AddComponent<CameraFollow>();
        race.timer = race.gameObject.AddComponent<RaceTimer>();
        race.score = race.gameObject.AddComponent<ScoreManager>();
        race.sound = new GameObject("AudioManager").AddComponent<AudioManager>();
        race.ui = ui;

        ui.timeText = Text(c, "00:00.00", 0, 480, 54);
        ui.speedText = Text(c, "0 km/jam", 700, -470, 46);
        ui.checkpointText = Text(c, "", -700, 480, 36);
        ui.messageText = Text(c, "", 0, 250, 56);
        ui.startButton = Button(c, "Start Race", 0, 0, race.StartRace);
        var pm = new GameObject("PauseManager").AddComponent<PauseManager>();
        pm.race = race;
        Button(c, "Pause", 760, 480, pm.Pause);
        pm.panel = Panel(c, "PausePanel");
        Text(pm.panel.transform, "PAUSE", 0, 230, 70);
        Button(pm.panel.transform, "Resume", 0, 60, pm.Resume);
        Button(pm.panel.transform, "Restart", 0, -50, pm.Restart);
        Button(pm.panel.transform, "Main Menu", 0, -160, pm.MainMenu);
        pm.panel.SetActive(false);
        Save("GamePlay");
    }

    static Vector3 Dir(Vector3[] p, int i) { return (p[(i + 1) % p.Length] - p[(i + p.Length - 1) % p.Length]).normalized; }

    static bool Clear(Vector3[] pts, Vector3 p, float min)
    {
        foreach (Vector3 q in pts) if (Vector3.Distance(p, q) < min) return false;
        return true;
    }

    static Checkpoint Gate(CheckpointManager m, Vector3[] p, int i, string name, Color color)
    {
        GameObject g = new GameObject(name);
        g.transform.position = p[i];
        g.transform.rotation = Quaternion.LookRotation(Dir(p, i));
        BoxCollider b = g.AddComponent<BoxCollider>();
        b.isTrigger = true; b.center = new Vector3(0, 2.5f, 0); b.size = new Vector3(14, 5, 1);
        Checkpoint c = g.AddComponent<Checkpoint>();
        c.manager = m;
        c.markers = new[] {
            Shape(PrimitiveType.Cube, g.transform, new Vector3(-7.5f, 2.5f, 0), new Vector3(0.5f, 5, 0.5f), color).GetComponent<Renderer>(),
            Shape(PrimitiveType.Cube, g.transform, new Vector3(7.5f, 2.5f, 0), new Vector3(0.5f, 5, 0.5f), color).GetComponent<Renderer>(),
            Shape(PrimitiveType.Cube, g.transform, new Vector3(0, 5.2f, 0), new Vector3(15.5f, 0.6f, 0.3f), color).GetComponent<Renderer>() };
        return c;
    }
}
