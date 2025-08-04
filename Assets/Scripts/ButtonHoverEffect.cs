using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Material material;
    public float radius = 0.5f;
    public float speed = 2f;

    private float progress = 0f;
    private bool isHovering = false;
    private Vector2 currentPoint;

    void Start()
    {
        var image = GetComponent<Image>();
        image.material = new Material(image.material);
        material = image.material;
        material.SetFloat("_Radius", radius);
        material.SetFloat("_Progress", 0f);
    }

    void Update()
    {
        float target = isHovering ? 1f : 0f;
        progress = Mathf.MoveTowards(progress, target, Time.deltaTime * speed);
        material.SetFloat("_Progress", progress);
        material.SetVector("_HoverPoint", currentPoint);
    }

    public void OnDisable()
    {
        isHovering = false;
        progress = 0f;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SetPoint(eventData);
        isHovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
    }

    private void SetPoint(PointerEventData data)
    {
        RectTransform rt = GetComponent<RectTransform>();
        Vector2 localPoint;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, data.position, data.enterEventCamera, out localPoint))
        {
            float normalizedX = (localPoint.x / rt.rect.width) + 0.5f;
            float normalizedY = (localPoint.y / rt.rect.height) + 0.5f;
            currentPoint = new Vector2(normalizedX, normalizedY);
        }
    }
}
