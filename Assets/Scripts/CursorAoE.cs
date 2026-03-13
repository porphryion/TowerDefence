using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CursorAoE : MonoBehaviour
{
    [Header("Shooting")]
    public float bulletDamage = 25f;
    public float bulletSpeed = 15f;
    public float fireInterval = 0.15f;
    public float bulletLifetime = 3f;
    public int extraBullets = 0;
    public float spreadAngle = 10f;

    [Header("Bullet Visual")]
    public float bulletSize = 0.15f;
    public Color bulletColor = new Color(1f, 0.9f, 0.2f);

    [Header("Pool")]
    public int poolSize = 100;

    private float _fireTimer;
    private Camera _cam;
    private Queue<Bullet> _pool = new Queue<Bullet>();
    private List<Bullet> _active = new List<Bullet>();
    private static Sprite _bulletSprite;

    void Awake()
    {
        _cam = Camera.main;
        EnsureBulletSprite();
        InitPool();

        // Remove any SpriteRenderer on this object (old ring visual)
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) Destroy(sr);
    }

    static void EnsureBulletSprite()
    {
        if (_bulletSprite != null) return;
        int size = 16;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[size * size];
        float center = size * 0.5f;
        float r2 = center * center;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center + 0.5f;
                float dy = y - center + 0.5f;
                pixels[y * size + x] = (dx * dx + dy * dy <= r2) ? Color.white : Color.clear;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        _bulletSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    void InitPool()
    {
        for (int i = 0; i < poolSize; i++)
            _pool.Enqueue(CreateBullet());
    }

    Bullet CreateBullet()
    {
        GameObject obj = new GameObject("Bullet");
        obj.SetActive(false);
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = _bulletSprite;
        sr.color = bulletColor;
        sr.sortingOrder = 8;
        obj.transform.localScale = Vector3.one * bulletSize;

        Bullet b = new Bullet { go = obj, sr = sr };
        return b;
    }

    Bullet GetBullet()
    {
        if (_pool.Count == 0)
            _pool.Enqueue(CreateBullet());
        return _pool.Dequeue();
    }

    void ReturnBullet(Bullet b)
    {
        b.go.SetActive(false);
        _pool.Enqueue(b);
    }

    // ── Update ──────────────────────────────────────────────────────────────────

    void Update()
    {
        if (Mouse.current == null) return;
        if (Base.Instance != null && Base.Instance.IsGameOver) return;

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorld = _cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        mouseWorld.z = 0f;

        // Fire bullets toward cursor
        _fireTimer += Time.deltaTime;
        if (_fireTimer >= fireInterval)
        {
            _fireTimer = 0f;
            FireBullets(mouseWorld);
        }

        // Move active bullets and check hits
        UpdateBullets();
    }

    void FireBullets(Vector3 mouseWorld)
    {
        Vector3 origin = Vector3.zero;
        if (Base.Instance != null)
            origin = Base.Instance.transform.position;

        Vector3 dir = (mouseWorld - origin).normalized;
        if (dir.sqrMagnitude < 0.001f) dir = Vector3.up;

        int totalBullets = 1 + extraBullets;

        if (totalBullets == 1)
        {
            SpawnBullet(origin, dir);
        }
        else
        {
            float totalSpread = spreadAngle * (totalBullets - 1);
            float startAngle = -totalSpread / 2f;

            for (int i = 0; i < totalBullets; i++)
            {
                float angle = startAngle + spreadAngle * i;
                Vector3 rotatedDir = Quaternion.Euler(0f, 0f, angle) * dir;
                SpawnBullet(origin, rotatedDir);
            }
        }
    }

    void SpawnBullet(Vector3 origin, Vector3 direction)
    {
        Bullet b = GetBullet();
        b.go.transform.position = origin;
        b.direction = direction;
        b.age = 0f;
        b.go.transform.localScale = Vector3.one * bulletSize;
        b.sr.color = bulletColor;
        b.go.SetActive(true);
        _active.Add(b);
    }

    void UpdateBullets()
    {
        float hitRadius = bulletSize * 0.5f + 0.3f;
        float hitR2 = hitRadius * hitRadius;
        float dmg = bulletDamage;

        for (int i = _active.Count - 1; i >= 0; i--)
        {
            Bullet b = _active[i];
            b.age += Time.deltaTime;

            if (b.age > bulletLifetime)
            {
                ReturnBullet(b);
                _active.RemoveAt(i);
                continue;
            }

            b.go.transform.position += b.direction * (bulletSpeed * Time.deltaTime);
            Vector3 pos = b.go.transform.position;

            // Check hit against enemies
            bool hit = false;
            for (int j = Enemy.ActiveEnemies.Count - 1; j >= 0; j--)
            {
                Enemy e = Enemy.ActiveEnemies[j];
                if (e == null || !e.gameObject.activeInHierarchy) continue;

                float dx = e.transform.position.x - pos.x;
                float dy = e.transform.position.y - pos.y;

                if (dx * dx + dy * dy <= hitR2)
                {
                    e.TakeDamage(dmg);
                    hit = true;
                    break;
                }
            }

            if (hit)
            {
                ReturnBullet(b);
                _active.RemoveAt(i);
            }
        }
    }

    // ── Upgrade helpers ─────────────────────────────────────────────────────────

    public void SetRadius(float newRadius)
    {
        // Legacy — now unused, kept for UpgradeManager compatibility
    }

    // ── Bullet data ─────────────────────────────────────────────────────────────

    private class Bullet
    {
        public GameObject go;
        public SpriteRenderer sr;
        public Vector3 direction;
        public float age;
    }
}
