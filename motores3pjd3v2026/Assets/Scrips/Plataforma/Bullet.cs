using UnityEngine;

/// <summary>
/// Bala do robô. Sai do robô e vai direto até a moeda alvo (mira automática).
/// Nunca é destruída: ao acertar (ou acabar o tempo) volta para a BulletPool.
/// </summary>
public class Bullet : MonoBehaviour
{
    private CoinTarget target;
    private Vector3 direction;
    private float speed;
    private float lifeLeft;
    private BulletPool pool;

    public void Launch(BulletPool ownerPool, Vector3 position, CoinTarget coin, float bulletSpeed, float lifetime)
    {
        pool = ownerPool;
        target = coin;
        speed = bulletSpeed;
        lifeLeft = lifetime;
        transform.position = position;
        direction = coin != null ? (coin.AimPoint - position).normalized : transform.forward;
    }

    private void Update()
    {
        lifeLeft -= Time.deltaTime;

        if (target != null && target.isActiveAndEnabled && !target.IsCollected)
        {
            Vector3 toTarget = target.AimPoint - transform.position;
            float step = speed * Time.deltaTime;

            if (toTarget.magnitude <= Mathf.Max(step, 0.25f))
            {
                target.Hit();
                ReturnToPool();
                return;
            }

            direction = toTarget.normalized;
        }

        transform.position += direction * (speed * Time.deltaTime);

        if (lifeLeft <= 0f)
        {
            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        target = null;

        if (pool != null)
        {
            pool.Release(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
