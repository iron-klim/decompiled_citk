using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Frontend.UI;

public class ScrollTransfer : MonoBehaviour, IScrollHandler, IEventSystemHandler
{
  [SerializeField]
  private MonoBehaviour targetObject;

  void IScrollHandler.OnScroll(PointerEventData eventData)
  {
    ((IScrollHandler) this.targetObject).OnScroll(eventData);
  }
}
