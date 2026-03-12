using System.Collections;
using UnityEngine;

public class SpawnPopIn : MonoBehaviour
{
    [SerializeField] private float popDuration = 0.15f;
    [SerializeField] private float overshoot = 1.2f;

    private Vector3 _targetScale;
    private bool _initialized;

    void Awake()
    {
        _targetScale = transform.localScale;
        _initialized = true;
    }

    void OnEnable()
    {
        if (!_initialized) return;
        StartCoroutine(PopIn());
    }

    private IEnumerator PopIn()
    {
        transform.localScale = Vector3.zero;
        float elapsed = 0f;

        while (elapsed < popDuration)
        {
            float t = elapsed / popDuration;
            // Overshoot curve: goes past target then settles
            float scale = t < 0.6f
                ? Mathf.Lerp(0f, overshoot, t / 0.6f)
                : Mathf.Lerp(overshoot, 1f, (t - 0.6f) / 0.4f);
            transform.localScale = _targetScale * scale;
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localScale = _targetScale;
    }
}
