using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using Frontend.UIElement.Output;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.WarsScene;

public class AdvisorEntity : MonoBehaviour
{
  [SerializeField]
  private SimplePopUpShowerWithUpdate simplePopUpShowerWithUpdate;
  [SerializeField]
  private TextMeshProUGUI title;
  [SerializeField]
  private StarsIndicator starsIndicator;
  [SerializeField]
  private Image portrait;
  [SerializeField]
  private Button button;
  [SerializeField]
  private WarSectorPanelController controller;
  private Characters character = Characters.CustomCharacter;

  public void OnPress() => this.controller.ChangeAdvisor(this.character);

  public void Repaint(
    Characters character,
    int level,
    string description,
    bool canBeAppointed,
    bool isActive)
  {
    if (isActive)
    {
      this.character = character;
      GameState gameState = GameStateManager.inst.GameState;
      this.gameObject.SetActive(true);
      this.portrait.sprite = PortraitsManager.inst.GetPortrait(gameState, character);
      this.title.text = PoliticUtils.GetPoliticFullName(gameState, character);
      this.starsIndicator.ChangeValue(WarsUtils.GetAdvisorsLevel(gameState, character));
      this.button.interactable = canBeAppointed;
      this.simplePopUpShowerWithUpdate.ChangeText(description, string.Empty);
    }
    else
      this.gameObject.SetActive(false);
  }
}
