using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// Editor-only recovery check. Does not enter Play Mode, contact servers,
// change scenes, change build settings, or build an APK.
[InitializeOnLoad]
public static class CardWarsRecoveryValidation
{
    private static double nextCheck;
    private static bool completed;

    [Serializable]
    private class RecoveryReport
    {
        public string checkedAtUtc;
        public string unityVersion;
        public bool editorCompiledGameAssembly;
        public string[] missingCoreTypes;
        public int enabledBuildScenes;
        public string[] missingSceneAssets;
        public bool androidModuleInstalled;
        public bool androidSdkConfigured;
        public bool jdkConfigured;
        public string activeBuildTarget;
        public bool playModeTested;
        public string limitation;
    }

    static CardWarsRecoveryValidation()
    {
        nextCheck = EditorApplication.timeSinceStartup + 10;
        EditorApplication.update += CheckWhenReady;
    }

    private static void CheckWhenReady()
    {
        if (completed || EditorApplication.timeSinceStartup < nextCheck)
            return;
        nextCheck = EditorApplication.timeSinceStartup + 5;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)
            return;
        try
        {
            WriteReport();
            completed = true;
            EditorApplication.update -= CheckWhenReady;
        }
        catch (Exception error)
        {
            completed = true;
            EditorApplication.update -= CheckWhenReady;
            Debug.LogError("CardWars recovery validation failed: " + error.Message);
        }
    }

    [MenuItem("CardWars/Run Recovery Validation")]
    public static void WriteReport()
    {
        Assembly gameAssembly = null;
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (assembly.GetName().Name == "Assembly-CSharp")
            {
                gameAssembly = assembly;
                break;
            }
        }
        string[] coreTypes = { "GameState", "Deck", "Lane", "CardForm", "BattleManagerScript", "PlayerInfoScript", "PlayerDeckManager" };
        List<string> missingTypes = new List<string>();
        foreach (string name in coreTypes)
            if (gameAssembly == null || gameAssembly.GetType(name, false) == null)
                missingTypes.Add(name);

        int enabledScenes = 0;
        List<string> missingScenes = new List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (!scene.enabled)
                continue;
            enabledScenes++;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scene.path) == null)
                missingScenes.Add(scene.path);
        }
        string androidPath = Path.Combine(EditorApplication.applicationContentsPath, "PlaybackEngines/AndroidPlayer");
        string sdkPath = EditorPrefs.GetString("AndroidSdkRoot", "");
        string jdkPath = EditorPrefs.GetString("JdkPath", "");
        RecoveryReport report = new RecoveryReport();
        report.checkedAtUtc = DateTime.UtcNow.ToString("o");
        report.unityVersion = Application.unityVersion;
        report.editorCompiledGameAssembly = gameAssembly != null && missingTypes.Count == 0;
        report.missingCoreTypes = missingTypes.ToArray();
        report.enabledBuildScenes = enabledScenes;
        report.missingSceneAssets = missingScenes.ToArray();
        report.androidModuleInstalled = Directory.Exists(androidPath);
        report.androidSdkConfigured = !String.IsNullOrEmpty(sdkPath) && Directory.Exists(sdkPath);
        report.jdkConfigured = !String.IsNullOrEmpty(jdkPath) && Directory.Exists(jdkPath);
        report.activeBuildTarget = EditorUserBuildSettings.activeBuildTarget.ToString();
        report.playModeTested = false;
        report.limitation = "Checks loaded game types, scene asset resolution and configured tool directories only. Does not test gameplay, SDK/JDK compatibility or Android builds.";
        string destination = Path.GetFullPath(Path.Combine(Application.dataPath, "../RecoveryValidation"));
        Directory.CreateDirectory(destination);
        File.WriteAllText(Path.Combine(destination, "editor-validation.json"), JsonUtility.ToJson(report, true));
        Debug.Log("CardWars recovery validation saved. Game assembly: " + report.editorCompiledGameAssembly + "; scenes: " + enabledScenes + "; missing scenes: " + missingScenes.Count);
    }
}
