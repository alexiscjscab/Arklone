using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    ISelectHandler, IDeselectHandler
{
    private bool isHighlighted;
    private Vector3 normalScale = Vector3.one;
    private Vector3 highlightedScale = new Vector3(1.045f, 1.045f, 1f);

    private void Update()
    {
        Vector3 targetScale = isHighlighted ? highlightedScale : normalScale;
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * 14f);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHighlighted = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHighlighted = false;
    }

    public void OnSelect(BaseEventData eventData)
    {
        isHighlighted = true;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        isHighlighted = false;
    }
}
