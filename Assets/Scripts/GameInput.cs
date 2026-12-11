using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Classe estática (NÃO vai em nenhum GameObject).
// Funciona tanto com o New Input System quanto com o Input Manager antigo.
public static class GameInput
{
    // A/D ou setas esquerda/direita
    public static float Horizontal()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard k = Keyboard.current;
        if (k == null) return 0f;
        float h = 0f;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) h -= 1f;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) h += 1f;
        return h;
#else
        return Input.GetAxisRaw("Horizontal");
#endif
    }

    // NOVO: W/S ou setas cima/baixo (andar "para o fundo" e "para a frente" da tela)
    public static float Vertical()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard k = Keyboard.current;
        if (k == null) return 0f;
        float v = 0f;
        if (k.sKey.isPressed || k.downArrowKey.isPressed) v -= 1f;
        if (k.wKey.isPressed || k.upArrowKey.isPressed) v += 1f;
        return v;
#else
        return Input.GetAxisRaw("Vertical");
#endif
    }

    // NOVO: movimento completo (x = esquerda/direita, y = fundo/frente)
    public static Vector2 Move()
    {
        return new Vector2(Horizontal(), Vertical());
    }

    public static bool InteractDown()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard k = Keyboard.current;
        return k != null && k.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    public static bool PauseDown()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard k = Keyboard.current;
        return k != null && k.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    public static bool SkipDown()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard k = Keyboard.current;
        return k != null && (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame || k.escapeKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}
