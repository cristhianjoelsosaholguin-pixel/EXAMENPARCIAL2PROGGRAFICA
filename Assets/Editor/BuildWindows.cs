using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildWindows
{
    [MenuItem("FICCT/Build Windows")]
    public static void Build()
    {
        string ruta = "Build/Windows/EvacuacionFICCT.exe";
        string[] escenas = { "Assets/Scenes/Escenario.unity" };

        BuildPlayerOptions opciones = new BuildPlayerOptions
        {
            scenes = escenas,
            locationPathName = ruta,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport reporte = UnityEditor.BuildPipeline.BuildPlayer(opciones);
        if (reporte.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("Build fallida: " + reporte.summary.result);
            EditorApplication.Exit(1);
        }
        else
        {
            Debug.Log("Build completada: " + ruta);
            EditorApplication.Exit(0);
        }
    }
}
