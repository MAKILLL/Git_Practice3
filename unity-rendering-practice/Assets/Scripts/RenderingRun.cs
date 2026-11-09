using System;
using System.IO;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class RenderingRun : MonoBehaviour
{
    private ProfilerRecorder draws;
    private ProfilerRecorder setPass;
    private ProfilerRecorder triangles;
    private string evidenceDirectory;
    private int frame;

    [Serializable]
    private sealed class Evidence
    {
        public string unity;
        public string graphicsApi;
        public int width;
        public int height;
        public int activeCameras;
        public int renderers;
        public bool countersAvailable;
        public long drawCalls;
        public long setPassCalls;
        public long triangleCount;
    }

    private void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        Application.runInBackground = true;
        string[] arguments = Environment.GetCommandLineArgs();
        for (int index = 1; index < arguments.Length; index++)
        {
            if (arguments[index] != "--evidence-dir")
                continue;
            if (++index == arguments.Length)
                throw new ArgumentException("--evidence-dir requires a directory");
            evidenceDirectory = Path.GetFullPath(arguments[index]);
        }
        if (evidenceDirectory == null)
            return;
        Directory.CreateDirectory(evidenceDirectory);
        draws = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
        setPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
        triangles = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
    }

    private void Update()
    {
        if (evidenceDirectory == null)
            return;
        frame++;
        if (frame == 180)
        {
            var evidence = new Evidence
            {
                unity = Application.unityVersion,
                graphicsApi = SystemInfo.graphicsDeviceType.ToString(),
                width = Screen.width,
                height = Screen.height,
                activeCameras = Camera.allCamerasCount,
                renderers = FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Length,
                countersAvailable = draws.Valid && setPass.Valid && triangles.Valid,
                drawCalls = draws.Valid ? draws.LastValue : -1,
                setPassCalls = setPass.Valid ? setPass.LastValue : -1,
                triangleCount = triangles.Valid ? triangles.LastValue : -1
            };
            File.WriteAllText(Path.Combine(evidenceDirectory, "rendering.json"), JsonUtility.ToJson(evidence, true));
            ScreenCapture.CaptureScreenshot(Path.Combine(evidenceDirectory, "player.png"));
            Debug.Log("LESSON5 EVIDENCE " + JsonUtility.ToJson(evidence));
        }
        // Leave rendered frames for the asynchronous screenshot before exiting.
        if (frame == 210)
            Application.Quit(0);
    }

    private void OnDestroy()
    {
        draws.Dispose();
        setPass.Dispose();
        triangles.Dispose();
    }
}
