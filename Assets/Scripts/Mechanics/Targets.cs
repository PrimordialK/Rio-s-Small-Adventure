using UnityEngine;

public class Targets : MonoBehaviour
{
    [Header("Associated Bridge")]
    [SerializeField] private Bridges associatedBridge; // Assign in inspector

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Barrel"))
        {
            if (associatedBridge != null)
            {
                associatedBridge.ActivateBridge();
            }
        }
    }
}
