using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UI;

public class ScrollbarButton : 
  MonoBehaviour,
  IPointerUpHandler,
  IEventSystemHandler,
  IPointerDownHandler
{
  [SerializeField]
  private Scrollbar scrollbar;
  [SerializeField]
  private bool isUp = true;
  private bool isBeingPressed;
  [SerializeField]
  private float speed = 0.1f;

  private void OnMouseDown() => this.isBeingPressed = true;

  private void OnMouseUp() => this.isBeingPressed = false;

  private void OnDestroy() => this.isBeingPressed = false;

  void IPointerDownHandler.OnPointerDown(PointerEventData eventData) => this.OnMouseDown();

  void IPointerUpHandler.OnPointerUp(PointerEventData eventData) => this.OnMouseUp();

  private void Update()
  {
    if (!this.isBeingPressed)
      return;
    this.scrollbar.value = Mathf.Clamp01(this.scrollbar.value + (float) ((double) Time.deltaTime * (double) this.speed * (this.isUp ? 1.0 : -1.0)));
  }
}
