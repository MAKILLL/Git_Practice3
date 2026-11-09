using UnityEditor;
using UnityEditor.SceneManagement;

public static class BatchBuilder
{
    public static void BuildPlayer()
    {
        EditorSceneManager.OpenScene(RenderingProjectBuilder.ScenePath);
        RenderingProjectBuilder.Build();
    }
}
