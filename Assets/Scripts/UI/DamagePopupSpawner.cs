using UnityEngine;

[RequireComponent(typeof(Health))]
public class DamagePopupSpawner : MonoBehaviour
{
    [SerializeField] private GameObject popupPrefab; // UI prefab (RectTransform) — это нормально
    [SerializeField] private string fxCanvasName = "FXCanvas";
    [SerializeField] private Vector3 worldOffset = new Vector3(0f, 0.6f, 0f);
    [SerializeField] private Vector2 randomOffsetPx = new Vector2(16f, 10f);

    private Health hp;
    private Camera cam;
    private RectTransform canvasRt;

    private void Awake()
    {
        hp = GetComponent<Health>();
        hp.OnDamaged += OnDamaged;

        cam = Camera.main;
        FindCanvas();
    }

    private void OnDestroy()
    {
        if (hp != null) hp.OnDamaged -= OnDamaged;
    }

    private void FindCanvas()
    {
        var canvasGo = GameObject.Find(fxCanvasName);
        if (canvasGo == null)
        {
            Debug.LogError($"[DamagePopupSpawner] Canvas '{fxCanvasName}' not found in scene. Create it (UI → Canvas) and name it FXCanvas.");
            return;
        }

        var canvas = canvasGo.GetComponent<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[DamagePopupSpawner] FXCanvas object has no Canvas component.");
            return;
        }

        canvasRt = canvas.GetComponent<RectTransform>();
    }

    private void OnDamaged(float amount)
    {
        if (popupPrefab == null) return;
        if (cam == null) cam = Camera.main;
        if (canvasRt == null) FindCanvas();
        if (cam == null || canvasRt == null) return;

        // world -> screen -> local point in canvas
        Vector3 worldPos = transform.position + worldOffset;
        Vector3 screenPos = cam.WorldToScreenPoint(worldPos);

        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRt, screenPos, null, out localPoint);

        localPoint.x += Random.Range(-randomOffsetPx.x, randomOffsetPx.x);
        localPoint.y += Random.Range(-randomOffsetPx.y, randomOffsetPx.y);

        var go = Instantiate(popupPrefab, canvasRt);
        var rt = go.GetComponent<RectTransform>();
        if (rt != null) rt.anchoredPosition = localPoint;

        var popup = go.GetComponent<DamagePopup>();
        if (popup != null) popup.SetValue(amount);
    }
}
