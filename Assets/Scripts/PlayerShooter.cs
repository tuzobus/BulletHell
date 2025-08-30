using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    public Transform puntoDisparo;
    public GameObject balaJugadorPrefab;
    public Transform balasParent;

    public float fireRate = 10f;
    public bool disparoAutomatico = true;

    float fireCooldown = 0f;

    void Update()
    {
        fireCooldown -= Time.deltaTime;

        bool fire = false;
        var kb = Keyboard.current;
        if (kb != null)
            fire = disparoAutomatico ? kb.spaceKey.isPressed : kb.spaceKey.wasPressedThisFrame;

        if (fire && fireCooldown <= 0f)
        {
            if (balaJugadorPrefab && puntoDisparo)
            {
                Instantiate(balaJugadorPrefab, puntoDisparo.position, Quaternion.identity,
                            balasParent ? balasParent : null);
            }
            fireCooldown = 1f / fireRate;
        }
    }
}
