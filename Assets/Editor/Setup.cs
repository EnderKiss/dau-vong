using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using System.IO;

public static class Setup {
    static string Id => new DirectoryInfo(Application.dataPath).Parent.Name;
    const string Scene = "Assets/Main.unity";
    [MenuItem("Portfolio/Prepare scene")]
    public static void Init(){
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var cam = new GameObject("Camera").AddComponent<Camera>();
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(13,18,35,255);
        cam.gameObject.AddComponent<Game>();
        EditorSceneManager.SaveScene(scene,Scene);
        EditorBuildSettings.scenes = new[]{new EditorBuildSettingsScene(Scene,true)};
        EditorSettings.defaultBehaviorMode = EditorBehaviorMode.Mode2D;
        PlayerSettings.productName = Id;
        PlayerSettings.companyName = "EnderKiss";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.enderkiss."+Id.ToLowerInvariant());
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.defaultScreenWidth=450;
        PlayerSettings.defaultScreenHeight=800;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        AssetDatabase.SaveAssets();
        Debug.Log("Portfolio ready");
    }
    [MenuItem("Portfolio/Build APK")]
    public static void Android(){ Build(BuildTarget.Android, ".apk"); }
    public static void Desktop(){ Build(BuildTarget.StandaloneWindows64, ".exe"); }
    static void Build(BuildTarget target,string ext){
        Directory.CreateDirectory("Build");
        EditorUserBuildSettings.buildAppBundle=false;
        var report=BuildPipeline.BuildPlayer(new[]{Scene},"Build/"+Id+ext,target,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded) throw new System.Exception("Build failed");
    }
}
