using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageNumber : MonoBehaviour
{
    [SerializeField] private float floatSpeed = 1.5f;
    [SerializeField] private float lifetime = 0.6f;
    [SerializeField] private float startSize = 0.3f;
    [SerializeField] private float punchSize = 0.45f;
    [SerializeField] private int poolSize = 30;

    private static DamageNumber _instance;
    private readonly Queue<TextMesh> _pool = new Queue<TextMesh>();

    void Awake()
    {
        _instance = this;
        for (int i = 0; i < poolSize; i++)
            _pool.Enqueue(CreatePooledText());
    }

    private TextMesh CreatePooledText()
    {
        var go = new GameObject("DmgNum");
        go.transform.SetParent(transform);
        go.SetActive(false);

        var tm = go.AddComponent<TextMesh>();
        tm.alignment = TextAlignment.Center;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.characterSize = 0.15f;
        tm.fontSize = 48;
        tm.fontStyle = FontStyle.Bold;

        var mr = go.GetComponent<MeshRenderer>();
        mr.sortingOrder = 20;

        return tm;
    }

    public static void Spawn(Vector3 position, float value, Color color, string prefix = "")
    {
        if (_instance == null) return;
        _instance.DoSpawn(position, value, color, prefix);
    }

    private void DoSpawn(Vector3 position, float value, Color color, string prefix)
    {
        if (_pool.Count == 0) return;

        var tm = _pool.Dequeue();
        tm.text = $"{prefix}{Mathf.RoundToInt(value)}";
        tm.color = color;
        tm.transform.position = position + Vector3.up * 0.3f;
        tm.transform.localScale = Vector3.one * startSize;
        tm.gameObject.SetActive(true);

        StartCoroutine(AnimateNumber(tm));
    }

    private IEnumerator AnimateNumber(TextMesh tm)
    {
        float elapsed = 0f;
        Vector3 startPos = tm.transform.position;
        Color startColor = tm.color;

        while (elapsed < lifetime)
        {
            float t = elapsed / lifetime;

            tm.transform.position = startPos + Vector3.up * (floatSpeed * t);

            float size = t < 0.2f
                ? Mathf.Lerp(startSize, punchSize, t / 0.2f)
                : Mathf.Lerp(punchSize, startSize * 0.8f, (t - 0.2f) / 0.8f);
            tm.transform.localScale = Vector3.one * size;

            float alpha = t > 0.6f ? Mathf.Lerp(1f, 0f, (t - 0.6f) / 0.4f) : 1f;
            tm.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            elapsed += Time.deltaTime;
            yield return null;
        }

        tm.gameObject.SetActive(false);
        _pool.Enqueue(tm);
    }

    void OnDestroy()
    {
        if (_instance == this) _instance = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        _instance = null;
    }
}
