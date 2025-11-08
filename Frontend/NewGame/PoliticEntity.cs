using Backend.Gamedesign;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.NewGame;

public class PoliticEntity : MonoBehaviour
{
  [SerializeField]
  private Characters character;
  [SerializeField]
  private NewGameController controller;

  public void Press() => this.controller.SetPolitic(this.character);

  public void Repaint()
  {
    Button component = this.GetComponent<Button>();
    Characters? currentPolitic = this.controller.currentPolitic;
    Characters character = this.character;
    int num = !(currentPolitic.GetValueOrDefault() == character & currentPolitic.HasValue) ? 1 : 0;
    component.interactable = num != 0;
  }
}
