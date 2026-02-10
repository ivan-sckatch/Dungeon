using TMPro;
using UnityEngine;

public class DamagePopup : MonoBehaviour
{
    [SerializeField] private float lifetime = 0.7f;
    [SerializeField] private float floatSpeed = 60f; // пикселей в секунду
    [SerializeField] private Vector2 drift = new Vector2(25f, 1f);

    private TMP_Text tmp;
    private RectTransform rt;
    private float t;
    private Vector2 dir;

    private void Awake()
    {
        tmp = GetComponentInChildren<TMP_Text>(true);
        rt = GetComponent<RectTransform>();

        // небольшой случайный разброс в сторону
        dir = new Vector2(Random.Range(-drift.x, drift.x), drift.y).normalized;
    }

    public void SetValue(float dmg)
    {
        if (tmp != null)
            tmp.text = Mathf.CeilToInt(dmg).ToString();
    }

    private void Update()
    {
        t += Time.unscaledDeltaTime; // чтобы работало даже при паузе

        if (rt != null)
            rt.anchoredPosition += dir * (floatSpeed * Time.unscaledDeltaTime);

        if (tmp != null)
        {
            var c = tmp.color;
            c.a = 1f - Mathf.Clamp01(t / lifetime);
            tmp.color = c;
        }

        if (t >= lifetime)
            Destroy(gameObject);
    }
}
