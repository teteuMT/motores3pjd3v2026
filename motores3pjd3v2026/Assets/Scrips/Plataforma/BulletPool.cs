using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// Padrão Object Pool para as balas, usando a classe ObjectPool da própria Unity
/// (como no exemplo da aula, só que para os tiros). Singleton da fase.
/// </summary>
public class BulletPool : MonoBehaviour
{
    public static BulletPool Instance { get; private set; }

    [SerializeField] private PlataformaConfig config;

    public ObjectPool<Bullet> Pool { get; private set; }

    private GameObject bulletPrefab;

    // Contadores para mostrar que as balas são reutilizadas.
    public int CreatedCount { get; private set; }
    public int CountActive => Pool != null ? Pool.CountActive : 0;
    public int CountInactive => Pool != null ? Pool.CountInactive : 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (config == null)
        {
            config = PlataformaConfig.Load();
        }

        bulletPrefab = config.bulletPrefab;

        Pool = new ObjectPool<Bullet>(CreateBullet, GetBullet, ReleaseBullet, DestroyBullet,
            true, config.poolDefaultCapacity, config.poolMaxSize);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private Bullet CreateBullet()
    {
        GameObject go = bulletPrefab != null ? Instantiate(bulletPrefab, transform) : CreateFallbackBullet();
        go.name = "Bala_" + CreatedCount;
        CreatedCount++;

        Bullet bullet = go.GetComponent<Bullet>();

        if (bullet == null)
        {
            bullet = go.AddComponent<Bullet>();
        }

        return bullet;
    }

    private GameObject CreateFallbackBullet()
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(transform, false);
        go.transform.localScale = Vector3.one * 0.2f;
        return go;
    }

    private void GetBullet(Bullet bullet)
    {
        bullet.gameObject.SetActive(true);
    }

    private void ReleaseBullet(Bullet bullet)
    {
        bullet.gameObject.SetActive(false);
    }

    private void DestroyBullet(Bullet bullet)
    {
        Destroy(bullet.gameObject);
    }

    /// <summary>Pega uma bala da pool e dispara contra a moeda.</summary>
    public void Fire(Vector3 from, CoinTarget target)
    {
        Bullet bullet = Pool.Get();
        bullet.Launch(this, from, target, config.bulletSpeed, config.bulletLifetime);
    }

    public void Release(Bullet bullet)
    {
        if (bullet.gameObject.activeSelf)
        {
            Pool.Release(bullet);
        }
    }
}
