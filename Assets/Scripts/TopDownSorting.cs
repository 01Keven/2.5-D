using UnityEngine;
using UnityEngine.Rendering;


public class TopDownSorting : MonoBehaviour
{
    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        Apply();
    }

    private void LateUpdate()
    {
        Apply();
    }

    private void Apply()
    {
        if (cam == null) return;

        Vector3 axis = cam.transform.forward;
        axis.y = 0f;
        if (axis.sqrMagnitude < 0.0001f) axis = Vector3.forward;
        axis.Normalize();

        cam.transparencySortMode = TransparencySortMode.CustomAxis;
        cam.transparencySortAxis = axis;

        GraphicsSettings.transparencySortMode = TransparencySortMode.CustomAxis;
        GraphicsSettings.transparencySortAxis = axis;
    }
}
