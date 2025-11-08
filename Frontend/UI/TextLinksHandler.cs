using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

#nullable disable
namespace Frontend.UI;

[RequireComponent(typeof (TextMeshProUGUI))]
public class TextLinksHandler : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler,
  IPointerClickHandler
{
  [SerializeField]
  private UnityEvent<string> onLinkEnter;
  [SerializeField]
  private UnityEvent<string> onLinkExit;
  [SerializeField]
  private UnityEvent<string> onLinkClick;
  private bool isHovering;
  private int? lastSelectedLink;

  private static Vector3 MousePosition => (Vector3) Pointer.current.position.ReadValue();

  void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData) => this.isHovering = true;

  void IPointerExitHandler.OnPointerExit(PointerEventData eventData) => this.isHovering = false;

  void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
  {
    if (!this.lastSelectedLink.HasValue)
      return;
    this.onLinkClick.Invoke(this.GetComponent<TextMeshProUGUI>().textInfo.linkInfo[this.lastSelectedLink.Value].GetLinkID());
  }

  private void LateUpdate()
  {
    if (!this.isHovering)
    {
      if (!this.lastSelectedLink.HasValue)
        return;
      this.onLinkExit.Invoke(this.GetComponent<TextMeshProUGUI>().textInfo.linkInfo[this.lastSelectedLink.Value].GetLinkID());
      this.lastSelectedLink = new int?();
    }
    else
    {
      int intersectingLink = TMP_TextUtilities.FindIntersectingLink((TMP_Text) this.GetComponent<TextMeshProUGUI>(), TextLinksHandler.MousePosition, Camera.main);
      int num = intersectingLink;
      int? lastSelectedLink = this.lastSelectedLink;
      int valueOrDefault = lastSelectedLink.GetValueOrDefault();
      if (num == valueOrDefault & lastSelectedLink.HasValue)
        return;
      if (this.lastSelectedLink.HasValue)
        this.onLinkExit.Invoke(this.GetComponent<TextMeshProUGUI>().textInfo.linkInfo[this.lastSelectedLink.Value].GetLinkID());
      if (intersectingLink == -1)
      {
        this.lastSelectedLink = new int?();
      }
      else
      {
        this.lastSelectedLink = new int?(intersectingLink);
        this.onLinkEnter.Invoke(this.GetComponent<TextMeshProUGUI>().textInfo.linkInfo[intersectingLink].GetLinkID());
      }
    }
  }
}
