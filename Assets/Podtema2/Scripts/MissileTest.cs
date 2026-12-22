using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

// Privremena testna scena za raketu. Stavi ovu skriptu na prazan GameObject
// i pritisni Play: tlo, meta, kamera i raketa nastaju same.
// Mis = nisanjenje, lijevi klik = ispaljivanje, Esc = oslobodi mis.
// U glavnoj sceni ovo zamjenjuju lanser (osoba 2) i meta/HUD (osoba 4).
public class MissileTest : MonoBehaviour
{
    public float mouseSensitivity = 0.1f;
    public float targetDistance = 200f;

    [Tooltip("Prefab rakete. Ako je prazno, raketa se slaže u kodu od cilindra.")]
    public Missile missilePrefab;

    Camera cam;
    Transform aimPoint;
    GameObject target;
    Missile missile;
    float yaw, pitch;
    int hits;

    void Start()
    {
        cam = Camera.main;
        if (cam == null) cam = new GameObject("Camera").AddComponent<Camera>();
        cam.transform.position = new Vector3(0f, 2f, 0f);
        cam.farClipPlane = 2000f;

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(100f, 1f, 100f); // 1 x 1 km
        ground.GetComponent<Renderer>().material.color = new Color(0.35f, 0.45f, 0.25f);

        aimPoint = new GameObject("AimPoint").transform;
        SpawnTarget();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        Vector2 look = ReadLook() * mouseSensitivity;
        yaw += look.x;
        pitch = Mathf.Clamp(pitch - look.y, -20f, 20f);
        cam.transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        aimPoint.position = Physics.Raycast(ray, out RaycastHit hit, 1000f)
            ? hit.point
            : ray.GetPoint(1000f);

        if (ReadFire() && missile == null) Fire();
    }

    void Fire()
    {
        Cursor.lockState = CursorLockMode.Locked;

        Vector3 position = cam.transform.TransformPoint(new Vector3(0.8f, -0.4f, 1.5f));

        if (missilePrefab != null)
        {
            missile = Instantiate(missilePrefab, position, cam.transform.rotation);
        }
        else
        {
            // Ishodiste je prazan objekt, a vidljivi cilindar njegovo dijete,
            // jer je cilindar po defaultu okrenut uzduz osi Y.
            GameObject body = new GameObject("Missile");
            body.transform.SetPositionAndRotation(position, cam.transform.rotation);

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(visual.GetComponent<Collider>());
            visual.transform.SetParent(body.transform, false);
            visual.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            visual.transform.localScale = new Vector3(0.3f, 0.6f, 0.3f);
            visual.GetComponent<Renderer>().material.color = Color.red;

            missile = body.AddComponent<Missile>();
        }

        missile.Exploded += ShowExplosion;
        missile.Launch(aimPoint);
    }

    void SpawnTarget()
    {
        float angle = Random.Range(-25f, 25f);
        Vector3 position = Quaternion.Euler(0f, angle, 0f) * Vector3.forward * targetDistance;

        target = GameObject.CreatePrimitive(PrimitiveType.Cube);
        target.name = "Target";
        target.transform.position = position + Vector3.up * 1.5f;
        target.transform.localScale = new Vector3(6f, 3f, 6f);
        target.GetComponent<Renderer>().material.color = Color.gray;
        target.AddComponent<TestTarget>().WasHit += OnTargetHit;
    }

    void OnTargetHit()
    {
        hits++;
        Destroy(target);
        Invoke(nameof(SpawnTarget), 2f);
    }

    void ShowExplosion(Vector3 point)
    {
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Explosion";
        Destroy(ball.GetComponent<Collider>());
        ball.transform.position = point;
        ball.transform.localScale = Vector3.one * 8f;
        ball.GetComponent<Renderer>().material.color = new Color(1f, 0.5f, 0f);
        Destroy(ball, 0.4f);
    }

    void OnGUI()
    {
        GUI.Label(new Rect(Screen.width / 2f - 5f, Screen.height / 2f - 11f, 20f, 22f), "+");
        string state = missile != null ? "U LETU" : "SPREMNA";
        float distance = Vector3.Distance(cam.transform.position, aimPoint.position);
        GUI.Label(new Rect(20f, 20f, 400f, 25f),
            $"Raketa: {state}   Udaljenost: {distance:F0} m   Pogoci: {hits}");
    }

    // Radi i sa starim i s novim Unity sustavom unosa.
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
    static Vector2 ReadLook() => Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;
    static bool ReadFire() => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
    static Vector2 ReadLook() => new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 20f;
    static bool ReadFire() => Input.GetMouseButtonDown(0);
#endif
}

// Samo za test. Prava meta (Target.cs) treba imati istu metodu Hit().
public class TestTarget : MonoBehaviour
{
    public event System.Action WasHit;
    public void Hit() => WasHit?.Invoke();
}
