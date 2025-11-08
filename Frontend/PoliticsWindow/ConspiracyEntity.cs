using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.PoliticsWindow;

public class ConspiracyEntity : MonoBehaviour
{
  [SerializeField]
  private GameObject joinButton;
  [SerializeField]
  private GameObject cancelButton;
  [SerializeField]
  private GameObject inviteButton;
  [SerializeField]
  private ConspiracyWindowController controller;
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private TextMeshProUGUI powerValue;
  [SerializeField]
  private TextMeshProUGUI powerSumValue;
  [SerializeField]
  private SimplePopUpShowerWithUpdate headerPopUp;
  [SerializeField]
  private Selectable activatedElement;
  [SerializeField]
  private SimplePopUpShowerWithUpdate joinButtonDesc;
  [SerializeField]
  private SimplePopUpShowerWithUpdate cancelButtonDesc;
  private int number;
  private bool joinButtonActive;
  private bool cancelButtonActive;

  public void Repaint(int number, ConspiracyInfo info, bool isSelected)
  {
    GameState gameState = GameStateManager.inst.GameState;
    this.number = number;
    (bool, string) tuple = ConspiracyUtils.CanJoinConspiracy(gameState, info);
    this.joinButtonActive = tuple.Item1;
    this.joinButtonDesc.ChangeText(tuple.Item2, string.Empty);
    string newText;
    (this.cancelButtonActive, newText) = ConspiracyUtils.CanCancelConspiracy(gameState, info);
    this.cancelButton.SetActive(this.cancelButtonActive);
    this.cancelButtonDesc.ChangeText(newText, string.Empty);
    this.powerValue.text = $"{info.power.ToString()}% ({(info.raisedLastStep ? "<color=#006400>+</color>" : "<color=#EA6144>-</color>")})";
    this.powerSumValue.text = ConspiracyUtils.GetConspiracyMembersPowerSum(info, gameState).ToString("F0");
    this.header.text = ConspiracyUtils.GetConspiracyName(gameState, info);
    if (!info.conspiracyPoliticTarget.HasValue)
    {
      this.headerPopUp.enabled = false;
    }
    else
    {
      this.headerPopUp.enabled = true;
      (string description, string header) descriptionForLink = CharacterUtils.GetPoliticDescriptionForLink(gameState, info.conspiracyPoliticTarget.Value);
      this.headerPopUp.ChangeText(descriptionForLink.description, descriptionForLink.header);
    }
    this.activatedElement.interactable = !isSelected;
    this.joinButton.SetActive(!info.members.Contains(gameState.gameCharacter));
    GameObject inviteButton = this.inviteButton;
    Characters? leader = info.leader;
    Characters gameCharacter = gameState.gameCharacter;
    int num = leader.GetValueOrDefault() == gameCharacter & leader.HasValue ? 1 : 0;
    inviteButton.SetActive(num != 0);
  }

  public void OpenList() => this.controller.OpenMembersList(this.number);

  public void Join()
  {
    if (!this.joinButtonActive)
      return;
    this.controller.JoinConspiracy(this.number);
  }

  public void Cancel()
  {
    if (!this.cancelButtonActive)
      return;
    this.controller.CancelConspiracy(this.number);
  }

  public void Invite() => this.controller.InviteToConspiracy(this.number);
}
