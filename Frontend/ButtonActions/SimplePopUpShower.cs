using Backend.Managers;
using UnityEngine;

#nullable disable
namespace Frontend.ButtonActions;

public class SimplePopUpShower : MonoBehaviour
{
  [SerializeField]
  private bool rightSided = true;
  [SerializeField]
  private string category = "";
  [SerializeField]
  private string text = "";
  [SerializeField]
  private string headerCategory = "";
  [SerializeField]
  private string headerText = "";
  [Header("Добавить, если окно нужно показывать в конкретном месте")]
  [SerializeField]
  private GameObject popUpPlace;

  public void ChangeText(string category, string text, string headerCategory, string headerText)
  {
    this.category = category;
    this.text = text;
    this.headerCategory = headerCategory;
    this.headerText = headerText;
  }

  public void ShowPopUp()
  {
    if (!this.enabled)
      return;
    PopUpWindowManager.inst.Show(LanguageManager.inst[this.category, this.text], string.IsNullOrEmpty(this.headerCategory) ? "" : LanguageManager.inst[this.headerCategory, this.headerText], (MonoBehaviour) this, (Object) this.popUpPlace == (Object) null ? new Vector3?() : new Vector3?(this.popUpPlace.transform.position), this.rightSided);
  }

  public void HidePopUp() => PopUpWindowManager.inst.Hide((MonoBehaviour) this);

  private void OnDisable() => PopUpWindowManager.inst.Hide((MonoBehaviour) this);
}
