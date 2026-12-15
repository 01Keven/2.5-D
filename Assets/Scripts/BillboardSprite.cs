using UnityEngine;

public class BillboardSprite : MonoBehaviour
{
    [SerializeField] private bool useCameraPitch = true;

    [SerializeField, Range(0f, 90f)] private float customTilt = 30f;

    private Camera cam;

    private void LateUpdate()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        Vector3 camEuler = cam.transform.eulerAngles;
        float pitch = useCameraPitch ? camEuler.x : customTilt;
        transform.rotation = Quaternion.Euler(pitch, camEuler.y, 0f);
    }

    
    public static float ScreenSign(Vector3 worldDirection)
    {
        Camera c = Camera.main;
        if (c == null) return Mathf.Sign(worldDirection.x);
        return Vector3.Dot(worldDirection, c.transform.right);
    }
}
