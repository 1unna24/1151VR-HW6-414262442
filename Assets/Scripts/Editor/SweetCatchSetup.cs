using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class SweetCatchSetup
{
    private const string PrefabFolder = "Assets/Prefabs";
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";

    [MenuItem("Sweet Catch/Build Assignment Scene")]
    public static void BuildAssignmentScene()
    {
        EnsureTag("Donut");
        EnsureTag("Bomb");
        EnsureFolder(PrefabFolder);
        RemoveIfExists("Apple");
        RemoveIfExists("Bomb");
        EnsureFolder("Assets/Scenes");

        var oldDonutPrefabPath = PrefabFolder + "/Apple.prefab";
        var donutPrefabPath = PrefabFolder + "/Donut.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(donutPrefabPath) == null && AssetDatabase.LoadAssetAtPath<GameObject>(oldDonutPrefabPath) != null)
            AssetDatabase.MoveAsset(oldDonutPrefabPath, donutPrefabPath);
        var donut = BuildPrefab("Assets/Donut.blend", PrefabFolder + "/Donut.prefab", "Donut", 1.25f);
        var bomb = BuildPrefab("Assets/black-handbomb.blend", PrefabFolder + "/Bomb.prefab", "Bomb", 1.25f);
        if (donut == null || bomb == null)
        {
            EditorUtility.DisplayDialog("Sweet Catch", "找不到 Assets/Donut.blend 或 Assets/black-handbomb.blend。請確認模型已完成匯入後再執行。", "確定");
            return;
        }

        var scene = SceneManager.GetActiveScene();
        if (!scene.IsValid()) scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        RemoveIfExists("SweetCatch_Runtime");

        var camera = Camera.main;
        if (camera == null)
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
        }
        camera.transform.position = new Vector3(0f, 10f, -12f);
        camera.transform.LookAt(new Vector3(0f, 0.8f, 0f));
        camera.fieldOfView = 40f;
        camera.clearFlags = CameraClearFlags.Skybox;

        // Blender model imports can include their own Camera and Light children.
        // Keep the gameplay camera as the only active camera, and hide the oversized
        // showcase model; the spawner uses the same source asset for bomb prefabs.
        foreach (var sceneCamera in Object.FindObjectsByType<Camera>())
            if (sceneCamera != camera) sceneCamera.enabled = false;
        var showcaseBomb = GameObject.Find("black-handbomb");
        if (showcaseBomb != null) showcaseBomb.SetActive(false);

        var runtime = new GameObject("SweetCatch_Runtime");
        var director = runtime.AddComponent<CatchGameDirector>();
        var spawner = runtime.AddComponent<CandySpawner>();
        SetField(spawner, "donutPrefab", donut);
        SetField(spawner, "bombPrefab", bomb);
        SetField(spawner, "interval", 1.2f);
        SetField(spawner, "spawnHeight", 6f);
        SetField(spawner, "fallSpeed", new Vector2(2f, 3.5f));
        SetField(spawner, "maxFallSpeed", new Vector2(4f, 6f));
        SetField(spawner, "accelerationDuration", 60f);
        SetField(spawner, "bombChance", 0.22f);

        var canvasObject = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        var score = MakeLabel(canvasObject.transform, "ScoreLabel", "Score  0", new Vector2(24, -24), new Vector2(300, 70), TextAnchor.UpperLeft);
        var timer = MakeLabel(canvasObject.transform, "TimerLabel", "Time  60", new Vector2(-24, -24), new Vector2(300, 70), TextAnchor.UpperRight);
        var message = MakeLabel(canvasObject.transform, "MessageLabel", "方向鍵移動盤子｜Donut +1｜Bomb -1", new Vector2(0, -100), new Vector2(850, 70), TextAnchor.UpperCenter);
        SetField(director, "scoreText", score);
        SetField(director, "timerText", timer);
        SetField(director, "messageText", message);
        SetField(director, "gameLength", 60f);

        var catcher = new GameObject("CatchZone");
        catcher.transform.position = new Vector3(0f, 1.3f, 0f);
        var box = catcher.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(2.2f, 0.3f, 2.2f);
        catcher.AddComponent<CatchZone>();
        var plate = GameObject.Find("plate") ?? GameObject.Find("Plate");
        var plateController = catcher.AddComponent<PlateController>();
        if (plate != null)
        {
            var platePosition = plate.transform.position;
            platePosition.y = 1.7f;
            plate.transform.position = platePosition;
        }
        SetField(plateController, "fixedPlateY", 1.7f);
        SetField(plateController, "gridSpacing", 2.5f);
        SetField(plateController, "gridSize", 3);
        SetField(spawner, "gridSpacing", 2.5f);
        SetField(spawner, "gridSize", 3);
        SetField(plateController, "plateVisual", plate != null ? plate.transform : null);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        var scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        EditorBuildSettings.scenes = scenes;
        Selection.activeGameObject = runtime;
        EditorUtility.DisplayDialog("Sweet Catch", "作業場景已建立。使用方向鍵讓盤子逐格移動至相鄰方塊中央；Donut 接到 +1 分，Bomb 接到 -1 分。按 Play 開始遊戲。", "開始遊玩");
    }

    private static GameObject BuildPrefab(string modelPath, string prefabPath, string itemTag, float scale)
    {
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (model == null) return null;

        var instance = new GameObject(itemTag);
        instance.tag = itemTag;
        var modelRoot = (GameObject)PrefabUtility.InstantiatePrefab(model);
        if (PrefabUtility.IsPartOfPrefabInstance(modelRoot))
            PrefabUtility.UnpackPrefabInstance(modelRoot, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

        if (itemTag == "Donut")
        {
            // Keep only the donut mesh from the Blender file; discard its camera,
            // light, plane, and other modeling helpers from the falling prefab.
            Renderer selectedRenderer = null;
            var renderers = modelRoot.GetComponentsInChildren<Renderer>(true);
            foreach (var renderer in renderers)
            {
                if (renderer.gameObject.name.Equals("Donut", System.StringComparison.OrdinalIgnoreCase) ||
                    renderer.gameObject.name.Equals("Donat", System.StringComparison.OrdinalIgnoreCase))
                {
                    selectedRenderer = renderer;
                    break;
                }
            }
            if (selectedRenderer == null)
            {
                foreach (var renderer in renderers)
                {
                    if (renderer.gameObject.name.IndexOf("plane", System.StringComparison.OrdinalIgnoreCase) >= 0) continue;
                    if (selectedRenderer == null || renderer.bounds.size.sqrMagnitude > selectedRenderer.bounds.size.sqrMagnitude)
                        selectedRenderer = renderer;
                }
            }
            if (selectedRenderer == null)
            {
                Object.DestroyImmediate(modelRoot);
                Object.DestroyImmediate(instance);
                return null;
            }

            var donutMesh = selectedRenderer.gameObject;
            if (donutMesh != modelRoot)
            {
                donutMesh.transform.SetParent(instance.transform, false);
                Object.DestroyImmediate(modelRoot);
            }
            else
            {
                donutMesh.transform.SetParent(instance.transform, false);
                foreach (Transform child in donutMesh.transform)
                    Object.DestroyImmediate(child.gameObject);
            }

            donutMesh.name = "Donut";
            donutMesh.transform.localPosition = new Vector3(0f, 0.02435463f, 0f);
            donutMesh.transform.localEulerAngles = new Vector3(-90f, 0f, 138.614f);
            donutMesh.transform.localScale = Vector3.one * 10f;
        }
        else
        {
            modelRoot.transform.SetParent(instance.transform, false);
            modelRoot.transform.localScale = Vector3.one;
            var modelRenderers = modelRoot.GetComponentsInChildren<Renderer>(true);
            var rawBounds = new Bounds(modelRoot.transform.position, Vector3.zero);
            foreach (var renderer in modelRenderers) rawBounds.Encapsulate(renderer.bounds);
            var rawSize = Mathf.Max(rawBounds.size.x, rawBounds.size.y, rawBounds.size.z, 0.01f);
            modelRoot.transform.localScale = Vector3.one * (scale / rawSize);

            // Blender model imports may include their own Camera and Light helpers.
            foreach (var childCamera in instance.GetComponentsInChildren<Camera>(true)) childCamera.enabled = false;
            foreach (var childLight in instance.GetComponentsInChildren<Light>(true)) childLight.enabled = false;
            foreach (var listener in instance.GetComponentsInChildren<AudioListener>(true)) listener.enabled = false;
        }

        var body = instance.AddComponent<Rigidbody>();
        body.mass = itemTag == "Bomb" ? 1.4f : 0.8f;
        body.linearDamping = 0.05f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        var remainingRenderers = instance.GetComponentsInChildren<Renderer>(true);
        var bounds = new Bounds(instance.transform.position, Vector3.zero);
        foreach (var renderer in remainingRenderers) bounds.Encapsulate(renderer.bounds);
        var sphere = instance.AddComponent<SphereCollider>();
        sphere.center = instance.transform.InverseTransformPoint(bounds.center);
        sphere.radius = Mathf.Max(bounds.extents.x, bounds.extents.y, bounds.extents.z, 0.25f);
        // Falling items must pass through the pastry tiles; the CatchZone trigger
        // handles catches while CatchItem removes anything that falls below the board.
        sphere.isTrigger = true;
        var catchItem = instance.AddComponent<CatchItem>();
        SetField(catchItem, "destroyBelowY", -0.3f);

        var prefab = PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
        Object.DestroyImmediate(instance);
        return prefab;
    }
    private static Text MakeLabel(Transform parent, string objectName, string value, Vector2 anchoredPosition, Vector2 size, TextAnchor alignment)
    {
        var go = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPosition;
        if (objectName == "TimerLabel")
        {
            rect.anchorMin = new Vector2(1, 1); rect.anchorMax = new Vector2(1, 1); rect.pivot = new Vector2(1, 1);
        }
        else if (objectName == "MessageLabel")
        {
            rect.anchorMin = new Vector2(0.5f, 1); rect.anchorMax = new Vector2(0.5f, 1); rect.pivot = new Vector2(0.5f, 1);
        }
        else
        {
            rect.anchorMin = new Vector2(0, 1); rect.anchorMax = new Vector2(0, 1); rect.pivot = new Vector2(0, 1);
        }
        var text = go.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = objectName == "MessageLabel" ? 30 : 34;
        text.color = Color.white;
        text.alignment = alignment;
        text.fontStyle = FontStyle.Bold;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        var outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0.13f, 0.05f, 0.18f, 0.9f);
        outline.effectDistance = new Vector2(2, -2);
        return text;
    }

    private static void EnsureTag(string tag)
    {
        var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var tags = settings.FindProperty("tags");
        for (var i = 0; i < tags.arraySize; i++) if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        settings.ApplyModifiedProperties();
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        var parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        var name = System.IO.Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }

    private static void RemoveIfExists(string objectName)
    {
        var old = GameObject.Find(objectName);
        if (old != null) Object.DestroyImmediate(old);
        var oldCanvas = GameObject.Find("HUD");
        if (oldCanvas != null) Object.DestroyImmediate(oldCanvas);
        var oldCatcher = GameObject.Find("CatchZone");
        if (oldCatcher != null) Object.DestroyImmediate(oldCatcher);
    }

    private static void SetField(object target, string fieldName, object value)
    {
        var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        if (field != null) field.SetValue(target, value);
    }
}


















