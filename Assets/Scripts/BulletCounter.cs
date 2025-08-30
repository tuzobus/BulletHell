using UnityEngine;
using UnityEngine.UI;

public class BulletCounter : MonoBehaviour
{
    public static int ActiveCount = 0;
    public static int EnemyActiveCount = 0;
    public static int PlayerActiveCount = 0;

    [SerializeField] Text counterText;

    void Reset()
    {
        counterText = GetComponent<Text>();
    }

    void LateUpdate()
    {
        if (!counterText) return;
        counterText.text =
            $"Balas totales: {ActiveCount}\n" +
            $"Enemigas: {EnemyActiveCount}\n" +
            $"Jugador: {PlayerActiveCount}";
    }
}
