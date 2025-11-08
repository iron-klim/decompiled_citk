using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using TMPro;
using UnityEngine;

#nullable disable
namespace Frontend.HighCouncil;

public class HighCouncilEntity : MonoBehaviour
{
  [SerializeField]
  private GameObject leadingFaction;
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private TextMeshProUGUI percents;
  [SerializeField]
  private GameObject supportButton;
  [SerializeField]
  private GameObject stopSupportButton;
  [SerializeField]
  private GameObject banButton;
  [SerializeField]
  private GameObject unbanButton;
  private HighCouncilPanelController controller;
  [SerializeField]
  private SimplePopUpShowerWithUpdate supportDesc;
  [SerializeField]
  private SimplePopUpShowerWithUpdate stopSupportDesc;
  [SerializeField]
  private SimplePopUpShowerWithUpdate banDesc;
  [SerializeField]
  private SimplePopUpShowerWithUpdate unbanDesc;
  [SerializeField]
  private Factions currentFaction;
  private bool banButtonStatus;
  private bool unbanButtonStatus;
  private bool supportButtonStatus;

  public void Repaint(
    int places,
    bool isLeading,
    bool displayActions,
    HighCouncilPanelController controller,
    GameState gameState)
  {
    this.controller = controller;
    this.leadingFaction.SetActive(isLeading);
    this.header.text = HighCouncilUtils.GetCurrentFactionName(gameState, this.currentFaction);
    this.percents.text = places.ToString();
    if (displayActions)
    {
      if (gameState.factionsStates[this.currentFaction].factionBanState == FactionState.FactionBanState.Banned)
      {
        this.banButton.SetActive(false);
        this.unbanButton.SetActive(true);
        (bool, string) banButtonState = HighCouncilUtils.GetBanButtonState(gameState, this.currentFaction, false);
        this.unbanButtonStatus = banButtonState.Item1;
        this.unbanDesc.ChangeText(banButtonState.Item2, LanguageManager.inst["high_council_window", "unban"]);
      }
      else
      {
        this.banButton.SetActive(true);
        this.unbanButton.SetActive(false);
        (bool, string) banButtonState = HighCouncilUtils.GetBanButtonState(gameState, this.currentFaction, true);
        this.banButtonStatus = banButtonState.Item1;
        this.banDesc.ChangeText(banButtonState.Item2, LanguageManager.inst["high_council_window", "ban"]);
      }
      if (gameState.factionsStates[this.currentFaction].isBeingSupported)
      {
        this.supportButton.SetActive(false);
        this.stopSupportButton.SetActive(true);
        this.stopSupportDesc.ChangeText(LanguageManager.inst["high_council_window", "stop_support"], string.Empty);
      }
      else
      {
        this.supportButton.SetActive(true);
        this.stopSupportButton.SetActive(false);
        (bool, string) supportButtonState = HighCouncilUtils.GetSupportButtonState(gameState, this.currentFaction);
        this.supportButtonStatus = supportButtonState.Item1;
        this.supportDesc.ChangeText(supportButtonState.Item2, LanguageManager.inst["high_council_window", "support"]);
      }
    }
    else
    {
      this.supportButton.SetActive(false);
      this.stopSupportButton.SetActive(false);
      this.banButton.SetActive(false);
      this.unbanButton.SetActive(false);
    }
    (string title, string description) factionDescription = HighCouncilUtils.GetFactionDescription(gameState, this.currentFaction);
    this.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(factionDescription.description, factionDescription.title);
  }

  public void Ban()
  {
    if (!this.banButtonStatus)
      return;
    this.controller.Ban(this.currentFaction);
  }

  public void UnBan()
  {
    if (!this.unbanButtonStatus)
      return;
    this.controller.UnBan(this.currentFaction);
  }

  public void Support()
  {
    if (!this.supportButtonStatus)
      return;
    this.controller.Support(this.currentFaction);
  }

  public void StopSupport() => this.controller.StopSupport(this.currentFaction);
}
