using UnityEngine;

#nullable disable
namespace Frontend.ButtonActions;

public class SimpleWindowHandler : MonoBehaviour
{
  [SerializeField]
  private GameObject window;
  [SerializeField]
  private SimpleTimeRestrictionHandler restrictionHandler;

  private void UpdateRestriction()
  {
    if ((Object) this.restrictionHandler == (Object) null)
      return;
    if (this.window.activeSelf)
      this.restrictionHandler.PlaceProhibition();
    else
      this.restrictionHandler.RemoveProhibition();
  }

  public void Close()
  {
    this.window.SetActive(false);
    this.UpdateRestriction();
  }

  public void Open()
  {
    this.window.SetActive(true);
    this.UpdateRestriction();
  }

  public void Switch()
  {
    this.window.SetActive(!this.window.activeSelf);
    this.UpdateRestriction();
  }
}
