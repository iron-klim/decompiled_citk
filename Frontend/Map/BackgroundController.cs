using Backend.Gamedesign;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Frontend.Map;

public class BackgroundController : 
  MonoBehaviour,
  IBeginDragHandler,
  IEventSystemHandler,
  IDragHandler,
  IEndDragHandler,
  IPointerClickHandler,
  IScrollHandler,
  IPointerEnterHandler,
  IPointerExitHandler
{
  [SerializeField]
  private MapController controller;

  public void OnPointerEnter(PointerEventData eventData)
  {
    this.controller.OnMouseEnter(new Regions?());
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    this.controller.OnMouseExit(new Regions?());
  }

  public void OnBeginDrag(PointerEventData eventData)
  {
    this.controller.OnBeginDrag(eventData.position);
  }

  public void OnDrag(PointerEventData eventData) => this.controller.OnDrag(eventData.position);

  public void OnEndDrag(PointerEventData eventData) => this.controller.OnEndDrag();

  void IPointerClickHandler.OnPointerClick(PointerEventData eventData) => this.controller.OnClick();

  void IScrollHandler.OnScroll(PointerEventData eventData)
  {
    this.controller.ReceiveMapScroll(eventData.scrollDelta.y);
  }
}
