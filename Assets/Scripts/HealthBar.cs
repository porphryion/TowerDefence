using UnityEngine;

public class HealthBar : MonoBehaviour
{
    private static Sprite _whitePixel;
    private static Texture2D _sharedTexture;

    [SerializeField] private Vector2 offset = new Vector2(0f, 0.6f);
    [SerializeField] private Vector2 size = new Vector2(0.8f, 0.08f);
    [SerializeField] private Color backgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);

    private Transform _fillTransform;
    private SpriteRenderer _fillRenderer;

    void Awake()
    {
        EnsureSharedSprite();
        CreateBar();
    }

    private static void EnsureSharedSprite()
    {
        if (_whitePixel != null) return;

        _sharedTexture = new Texture2D(1, 1);
        _sharedTexture.SetPixel(0, 0, Color.white);
        _sharedTexture.Apply();
        _whitePixel = Sprite.Create(_sharedTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1);
    }

    private void CreateBar()
    {
        var bg = new GameObject("HealthBG");
        bg.transform.SetParent(transform);
        bg.transform.localPosition = (Vector3)offset;
        bg.transform.localScale = new Vector3(size.x, size.y, 1f);

        var bgRenderer = bg.AddComponent<SpriteRenderer>();
        bgRenderer.sprite = _whitePixel;
        bgRenderer.color = backgroundColor;
        bgRenderer.sortingOrder = 9;

        var fill = new GameObject("HealthFill");
        fill.transform.SetParent(bg.transform);
        fill.transform.localPosition = Vector3.zero;
        fill.transform.localScale = Vector3.one;

        _fillTransform = fill.transform;
        _fillRenderer = fill.AddComponent<SpriteRenderer>();
        _fillRenderer.sprite = _whitePixel;
        _fillRenderer.color = Color.green;
        _fillRenderer.sortingOrder = 10;
    }

    public void SetFill(float normalizedValue)
    {
        if (_fillTransform == null) return;

        normalizedValue = Mathf.Clamp01(normalizedValue);
        _fillTransform.localScale = new Vector3(normalizedValue, 1f, 1f);
        _fillTransform.localPosition = new Vector3((normalizedValue - 1f) * 0.5f, 0f, 0f);
    }

    public void SetColor(Color color)
    {
        if (_fillRenderer != null)
            _fillRenderer.color = color;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        _whitePixel = null;
        _sharedTexture = null;
    }
}
