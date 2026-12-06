using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>
/// Herramienta de Editor que construye la escena de la Zona 2 ("Assets/Scenes/Nivel2.unity").
/// Menú: Requiem > Construir escena Nivel 2 (Sector B).
///
/// El mapa se pinta con los MISMOS tiles "Laboratorio" que la Zona 1. Las piezas de pared, esquinas y
/// pasillos se eligieron con las reglas de autotile deducidas del mapa de la Zona 1 (qué tile usa el
/// equipo según qué celdas de suelo tiene alrededor), así el Sector B mantiene el mismo estilo y las
/// mismas colisiones, pero con una distribución nueva de 5 salas:
///   R0 Llegada -> R1 Contención (oleadas) -> R2 Almacén (armas) -> R3 Criadero (nidos + tóxico)
///   -> R4 Laboratorio central (Muestra Génesis + extracción).
///
/// Volver a ejecutarla regenera la escena desde cero (pide confirmación si ya existe).
/// </summary>
public static class ConstructorNivel2
{
    private const string RutaEscena = "Assets/Scenes/Nivel2.unity";
    private const string RutaJugador = "Assets/Prefabs/REQUIEM-01.prefab";
    private const string RutaInfectado = "Assets/Prefabs/Infectado.prefab";
    private const string RutaBotiquin = "Assets/Prefabs/Botiquin.prefab";
    private const string RutaMunicion = "Assets/Prefabs/Municion.prefab";

    private const int OrigenX = -11;
    private const int OrigenYSuperior = 20;
    // Índice de paleta -> GUID del tile (mismos tiles "Laboratorio" que la Zona 1)
    private static readonly Dictionary<int, string> Paleta = new Dictionary<int, string>
    {
        { 8, "e1dd07c7625a4c348b692e99ecb8c3ab" }, // Laboratorio_39
        { 9, "d116bf3827b0e4d4e9e29a71315f40c0" }, // Laboratorio_12
        { 10, "2e6ac05f2293e154ea843ad9cd90148e" }, // Laboratorio_82
        { 11, "e8a33057ba1f2814dad6e599306d2fc4" }, // Laboratorio_35
        { 12, "65fece23b4660b6479b58cdd04d804d9" }, // Laboratorio_10
        { 14, "c12e8a13768ac21419dbdb0fc291ee9a" }, // Laboratorio_65
        { 15, "5f11a0c3d6e60cb4b92c395aa7a9d7f0" }, // Laboratorio_31
        { 16, "6a64f23866f3eed409d5fe85b4de04ad" }, // Laboratorio_4
        { 17, "9d3438737ea009d4195d7c043c80331d" }, // Laboratorio_16
        { 19, "9a3a5b2038430fd448db4d255bddc07f" }, // Laboratorio_33
        { 21, "2802cfa26c0a0a540b8dc7eebdff9e00" }, // Laboratorio_0
        { 24, "e120a2bd7c3bc064cb68ee5e165c6751" }, // Laboratorio_59
        { 25, "437f888467870e646aea496e792c44a2" }, // Laboratorio_57
        { 26, "eb6cbb6668d733d4b8562049f08dc0c6" }, // Laboratorio_56
        { 28, "d55ddeed3d8d4274fa15b8ba933de342" }, // Laboratorio_3
        { 29, "f9acffe8cb587bb449ac179f40fc5ddf" }, // Laboratorio_17
        { 30, "3d19e3a2f6c23ee498be0eb5fffc3aba" }, // Laboratorio_7
        { 31, "4757236abc552eb41a07cfadaddb88c0" }, // Laboratorio_6
        { 32, "d90688239118d2543b1c9dab0eef0921" }, // Laboratorio_29
        { 33, "ac80bc5a4ae912c46b95c16e007241b7" }, // Laboratorio_8
        { 35, "453867d852556974d98dd754be9a0d5e" }, // Laboratorio_41
        { 36, "e71c6f6c64e8ddb45907f7f0eb6af112" }, // Laboratorio_52
        { 37, "efaa7e9d93c4a3d409e85c543936226e" }, // Laboratorio_91
        { 38, "24814f73ce3404e438127839f60d1162" }, // Laboratorio_90
        { 39, "0758e6cbd78913849ad323743a925822" }, // Laboratorio_54
        { 40, "fbeb5b4922fed7d4f9cbee4a60899a2f" }, // Laboratorio_40
    };
    // Cada carácter es (char)(48 + índice de paleta). Fila 0 = la más alta.
    private static readonly string[] Filas =
    {
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::ONNNNNNNNNNNN9:::::::::::::::::::::::::::::ONNNNNNNNNNNNNNNNNN9:::::::::",
        ":::::::::::::::::::::::::ONNNNNNNNNNNNNNNNNN9::PA@@@@@@@@@@M;:::::::::::::::::::::::::::::PA@@@@@@@@@@@@@@@@M;:::::::::",
        ":::::::::::::::::::::::::PA@@@@@@@@@@@@@@@@M;::P8XXXXXXXXXXS;::ONNNNNNNNNNNNNNNNNNNNNN9:::P8XXXXXXXXXXXXXXXXS;:::::::::",
        ":::::::::ONNNNNNNNNNNNN9:P8XXXXXXXXXXXXXXXXS;::PTEEEEEEEEEEW;::PA@@@@@@@@@@@@@@@@@@@@M;:::PTEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::PA@@@@@@@@@@@M;:PTEEEEEEEEEEEEEEEEW;::PTEEEEEEEEEEW;::P8XXXXXXXXXXXXXXXXXXXXS;:::PTEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::P8XXXXXXXXXXXS;:PTEEEEEEEEEEEEEEEEW;::PTEEEEEEEEEEW;::PTEEEEEEEEEEEEEEEEEEEEW;:::PTEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::PTEEEEEEEEEEEW;:PTEEEEEEEEEEEEEEEEW;::PTEEEEEEEEEEW;::PTEEEEEEEEEEEEEEEEEEEEW;:::PTEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::PTEEEEEEEEEEEW<NQTEEEEEEEEEEEEEEEEW;::PTEEEEEEEEEEW;::PTEEEEEEEEEEEEEEEEEEEEW;:::PTEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::PTEEEEEEEEEEEWL@@>EEEEEEEEEEEEEEEEW;::PTEEEEEEEEEEW;::PTEEEEEEEEEEEEEEEEEEEEW;:::PTEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::PTEEEEEEEEEEEVXXXUEEEEEEEEEEEEEEEEW;::PTEEEEEEEEEEW;::PTEEEEEEEEEEEEEEEEEEEEW;:::PTEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::PTEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEW;::PTEEEEEEEEEEW<NNQTEEEEEEEEEEEEEEEEEEEEW;:::PTEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::PTEEEEEEEEEEEWHJITEEEEEEEEEEEEEEEEW<NNQTEEEEEEEEEEWL@@@>EEEEEEEEEEEEEEEEEEEEW;:::PTEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::PTEEEEEEEEEEEW;:PTEEEEEEEEEEEEEEEEWL@@@>EEEEEEEEEEVXXXXUEEEEEEEEEEEEEEEEEEEEW;:::PTEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::PTEEEEEEEEEEEW;:PTEEEEEEEEEEEEEEEEVXXXXUEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEW;:::PTEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::?JJJJJJJJJJJJJC:PTEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEWHJJITEEEEEEEEEEEEEEEEEEEEW;:::PTEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::::::::::::::::::PTEEEEEEEEEEEEEEEEWHJJITEEEEEEEEEEW;::PTEEEEEEEEEEEEEEEEEEEEW<NNNQTEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::::::::::::::::::PTEEEEEEEEEEEEEEEEW;::PTEEEEEEEEEEW;::PTEEEEEEEEEEEEEEEEEEEEWL@@@@>EEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::::::::::::::::::PTEEEEEEEEEEEEEEEEW;::PTEEEEEEEEEEW;::PTEEEEEEEEEEEEEEEEEEEEVXXXXXUEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::::::::::::::::::?JJJJJJJJJJJJJJJJJJC::?JJJJJJJJJJJJC::PTEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::PTEEEEEEEEEEEEEEEEEEEEWHJJJITEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::PTEEEEEEEEEEEEEEEEEEEEW;:::PTEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::PTEEEEEEEEEEEEEEEEEEEEW;:::PTEEEEEEEEEEEEEEEEW;:::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::?JJJJJJJJJJJJJJJJJJJJJJC:::?JJJJJJJJJJJJJJJJJJC:::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
        ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
    };

    [MenuItem("Requiem/Construir escena Nivel 2 (Sector B)", true)]
    private static bool ValidarFueraDeJuego() => !Application.isPlaying; // no se puede usar en Play Mode

    [MenuItem("Requiem/Construir escena Nivel 2 (Sector B)")]
    public static void Construir()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(RutaEscena) != null &&
            !EditorUtility.DisplayDialog("Nivel 2", "La escena Nivel2 ya existe. ¿Regenerarla desde cero?", "Regenerar", "Cancelar"))
            return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        GameObject prefJugador = AssetDatabase.LoadAssetAtPath<GameObject>(RutaJugador);
        GameObject prefInfectado = AssetDatabase.LoadAssetAtPath<GameObject>(RutaInfectado);
        GameObject prefBotiquin = AssetDatabase.LoadAssetAtPath<GameObject>(RutaBotiquin);
        GameObject prefMunicion = AssetDatabase.LoadAssetAtPath<GameObject>(RutaMunicion);
        if (prefJugador == null || prefInfectado == null || prefBotiquin == null || prefMunicion == null)
        {
            Debug.LogError("ConstructorNivel2: no se encontraron los prefabs en Assets/Prefabs.");
            return;
        }

        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // ---------------- Mapa ----------------
        GameObject grid = new GameObject("Grid", typeof(Grid));
        GameObject goTilemap = new GameObject("Tilemap", typeof(Tilemap), typeof(TilemapRenderer));
        goTilemap.transform.SetParent(grid.transform, false);
        Tilemap tilemap = goTilemap.GetComponent<Tilemap>();
        Rigidbody2D rbMapa = goTilemap.AddComponent<Rigidbody2D>();
        rbMapa.bodyType = RigidbodyType2D.Static;
        TilemapCollider2D colTiles = goTilemap.AddComponent<TilemapCollider2D>();
        colTiles.usedByComposite = true;
        colTiles.extrusionFactor = 0.00001f; // igual que la Zona 1: evita huecos entre celdas al componer
        CompositeCollider2D compuesto = goTilemap.AddComponent<CompositeCollider2D>();
        compuesto.geometryType = CompositeCollider2D.GeometryType.Polygons;

        Dictionary<int, TileBase> tiles = new Dictionary<int, TileBase>();
        foreach (var par in Paleta)
        {
            TileBase t = AssetDatabase.LoadAssetAtPath<TileBase>(AssetDatabase.GUIDToAssetPath(par.Value));
            if (t == null) Debug.LogWarning("ConstructorNivel2: falta el tile con GUID " + par.Value);
            tiles[par.Key] = t;
        }
        for (int fila = 0; fila < Filas.Length; fila++)
        {
            string f = Filas[fila];
            for (int col = 0; col < f.Length; col++)
            {
                int indice = f[col] - 48;
                if (tiles.TryGetValue(indice, out TileBase tile) && tile != null)
                    tilemap.SetTile(new Vector3Int(OrigenX + col, OrigenYSuperior - fila, 0), tile);
            }
        }

        // ---------------- Física de las paredes ----------------
        // El TilemapCollider2D procesa los tiles nuevos de forma diferida; si la escena se guarda antes,
        // el CompositeCollider2D queda sin geometría (0 formas) y las paredes no tienen física.
        // Por eso se fuerza el cálculo aquí y se comprueba el resultado.
        tilemap.RefreshAllTiles();
        colTiles.ProcessTilemapChanges();
        compuesto.GenerateGeometry();
        if (compuesto.pathCount == 0)
        {
            // Respaldo: colisionador por tile (una caja por celda de pared), sin composite.
            Debug.LogWarning("ConstructorNivel2: el composite no generó geometría; se usan colisionadores por tile.");
            colTiles.usedByComposite = false;
            Object.DestroyImmediate(compuesto);
            colTiles.ProcessTilemapChanges();
        }
        else
        {
            Debug.Log("ConstructorNivel2: física de paredes generada (" + compuesto.pathCount + " contornos, " +
                      compuesto.pointCount + " vértices).");
        }

        // ---------------- Jugador y cámara ----------------
        GameObject jugador = (GameObject)PrefabUtility.InstantiatePrefab(prefJugador);
        jugador.transform.position = new Vector3(3.5f, 3.5f, 0f);
        CircleCollider2D colJugador = jugador.GetComponent<CircleCollider2D>();
        if (colJugador != null) { colJugador.offset = new Vector2(0f, -0.2f); Registrar(colJugador); }
        Registrar(jugador.transform);

        GameObject camara = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        camara.tag = "MainCamera";
        camara.transform.SetParent(jugador.transform, false);
        camara.transform.localPosition = new Vector3(0f, 0f, -10f);
        Camera cam = camara.GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.04f, 0.06f, 0.08f);

        new GameObject("MenuPausa").AddComponent<MenuPausa>();

        // ---------------- Objetos por sala ----------------
        Transform objetos = new GameObject("OBJETOS").transform;
        Transform enemigos = new GameObject("INFECTADOS").transform;

        // R0 Llegada (zona segura)
        CrearRecolectable(prefMunicion, new Vector2(8.5f, 6.5f), objetos);

        // R1 Contención: dos oleadas
        SalaContencion r1 = new GameObject("Sala R1 (Contención)").AddComponent<SalaContencion>();
        r1.Configurar("SALA DE CONTENCIÓN B-1", new Vector2(16f, -4f), new Vector2(32f, 10f), prefInfectado,
            new[] { CrearPuerta(15.5f, 4.5f), CrearPuerta(32.5f, 0.5f) },
            // Puntos de aparición en la mitad este: a 6+ unidades de la entrada para dar tiempo a reaccionar
            new[] { V(29.5f, 8.5f), V(30.5f, 3f), V(29.5f, -3f), V(25.5f, -3.5f), V(25.5f, 9f) },
            new[] { CrearOleada(3, 0, 0), CrearOleada(2, 2, 0) },
            new NidoInfeccion[0]);
        CrearRecolectable(prefBotiquin, new Vector2(30.5f, 8.5f), objetos);

        // R2 Almacén: armas y suministros, pocos enemigos
        CrearCofre(new Vector2(40.5f, 8.5f), TipoArma.Escopeta, objetos);
        CrearCofre(new Vector2(45.5f, 8.5f), TipoArma.Subfusil, objetos);
        CrearRecolectable(prefBotiquin, new Vector2(39.5f, -3.5f), objetos);
        CrearRecolectable(prefMunicion, new Vector2(46.5f, -3.5f), objetos);
        CrearRecolectable(prefMunicion, new Vector2(43f, -3.5f), objetos);
        CrearInfectado(prefInfectado, TipoInfectado.Normal, new Vector2(42.5f, 4.5f), enemigos);
        CrearInfectado(prefInfectado, TipoInfectado.Corredor, new Vector2(45.5f, 1.5f), enemigos);

        // R3 Criadero: nidos + charcos tóxicos + oleada con Bruto
        NidoInfeccion n1 = CrearNido(prefInfectado, new Vector2(58.5f, 6f), objetos);
        NidoInfeccion n2 = CrearNido(prefInfectado, new Vector2(70f, 6f), objetos);
        NidoInfeccion n3 = CrearNido(prefInfectado, new Vector2(63.5f, -6f), objetos);
        CrearToxico(new Vector2(61.5f, 1.5f), new Vector2(3f, 2.5f), objetos);
        CrearToxico(new Vector2(67.5f, -2.5f), new Vector2(2.5f, 3f), objetos);
        CrearToxico(new Vector2(57.5f, -5.5f), new Vector2(2f, 2f), objetos);
        SalaContencion r3 = new GameObject("Sala R3 (Criadero)").AddComponent<SalaContencion>();
        r3.Configurar("CRIADERO B-3", new Vector2(54f, -8f), new Vector2(74f, 9f), prefInfectado,
            new[] { CrearPuerta(53.5f, 1.5f), CrearPuerta(74.5f, -3.5f) },
            new[] { V(71.5f, 7.5f), V(72f, 0f), V(66f, -7.5f), V(65f, 7.5f) },
            new[] { CrearOleada(2, 0, 1) },
            new[] { n1, n2, n3 });
        CrearRecolectable(prefMunicion, new Vector2(55.5f, -7.5f), objetos);
        CrearRecolectable(prefMunicion, new Vector2(72.5f, 7.5f), objetos);
        CrearRecolectable(prefBotiquin, new Vector2(72.5f, -7.5f), objetos);

        // R4 Laboratorio central: muestra, extracción y enemigos de guardia
        MuestraGenesis muestra = new GameObject("Muestra Génesis").AddComponent<MuestraGenesis>();
        muestra.transform.position = new Vector3(92.5f, 7.5f, 0f);
        Ascensor ascensor = new GameObject("Ascensor (Extracción)").AddComponent<Ascensor>();
        ascensor.transform.position = new Vector3(83.5f, -6.5f, 0f);
        ascensor.Configurar(Ascensor.Modo.Extraccion, false);
        CrearToxico(new Vector2(89.5f, 0.5f), new Vector2(2.5f, 2.5f), objetos);
        CrearInfectado(prefInfectado, TipoInfectado.Normal, new Vector2(88.5f, 3.5f), enemigos);
        CrearInfectado(prefInfectado, TipoInfectado.Normal, new Vector2(91.5f, -2.5f), enemigos);
        CrearInfectado(prefInfectado, TipoInfectado.Corredor, new Vector2(94.5f, 2.5f), enemigos);
        CrearInfectado(prefInfectado, TipoInfectado.Bruto, new Vector2(88.5f, -5.5f), enemigos);
        CrearRecolectable(prefBotiquin, new Vector2(95.5f, 9.5f), objetos);
        CrearRecolectable(prefBotiquin, new Vector2(86.5f, -7.5f), objetos);
        CrearRecolectable(prefMunicion, new Vector2(82.5f, 9.5f), objetos);
        CrearRecolectable(prefMunicion, new Vector2(95.5f, -7.5f), objetos);

        // ---------------- Director ----------------
        Zona2 director = new GameObject("Zona2 (director)").AddComponent<Zona2>();
        director.Configurar(prefInfectado, new[] { r1, r3 }, muestra, ascensor,
            new[] { V(82.5f, 9.5f), V(95.5f, 9.5f), V(95.5f, -7f), V(89f, 10f) },
            new Vector2(80.5f, -3.5f));

        // ---------------- Guardar y añadir a Build Settings ----------------
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena, RutaEscena);
        AgregarABuildSettings();
        Debug.Log("ConstructorNivel2: escena creada en " + RutaEscena + " y añadida a Build Settings.");
    }

    // ------------------------------------------------------------------ utilidades

    private static Vector2 V(float x, float y) => new Vector2(x, y);

    private static SalaContencion.Puerta CrearPuerta(float x, float y) =>
        new SalaContencion.Puerta { posicion = new Vector2(x, y), tamano = new Vector2(1f, 3f) };

    private static SalaContencion.Oleada CrearOleada(int normales, int corredores, int brutos) =>
        new SalaContencion.Oleada { normales = normales, corredores = corredores, brutos = brutos };

    private static void Registrar(Object o) => PrefabUtility.RecordPrefabInstancePropertyModifications(o);

    private static void CrearRecolectable(GameObject prefab, Vector2 pos, Transform padre)
    {
        GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, padre);
        go.transform.position = pos;
        Registrar(go.transform);
    }

    private static void CrearInfectado(GameObject prefab, TipoInfectado tipo, Vector2 pos, Transform padre)
    {
        GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, padre);
        go.transform.position = pos;
        VariantesInfectado.Aplicar(go, tipo, 1.1f);
        Registrar(go);
        Registrar(go.transform);
        foreach (Component c in go.GetComponentsInChildren<Component>()) if (c != null) Registrar(c);
    }

    private static void CrearCofre(Vector2 pos, TipoArma arma, Transform padre)
    {
        GameObject go = new GameObject("Cofre (" + arma + ")");
        go.transform.SetParent(padre, false);
        go.transform.position = pos;
        go.AddComponent<Cofre>().Configurar(arma, false);
    }

    private static NidoInfeccion CrearNido(GameObject prefab, Vector2 pos, Transform padre)
    {
        GameObject go = new GameObject("Nido de infección");
        go.transform.SetParent(padre, false);
        go.transform.position = pos;
        go.AddComponent<SpriteRenderer>(); // antes que Salud, para que el parpadeo de daño lo encuentre
        go.AddComponent<Salud>();
        NidoInfeccion nido = go.AddComponent<NidoInfeccion>();
        nido.Configurar(prefab, 5f, 3, 8);
        return nido;
    }

    private static void CrearToxico(Vector2 pos, Vector2 escala, Transform padre)
    {
        GameObject go = new GameObject("Residuo tóxico");
        go.transform.SetParent(padre, false);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(escala.x, escala.y, 1f);
        go.AddComponent<ZonaToxica>();
    }

    private static void AgregarABuildSettings()
    {
        List<EditorBuildSettingsScene> escenas = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (escenas.Exists(e => e.path == RutaEscena)) return;
        int i = escenas.FindIndex(e => e.path == "Assets/Scenes/NivelPrueba.unity");
        EditorBuildSettingsScene nueva = new EditorBuildSettingsScene(RutaEscena, true);
        if (i >= 0) escenas.Insert(i + 1, nueva); else escenas.Add(nueva);
        EditorBuildSettings.scenes = escenas.ToArray();
    }
}
