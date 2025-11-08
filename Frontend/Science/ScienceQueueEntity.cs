using System.Drawing;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Frontend.Science;

public class ScienceQueueEntity : 
  MonoBehaviour,
  IBeginDragHandler,
  IEventSystemHandler,
  IDragHandler,
  IEndDragHandler
{
  [SerializeField]
  private CanvasGroup canvasGroup;
  [SerializeField]
  private Image imageToDrag;
  [SerializeField]
  private ScienceQueueDragAndDropController controller;
  private int queuePosition;

  public int QueuePosition => this.queuePosition;

  public void OnClick() => this.controller.OnClick(this.queuePosition);

  public void Show() => this.canvasGroup.alpha = 1f;

  public void Hide() => this.canvasGroup.alpha = 0.0f;

  public void SetQueuePosition(int queuePosition) => this.queuePosition = queuePosition;

  void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
  {
    this.controller.StartDrag(this, eventData.position);
  }

  void IDragHandler.OnDrag(PointerEventData eventData)
  {
    this.controller.OnDrag(this, eventData.position);
  }

  void IEndDragHandler.OnEndDrag(PointerEventData eventData) => this.controller.EndDrag(this);
}
