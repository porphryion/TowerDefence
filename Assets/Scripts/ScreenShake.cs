using System.Collections;
using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    [SerializeField] private float baseDamageShakeIntensity = 0.15f;
    [SerializeField] private float baseDamageShakeDuration = 0.2f;
    [SerializeField] private float baseDestroyedShakeIntensity = 0.4f;
    [SerializeField] private float baseDestroyedShakeDuration = 0.5f;

    private Vector3 _originalPosition;
    private Coroutine _shakeCoroutine;

    void Awake()
    {
        _originalPosition = transform.localPosition;
    }

    void OnEnable()
    {
        Base.OnHealthChanged += OnBaseDamaged;
        Base.OnBaseDestroyed += OnBaseDestroyed;
    }

    void OnDisable()
    {
        Base.OnHealthChanged -= OnBaseDamaged;
        Base.OnBaseDestroyed -= OnBaseDestroyed;
        transform.localPosition = _originalPosition;
    }

    private void OnBaseDamaged(float current, float max)
    {
        Shake(baseDamageShakeIntensity, baseDamageShakeDuration);
    }

    private void OnBaseDestroyed()
    {
        Shake(baseDestroyedShakeIntensity, baseDestroyedShakeDuration);
    }

    public void Shake(float intensity, float duration)
    {
        if (_shakeCoroutine != null)
            StopCoroutine(_shakeCoroutine);
        _shakeCoroutine = StartCoroutine(ShakeRoutine(intensity, duration));
    }

    private IEnumerator ShakeRoutine(float intensity, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = 1f - (elapsed / duration);
            float currentIntensity = intensity * t;

            transform.localPosition = _originalPosition + (Vector3)Random.insideUnitCircle * currentIntensity;

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        transform.localPosition = _originalPosition;
        _shakeCoroutine = null;
    }
}
