using UnityEngine;

public class SimpleFx : MonoBehaviour
{
    [SerializeField] private float lifetime = 0.25f;
    [SerializeField] private float startScale = 0.6f;
    [SerializeField] private float endScale = 1.4f;

    private SpriteRenderer[] renderers;
    private float t;

    // Храним цвет без альфы (альфу будем контролировать сами)
    private Color tint = Color.white;

    private void Awake()
    {
        // Берём ВСЕ SpriteRenderer'ы (и на корне, и в детях)
        renderers = GetComponentsInChildren<SpriteRenderer>(true);

        transform.localScale = Vector3.one * startScale;
        ApplyTintWithAlpha(1f);
    }

    public void SetTint(Color c)
    {
        // фиксируем RGB, альфу контролируем сами
        tint = new Color(c.r, c.g, c.b, 1f);
        ApplyTintWithAlpha(1f);
    }

    private void Update()
    {
        t += Time.deltaTime;
        float k = Mathf.Clamp01(t / lifetime);

        float s = Mathf.Lerp(startScale, endScale, k);
        transform.localScale = Vector3.one * s;

        float a = 1f - k;
        ApplyTintWithAlpha(a);

        if (t >= lifetime)
            Destroy(gameObject);
    }

    private void ApplyTintWithAlpha(float a)
    {
        if (renderers == null) return;

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            renderers[i].color = new Color(tint.r, tint.g, tint.b, a);
        }
    }
}
