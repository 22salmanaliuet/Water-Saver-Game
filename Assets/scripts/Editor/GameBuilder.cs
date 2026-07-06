#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameBuilder : EditorWindow
{
    [MenuItem("Water Saver/✨ MAGIC SETUP BUTTON ✨")]
    public static void BuildEverything()
    {
        // 1. Setup Scene (Must be Empty so we can create a true 2D camera)
        Scene gameScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        gameScene.name = "Game";
        
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        camObj.transform.position = new Vector3(0, 0, -10);
        cam.backgroundColor = new Color(0.8f, 0.95f, 1f); // light blue
        cam.clearFlags = CameraClearFlags.SolidColor;
        camObj.AddComponent<AudioListener>(); // CRITICAL for sound to play

        // 2. Add Tags
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");
        AddTag(tagsProp, "CleanDrop");
        AddTag(tagsProp, "PollutedDrop");
        tagManager.ApplyModifiedProperties();

        // 3. Sprites
        Sprite circleSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        Sprite squareSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        // 4. Prefabs
        GameObject cleanDrop = CreateDrop("CleanDrop", new Color(0.1f, 0.5f, 1f), "CleanDrop", circleSprite);
        GameObject pollutedDrop = CreateDrop("PollutedDrop", new Color(0.5f, 0.3f, 0.1f), "PollutedDrop", circleSprite);

        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
        GameObject cleanPrefab = PrefabUtility.SaveAsPrefabAsset(cleanDrop, "Assets/Prefabs/CleanDrop.prefab");
        GameObject pollutedPrefab = PrefabUtility.SaveAsPrefabAsset(pollutedDrop, "Assets/Prefabs/PollutedDrop.prefab");
        DestroyImmediate(cleanDrop);
        DestroyImmediate(pollutedDrop);

        // 5. Bucket
        GameObject bucket = new GameObject("Bucket");
        bucket.transform.position = new Vector3(0, -4, 0);
        // Scale highly because default UISprite is only 32x32 pixels
        bucket.transform.localScale = new Vector3(15f, 2f, 1f); 
        SpriteRenderer sr = bucket.AddComponent<SpriteRenderer>();
        sr.sprite = squareSprite;
        sr.color = Color.white;
        BoxCollider2D bc = bucket.AddComponent<BoxCollider2D>();
        bc.isTrigger = true;
        bucket.AddComponent<PlayerController>();

        // 6. Spawner
        GameObject spawner = new GameObject("Spawner");
        spawner.transform.position = new Vector3(0, 6, 0);
        Spawner spawnerScript = spawner.AddComponent<Spawner>();
        spawnerScript.cleanDropPrefab = cleanPrefab;
        spawnerScript.pollutedDropPrefab = pollutedPrefab;

        // Add Clouds
        CreateClouds(circleSprite);

        // 7. UI Canvas
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();
        
        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        GameObject gmObj = new GameObject("GameManager");
        GameManager gm = gmObj.AddComponent<GameManager>();

        Text scoreText = CreateText(canvasObj.transform, "ScoreText", new Vector2(20, -20), TextAnchor.UpperLeft);
        Text timerText = CreateText(canvasObj.transform, "TimerText", new Vector2(0, -20), TextAnchor.UpperCenter);
        Text healthText = CreateText(canvasObj.transform, "HealthText", new Vector2(-20, -20), TextAnchor.UpperRight);
        
        gm.scoreText = scoreText;
        gm.timerText = timerText;
        gm.healthText = healthText;

        // 8. Screens
        GameObject gameOverScreen = CreatePanel(canvasObj.transform, "GameOverScreen", new Color(0.1f, 0.1f, 0.1f, 0.95f));
        Text goText = CreateText(gameOverScreen.transform, "Title", new Vector2(0, 50), TextAnchor.MiddleCenter);
        goText.text = "MISSION FAILED"; goText.fontSize = 60; goText.color = Color.red;
        CreateButton(gameOverScreen.transform, "Retry Mission", new Vector2(0, -50), gm, "RestartGame");

        GameObject gameWonScreen = CreatePanel(canvasObj.transform, "GameWonScreen", new Color(0.1f, 0.2f, 0.1f, 0.95f));
        Text gwText = CreateText(gameWonScreen.transform, "Title", new Vector2(0, 50), TextAnchor.MiddleCenter);
        gwText.text = "VICTORY"; gwText.fontSize = 60; gwText.color = Color.green;
        Text finalScore = CreateText(gameWonScreen.transform, "FinalScore", new Vector2(0, -20), TextAnchor.MiddleCenter);
        finalScore.color = Color.white;
        CreateButton(gameWonScreen.transform, "Play Again", new Vector2(0, -100), gm, "RestartGame");

        gm.gameOverScreen = gameOverScreen;
        gm.gameWonScreen = gameWonScreen;
        gm.endScoreText = finalScore;

        gameOverScreen.SetActive(false);
        gameWonScreen.SetActive(false);

        // SAVE THE GAME SCENE BEFORE CREATING MAIN MENU!
        EditorSceneManager.SaveScene(gameScene, "Assets/Game.unity");

        // 9. Create Main Menu Scene
        Scene menuScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        menuScene.name = "MainMenu";
        
        GameObject menuCamObj = new GameObject("Main Camera");
        menuCamObj.tag = "MainCamera";
        Camera menuCam = menuCamObj.AddComponent<Camera>();
        menuCam.orthographic = true;
        menuCam.backgroundColor = new Color(0.2f, 0.6f, 1f);
        menuCam.clearFlags = CameraClearFlags.SolidColor;
        
        GameObject menuCanvasObj = new GameObject("Canvas");
        Canvas menuCanvas = menuCanvasObj.AddComponent<Canvas>();
        menuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        menuCanvasObj.AddComponent<CanvasScaler>();
        menuCanvasObj.AddComponent<GraphicRaycaster>();
        
        GameObject menuEventSystem = new GameObject("EventSystem");
        menuEventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
        menuEventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        GameObject mainMenuManager = new GameObject("MainMenuManager");
        MainMenu menuScript = mainMenuManager.AddComponent<MainMenu>();

        Text titleText = CreateText(menuCanvasObj.transform, "TitleText", new Vector2(0, 100), TextAnchor.MiddleCenter);
        titleText.text = "WATER SAVER\n<size=40>Interactive Simulation</size>";
        titleText.fontSize = 80;
        titleText.color = new Color(0.1f, 0.8f, 1f);

        CreateMenuButton(menuCanvasObj.transform, "Start Journey", new Vector2(0, -50), menuScript, "StartGame");
        CreateMenuButton(menuCanvasObj.transform, "Exit Simulation", new Vector2(0, -150), menuScript, "QuitGame");

        EditorSceneManager.SaveScene(menuScene, "Assets/MainMenu.unity");

        // 10. Add to Build Settings
        EditorBuildSettingsScene[] buildScenes = new EditorBuildSettingsScene[2];
        buildScenes[0] = new EditorBuildSettingsScene("Assets/MainMenu.unity", true);
        buildScenes[1] = new EditorBuildSettingsScene("Assets/Game.unity", true);
        EditorBuildSettings.scenes = buildScenes;

        EditorUtility.DisplayDialog("Magic Setup Complete!", "I have built the entire game AND the Main Menu for you!\n\nThe camera is properly 2D, the bucket is HUGE, physics are fully wired, and sound effects are enabled!\n\nYou are currently looking at the Main Menu. Click PLAY to start the game!", "Awesome!");
    }

    static void AddTag(SerializedProperty tagsProp, string newTag)
    {
        for (int i = 0; i < tagsProp.arraySize; i++)
            if (tagsProp.GetArrayElementAtIndex(i).stringValue == newTag) return;
        tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
        tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = newTag;
    }

    static GameObject CreateDrop(string name, Color color, string tag, Sprite sprite)
    {
        GameObject drop = new GameObject(name);
        drop.tag = tag;
        drop.transform.localScale = new Vector3(3f, 3f, 1f); 
        SpriteRenderer sr = drop.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = 5; // Ensure drops are in front of clouds
        CircleCollider2D cc = drop.AddComponent<CircleCollider2D>();
        cc.isTrigger = true;
        
        Rigidbody2D rb = drop.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0; 

        drop.AddComponent<Drop>();
        return drop;
    }

    static Text CreateText(Transform parent, string name, Vector2 pos, TextAnchor alignment)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Text txt = obj.AddComponent<Text>();
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.alignment = alignment;
        txt.color = Color.white;
        Shadow shadow = obj.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.8f);
        shadow.effectDistance = new Vector2(2, -2);
        txt.fontSize = 30;
        txt.horizontalOverflow = HorizontalWrapMode.Overflow;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        RectTransform rt = txt.GetComponent<RectTransform>();
        if (alignment == TextAnchor.UpperLeft) { rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1); }
        else if (alignment == TextAnchor.UpperRight) { rt.anchorMin = new Vector2(1, 1); rt.anchorMax = new Vector2(1, 1); rt.pivot = new Vector2(1, 1); }
        else if (alignment == TextAnchor.UpperCenter) { rt.anchorMin = new Vector2(0.5f, 1); rt.anchorMax = new Vector2(0.5f, 1); rt.pivot = new Vector2(0.5f, 1); }
        else { rt.anchorMin = new Vector2(0.5f, 0.5f); rt.anchorMax = new Vector2(0.5f, 0.5f); rt.pivot = new Vector2(0.5f, 0.5f); }
        rt.anchoredPosition = pos;
        return txt;
    }

    static GameObject CreatePanel(Transform parent, string name, Color color)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Image img = obj.AddComponent<Image>();
        img.color = color;
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero;
        return obj;
    }

    static void CreateButton(Transform parent, string text, Vector2 pos, GameManager gm, string methodName)
    {
        GameObject obj = new GameObject("Button");
        obj.transform.SetParent(parent, false);
        Image img = obj.AddComponent<Image>();
        img.color = new Color(0.1f, 0.4f, 0.8f, 0.8f);
        Button btn = obj.AddComponent<Button>();
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(160, 50);
        
        Text txt = CreateText(obj.transform, "Text", Vector2.zero, TextAnchor.MiddleCenter);
        txt.text = text; txt.fontSize = 24;
        
        UnityEngine.Events.UnityAction action = new UnityEngine.Events.UnityAction(gm.RestartGame);
        UnityEditor.Events.UnityEventTools.AddVoidPersistentListener(btn.onClick, action);
    }

    static void CreateMenuButton(Transform parent, string text, Vector2 pos, MainMenu mm, string methodName)
    {
        GameObject obj = new GameObject("Button");
        obj.transform.SetParent(parent, false);
        Image img = obj.AddComponent<Image>();
        img.color = new Color(0.1f, 0.4f, 0.8f, 0.8f);
        Button btn = obj.AddComponent<Button>();
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(160, 50);
        
        Text txt = CreateText(obj.transform, "Text", Vector2.zero, TextAnchor.MiddleCenter);
        txt.text = text; txt.fontSize = 24;
        
        if (methodName == "StartGame") {
            UnityEngine.Events.UnityAction action = new UnityEngine.Events.UnityAction(mm.StartGame);
            UnityEditor.Events.UnityEventTools.AddVoidPersistentListener(btn.onClick, action);
        } else {
            UnityEngine.Events.UnityAction action = new UnityEngine.Events.UnityAction(mm.QuitGame);
            UnityEditor.Events.UnityEventTools.AddVoidPersistentListener(btn.onClick, action);
        }
    }

    static void CreateClouds(Sprite circleSprite)
    {
        GameObject cloudContainer = new GameObject("Clouds");
        
        // Layering stretched circles to create a realistic, fluffy cloud bank at the top
        CreateCloudPart(cloudContainer.transform, new Vector2(-5, 6f), new Vector2(18f, 6f), circleSprite);
        CreateCloudPart(cloudContainer.transform, new Vector2(0, 6.5f), new Vector2(25f, 7f), circleSprite);
        CreateCloudPart(cloudContainer.transform, new Vector2(5, 6f), new Vector2(18f, 6f), circleSprite);
        CreateCloudPart(cloudContainer.transform, new Vector2(-8, 5.5f), new Vector2(12f, 4f), circleSprite);
        CreateCloudPart(cloudContainer.transform, new Vector2(8, 5.5f), new Vector2(12f, 4f), circleSprite);
    }

    static void CreateCloudPart(Transform parent, Vector2 pos, Vector2 scale, Sprite sprite)
    {
        GameObject part = new GameObject("CloudPart");
        part.transform.SetParent(parent);
        part.transform.position = new Vector3(pos.x, pos.y, 0);
        part.transform.localScale = new Vector3(scale.x, scale.y, 1);
        SpriteRenderer sr = part.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        // Light fluffy gray-white color
        sr.color = new Color(0.9f, 0.92f, 0.95f, 0.95f);
        // Ensure it stays in the background behind the drops
        sr.sortingOrder = -10; 
    }
}
#endif
