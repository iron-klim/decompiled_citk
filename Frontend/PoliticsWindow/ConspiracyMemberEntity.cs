using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.PoliticsWindow;

public class ConspiracyMemberEntity : MonoBehaviour
{
  [SerializeField]
  private ConspiracyWindowController controller;
  [SerializeField]
  private SimplePopUpShowerWithUpdate askToLeaveButtonDesc;
  [SerializeField]
  private SimplePopUpShowerWithUpdate inviteButtonDesc;
  [SerializeField]
  private GameObject askToLeaveButton;
  [SerializeField]
  private GameObject leaveButton;
  [SerializeField]
  private GameObject inviteButton;
  [SerializeField]
  private GameObject isLeader;
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private SimplePopUpShowerWithUpdate headerPopUp;
  [SerializeField]
  private Image portrait;
  private Characters character;
  private int conspiracyNumber;

  private void RepaintCommonInfo(Characters character, bool isConspiracyLeader)
  {
    this.isLeader.SetActive(isConspiracyLeader);
    this.portrait.sprite = PortraitsManager.inst.GetPortrait(GameStateManager.inst.GameState, character);
    this.header.text = PoliticUtils.GetPoliticFullName(GameStateManager.inst.GameState, character);
    (string description, string header) descriptionForLink = CharacterUtils.GetPoliticDescriptionForLink(GameStateManager.inst.GameState, character);
    this.headerPopUp.ChangeText(descriptionForLink.description, descriptionForLink.header);
  }

  public void RepaintCurrentConspiracyMember(
    Characters character,
    int conspiracyNumber,
    ConspiracyInfo conspiracy)
  {
    GameState gameState = GameStateManager.inst.GameState;
    this.conspiracyNumber = conspiracyNumber;
    this.character = character;
    int character1 = (int) character;
    Characters? leader1 = conspiracy.leader;
    Characters characters = character;
    int num1 = leader1.GetValueOrDefault() == characters & leader1.HasValue ? 1 : 0;
    this.RepaintCommonInfo((Characters) character1, num1 != 0);
    this.inviteButton.SetActive(false);
    if (character == gameState.gameCharacter)
    {
      this.askToLeaveButton.SetActive(false);
      GameObject leaveButton = this.leaveButton;
      int gameCharacter = (int) gameState.gameCharacter;
      Characters? leader2 = conspiracy.leader;
      int valueOrDefault = (int) leader2.GetValueOrDefault();
      int num2 = !(gameCharacter == valueOrDefault & leader2.HasValue) ? 1 : 0;
      leaveButton.SetActive(num2 != 0);
    }
    else
    {
      this.askToLeaveButton.SetActive(true);
      this.leaveButton.SetActive(false);
      (bool, string) conspiracyButtonStatus = ConspiracyUtils.AskToLeaveConspiracyButtonStatus(gameState, conspiracy, character);
      bool flag = conspiracyButtonStatus.Item1;
      this.askToLeaveButtonDesc.ChangeText(conspiracyButtonStatus.Item2, string.Empty);
      this.askToLeaveButton.GetComponent<Button>().interactable = flag;
    }
  }

  public void RepaintPotentialConspiracyMember(
    Characters character,
    int conspiracyNumber,
    ConspiracyInfo conspiracy)
  {
    this.conspiracyNumber = conspiracyNumber;
    this.character = character;
    this.RepaintCommonInfo(character, false);
    this.askToLeaveButton.SetActive(false);
    this.leaveButton.SetActive(false);
    this.inviteButton.SetActive(true);
    (bool status, string str) = ConspiracyUtils.InviteToConspiracyButtonStatus(GameStateManager.inst.GameState, conspiracy, character);
    this.inviteButton.GetComponent<Button>().interactable = status;
    this.inviteButtonDesc.ChangeText(str, string.Empty);
  }

  public void AskToLeave()
  {
    this.controller.AskToLeaveConspiracy(this.conspiracyNumber, this.character);
  }

  public void LeaveConspiracy() => this.controller.LeaveConspiracy(this.conspiracyNumber);

  public void InviteToConspiracy()
  {
    this.controller.InviteToConspiracy(this.character, this.conspiracyNumber);
  }
}
