using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
    private const float HIT_RADIUS = 0.4f;
    private const float GROUND_THRESHOLD = 0.3f;

    private SpriteRenderer _sr;
    private Sprite _normalSprite;
    private Sprite _critSprite;

    private float _damage;
    private float _critChance;
    private float _critMult;
    private int _pierceRemaining;
    private float _splash;
    private bool _isCrit;
    private bool _active;
    private float _frostAmount;
    private float _frostDuration;

    // Arc flight
    private Vector2 _startPos;
    private Vector2 _endPos;
    private float _flightDuration;
    private float _flightTime;
    private float _maxHeight;

    private readonly HashSet<Enemy> _hitEnemies = new HashSet<Enemy>();

    public void SetSprites(Sprite normal, Sprite crit)
    {
        _normalSprite = normal;
        _critSprite = crit;
    }

    public void Launch(Vector3 origin, Vector2 targetPos, float damage,
        float critChance, float critMult, int pierce, float splash,
        float speed, float maxFlightTime,
        bool forceCrit = false, float frostAmount = 0f, float frostDuration = 0f)
    {
        _sr = GetComponent<SpriteRenderer>();
        _damage = damage;
        _critChance = critChance;
        _critMult = critMult;
        _pierceRemaining = pierce + 1;
        _splash = splash;
        _frostAmount = frostAmount;
        _frostDuration = frostDuration;
        _active = true;
        _hitEnemies.Clear();

        _startPos = origin;
        _endPos = targetPos;

        float distance = Vector2.Distance(_startPos, _endPos);
        float effectiveDist = Mathf.Max(distance, 1.5f);
        _flightDuration = effectiveDist / speed;
        _maxHeight = effectiveDist * 0.4f;
        _flightTime = 0f;

        _isCrit = forceCrit || Random.value < _critChance;
        _sr.sprite = _isCrit ? _critSprite : _normalSprite;

        // Frost tint
        if (_frostAmount > 0f)
            _sr.color = new Color(0.6f, 0.85f, 1f, 1f);
        else
            _sr.color = Color.white;

        transform.position = origin;
        gameObject.SetActive(true);
    }

    void Update()
    {
        if (!_active) return;

        _flightTime += Time.deltaTime;
        float t = Mathf.Clamp01(_flightTime / _flightDuration);

        // Ground position (linear interpolation)
        Vector2 groundPos = Vector2.Lerp(_startPos, _endPos, t);

        // Parabolic height: 0 at start, max at apex, 0 at end
        float height = 4f * _maxHeight * t * (1f - t);

        // Visual position: ground + height offset (Y-up = "height" on screen)
        transform.position = new Vector3(groundPos.x, groundPos.y + height, 0f);

        // Scale: slightly smaller at apex, punch up on landing
        float scaleBase = _isCrit ? 1.4f : 1f;
        float scaleMod = 1f - (height / (_maxHeight + 0.1f)) * 0.3f;
        transform.localScale = Vector3.one * scaleBase * Mathf.Max(0.5f, scaleMod);

        // Rotation follows trajectory tangent
        Vector2 groundVel = (_endPos - _startPos) / Mathf.Max(_flightDuration, 0.01f);
        float heightVel = 4f * _maxHeight * (1f - 2f * t) / Mathf.Max(_flightDuration, 0.01f);
        Vector2 tangent = new Vector2(groundVel.x, groundVel.y + heightVel);
        if (tangent.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(tangent.y, tangent.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        // Only check hits when coming down and near ground
        bool comingDown = t > 0.5f;
        if (comingDown && height < GROUND_THRESHOLD)
        {
            CheckHits(groundPos);
        }

        // Arrow landed
        if (t >= 1f)
        {
            CheckHits(groundPos);
            Deactivate();
        }
    }

    private void CheckHits(Vector2 groundPos)
    {
        float hitRadSqr = HIT_RADIUS * HIT_RADIUS;

        for (int i = Enemy.ActiveEnemies.Count - 1; i >= 0; i--)
        {
            if (i >= Enemy.ActiveEnemies.Count) continue;
            var enemy = Enemy.ActiveEnemies[i];
            if (enemy == null || !enemy.gameObject.activeInHierarchy) continue;
            if (_hitEnemies.Contains(enemy)) continue;

            float dx = enemy.transform.position.x - groundPos.x;
            float dy = enemy.transform.position.y - groundPos.y;

            if (dx * dx + dy * dy <= hitRadSqr)
            {
                HitEnemy(enemy);
                if (_pierceRemaining <= 0)
                {
                    Deactivate();
                    return;
                }
            }
        }
    }

    private void HitEnemy(Enemy enemy)
    {
        _hitEnemies.Add(enemy);
        _pierceRemaining--;

        float dmg = _isCrit ? _damage * _critMult : _damage;

        enemy.TakeDamage(dmg);

        if (_frostAmount > 0f)
            enemy.ApplySlow(_frostAmount, _frostDuration);

        if (_isCrit)
        {
            DamageNumber.Spawn(enemy.transform.position, dmg,
                new Color(1f, 0.3f, 0.1f), "!");

            var shake = Object.FindAnyObjectByType<ScreenShake>();
            shake?.Shake(0.06f, 0.1f);
        }
        else
        {
            DamageNumber.Spawn(enemy.transform.position, dmg, Color.yellow);
        }

        // Splash
        if (_splash > 0f)
        {
            float splashSqr = _splash * _splash;
            float splashDmg = dmg * 0.5f;

            for (int i = Enemy.ActiveEnemies.Count - 1; i >= 0; i--)
            {
                if (i >= Enemy.ActiveEnemies.Count) continue;
                var other = Enemy.ActiveEnemies[i];
                if (other == null || other == enemy || !other.gameObject.activeInHierarchy) continue;
                if (_hitEnemies.Contains(other)) continue;

                float ddx = other.transform.position.x - enemy.transform.position.x;
                float ddy = other.transform.position.y - enemy.transform.position.y;

                if (ddx * ddx + ddy * ddy <= splashSqr)
                {
                    other.TakeDamage(splashDmg);
                    DamageNumber.Spawn(other.transform.position, splashDmg,
                        new Color(1f, 0.5f, 0.2f));
                }
            }
        }
    }

    private void Deactivate()
    {
        _active = false;
        gameObject.SetActive(false);
    }
}
