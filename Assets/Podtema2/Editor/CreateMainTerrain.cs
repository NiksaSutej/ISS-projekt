using UnityEditor;
using UnityEngine;

// Mora biti u folderu koji se zove "Editor"
public static class CreateMainTerrain
{
    const float Size = 1000f;       // 1 x 1 km, 1 jedinica = 1 m
    const float MaxHeight = 100f;
    const string Folder = "Assets/Podtema2/Terrain";

    [MenuItem("POVRS/Napravi teren")]
    static void Create()
    {
        if (GameObject.Find("MainTerrain") != null)
        {
            Debug.LogWarning("MainTerrain vec postoji u sceni.");
            return;
        }

        if (!AssetDatabase.IsValidFolder("Assets/Podtema2"))
            AssetDatabase.CreateFolder("Assets", "Podtema2");
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets/Podtema2", "Terrain");

        TerrainData data = new TerrainData();
        data.heightmapResolution = 513;             // prije size!
        data.size = new Vector3(Size, MaxHeight, Size);

        // lanser je u (0,0,0), teren se proteze 500 m lijevo/desno i 900 m naprijed
        Vector3 origin = new Vector3(-500f, 0f, -100f);

        // x, z, polumjer, visina; sredina do 500 m ostaje ravna
        Vector4[] hills =
        {
            new Vector4(-250, 250, 150, 30),
            new Vector4( 260, 380, 180, 45),
            new Vector4(-220, 640, 190, 55),
            new Vector4( 280, 720, 160, 40),
            new Vector4(   0, 820, 170, 60),
        };

        int res = data.heightmapResolution;
        float[,] heights = new float[res, res];     // [z, x]

        for (int z = 0; z < res; z++)
        for (int x = 0; x < res; x++)
        {
            float wx = origin.x + Size * x / (res - 1);
            float wz = origin.z + Size * z / (res - 1);
            float h = 0f;

            foreach (Vector4 hill in hills)
            {
                float d = Vector2.Distance(new Vector2(wx, wz), new Vector2(hill.x, hill.y));
                h += hill.w * Mathf.SmoothStep(0f, 1f, 1f - d / hill.z);
            }
            heights[z, x] = h / MaxHeight;
        }
        data.SetHeights(0, 0, heights);
        AssetDatabase.CreateAsset(data, Folder + "/MainTerrainData.asset");

        // jednobojna zelena podloga
        Texture2D texture = new Texture2D(4, 4);
        Color[] pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color(0.33f, 0.42f, 0.2f);
        texture.SetPixels(pixels);
        texture.Apply();
        AssetDatabase.CreateAsset(texture, Folder + "/Grass.asset");

        TerrainLayer layer = new TerrainLayer { diffuseTexture = texture, tileSize = new Vector2(10, 10) };
        AssetDatabase.CreateAsset(layer, Folder + "/Grass.terrainlayer");
        data.terrainLayers = new[] { layer };

        GameObject terrain = Terrain.CreateTerrainGameObject(data);
        terrain.name = "MainTerrain";
        terrain.transform.position = origin;

        new GameObject("LauncherSpawn").transform.position = Vector3.zero;
        new GameObject("TargetSpawn").transform.position = new Vector3(0f, 0f, 500f);

        AssetDatabase.SaveAssets();
        UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
    }
}
