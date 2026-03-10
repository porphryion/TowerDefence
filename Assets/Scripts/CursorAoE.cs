using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CursorAoE : MonoBehaviour
{
    [Header("AoE Settings")]
    public float radius = 2f;
    public float damagePerSecond = 20f;
    [Tooltip("How often damage ticks (seconds).")]
    public float tickInterval = 0.15f;

    [Header("Visual")]
    public Color ringColor = new Color(1f, 0.3f, 0.1f, 0.9f);
    [Tooltip("Ring border thickness in pixels (texture is 256px).")]
    [Range(2, 20)]
    public int ringThickness = 6;

    private float _tickTimer;
    private Camera _cam;
    private readonly List<Enemy> _snapshot = new List<Enemy>();

    void Awake()
    {
        _cam = Camera.main;
        BuildRingSprite();
    }

    // ── Visual — SpriteRenderer ring ──────────────────────────────────────────

    void BuildRingSprite()
    {
        const int size = 256;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode   = TextureWrapMode.Clamp;

        Color[] pixels = new Color[size * size];

        float center  = size * 0.5f;
        float outerR  = center - 1f;
        float innerR  = outerR - ringThickness;
        float outerR2 = outerR * outerR;
        float innerR2 = innerR * innerR;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float d2 = dx * dx + dy * dy;
                pixels[y * size + x] = (d2 >= innerR2 && d2 <= outerR2) ? ringColor : Color.clear;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        // PPU = size → sprite is 1×1 world unit. Scale by diameter to match radius.
        Sprite spr = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);

        SpriteRenderer sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite       = spr;
        sr.sortingOrder = 10;

        transform.localScale = Vector3.one * (radius * 2f);
    }

    // ── Update — follow mouse & tick damage ───────────────────────────────────

    void Update()
    {
        // New Input System: read mouse screen position
        if (Mouse.current == null) return;
        Vector2 screenPos = Mouse.current.position.ReadValue();

        Vector3 worldPos = _cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        worldPos.z = 0f;
        transform.position = worldPos;

        _tickTimer += Time.deltaTime;
        if (_tickTimer >= tickInterval)
        {
            _tickTimer = 0f;
            ApplyDamage(worldPos);
        }
    }

    // ── Damage — snapshot for safe iteration ──────────────────────────────────

    void ApplyDamage(Vector3 center)
    {
        float dmg = damagePerSecond * tickInterval;
        float r2  = radius * radius;

        _snapshot.Clear();
        _snapshot.AddRange(Enemy.ActiveEnemies);

        foreach (Enemy e in _snapshot)
        {
            if (e == null || !e.gameObject.activeInHierarchy) continue;

            float dx = e.transform.position.x - center.x;
            float dy = e.transform.position.y - center.y;

            if (dx * dx + dy * dy <= r2)
                e.TakeDamage(dmg);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = ringColor;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
