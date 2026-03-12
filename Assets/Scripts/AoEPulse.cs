using UnityEngine;

public class AoEPulse : MonoBehaviour
{
    [SerializeField] private float pulseAmount = 0.08f;
    [SerializeField] private float pulseSpeed = 12f;

    private float _pulseTimer;
    private bool _pulsing;

    void Update()
    {
        if (!_pulsing) return;

        _pulseTimer += Time.deltaTime * pulseSpeed;
        float wave = Mathf.Sin(_pulseTimer * Mathf.PI) * pulseAmount;
        transform.localScale = GetBaseScale() * (1f + wave);

        if (_pulseTimer >= 1f)
        {
            _pulsing = false;
            transform.localScale = GetBaseScale();
        }
    }

    public void Pulse()
    {
        if (!_pulsing)
            _pulseTimer = 0f;
        _pulsing = true;
    }

    private Vector3 GetBaseScale()
    {
        var aoe = GetComponent<CursorAoE>();
        if (aoe != null)
            return Vector3.one * (aoe.Radius * 2f);
        return transform.localScale;
    }
}
