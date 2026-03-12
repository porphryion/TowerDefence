using System.Collections;
using UnityEngine;

public class DeathEffect : MonoBehaviour
{
    [SerializeField] private float popScale = 1.4f;
    [SerializeField] private float popDuration = 0.12f;
    [SerializeField] private float fadeSpeed = 4f;

    private SpriteRenderer _spriteRenderer;
    private Vector3 _originalScale;

    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _originalScale = transform.localScale;
    }

    public void Play(System.Action onComplete)
    {
        StartCoroutine(DeathRoutine(onComplete));
    }

    public void ResetVisuals()
    {
        transform.localScale = _originalScale;
        if (_spriteRenderer != null)
        {
            var c = _spriteRenderer.color;
            c.a = 1f;
            _spriteRenderer.color = c;
        }
    }

    private IEnumerator DeathRoutine(System.Action onComplete)
    {
        float elapsed = 0f;

        // Pop out
        while (elapsed < popDuration)
        {
            float t = elapsed / popDuration;
            float scale = Mathf.Lerp(1f, popScale, t);
            transform.localScale = _originalScale * scale;

            if (_spriteRenderer != null)
            {
                var c = _spriteRenderer.color;
                c.a = Mathf.Lerp(1f, 0f, t * fadeSpeed);
                _spriteRenderer.color = c;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        onComplete?.Invoke();
    }
}
