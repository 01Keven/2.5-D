using UnityEngine;

// NOVO. Vai no filho "Visual" de tudo que é sprite 2D (carteiro, cachorro, carta, árvore).
// Faz o sprite ficar sempre virado para a câmera, como no estilo "Octopath" / "Paper Mario".
// O pivô do sprite deve ser "Bottom" (pés no chão).
public class BillboardSprite : MonoBehaviour
{
    [Tooltip("Marcado: o sprite copia a inclinação da câmera (fica 'de frente' para a tela, sem achatar).")]
    [SerializeField] private bool useCameraPitch = true;

    [Tooltip("Só usado se 'Use Camera Pitch' estiver desmarcado. 0 = em pé, 90 = deitado.")]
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

    // Retorna > 0 se a direção do mundo aponta para a DIREITA da tela, < 0 se aponta para a esquerda.
    // Usado para espelhar o sprite (esquerda/direita) independente da rotação da câmera.
    public static float ScreenSign(Vector3 worldDirection)
    {
        Camera c = Camera.main;
        if (c == null) return Mathf.Sign(worldDirection.x);
        return Vector3.Dot(worldDirection, c.transform.right);
    }
}
