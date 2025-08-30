using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float velocidadNormal = 8f;
    public float velocidadLenta = 3.5f;
    public float margenPantalla = 0.3f;

    Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        var kb = Keyboard.current;
        Vector2 move = Vector2.zero;

        if (kb != null)
        {
            float h = 0f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)  h -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) h += 1f;

            float v = 0f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed)  v -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed)    v += 1f;

            move = new Vector2(h, v);
            if (move.sqrMagnitude > 1f) move.Normalize();
        }

        float vel = (kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed))
                    ? velocidadLenta : velocidadNormal;

        transform.position += (Vector3)(move * vel * Time.deltaTime);

        if (cam != null)
        {
            float ortho = cam.orthographicSize;
            float aspect = cam.aspect;

            float xMin = -aspect * ortho + margenPantalla;
            float xMax =  aspect * ortho - margenPantalla;
            float yMin = -ortho + margenPantalla;
            float yMax =  ortho - margenPantalla;

            Vector3 p = transform.position;
            p.x = Mathf.Clamp(p.x, xMin, xMax);
            p.y = Mathf.Clamp(p.y, yMin, yMax);
            transform.position = p;
        }
    }
}
