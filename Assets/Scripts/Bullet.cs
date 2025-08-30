using UnityEngine;

public class Bullet : MonoBehaviour
{
    public enum BulletPath { Straight, Sine, TurnAfterTime }

    // Movimiento
    public BulletPath path = BulletPath.Straight;
    public float speed = 6f;
    public Vector2 direction = Vector2.up;
    public float lifeTime = 6f;

    // Sine
    public float sineAmplitude = 0.5f;
    public float sineFrequency = 5f;

    // Turn
    public float turnDelay = 0.6f;
    public float turnAngleDeg = 90f;

    float age = 0f;
    bool turned = false;

    Camera cam;
    float initialX;

    void OnEnable()
    {
        BulletCounter.ActiveCount++;
        BulletCounter.EnemyActiveCount++;
    }

    void OnDestroy()
    {
        BulletCounter.ActiveCount--;
        BulletCounter.EnemyActiveCount--;
    }

    void Start()
    {
        cam = Camera.main;
        direction = direction.normalized;
        initialX = transform.position.x;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        age += dt;

        switch (path)
        {
            case BulletPath.Straight:
                transform.position += (Vector3)(direction * speed * dt);
                break;

            case BulletPath.Sine:
                Vector3 p = transform.position + (Vector3)(direction * speed * dt);
                float x = initialX + Mathf.Sin(age * sineFrequency) * sineAmplitude;
                transform.position = new Vector3(x, p.y, p.z);
                break;

            case BulletPath.TurnAfterTime:
                if (!turned && age >= turnDelay)
                {
                    direction = Rotate(direction, turnAngleDeg).normalized;
                    turned = true;
                }
                transform.position += (Vector3)(direction * speed * dt);
                break;
        }

        if (age >= lifeTime) Destroy(gameObject);

        if (cam != null)
        {
            Vector3 vp = cam.WorldToViewportPoint(transform.position);
            if (vp.z < 0 || vp.x < -0.2f || vp.x > 1.2f || vp.y < -0.2f || vp.y > 1.2f)
                Destroy(gameObject);
        }
    }

    static Vector2 Rotate(Vector2 v, float degrees)
    {
        float r = degrees * Mathf.Deg2Rad;
        float c = Mathf.Cos(r);
        float s = Mathf.Sin(r);
        return new Vector2(c * v.x - s * v.y, s * v.x + c * v.y);
    }
}
