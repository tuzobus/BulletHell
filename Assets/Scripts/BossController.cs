using System.Collections;
using UnityEngine;

public class BossController : MonoBehaviour
{
    // Referencias
    public Transform bulletsParent;
    public GameObject bulletPrefab;

    // Tiempo
    public float startDelay = 1f;

    void Start()
    {
        StartCoroutine(RunShowcase());
    }

    IEnumerator RunShowcase()
    {
        yield return new WaitForSeconds(startDelay);
        yield return StartCoroutine(Pattern_SpiralRings(10f));
        yield return StartCoroutine(Pattern_MovingZigzag(10f));
        yield return StartCoroutine(Pattern_OrbitingEmitters(10f));
    }

    IEnumerator Pattern_SpiralRings(float duration)
    {
        float t = 0f;
        float shootInterval = 0.18f;
        int bulletsPerRing = 18;
        float baseAngle = 0f;
        float angleStep = 360f / bulletsPerRing;
        float baseAngleIncPerBurst = 12f;

        while (t < duration)
        {
            for (int i = 0; i < bulletsPerRing; i++)
            {
                float angle = baseAngle + i * angleStep;
                Vector2 dir = AngleToDir(angle);
                SpawnBullet(transform.position, dir, Bullet.BulletPath.Straight, 7f, 6f);
            }
            baseAngle += baseAngleIncPerBurst;
            yield return new WaitForSeconds(shootInterval);
            t += shootInterval;
        }
    }

    IEnumerator Pattern_MovingZigzag(float duration)
    {
        float t = 0f;
        float shootEvery = 0.08f;
        Vector3 leftStart  = transform.position + new Vector3(-3.5f, 1.2f, 0);
        Vector3 rightStart = transform.position + new Vector3( 3.5f, 1.2f, 0);
        float sweepWidth = 3.5f;
        float sweepSpeed = 1.2f;

        while (t < duration)
        {
            float px = Mathf.PingPong(Time.time * sweepSpeed, sweepWidth * 2f) - sweepWidth;
            Vector3 leftPos  = new Vector3(leftStart.x  + px, leftStart.y,  0);
            Vector3 rightPos = new Vector3(rightStart.x - px, rightStart.y, 0);
            Vector2 d = Vector2.down;

            SpawnBullet(leftPos,  d, Bullet.BulletPath.Sine, 6f, 6f, 0.6f, 6f);
            SpawnBullet(rightPos, d, Bullet.BulletPath.Sine, 6f, 6f, 0.6f, 6f);

            yield return new WaitForSeconds(shootEvery);
            t += shootEvery;
        }
    }

    IEnumerator Pattern_OrbitingEmitters(float duration)
    {
        float t = 0f;
        float orbitRadius = 2.2f;
        int emitters = 4;
        float orbitSpeedDegPerSec = 90f;
        float shootEvery = 0.06f;
        float angleOffset = 0f;

        while (t < duration)
        {
            for (int i = 0; i < emitters; i++)
            {
                float angle = angleOffset + i * (360f / emitters);
                Vector3 emitPos = transform.position + (Vector3)AngleToDir(angle) * orbitRadius;
                Vector2 dirOut  = (emitPos - transform.position).normalized;
                SpawnBullet(emitPos, dirOut, Bullet.BulletPath.TurnAfterTime, 7.5f, 6f, 0.5f, 25f);
            }
            angleOffset += orbitSpeedDegPerSec * shootEvery;
            yield return new WaitForSeconds(shootEvery);
            t += shootEvery;
        }
    }

    void SpawnBullet(
        Vector3 pos, Vector2 dir, Bullet.BulletPath path, float speed, float life,
        float a = 0.5f, float b = 5f, float c = 0.6f, float d = 90f)
    {
        GameObject go = Instantiate(bulletPrefab, pos, Quaternion.identity, bulletsParent);
        var bullet = go.GetComponent<Bullet>();
        bullet.path = path;
        bullet.direction = dir;
        bullet.speed = speed;
        bullet.lifeTime = life;
        bullet.sineAmplitude = a;
        bullet.sineFrequency = b;
        bullet.turnDelay = c;
        bullet.turnAngleDeg = d;

        float z = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        go.transform.rotation = Quaternion.Euler(0, 0, z);
    }

    Vector2 AngleToDir(float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }
}
