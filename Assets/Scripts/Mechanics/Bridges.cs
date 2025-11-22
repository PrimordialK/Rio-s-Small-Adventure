using UnityEngine;

public class Bridges : MonoBehaviour
{
    private MeshRenderer bridgeRenderer;

    private void Awake()
    {
        bridgeRenderer = GetComponent<MeshRenderer>();
        if (bridgeRenderer != null)
        {
            bridgeRenderer.enabled = false; // Start invisible
        }
    }

    public void ActivateBridge()
    {
        if (bridgeRenderer != null)
        {
            bridgeRenderer.enabled = true; // Make visible
        }
    }
}