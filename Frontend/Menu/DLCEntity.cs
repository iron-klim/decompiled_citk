using Backend.Managers;
using Frontend.ButtonActions;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Menu;

public class DLCEntity : MonoBehaviour
{
  [SerializeField]
  private DLCManager.DLCs dlc;

  public void Press()
  {
    if (DLCManager.inst.IsDLCActive(this.dlc))
      return;
    Application.OpenURL(DLCManager.inst.GetDLCReference(this.dlc));
  }

  private void Start()
  {
    this.GetComponent<Image>().color = DLCManager.inst.IsDLCActive(this.dlc) ? Color.white : new Color(0.0f, 1f, 1f, 1f);
    this.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(LanguageManager.inst["dlcs", $"dlc{(int) this.dlc}"], string.Empty);
  }
}
