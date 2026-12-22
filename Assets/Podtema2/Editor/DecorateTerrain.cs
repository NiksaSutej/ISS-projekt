using UnityEditor;
using UnityEngine;

// Mora biti u folderu "Editor"
public static class DecorateTerrain
{
    const string Folder = "Assets/Podtema2/Terrain";

    [MenuItem("POVRS/Dodaj teksturu i objekte")]
    static void Decorate()
    {
        GameObject terrainObject = GameObject.Find("MainTerrain");
        if (terrainObject == null || GameObject.Find("Objekti") != null)
        {
            Debug.LogWarning("Nema MainTerrain ili su objekti vec dodani.");
            return;
        }
        Terrain terrain = terrainObject.GetComponent<Terrain>();
        Random.InitState(12);       // svaki put isti raspored

        // 1) tekstura trave sa sarama
        Texture2D texture = new Texture2D(256, 256, TextureFormat.RGB24, true);
        for (int y = 0; y < 256; y++)
        for (int x = 0; x < 256; x++)
        {
            float n = Mathf.PerlinNoise(x / 24f, y / 24f) * 0.7f + Random.value * 0.3f;
            texture.SetPixel(x, y, Color.Lerp(new Color(0.22f, 0.3f, 0.12f), new Color(0.48f, 0.52f, 0.26f), n));
        }
        texture.Apply();
        AssetDatabase.CreateAsset(texture, Folder + "/GrassDetail.asset");

        TerrainLayer layer = terrain.terrainData.terrainLayers[0];
        layer.diffuseTexture = texture;
        layer.tileSize = new Vector2(30f, 30f);
        layer.smoothness = 0f;
        EditorUtility.SetDirty(layer);

        // 2) objekti
        Material trunk = NewMaterial("Deblo", new Color(0.3f, 0.2f, 0.1f));
        Material leaves = NewMaterial("Krosnja", new Color(0.1f, 0.3f, 0.1f));
        Material wall = NewMaterial("Zid", new Color(0.8f, 0.75f, 0.65f));
        Material roof = NewMaterial("Krov", new Color(0.55f, 0.2f, 0.12f));

        Transform root = new GameObject("Objekti").transform;

        for (int i = 0; i < 250; i++)
        {
            Transform tree = Place("Stablo", root, terrain);
            float s = Random.Range(0.8f, 1.4f);
            Part(PrimitiveType.Cylinder, tree, new Vector3(0, 2, 0), new Vector3(0.8f, 2, 0.8f), trunk);
            Part(PrimitiveType.Sphere, tree, new Vector3(0, 6, 0), new Vector3(5, 6, 5), leaves);
            tree.localScale = Vector3.one * s;
        }

        for (int i = 0; i < 12; i++)
        {
            Transform house = Place("Kuca", root, terrain);
            house.rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
            Part(PrimitiveType.Cube, house, new Vector3(0, 2, 0), new Vector3(9, 6, 7), wall);
            Part(PrimitiveType.Cube, house, new Vector3(0, 5.6f, 0), new Vector3(10, 1.2f, 8), roof);
        }

        AssetDatabase.SaveAssets();
        UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
    }

    // nasumicno mjesto na terenu, izvan cistine izmedju lansera i mete
    static Transform Place(string name, Transform root, Terrain terrain)
    {
        Vector3 p;
        do p = new Vector3(Random.Range(-480f, 480f), 0f, Random.Range(-80f, 880f));
        while (Mathf.Abs(p.x) < 60f && p.z < 620f);

        p.y = terrain.SampleHeight(p) + terrain.transform.position.y;
        Transform t = new GameObject(name).transform;
        t.SetParent(root);
        t.position = p;
        return t;
    }

    static void Part(PrimitiveType type, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().sharedMaterial = material;
    }

    static Material NewMaterial(string name, Color color)
    {
        Material m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
        m.SetFloat("_Smoothness", 0f);
        AssetDatabase.CreateAsset(m, Folder + "/" + name + ".mat");
        return m;
    }
}
