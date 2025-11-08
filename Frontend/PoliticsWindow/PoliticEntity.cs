using Backend.Gamedesign;
using Backend.Gamedesign.TraitsSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Backend.OtherUtils;
using Frontend.ButtonActions;
using Frontend.UI;
using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Frontend.PoliticsWindow;

public class PoliticEntity : MonoBehaviour
{
  [SerializeField]
  private GameObject selectedCharacterBorder;
  [SerializeField]
  private GameObject wikipediaLink;
  [SerializeField]
  private GameObject positionWikipediaLink;
  [SerializeField]
  private Image factionColor;
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private TextMeshProUGUI relationsDesc;
  [SerializeField]
  private GameObject[] icons;
  [SerializeField]
  private DynamicSlider relations;
  [SerializeField]
  private Image portrait;
  [SerializeField]
  private TextMeshProUGUI[] characteristics;
  [SerializeField]
  private DynamicSlider[] characteristicsExp;
  [SerializeField]
  private Image position;
  [SerializeField]
  private Image[] traits;
  [SerializeField]
  private SimplePopUpShowerWithUpdate[] traitsPopUp;
  [SerializeField]
  private SimplePopUpShowerWithUpdate positionPopUp;
  [SerializeField]
  private PoliticsWindowController controller;
  [SerializeField]
  private TextMeshProUGUI relTextValue;
  [SerializeField]
  private TextMeshProUGUI rankingValue;
  [SerializeField]
  private Sprite[] positionsSprites;
  [SerializeField]
  private Sprite[] traitsSprites;
  private Characters? lastCharacter;

  public void Press() => this.controller.PoliticPress(this.lastCharacter.Value);

  public void PositionsPress()
  {
    this.controller.PoliticPositionsButtonsPress(this.lastCharacter.Value);
  }

  public void MoreInfoPress()
  {
    this.controller.PoliticMoreInfoButtonPress(this.lastCharacter.Value);
  }

  private void ApplyFactionsColor(Factions faction)
  {
    this.factionColor.color = Color.Lerp(GameStateManager.inst.GameRules.factionsColors[faction].FromTupleToColor(), Color.white, 0.25f);
  }

  public void Repaint(
    bool isActive,
    Characters currentCharacter,
    Characters? selectedCharacter,
    bool isSelected = false)
  {
    GameState gameState = GameStateManager.inst.GameState;
    GameRules gameRules = GameStateManager.inst.GameRules;
    Characters? nullable1 = selectedCharacter;
    if (!isActive)
    {
      this.gameObject.SetActive(false);
    }
    else
    {
      this.gameObject.SetActive(true);
      CharacterInfo character = gameState.characters[currentCharacter];
      PoliticPosition? politicPosition = gameState.politicPositions[currentCharacter];
      int num1 = (int) currentCharacter;
      Characters? nullable2 = this.lastCharacter;
      int valueOrDefault1 = (int) nullable2.GetValueOrDefault();
      if (!(num1 == valueOrDefault1 & nullable2.HasValue))
      {
        this.portrait.sprite = PortraitsManager.inst.GetPortrait(gameState, currentCharacter);
        if (LanguageManager.inst.CheckItemAvailabilityInCategory("char_wiki_links", currentCharacter.ToString()))
        {
          string linkTarget = LanguageManager.inst["char_wiki_links", currentCharacter.ToString()];
          this.wikipediaLink.SetActive(true);
          this.wikipediaLink.GetComponent<Button>().onClick.RemoveAllListeners();
          this.wikipediaLink.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.wikipediaLink.GetComponent<URLOpener>().OpenURL(linkTarget)));
        }
        else
          this.wikipediaLink.SetActive(false);
        foreach (CharacterInfo.PoliticCharacteristic key in (CharacterInfo.PoliticCharacteristic[]) Enum.GetValues(typeof (CharacterInfo.PoliticCharacteristic)))
        {
          this.characteristicsExp[(int) key].ChangeValue(character.charExp[key]);
          this.characteristics[(int) key].text = character.charLevel[key].ToString();
        }
      }
      if (this.traits.Length != 0)
      {
        int index = 0;
        foreach (Traits trait in character.traits)
        {
          this.traits[index].gameObject.SetActive(true);
          this.traits[index].sprite = this.traitsSprites[(int) trait];
          this.traitsPopUp[index].ChangeText(gameState.politicPositions[currentCharacter].HasValue ? TraitsManager.inst.GetTrait(trait).GetDescription(gameState, character.charLevel[CharacterInfo.PoliticCharacteristic.Thrift], character.charLevel[CharacterInfo.PoliticCharacteristic.Intrigue], character.charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy], politicPosition, character.homeLand, PoliticUtils.GetFactionFromPolitician(character)) : LanguageManager.inst["trait_titles", "trait"], trait < Traits.ProSocialPatriot || trait >= Traits.Intelligent || DoctrineUtils.IsOneParty(gameState) ? LanguageManager.inst["trait_titles", $"trait{(int) trait}"] : $"{LanguageManager.inst["trait_titles", "trait_party"]} {LanguageManager.inst["foreign_party_names", $"{gameState.playerCountry}_party{(int) (trait - 30)}_{gameState.partyStates[(Factions) (trait - 30)].nameType}"]}");
          ++index;
        }
        for (; index < this.traits.Length; ++index)
          this.traits[index].gameObject.SetActive(false);
      }
      int num2;
      if (nullable1.HasValue)
      {
        int num3 = (int) currentCharacter;
        nullable2 = nullable1;
        int valueOrDefault2 = (int) nullable2.GetValueOrDefault();
        if (!(num3 == valueOrDefault2 & nullable2.HasValue))
        {
          num2 = currentCharacter == gameState.gameCharacter ? 1 : 0;
          goto label_21;
        }
      }
      num2 = 1;
label_21:
      if (num2 != 0)
      {
        this.relationsDesc.gameObject.SetActive(false);
        this.header.text = $"{PoliticUtils.GetPoliticFullName(gameState, currentCharacter)}. {character.Age(gameState.date)}{LanguageManager.inst["politics_window", "age_has"]}";
        if ((UnityEngine.Object) this.relTextValue != (UnityEngine.Object) null)
          this.relTextValue.text = string.Empty;
      }
      else
      {
        this.relationsDesc.gameObject.SetActive(true);
        float relationsTo = currentCharacter.GetRelationsTo(nullable1.Value, gameState, gameRules);
        this.relations.value = relationsTo;
        this.relationsDesc.text = string.Format(LanguageManager.inst["politics_window", "relations_with"], (object) PoliticUtils.GetPoliticFullName(gameState, nullable1.Value));
        this.header.text = $"{PoliticUtils.GetPoliticFullName(gameState, currentCharacter)}. {character.Age(gameState.date)}{LanguageManager.inst["politics_window", "age_has"]}";
        if ((UnityEngine.Object) this.relTextValue != (UnityEngine.Object) null)
          this.relTextValue.text = relationsTo.ToString("F0");
      }
      if (politicPosition.HasValue && (UnityEngine.Object) this.position.sprite != (UnityEngine.Object) this.positionsSprites[(int) politicPosition.Value])
        this.position.sprite = this.positionsSprites[(int) politicPosition.Value];
      this.position.gameObject.SetActive(politicPosition.HasValue);
      if (politicPosition.HasValue)
      {
        (string header, string description) positionPopUpText = PoliticUtils.GetPositionPopUpText(politicPosition.Value);
        this.positionPopUp.ChangeText(positionPopUpText.description, positionPopUpText.header);
        string positionWikiLink = PoliticUtils.GetPositionURLWiki(gameState, politicPosition.Value, gameState.playerCountry);
        if (!string.IsNullOrEmpty(positionWikiLink))
        {
          this.positionWikipediaLink?.SetActive(true);
          this.positionWikipediaLink?.GetComponent<Button>().onClick.RemoveAllListeners();
          this.positionWikipediaLink?.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.positionWikipediaLink.GetComponent<URLOpener>().OpenURL(positionWikiLink)));
        }
        else
          this.positionWikipediaLink?.SetActive(false);
      }
      else
        this.positionWikipediaLink?.SetActive(false);
      this.icons[0].SetActive(gameState.conspiracies.Any<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (consp =>
      {
        if (consp.GetVisibilityStatus(gameState))
        {
          Characters? nullable3 = consp.leader;
          Characters gameCharacter = gameState.gameCharacter;
          if (nullable3.GetValueOrDefault() == gameCharacter & nullable3.HasValue)
          {
            nullable3 = consp.conspiracyPoliticTarget;
            Characters characters = currentCharacter;
            return nullable3.GetValueOrDefault() == characters & nullable3.HasValue;
          }
        }
        return false;
      })));
      this.icons[1].SetActive(character.underSupport);
      this.icons[2].SetActive(character.underSuppress);
      this.icons[3].SetActive(gameState.conspiracies.Any<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (consp =>
      {
        if (consp.GetVisibilityStatus(gameState))
        {
          Characters? leader = consp.leader;
          Characters gameCharacter = gameState.gameCharacter;
          if (leader.GetValueOrDefault() == gameCharacter & leader.HasValue)
            return consp.members.Contains(currentCharacter);
        }
        return false;
      })));
      this.icons[4].SetActive(gameState.conspiracies.Any<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (consp =>
      {
        if (!consp.GetVisibilityStatus(gameState))
          return false;
        Characters? leader = consp.leader;
        Characters characters = currentCharacter;
        return leader.GetValueOrDefault() == characters & leader.HasValue;
      })));
      if (character.underSurveillance)
      {
        this.icons[5].SetActive(true);
        this.icons[5].GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(string.Format(LanguageManager.inst["politics_window", "surveillance_until"], (object) character.surveillanceUntil.ToString("dd.MM.yyyy")), string.Empty);
      }
      else
        this.icons[5].SetActive(false);
      if (gameState.politBuro.Contains(currentCharacter))
      {
        this.icons[6].SetActive(true);
        (string description, string title) politicianPolitburoText = PoliticUtils.GetPoliticianPolitburoText(gameState, currentCharacter);
        this.icons[6].GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(politicianPolitburoText.description, politicianPolitburoText.title);
      }
      else
        this.icons[6].SetActive(false);
      if ((UnityEngine.Object) this.rankingValue != (UnityEngine.Object) null)
        this.rankingValue.text = $"#{PoliticUtils.GetRankOfPoliticianByPower(gameState, currentCharacter)}";
      this.selectedCharacterBorder.SetActive(isSelected);
      this.lastCharacter = new Characters?(currentCharacter);
      this.ApplyFactionsColor(PoliticUtils.GetFactionFromPolitician(character));
    }
  }

  public void MouseEnter() => this.controller.PoliticMouseEnter(this.lastCharacter.Value);

  public void MouseExit() => this.controller.PoliticMouseExit(this.lastCharacter.Value);
}
