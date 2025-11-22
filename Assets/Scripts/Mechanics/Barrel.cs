using UnityEngine;

public class Barrel : MonoBehaviour
{
    private Rigidbody rb;

    [Header("Pickup Settings")]
    [SerializeField] private Transform pickupParent; // Assign in inspector if you want a default parent

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void PickUp(Transform parent = null)
    {
        // Use the provided parent, or fallback to the serialized field
        Transform targetParent = parent != null ? parent : pickupParent;
        if (targetParent != null)
        {
            transform.SetParent(targetParent);
            transform.localPosition = Vector3.zero; // Optional: snap to hold point
            transform.localRotation = Quaternion.identity; // Optional: reset rotation
        }
        if (rb != null)
        {
            rb.isKinematic = true; // Disable physics while held
        }
    }

    public void Throw(Vector3 force)
    {
        transform.SetParent(null);
        if (rb != null)
        {
            rb.isKinematic = false; // Enable physics
            rb.linearVelocity = Vector3.zero; // Reset velocity (updated for Unity API)
            rb.AddForce(force, ForceMode.Impulse);
        }
    }
}
