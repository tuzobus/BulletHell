using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    public float speed = 14f;
    public float lifeTime = 4f;

    float age = 0f;
    Camera cam;

    void OnEnable()
    {
        BulletCounter.ActiveCount++;
        BulletCounter.PlayerActiveCount++;
    }

    void OnDestroy()
    {
        BulletCounter.ActiveCount--;
        BulletCounter.PlayerActiveCount--;
    }

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        transform.position += Vector3.up * speed * Time.deltaTime;
        age += Time.deltaTime;

        if (age >= lifeTime) Destroy(gameObject);

        if (cam != null)
        {
            Vector3 vp = cam.WorldToViewportPoint(transform.position);
            if (vp.z < 0 || vp.y > 1.1f) Destroy(gameObject);
        }
    }
}
