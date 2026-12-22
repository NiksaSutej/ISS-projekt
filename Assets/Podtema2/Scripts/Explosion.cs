using UnityEngine;

// Ne treba je nigdje dodavati: pozove se s Explosion.Spawn(pozicija).
public class Explosion : MonoBehaviour
{
    const float Duration = 0.6f;   // sekunde
    const float MaxSize = 10f;     // metri
    float age;

    public static void Spawn(Vector3 position)
    {
        // vatrena kugla
        GameObject ball = Create(PrimitiveType.Sphere, position, 1f, new Color(1f, 0.45f, 0f));
        Collider col = ball.GetComponent<Collider>();
        col.enabled = false;
        Destroy(col);
        ball.AddComponent<Explosion>();

        // krhotine
        for (int i = 0; i < 20; i++)
        {
            GameObject piece = Create(PrimitiveType.Cube, position + Random.insideUnitSphere, 0.4f, Color.black);
            Rigidbody body = piece.AddComponent<Rigidbody>();
            body.linearVelocity = Random.insideUnitSphere * 10f + Vector3.up * 10f;
            Destroy(piece, 4f);
        }
    }

    static GameObject Create(PrimitiveType type, Vector3 position, float size, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.transform.position = position;
        go.transform.localScale = Vector3.one * size;
        go.GetComponent<Renderer>().material.color = color;
        return go;
    }

    void Update()
    {
        age += Time.deltaTime;
        transform.localScale = Vector3.one * Mathf.Lerp(1f, MaxSize, age / Duration);
        if (age >= Duration) Destroy(gameObject);
    }
}
