using UnityEngine;
using UnityEngine.Rendering;

// NOVO. Vai na Main Camera (cena Game e, se quiser, na Cutscene).
// Ordena os sprites pela profundidade no chão: quem está mais perto da câmera aparece na frente.
// Sem isso, árvore e carteiro podem "brigar" para ver quem desenha por cima.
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

        // Eixo = direção da câmera "achatada" no chão (para onde a câmera olha, sem inclinação).
        Vector3 axis = cam.transform.forward;
        axis.y = 0f;
        if (axis.sqrMagnitude < 0.0001f) axis = Vector3.forward;
        axis.Normalize();

        cam.transparencySortMode = TransparencySortMode.CustomAxis;
        cam.transparencySortAxis = axis;

        // O URP lê estes valores das configurações de Graphics.
        GraphicsSettings.transparencySortMode = TransparencySortMode.CustomAxis;
        GraphicsSettings.transparencySortAxis = axis;
    }
}
