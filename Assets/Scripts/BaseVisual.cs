using System.Collections;
using UnityEngine;

public class BaseVisual : MonoBehaviour
{
    [SerializeField] private float flashDuration = 0.15f;
    [SerializeField] private Color hitColor = new Color(1f, 0.2f, 0.2f, 0.8f);
    [SerializeField] private Color normalColor = new Color(0.3f, 0.5f, 1f, 0.6f);
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float baseRadius = 0.3f;

    private SpriteRenderer _sr;
    private Coroutine _flashCoroutine;
    private static Sprite _circleSprite;

    void Awake()
    {
        CreateVisual();
    }

    void OnEnable()
    {
        Base.OnHealthChanged += OnBaseHit;
    }

    void OnDisable()
    {
        Base.OnHealthChanged -= OnBaseHit;
    }

    void Update()
    {
        if (_sr == null) return;

        // Gentle breathing pulse
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * 0.1f;
        transform.localScale = Vector3.one * (baseRadius * pulse);
    }

    private void OnBaseHit(float current, float max)
    {
        if (_flashCoroutine != null)
            StopCoroutine(_flashCoroutine);
        _flashCoroutine = StartCoroutine(FlashRoutine());
    }

    private void CreateVisual()
    {
        if (_circleSprite == null)
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            float center = size * 0.5f;
            float radiusSqr = center * center;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - center;
                    float dy = y - center;
                    float distSqr = dx * dx + dy * dy;

                    if (distSqr <= radiusSqr)
                    {
                        float t = distSqr / radiusSqr;
                        float alpha = Mathf.Lerp(0.8f, 0f, t);
                        pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                    }
                    else
                    {
                        pixels[y * size + x] = Color.clear;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _circleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        _sr = gameObject.AddComponent<SpriteRenderer>();
        _sr.sprite = _circleSprite;
        _sr.color = normalColor;
        _sr.sortingOrder = 1;
        transform.localScale = Vector3.one * baseRadius;
    }

    private IEnumerator FlashRoutine()
    {
        _sr.color = hitColor;
        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            _sr.color = Color.Lerp(hitColor, normalColor, elapsed / flashDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        _sr.color = normalColor;
        _flashCoroutine = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        _circleSprite = null;
    }
}
