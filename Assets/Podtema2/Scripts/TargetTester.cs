using UnityEngine;
using UnityEngine.InputSystem;

// Samo za testnu scenu: tipka T pogađa metu (dok nema rakete).
public class TargetTester : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.tKey.wasPressedThisFrame) return;

        Target target = FindFirstObjectByType<Target>();
        if (target != null) target.Hit();
    }
}
