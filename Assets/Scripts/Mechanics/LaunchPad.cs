using UnityEngine;

public class LaunchPad : MonoBehaviour
{
    [Header("Launch Velocity (per axis)")]
    [SerializeField] private float launchX = 0f;
    [SerializeField] private float launchY = 50f;
    [SerializeField] private float launchZ = 0f;

    public Vector3 GetLaunchVelocity()
    {
        return new Vector3(launchX, launchY, launchZ);
    }
}
