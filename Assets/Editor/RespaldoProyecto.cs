using System;
using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Crea un respaldo local (ZIP) del proyecto FUERA de la carpeta del repositorio, para poder recuperar
/// el trabajo aunque algo salga mal con Unity Version Control.
/// Menú: Requiem > Crear respaldo local del proyecto.
/// Destino: C:\Users\&lt;usuario&gt;\Respaldos_Requiem\Requiem_Black_Protocol_AAAA-MM-DD_HHMM.zip
/// Incluye Assets, Packages, ProjectSettings, Builds y los archivos de la raíz. No incluye Library,
/// Temp, Logs ni .plastic (Unity los regenera o son datos del control de versiones).
/// Para restaurar: descomprimir en una carpeta nueva y abrirla con Unity Hub (Unity 2022.3.62f2).
/// </summary>
public static class RespaldoProyecto
{
    private static readonly string[] Carpetas = { "Assets", "Packages", "ProjectSettings", "Builds", "_RespaldoMerge_20261204" };
    private static readonly string[] ArchivosRaiz = { "ignore.conf", ".vsconfig", "AGENTS.md" };

    [MenuItem("Requiem/Crear respaldo local del proyecto", true)]
    private static bool Validar() => !Application.isPlaying;

    [MenuItem("Requiem/Crear respaldo local del proyecto")]
    public static void Crear()
    {
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();

        string raiz = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        string destino = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Respaldos_Requiem");
        Directory.CreateDirectory(destino);
        string zip = Path.Combine(destino, "Requiem_Black_Protocol_" + DateTime.Now.ToString("yyyy-MM-dd_HHmm") + ".zip");

        int archivos = 0;
        try
        {
            using (ZipArchive archivo = ZipFile.Open(zip, ZipArchiveMode.Create))
            {
                foreach (string carpeta in Carpetas)
                {
                    string ruta = Path.Combine(raiz, carpeta);
                    if (!Directory.Exists(ruta)) continue;
                    string[] lista = Directory.GetFiles(ruta, "*", SearchOption.AllDirectories);
                    for (int i = 0; i < lista.Length; i++)
                    {
                        if (i % 20 == 0)
                            EditorUtility.DisplayProgressBar("Respaldo del proyecto", carpeta + "  (" + i + " / " + lista.Length + ")",
                                                             i / (float)Mathf.Max(1, lista.Length));
                        Agregar(archivo, raiz, lista[i]);
                        archivos++;
                    }
                }
                foreach (string nombre in ArchivosRaiz)
                {
                    string ruta = Path.Combine(raiz, nombre);
                    if (File.Exists(ruta)) { Agregar(archivo, raiz, ruta); archivos++; }
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        long bytes = new FileInfo(zip).Length;
        Debug.Log("RespaldoProyecto: RESPALDO CREADO en " + zip + "  (" + archivos + " archivos, " +
                  (bytes / (1024f * 1024f)).ToString("0.0") + " MB)");
    }

    private static void Agregar(ZipArchive archivo, string raiz, string ruta)
    {
        string relativa = ruta.Substring(raiz.Length).TrimStart('\\', '/').Replace('\\', '/');
        archivo.CreateEntryFromFile(ruta, relativa, System.IO.Compression.CompressionLevel.Optimal);
    }
}
