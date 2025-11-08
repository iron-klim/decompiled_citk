using Backend.Gamedesign;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Frontend.Map;

public class RegionController : 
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
  [SerializeField]
  private Regions region;
  private Color currentColor = Color.white;
  [SerializeField]
  private bool isSelected = true;
  private SpriteRenderer spriteRenderer;

  public Regions CurrentRegion => this.region;

  private void Awake()
  {
    this.spriteRenderer = this.GetComponent<SpriteRenderer>();
    this.controller.RegisterRegion(this);
  }

  public void Repaint(Color color, bool isSelected)
  {
    this.isSelected = isSelected;
    SpriteRenderer spriteRenderer = this.spriteRenderer;
    Color color1 = new Color(color.r, color.g, color.b, 1f);
    Color color2 = color1;
    spriteRenderer.color = color2;
    this.currentColor = color1;
  }

  private void Update()
  {
    if (!this.isSelected)
      return;
    this.spriteRenderer.color = new Color(this.currentColor.r, this.currentColor.g, this.currentColor.b, (float) ((double) Mathf.Sin(Time.time * 5f) * 0.5 + 1.0));
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    this.controller.OnMouseEnter(new Regions?(this.region));
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    this.controller.OnMouseExit(new Regions?(this.region));
  }

  public void OnBeginDrag(PointerEventData eventData)
  {
    this.controller.OnBeginDrag(eventData.position);
  }

  public void OnDrag(PointerEventData eventData) => this.controller.OnDrag(eventData.position);

  public void OnEndDrag(PointerEventData eventData) => this.controller.OnEndDrag();

  void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
  {
    if (this.isSelected)
      this.controller.OnClick(new Regions?(this.region));
    else
      this.controller.OnClick(new Regions?(this.region));
  }

  void IScrollHandler.OnScroll(PointerEventData eventData)
  {
    this.controller.ReceiveMapScroll(eventData.scrollDelta.y);
  }
}
