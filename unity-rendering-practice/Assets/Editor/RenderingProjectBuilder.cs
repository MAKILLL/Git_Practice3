using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class RenderingProjectBuilder
{
    public const string ScenePath = "Assets/Scenes/RenderingLab.unity";

    [MenuItem("Lesson 5/Create Fresh Lab Scene")]
    public static void CreateScene()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Materials");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Shader shader = Shader.Find("Lesson5/Opaque");
        if (shader == null || !shader.isSupported)
            throw new BuildFailedException("Lesson5/Opaque shader is unavailable or unsupported");
        string materialPath = "Assets/Materials/LabSurface.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, materialPath);
        }
        material.enableInstancing = false;
        var root = new GameObject("Exhibit - 400 objects");
        for (int index = 0; index < 400; index++)
        {
            var item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = "Exhibit_" + index.ToString("D3");
            item.transform.SetParent(root.transform);
            item.transform.position = new Vector3((index % 20 - 9.5f) * 1.2f, (index / 20 - 9.5f) * 1.2f, 0);
            item.transform.rotation = Quaternion.Euler(18, 28, 0);
            var renderer = item.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            Object.DestroyImmediate(item.GetComponent<Collider>());
        }
        Camera first = CreateCamera("Exhibit Camera", 0);
        first.tag = "MainCamera";
        CreateCamera("Presentation Camera", 1);
        new GameObject("Run Settings").AddComponent<RenderingRun>();
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
    }

    private static Camera CreateCamera(string name, float depth)
    {
        var camera = new GameObject(name).AddComponent<Camera>();
        camera.transform.position = new Vector3(0, 0, -30);
        camera.orthographic = true;
        camera.orthographicSize = 14;
        camera.nearClipPlane = 0.3f;
        camera.farClipPlane = 60;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.035f, 0.06f, 0.09f);
        camera.depth = depth;
        camera.renderingPath = RenderingPath.Forward;
        camera.allowHDR = false;
        camera.allowMSAA = false;
        camera.useOcclusionCulling = false;
        return camera;
    }

    [MenuItem("Lesson 5/Build Current Scene - Development Player")]
    public static void Build()
    {
        if (EditorSceneManager.GetActiveScene().path != ScenePath)
            throw new BuildFailedException("Open Assets/Scenes/RenderingLab.unity before building");
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        PlayerSettings.companyName = "Mire Education";
        PlayerSettings.productName = "Unity Rendering Lab";
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.runInBackground = true;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.Direct3D11 });
        PlayerSettings.gpuSkinning = false;
        PlayerSettings.MTRendering = true;
        PlayerSettings.SetStaticBatchingForPlatform(BuildTarget.StandaloneWindows64, false);
        PlayerSettings.SetDynamicBatchingForPlatform(BuildTarget.StandaloneWindows64, false);
        QualitySettings.vSyncCount = 0;
        QualitySettings.antiAliasing = 0;
        Directory.CreateDirectory("Build");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = Path.GetFullPath("Build/UnityRenderingLab.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.Development
        });
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new BuildFailedException(report.summary.result.ToString());
        Debug.Log("LESSON5 BUILD PASS bytes=" + report.summary.totalSize);
    }

    public static void CreateAndBuild()
    {
        CreateScene();
        Build();
    }
}
