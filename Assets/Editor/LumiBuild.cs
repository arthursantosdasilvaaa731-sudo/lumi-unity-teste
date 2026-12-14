using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Build chamado pelo GitHub Actions (GameCI): cria a cena e compila.
public static class LumiBuild
{
    const string CenaPath = "Assets/Scenes/Main.unity";

    static string Arg(string nome, string padrao)
    {
        var args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == "-" + nome) return args[i + 1];
        return padrao;
    }

    public static void CriarCena()
    {
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = new GameObject("Main Camera").AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.02f, 0.03f, 0.08f);
        new GameObject("Lumi").AddComponent<OlaLumi>();
        EditorSceneManager.SaveScene(cena, CenaPath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(CenaPath, true) };
    }

    public static void Build()
    {
        CriarCena();
        var alvo = (BuildTarget)Enum.Parse(typeof(BuildTarget), Arg("buildTarget", "Android"));
        var saida = Arg("customBuildPath", alvo == BuildTarget.Android ? "build/Android/jogo.apk" : "build/WebGL");
        PlayerSettings.companyName = "Lumi";
        PlayerSettings.productName = "Ola Lumi";
        if (alvo == BuildTarget.Android)
        {
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.lumi.unityteste");
            EditorUserBuildSettings.buildAppBundle = false;
        }
        if (alvo == BuildTarget.WebGL)
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { CenaPath },
            locationPathName = saida,
            target = alvo,
            options = BuildOptions.None
        });
        Debug.Log("Resultado do build: " + r.summary.result);
        if (r.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            EditorApplication.Exit(1);
    }
}
