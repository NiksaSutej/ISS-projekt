using System;
using UnityEngine;

// Pojednostavljeni kinematicki model rakete: stalna brzina i ogranicena
// brzina skretanja prema tocki nisana. Nema sila ni momenata.
// Pravila tima: 1 jedinica = 1 metar, naprijed je os +Z.
public class Missile : MonoBehaviour
{
    [Tooltip("Brzina leta u m/s")]
    public float speed = 80f;

    [Tooltip("Najvece skretanje u stupnjevima po sekundi")]
    public float turnRate = 45f;

    [Tooltip("Nakon koliko sekundi se raketa sama unisti")]
    public float maxFlightTime = 15f;

    public bool InFlight { get; private set; }

    // Javlja tocku u kojoj je let zavrsio (za eksploziju, zvuk i HUD).
    public event Action<Vector3> Exploded;

    Transform aimPoint;
    float flightTime;

    public void Launch(Transform newAimPoint)
    {
        aimPoint = newAimPoint;
        flightTime = 0f;
        InFlight = true;
    }

    void Update()
    {
        if (!InFlight) return;

        flightTime += Time.deltaTime;
        if (flightTime > maxFlightTime)
        {
            Explode(transform.position);
            return;
        }

        Steer();

        // Provjeravamo cijeli put u ovom frameu da brza raketa
        // ne "preskoci" tanku metu.
        float step = speed * Time.deltaTime;
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, step))
        {
            // Poziva Hit() na pogodenom objektu ili roditelju, ako postoji.
            hit.collider.SendMessageUpwards("Hit", SendMessageOptions.DontRequireReceiver);
            Explode(hit.point);
            return;
        }

        transform.position += transform.forward * step;
    }

    void Steer()
    {
        if (aimPoint == null) return;

        Vector3 toAim = aimPoint.position - transform.position;

        // Ako je tocka vec iza rakete, nastavi ravno umjesto kruzenja.
        if (Vector3.Dot(toAim, transform.forward) <= 0f) return;

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            Quaternion.LookRotation(toAim),
            turnRate * Time.deltaTime);
    }

    void Explode(Vector3 point)
    {
        InFlight = false;
        Exploded?.Invoke(point);
        Destroy(gameObject);
    }
}
