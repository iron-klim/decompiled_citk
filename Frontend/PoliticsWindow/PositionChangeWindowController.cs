using Backend.Gamedesign;
using Backend.Gamedesign.TraitsSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Frontend.PoliticsWindow;

public class PositionChangeWindowController : MonoBehaviour
{
  [SerializeField]
  private PoliticsWindowController controller;
  [SerializeField]
  private GameObject currentPoliticEntityObj;
  [SerializeField]
  private PoliticEntity politicEntity;
  [SerializeField]
  private PoliticEntity currentPoliticEntity;
  [SerializeField]
  private Button acceptButton;
  [SerializeField]
  private SimplePopUpShowerWithUpdate acceptButtonPopUp;
  [SerializeField]
  private Image[] traits;
  [SerializeField]
  private SimplePopUpShowerWithUpdate[] traitsPopUp;
  [SerializeField]
  private List<GameObject> positions;
  private Characters currentCharacter;
  private PoliticPosition? selectedPosition;
  [SerializeField]
  private Sprite positionEmpty;
  [SerializeField]
  private Sprite positionCanBeChanged;
  [SerializeField]
  private Sprite positionCanNotBeChanged;
  [SerializeField]
  private Sprite positionDefault;
  private bool clickedAnything;
  private List<(PoliticPosition? position, bool active, string description)> possiblePositions = new List<(PoliticPosition?, bool, string)>();

  public void Accept()
  {
    PoliticUtils.ChangePoliticalPosition(GameStateManager.inst.GameState, this.currentCharacter, this.selectedPosition);
  }

  private void Repaint()
  {
    this.possiblePositions = PoliticUtils.GetPossiblePositions(GameStateManager.inst.GameState, this.currentCharacter).ToList<(PoliticPosition?, bool, string)>();
    this.RepaintTraits();
    this.RepaintPositions();
    this.politicEntity.Repaint(true, this.currentCharacter, new Characters?(GameStateManager.inst.GameState.gameCharacter));
    this.RepaintAcceptButton();
    this.RepaintCurrentPolitician();
  }

  private void RepaintCurrentPolitician()
  {
    if (this.selectedPosition.HasValue)
    {
      Characters? politicPosition = GameStateManager.inst.GameState.politicPositions[this.selectedPosition.Value];
      if (politicPosition.HasValue)
      {
        this.currentPoliticEntityObj.SetActive(true);
        this.currentPoliticEntity.Repaint(true, politicPosition.Value, new Characters?(GameStateManager.inst.GameState.gameCharacter));
      }
      else
        this.currentPoliticEntityObj.SetActive(false);
    }
    else
      this.currentPoliticEntityObj.SetActive(false);
  }

  private void RepaintPositions()
  {
    GameState gameState = GameStateManager.inst.GameState;
    Frontend.Utils.Utils.PopulateList(this.positions, this.possiblePositions.Count<(PoliticPosition?, bool, string)>());
    int index = 0;
    foreach ((_, _, _) in this.possiblePositions)
    {
      GameObject position = this.positions[index];
      position.SetActive(true);
      Image component1 = position.GetComponent<Image>();
      Characters? politicPosition;
      int num1;
      (PoliticPosition?, bool, string) possiblePosition;
      if (possiblePosition.Item1.HasValue)
      {
        politicPosition = gameState.politicPositions[possiblePosition.Item1.Value];
        num1 = !politicPosition.HasValue ? 1 : 0;
      }
      else
        num1 = 0;
      int num2;
      if (possiblePosition.Item1.HasValue)
      {
        politicPosition = gameState.politicPositions[possiblePosition.Item1.Value];
        if (politicPosition.HasValue)
        {
          num2 = possiblePosition.Item2 ? 1 : 0;
          goto label_9;
        }
      }
      num2 = 0;
label_9:
      bool flag1 = num2 != 0;
      int num3;
      if (possiblePosition.Item1.HasValue)
      {
        politicPosition = gameState.politicPositions[possiblePosition.Item1.Value];
        if (politicPosition.HasValue)
        {
          num3 = !possiblePosition.Item2 ? 1 : 0;
          goto label_13;
        }
      }
      num3 = 0;
label_13:
      bool flag2 = num3 != 0;
      component1.sprite = num1 == 0 ? (!flag1 ? (!flag2 ? this.positionDefault : this.positionCanNotBeChanged) : this.positionCanBeChanged) : this.positionEmpty;
      position.GetComponent<Button>().onClick.RemoveAllListeners();
      position.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.SetPosition(possiblePosition.Item1)));
      Button component2 = position.GetComponent<Button>();
      int num4;
      if (this.clickedAnything)
      {
        PoliticPosition? selectedPosition = this.selectedPosition;
        PoliticPosition? nullable = possiblePosition.Item1;
        num4 = !(selectedPosition.GetValueOrDefault() == nullable.GetValueOrDefault() & selectedPosition.HasValue == nullable.HasValue) ? 1 : 0;
      }
      else
        num4 = 1;
      component2.interactable = num4 != 0;
      position.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = possiblePosition.Item1.HasValue ? PoliticUtils.GetPositionStringName(gameState, possiblePosition.Item1.Value, true) : LanguageManager.inst["politic_position_name", "no"];
      if (possiblePosition.Item1.HasValue)
      {
        (string header, string description) positionPopUpText = PoliticUtils.GetPositionPopUpText(possiblePosition.Item1.Value);
        position.GetComponent<SimplePopUpShowerWithUpdate>().enabled = true;
        position.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(positionPopUpText.description, positionPopUpText.header);
      }
      else
        position.GetComponent<SimplePopUpShowerWithUpdate>().enabled = false;
      if (possiblePosition.Item1.HasValue)
      {
        position.transform.GetChild(0).gameObject.SetActive(true);
        position.transform.GetChild(0).GetComponent<Image>().sprite = this.controller.positions[(int) possiblePosition.Item1.Value];
      }
      else
        position.transform.GetChild(0).gameObject.SetActive(false);
      ++index;
    }
    for (; index < this.positions.Count; ++index)
      this.positions[index].SetActive(false);
  }

  private void RepaintAcceptButton()
  {
    if (!this.clickedAnything)
    {
      this.acceptButton.gameObject.SetActive(false);
    }
    else
    {
      this.acceptButton.gameObject.SetActive(true);
      (PoliticPosition?, bool, string) tuple = this.possiblePositions.First<(PoliticPosition?, bool, string)>((Func<(PoliticPosition?, bool, string), bool>) (pos =>
      {
        PoliticPosition? position = pos.position;
        PoliticPosition? selectedPosition = this.selectedPosition;
        return position.GetValueOrDefault() == selectedPosition.GetValueOrDefault() & position.HasValue == selectedPosition.HasValue;
      }));
      this.acceptButton.interactable = tuple.Item2;
      this.acceptButtonPopUp.ChangeText(tuple.Item3, string.Empty);
    }
  }

  private void RepaintTraits()
  {
    GameState gameState = GameStateManager.inst.GameState;
    CharacterInfo character = gameState.characters[this.currentCharacter];
    int index = 0;
    foreach (Traits trait in character.traits)
    {
      this.traits[index].gameObject.SetActive(true);
      this.traits[index].sprite = this.controller.traits[(int) trait];
      this.traitsPopUp[index].ChangeText(TraitsManager.inst.GetTrait(trait).GetDescription(gameState, character.charLevel[CharacterInfo.PoliticCharacteristic.Thrift], character.charLevel[CharacterInfo.PoliticCharacteristic.Intrigue], character.charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy], this.selectedPosition, character.homeLand, PoliticUtils.GetFactionFromPolitician(character)), trait < Traits.ProSocialPatriot || trait >= Traits.Intelligent || DoctrineUtils.IsOneParty(gameState) ? LanguageManager.inst["trait_titles", $"trait{(int) trait}"] : $"{LanguageManager.inst["trait_titles", "trait_party"]} {LanguageManager.inst["foreign_party_names", $"{GameStateManager.inst.GameState.playerCountry}_party{(int) (trait - 30)}_{gameState.partyStates[(Factions) (trait - 30)].nameType}"]}");
      ++index;
    }
    for (; index < this.traits.Length; ++index)
      this.traits[index].gameObject.SetActive(false);
  }

  public void SetPosition(PoliticPosition? position)
  {
    this.clickedAnything = true;
    this.selectedPosition = position;
    this.Repaint();
  }

  public void SetCharacter(Characters character)
  {
    this.currentCharacter = character;
    this.selectedPosition = new PoliticPosition?();
    this.clickedAnything = false;
    this.Repaint();
  }
}
