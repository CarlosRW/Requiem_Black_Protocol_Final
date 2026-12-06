using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Compila el ejecutable de Windows (64 bits) con las escenas activas de File > Build Settings.
/// Menú: Requiem > Compilar ejecutable (Windows).
/// Salida: &lt;proyecto&gt;/Builds/Windows/Requiem Black Protocol.exe
/// (la carpeta Builds está en ignore.conf, así que no se sube al repositorio).
/// </summary>
public static class ConstructorBuild
{
    private const string Carpeta = "Builds/Windows";
    private const string Ejecutable = "Requiem Black Protocol.exe";

    [MenuItem("Requiem/Ejecutar el juego compilado")]
    public static void Ejecutar()
    {
        string exe = Path.Combine(Path.GetFullPath(Path.Combine(Application.dataPath, "..")), Carpeta, Ejecutable);
        if (!File.Exists(exe)) { Debug.LogError("ConstructorBuild: primero compila el ejecutable."); return; }
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(exe) { UseShellExecute = true });
    }

    [MenuItem("Requiem/Compilar ejecutable (Windows)", true)]
    private static bool Validar() => !Application.isPlaying && !BuildPipeline.isBuildingPlayer;

    [MenuItem("Requiem/Compilar ejecutable (Windows)")]
    public static void Compilar()
    {
        string[] escenas = EditorBuildSettings.scenes.Where(e => e.enabled).Select(e => e.path).ToArray();
        if (escenas.Length == 0)
        {
            Debug.LogError("ConstructorBuild: no hay escenas activas en Build Settings.");
            return;
        }

        string raiz = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        string carpeta = Path.Combine(raiz, Carpeta);
        Directory.CreateDirectory(carpeta);

        BuildPlayerOptions opciones = new BuildPlayerOptions
        {
            scenes = escenas,
            locationPathName = Path.Combine(carpeta, Ejecutable),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        Debug.Log("ConstructorBuild: compilando escenas -> " + string.Join(", ", escenas));
        BuildReport informe = BuildPipeline.BuildPlayer(opciones);
        BuildSummary r = informe.summary;

        if (r.result == BuildResult.Succeeded)
        {
            Debug.Log("ConstructorBuild: COMPILACIÓN CORRECTA en " + r.outputPath +
                      "  (" + (r.totalSize / (1024f * 1024f)).ToString("0.0") + " MB, " +
                      r.totalTime.TotalSeconds.ToString("0") + " s, " + r.totalWarnings + " advertencias)");
            EditorUtility.RevealInFinder(r.outputPath);
        }
        else
        {
            Debug.LogError("ConstructorBuild: la compilación terminó con resultado " + r.result +
                           " y " + r.totalErrors + " errores. Revisa la consola.");
        }
    }
}
