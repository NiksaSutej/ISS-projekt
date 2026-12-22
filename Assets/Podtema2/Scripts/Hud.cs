using UnityEngine;

// Križić, udaljenost i stanje rakete. Stavi na prazan objekt "HUD".
public class Hud : MonoBehaviour
{
    void OnGUI()
    {
        float x = Screen.width / 2f;
        float y = Screen.height / 2f;

        GUI.color = Color.green;
        GUI.DrawTexture(new Rect(x - 15, y - 1, 30, 2), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(x - 1, y - 15, 2, 30), Texture2D.whiteTexture);

        string distance = "---";
        Camera cam = Camera.main;
        if (cam != null && Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, 5000f))
            distance = Mathf.RoundToInt(hit.distance) + " m";

        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 22 };
        GUI.Label(new Rect(20, 20, 400, 30), "Udaljenost: " + distance, style);
        GUI.Label(new Rect(20, 50, 400, 30), "Raketa: " + (FindFirstObjectByType<Missile>() != null ? "u letu" : "spremna"), style);
    }
}
