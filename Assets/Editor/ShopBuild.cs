using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ShopBuild
{
    [MenuItem("Spell Shop/Play in Editor")]
    public static void Play()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode) return;
        if(!UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Shop.unity");
        EditorApplication.EnterPlaymode();
    }

    [MenuItem("Spell Shop/Build Windows game")]
    public static void Windows()
    {
        PlayerSettings.productName = "The Spell Shop";
        PlayerSettings.companyName = "Spell Shop";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.resizableWindow = true;
        var result = BuildPipeline.BuildPlayer(
            new[] { "Assets/Shop.unity" },
            "Builds/Windows/SpellShop.exe",
            BuildTarget.StandaloneWindows64, BuildOptions.None);
        if (result.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Windows build failed: " + result.summary.result);
    }
}
