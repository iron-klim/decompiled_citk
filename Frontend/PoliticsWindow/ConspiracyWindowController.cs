using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using Frontend.UI;
using Frontend.UpPanel;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.PoliticsWindow;

public class ConspiracyWindowController : MonoBehaviour
{
  [SerializeField]
  private UpPanelController upPanelController;
  [SerializeField]
  private GameObject additionalWindow;
  [SerializeField]
  private List<GameObject> conspiraciesEntities = new List<GameObject>();
  [SerializeField]
  private List<GameObject> politicsEntities = new List<GameObject>();
  private int? selectedConspiracy;
  private List<ConspiracyInfo> conspiracies;
  [SerializeField]
  private Button findConspiraciesButton;
  [SerializeField]
  private SimplePopUpShowerWithUpdate findConspiraciesPopUp;
  [SerializeField]
  private ButtonsGroupMultiSelection filter;
  private static readonly Dictionary<int, HashSet<ConspiracyType>> conspiracyTypeMapping = new Dictionary<int, HashSet<ConspiracyType>>()
  {
    {
      0,
      new HashSet<ConspiracyType>()
      {
        ConspiracyType.ChangeFactionCons,
        ConspiracyType.ChangeFactionDem,
        ConspiracyType.ChangeFactionLib,
        ConspiracyType.ChangeFactionMod,
        ConspiracyType.ChangeFactionRef,
        ConspiracyType.ChangeFactionSocPat,
        ConspiracyType.ChangeFactionStal,
        ConspiracyType.ChangeFactionTrot
      }
    },
    {
      1,
      new HashSet<ConspiracyType>() { ConspiracyType.Demotion }
    },
    {
      2,
      new HashSet<ConspiracyType>()
      {
        ConspiracyType.Murder,
        ConspiracyType.ExclusionFromPolitics
      }
    },
    {
      3,
      new HashSet<ConspiracyType>() { ConspiracyType.MakeStress }
    },
    {
      4,
      new HashSet<ConspiracyType>()
      {
        ConspiracyType.PoliticResignation
      }
    },
    {
      5,
      new HashSet<ConspiracyType>()
      {
        ConspiracyType.RelationshipImprovement
      }
    }
  };

  private List<ConspiracyInfo> FilterConspiracies(IEnumerable<ConspiracyInfo> conspiracies)
  {
    if (this.filter.Selected.Count == 0)
      return conspiracies.ToList<ConspiracyInfo>();
    HashSet<ConspiracyType> selectedTypes = ConspiracyWindowController.conspiracyTypeMapping[this.filter.Selected.Single<int>()];
    return conspiracies.Where<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c => selectedTypes.Contains(c.type))).ToList<ConspiracyInfo>();
  }

  public void OpenMembersList(int number)
  {
    this.selectedConspiracy = new int?(number);
    this.Repaint();
  }

  public void CancelConspiracy(int number)
  {
    ConspiracyUtils.EndConspiracy(GameStateManager.inst.GameState, this.conspiracies[number], false);
    this.selectedConspiracy = new int?();
    this.Repaint();
  }

  public void JoinConspiracy(int number)
  {
    ConspiracyUtils.AddConspiracyMemebr(this.conspiracies[number], GameStateManager.inst.GameState.gameCharacter);
    this.selectedConspiracy = new int?();
    this.Repaint();
  }

  public void AskToLeaveConspiracy(int number, Characters character)
  {
    if (ConspiracyUtils.AskToLeaveConspiracy(GameStateManager.inst.GameState, this.conspiracies[number], character))
      this.selectedConspiracy = new int?();
    this.Repaint();
  }

  public void InviteToConspiracy(Characters character, int conspiracyNumber)
  {
    ConspiracyUtils.InviteToConspiracy(GameStateManager.inst.GameState, this.conspiracies[conspiracyNumber], character);
    this.Repaint();
  }

  public void LeaveConspiracy(int number)
  {
    if (ConspiracyUtils.RemoveConspiracyMemebr(this.conspiracies[number], GameStateManager.inst.GameState.gameCharacter))
      this.selectedConspiracy = new int?();
    this.Repaint();
  }

  public void Repaint()
  {
    this.RepaintConspiraciesList(false);
    this.RepaintFindConspiraciesButton();
    this.upPanelController.Repaint();
  }

  private void RepaintConspiraciesList(bool inviteButtonPressed)
  {
    this.conspiracies = this.FilterConspiracies(GameStateManager.inst.GameState.GetVisibleConspiracies());
    Frontend.Utils.Utils.PopulateList(this.conspiraciesEntities, this.conspiracies.Count);
    int index;
    for (index = 0; index < this.conspiracies.Count; ++index)
    {
      this.conspiraciesEntities[index].SetActive(true);
      ConspiracyEntity component = this.conspiraciesEntities[index].GetComponent<ConspiracyEntity>();
      int number = index;
      ConspiracyInfo conspiracy = this.conspiracies[index];
      int num1 = index;
      int? selectedConspiracy = this.selectedConspiracy;
      int valueOrDefault = selectedConspiracy.GetValueOrDefault();
      int num2 = num1 == valueOrDefault & selectedConspiracy.HasValue ? 1 : 0;
      component.Repaint(number, conspiracy, num2 != 0);
    }
    for (; index < this.conspiraciesEntities.Count; ++index)
      this.conspiraciesEntities[index].SetActive(false);
    if (this.selectedConspiracy.HasValue)
      this.RepaintAdditionalWindow(true, inviteButtonPressed);
    else
      this.RepaintAdditionalWindow(false, false);
  }

  public void InviteToConspiracy(int conspiracyNumber)
  {
    this.selectedConspiracy = new int?(conspiracyNumber);
    this.RepaintConspiraciesList(true);
  }

  public void FindConspiracies()
  {
    ConspiracyUtils.FindConspiraciesButtonClick(GameStateManager.inst.GameState);
    this.Repaint();
  }

  private void RepaintFindConspiraciesButton()
  {
    GameState gameState = GameStateManager.inst.GameState;
    (string header, string desc) buttonDescription = ConspiracyUtils.GetFindConspiraciesButtonDescription(gameState);
    this.findConspiraciesButton.interactable = ConspiracyUtils.IfFindConspiraciesButtonActive(gameState);
    this.findConspiraciesPopUp.ChangeText(buttonDescription.desc, buttonDescription.header);
  }

  private void RepaintAdditionalWindow(bool shouldBeDisplayed, bool pressedOnInviteButton)
  {
    this.additionalWindow.SetActive(shouldBeDisplayed);
    if (!shouldBeDisplayed)
      return;
    GameState gameState = GameStateManager.inst.GameState;
    ConspiracyInfo conspiracy = this.conspiracies[this.selectedConspiracy.Value];
    IEnumerable<Characters> source = !pressedOnInviteButton ? (IEnumerable<Characters>) conspiracy.members : (IEnumerable<Characters>) ConspiracyUtils.GetPotentialConspiracyMembers(gameState, conspiracy, GameStateManager.inst.GameRules);
    Frontend.Utils.Utils.PopulateList(this.politicsEntities, source.Count<Characters>());
    int index = 0;
    foreach (Characters character in source)
    {
      this.politicsEntities[index].SetActive(true);
      if (pressedOnInviteButton)
        this.politicsEntities[index].GetComponent<ConspiracyMemberEntity>().RepaintPotentialConspiracyMember(character, this.selectedConspiracy.Value, conspiracy);
      else
        this.politicsEntities[index].GetComponent<ConspiracyMemberEntity>().RepaintCurrentConspiracyMember(character, this.selectedConspiracy.Value, conspiracy);
      ++index;
    }
    for (; index < this.politicsEntities.Count; ++index)
      this.politicsEntities[index].SetActive(false);
  }

  public void CloseAdditionalWindow()
  {
    this.selectedConspiracy = new int?();
    this.Repaint();
  }
}
