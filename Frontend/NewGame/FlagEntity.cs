using Backend.Gamedesign;
using Backend.Managers;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.NewGame;

public class FlagEntity : MonoBehaviour
{
  [SerializeField]
  private Countries country;
  [SerializeField]
  private NewGameController controller;
  [SerializeField]
  private GameObject selection;
  [SerializeField]
  private GameObject comingSoon;

  public void Press() => this.controller.SetCountry(this.country);

  public void Repaint()
  {
    GameObject selection = this.selection;
    Countries? currentCountry = this.controller.currentCountry;
    Countries country = this.country;
    int num = currentCountry.GetValueOrDefault() == country & currentCountry.HasValue ? 1 : 0;
    selection.SetActive(num != 0);
    if (!DLCManager.inst.IfCountryPossibleToPick(this.country))
      this.GetComponent<Image>().color = new Color(0.0f, 1f, 1f, 1f);
    else
      this.GetComponent<Image>().color = Color.white;
  }
}
