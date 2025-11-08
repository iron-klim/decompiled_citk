using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using Frontend.UIElement.Dropdown;
using Frontend.UpPanel;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Frontend.PoliticsWindow;

public class DetailedPoliticWindowController : MonoBehaviour
{
  [SerializeField]
  private UpPanelController upPanelController;
  [SerializeField]
  private GameObject buttonsSystem;
  [SerializeField]
  private SimpleDropdown possibleConspiraciesDropDown;
  [SerializeField]
  private List<GameObject> possibleConspiraciesButtons = new List<GameObject>();
  [SerializeField]
  private List<GameObject> conspiraciesEntities = new List<GameObject>();
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private TextMeshProUGUI currentPositionText;
  [SerializeField]
  private TextMeshProUGUI desiredPositionText;
  [SerializeField]
  private TextMeshProUGUI additionalPositionText;
  [SerializeField]
  private TextMeshProUGUI countryOfOriginText;
  [SerializeField]
  private TMP_InputField nameInputField;
  [SerializeField]
  private TMP_InputField surnameInputField;
  private Characters selectedCharacter;
  [SerializeField]
  private GameObject startConspiracyButton;
  [SerializeField]
  private GameObject stopConspiracyButton;
  [SerializeField]
  private GameObject supportButton;
  [SerializeField]
  private GameObject supportStopButton;
  [SerializeField]
  private GameObject suppressButton;
  [SerializeField]
  private GameObject suppressStopButton;
  [SerializeField]
  private GameObject teachButton;
  [SerializeField]
  private GameObject surveillanceButton;
  [SerializeField]
  private GameObject surveillanceStopButton;
  [SerializeField]
  private GameObject enterPolitburoButton;
  [SerializeField]
  private GameObject exitPolitburoButton;
  [SerializeField]
  private TextMeshProUGUI rankingValue;
  [SerializeField]
  private bool displayActions = true;

  public void ChangeCharacter(Characters character)
  {
    this.selectedCharacter = character;
    this.Repaint();
  }

  private void Repaint()
  {
    GameState gameState = GameStateManager.inst.GameState;
    this.buttonsSystem.SetActive(this.selectedCharacter != gameState.gameCharacter && this.displayActions);
    CharacterInfo character = gameState.characters[this.selectedCharacter];
    this.header.text = $"{PoliticUtils.GetPoliticFullName(gameState, this.selectedCharacter)}. {character.Age(gameState.date)}{LanguageManager.inst["politics_window", "age_has"]}";
    PoliticPosition? politicPosition = gameState.politicPositions[this.selectedCharacter];
    if (politicPosition.HasValue)
    {
      string positionStringName = PoliticUtils.GetPositionStringName(gameState, politicPosition.Value, true);
      this.currentPositionText.text = $"{LanguageManager.inst["politics_window", "current_position"]} <b>{positionStringName}</b>";
    }
    else
      this.currentPositionText.text = $"{LanguageManager.inst["politics_window", "current_position"]} <b>{LanguageManager.inst["politics_window", "no_position"]}</b>";
    if (character.desiredPosition.HasValue)
    {
      string positionStringName = PoliticUtils.GetPositionStringName(gameState, character.desiredPosition.Value, true);
      this.desiredPositionText.text = $"{LanguageManager.inst["politics_window", "desired_position"]} <b>{positionStringName}</b>";
    }
    else
      this.desiredPositionText.text = $"{LanguageManager.inst["politics_window", "desired_position"]} <b>{LanguageManager.inst["politics_window", "no_position"]}</b>";
    string politicianPositions = gameState.GetAdditionalPoliticianPositions(this.selectedCharacter);
    if (string.IsNullOrEmpty(politicianPositions))
    {
      this.additionalPositionText.text = string.Empty;
      this.additionalPositionText.gameObject.SetActive(false);
    }
    else
    {
      this.additionalPositionText.text = $"{LanguageManager.inst["politics_window", "additional_positions"]} <b>{politicianPositions}</b>";
      this.additionalPositionText.gameObject.SetActive(true);
    }
    this.countryOfOriginText.text = string.Format(LanguageManager.inst["politics_window", "country_of_origin"], (object) $"<b>{CountryUtils.GetCountryName(gameState, character.homeLand)}</b>");
    this.RepaintPossibleConspiraciesList();
    this.supportButton.SetActive(!character.underSupport);
    this.supportStopButton.SetActive(character.underSupport);
    if (!character.underSupport)
    {
      (bool flag, string newText) = PoliticUtils.GetSupportButtonStatus(gameState, this.selectedCharacter);
      this.supportButton.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(newText, LanguageManager.inst["politics_window", "support_start"]);
      this.supportButton.GetComponent<Button>().interactable = flag;
    }
    this.suppressButton.SetActive(!character.underSuppress);
    this.suppressStopButton.SetActive(character.underSuppress);
    if (!character.underSuppress)
    {
      (bool flag, string newText) = PoliticUtils.GetSuppressButtonStatus(gameState, this.selectedCharacter);
      this.suppressButton.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(newText, LanguageManager.inst["politics_window", "suppress_start"]);
      this.supportButton.GetComponent<Button>().interactable = flag;
    }
    this.surveillanceButton.SetActive(!character.underSurveillance);
    this.surveillanceStopButton.SetActive(character.underSurveillance);
    if (!character.underSurveillance)
    {
      (bool flag, string newText) = PoliticUtils.GetSurveillanceButtonStatus(gameState, this.selectedCharacter);
      this.surveillanceButton.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(newText, LanguageManager.inst["politics_window", "surveillance_start"]);
      this.surveillanceButton.GetComponent<Button>().interactable = flag;
    }
    else
      this.surveillanceStopButton.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(string.Format(LanguageManager.inst["politics_window", "surveillance_until"], (object) gameState.characters[this.selectedCharacter].surveillanceUntil.ToString("dd.MM.yyyy")), string.Empty);
    if (gameState.politBuro.Contains(this.selectedCharacter))
    {
      this.enterPolitburoButton.SetActive(false);
      this.exitPolitburoButton.SetActive(true);
      (bool isEnabled, string description) politburoButtonStatus = PoliticUtils.GetExitPolitburoButtonStatus(gameState, this.selectedCharacter);
      this.exitPolitburoButton.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(politburoButtonStatus.description, LanguageManager.inst["politics_window", (DoctrineUtils.IsOneParty(gameState) ? "exit_politburo" : "exit_sovbez") ?? ""]);
      this.exitPolitburoButton.GetComponent<Button>().interactable = politburoButtonStatus.isEnabled;
    }
    else
    {
      this.enterPolitburoButton.SetActive(true);
      this.exitPolitburoButton.SetActive(false);
      (bool isEnabled, string description) politburoButtonStatus = PoliticUtils.GetEnterPolitburoButtonStatus(gameState, this.selectedCharacter);
      this.enterPolitburoButton.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(politburoButtonStatus.description, LanguageManager.inst["politics_window", (DoctrineUtils.IsOneParty(gameState) ? "enter_politburo" : "enter_sovbez") ?? ""]);
      this.enterPolitburoButton.GetComponent<Button>().interactable = politburoButtonStatus.isEnabled;
    }
    this.teachButton.SetActive(true);
    (bool active, string description) teachButtonStatus = PoliticUtils.GetTeachButtonStatus(gameState, this.selectedCharacter);
    this.teachButton.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(teachButtonStatus.description, string.Empty);
    this.teachButton.GetComponent<Button>().interactable = teachButtonStatus.active;
    List<ConspiracyInfo> list = gameState.GetVisibleConspiracies().Where<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (con =>
    {
      Characters? leader = con.leader;
      Characters selectedCharacter1 = this.selectedCharacter;
      if (leader.GetValueOrDefault() == selectedCharacter1 & leader.HasValue || con.members.Contains(this.selectedCharacter))
        return true;
      Characters? conspiracyPoliticTarget = con.conspiracyPoliticTarget;
      Characters selectedCharacter2 = this.selectedCharacter;
      return conspiracyPoliticTarget.GetValueOrDefault() == selectedCharacter2 & conspiracyPoliticTarget.HasValue;
    })).ToList<ConspiracyInfo>();
    Frontend.Utils.Utils.PopulateList(this.conspiraciesEntities, list.Count);
    int index = 0;
    foreach (ConspiracyInfo conspiracy in list)
    {
      GameObject conspiraciesEntity = this.conspiraciesEntities[index];
      conspiraciesEntity.SetActive(true);
      conspiraciesEntity.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = ConspiracyUtils.GetConspiracyName(gameState, conspiracy);
      GameObject gameObject1 = conspiraciesEntity.transform.GetChild(1).gameObject;
      Characters? leader = conspiracy.leader;
      Characters selectedCharacter3 = this.selectedCharacter;
      int num1 = leader.GetValueOrDefault() == selectedCharacter3 & leader.HasValue ? 1 : 0;
      gameObject1.SetActive(num1 != 0);
      GameObject gameObject2 = conspiraciesEntity.transform.GetChild(2).gameObject;
      Characters? conspiracyPoliticTarget = conspiracy.conspiracyPoliticTarget;
      Characters selectedCharacter4 = this.selectedCharacter;
      int num2 = conspiracyPoliticTarget.GetValueOrDefault() == selectedCharacter4 & conspiracyPoliticTarget.HasValue ? 1 : 0;
      gameObject2.SetActive(num2 != 0);
      conspiraciesEntity.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = conspiracy.power.ToString() + "%";
      ++index;
    }
    for (; index < this.conspiraciesEntities.Count; ++index)
      this.conspiraciesEntities[index].SetActive(false);
    this.rankingValue.text = $"{LanguageManager.inst["politics_window", "rank"]} #{PoliticUtils.GetRankOfPoliticianByPower(gameState, this.selectedCharacter)}: {gameState.characters[this.selectedCharacter].Power:F0}/100";
    if (gameState.characters[this.selectedCharacter].customCharacterInfo != null && this.displayActions)
    {
      this.nameInputField.text = gameState.characters[this.selectedCharacter].customCharacterInfo.politicName;
      this.nameInputField.gameObject.SetActive(true);
      this.surnameInputField.text = gameState.characters[this.selectedCharacter].customCharacterInfo.politicSurname;
      this.surnameInputField.gameObject.SetActive(true);
      this.header.gameObject.SetActive(false);
    }
    else
    {
      this.nameInputField.gameObject.SetActive(false);
      this.surnameInputField.gameObject.SetActive(false);
      this.header.gameObject.SetActive(true);
    }
    this.upPanelController?.Repaint();
  }

  public void OnNameChanged(string newName)
  {
    GameStateManager.inst.GameState.characters[this.selectedCharacter].customCharacterInfo.politicName = newName;
    this.Repaint();
  }

  public void OnSurnameChanged(string newName)
  {
    GameStateManager.inst.GameState.characters[this.selectedCharacter].customCharacterInfo.politicSurname = newName;
    this.Repaint();
  }

  private void RepaintPossibleConspiraciesList()
  {
    GameState gameState = GameStateManager.inst.GameState;
    List<(bool avaliability, string desc, ConspiracyType type)> conspiraciesByPlayer = ConspiracyUtils.GetPossibleConspiraciesByPlayer(gameState, this.selectedCharacter);
    Frontend.Utils.Utils.PopulateList(this.possibleConspiraciesButtons, conspiraciesByPlayer.Count);
    (bool isDisplayed, bool isInteractable, string description) conspiracyButtonStatus1 = PoliticUtils.GetStartConspiracyButtonStatus(gameState, this.selectedCharacter);
    this.startConspiracyButton.SetActive(conspiracyButtonStatus1.isDisplayed);
    this.startConspiracyButton.GetComponent<Button>().interactable = conspiracyButtonStatus1.isInteractable;
    this.startConspiracyButton.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(conspiracyButtonStatus1.description, string.Empty);
    (bool isDisplayed, bool isInteractable, string description) conspiracyButtonStatus2 = PoliticUtils.GetStopConspiracyButtonStatus(gameState, this.selectedCharacter);
    this.stopConspiracyButton.SetActive(conspiracyButtonStatus2.isDisplayed);
    this.stopConspiracyButton.GetComponent<Button>().interactable = conspiracyButtonStatus2.isInteractable;
    this.stopConspiracyButton.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(conspiracyButtonStatus2.description, string.Empty);
    int index = 0;
    foreach ((_, _, _) in conspiraciesByPlayer)
    {
      GameObject conspiraciesButton = this.possibleConspiraciesButtons[index];
      conspiraciesButton.SetActive(true);
      conspiraciesButton.GetComponent<Button>().onClick.RemoveAllListeners();
      (bool, string, ConspiracyType) possibleConspiracy;
      if (possibleConspiracy.Item1)
      {
        conspiraciesButton.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.StartConspiracy(possibleConspiracy.Item3)));
        conspiraciesButton.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.possibleConspiraciesDropDown.FinalizeHide()));
      }
      conspiraciesButton.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = LanguageManager.inst["conspiracy_type_names", $"type{(int) possibleConspiracy.Item3}"];
      conspiraciesButton.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(possibleConspiracy.Item2, string.Empty);
      ++index;
    }
    for (; index < this.possibleConspiraciesButtons.Count; ++index)
      this.possibleConspiraciesButtons[index].SetActive(false);
  }

  public void StartConspiracy(ConspiracyType conspiracyType)
  {
    ConspiracyUtils.StartNewPlayerConspiracy(GameStateManager.inst.GameState, conspiracyType, this.selectedCharacter);
    this.Repaint();
  }

  public void StopConspiracy()
  {
    GameState gameState = GameStateManager.inst.GameState;
    ConspiracyUtils.EndConspiracy(gameState, gameState.conspiracies.First<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (conspiracy =>
    {
      Characters? leader = conspiracy.leader;
      Characters gameCharacter = gameState.gameCharacter;
      if (!(leader.GetValueOrDefault() == gameCharacter & leader.HasValue))
        return false;
      Characters? conspiracyPoliticTarget = conspiracy.conspiracyPoliticTarget;
      Characters selectedCharacter = this.selectedCharacter;
      return conspiracyPoliticTarget.GetValueOrDefault() == selectedCharacter & conspiracyPoliticTarget.HasValue;
    })), false);
    this.Repaint();
  }

  public void ChangeSupportState(bool acivated)
  {
    CharacterInfo character = GameStateManager.inst.GameState.characters[this.selectedCharacter];
    character.underSupport = acivated;
    if (acivated)
      character.underSuppress = false;
    this.Repaint();
  }

  public void ChangeTeachState(bool activated)
  {
    PoliticUtils.TeachButtonPressed(GameStateManager.inst.GameState, this.selectedCharacter);
    this.Repaint();
  }

  public void ChangeSuppressState(bool acivated)
  {
    CharacterInfo character = GameStateManager.inst.GameState.characters[this.selectedCharacter];
    character.underSuppress = acivated;
    if (acivated)
      character.underSupport = false;
    this.Repaint();
  }

  public void StartSurveillance()
  {
    PoliticUtils.StartSurveillance(GameStateManager.inst.GameState, this.selectedCharacter);
    this.Repaint();
  }

  public void EnterPolitburo()
  {
    PoliticUtils.EnterPolitburo(GameStateManager.inst.GameState, this.selectedCharacter);
    this.Repaint();
  }

  public void ExitPolitburo()
  {
    PoliticUtils.ExitPolitburo(GameStateManager.inst.GameState, this.selectedCharacter);
    this.Repaint();
  }
}
