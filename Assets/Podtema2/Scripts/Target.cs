using UnityEngine;

// Stavi na glavni (prazni) objekt mete. Raketa poziva Hit().
public class Target : MonoBehaviour
{
    bool destroyed;

    public void Hit()
    {
        if (destroyed) return;   // da ne eksplodira dvaput
        destroyed = true;

        Explosion.Spawn(transform.position + Vector3.up * 1.5f);
        Destroy(gameObject);
    }
}
