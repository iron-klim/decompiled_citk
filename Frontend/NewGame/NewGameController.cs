using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using Frontend.CharacterCreation;
using Frontend.MapWindow;
using Frontend.SceneLoadManagement;
using Frontend.UI;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.NewGame;

public class NewGameController : MonoBehaviour
{
  [SerializeField]
  private GameObject achNotification;
  public GameObject DLCButton;
  public GameObject nextButton;
  public GameObject addPoliticianButton;
  public ElementsHorizontalSelect difficultySelection;
  public ElementsHorizontalSelect yearSelection;
  public GameObject[] lastHeroButtons;
  public GameObject[] doubleIncomeButtons;
  public GameObject[] doublePoliticalPowerButtons;
  public GameObject cheatsPanel;
  public TextMeshProUGUI descText;
  public GameObject[] politicSets;
  public ScenarioType[] politicSetsScenarios;
  public List<PoliticEntity> politics = new List<PoliticEntity>();
  public List<FlagEntity> flags = new List<FlagEntity>();
  private bool lastHeroActivated;
  private int currentYear;
  public Characters? currentPolitic;
  public Countries? currentCountry = new Countries?(Countries.USSR);
  private HashSet<Cheats> activatedCheats = new HashSet<Cheats>();

  private Difficulty GetCurrentDifficulty()
  {
    return (Difficulty) (1 + this.difficultySelection.GetSelected());
  }

  private List<Cheats> PrepateCheatsList()
  {
    return this.GetCurrentDifficulty() != Difficulty.FreeMode ? new List<Cheats>() : this.activatedCheats.ToList<Cheats>();
  }

  public void BuyDLC()
  {
    Application.OpenURL(DLCManager.inst.GetDLCReference(DLCManager.inst.GetDLCToOpenCountry(this.currentCountry.Value)));
  }

  private void Awake() => this.Repaint();

  public void SetYear(int year)
  {
    this.currentYear = year;
    this.currentPolitic = new Characters?();
    this.Repaint();
  }

  public void SetCountry(Countries country)
  {
    this.currentCountry = new Countries?(country);
    this.currentPolitic = new Characters?();
    this.Repaint();
  }

  public void SetPolitic(Characters character)
  {
    this.currentPolitic = new Characters?(character);
    this.Repaint();
    if (character != Characters.CustomCharacter)
      this.descText.SetText(LanguageManager.inst["politics_long_desc", $"pol{(int) this.currentPolitic.Value}"]);
    else
      this.descText.SetText(LanguageManager.inst["politics_long_desc", "custom"]);
  }

  public void AddPolitician()
  {
    if (!this.currentPolitic.HasValue || !this.currentCountry.HasValue)
      return;
    Characters? currentPolitic = this.currentPolitic;
    Characters characters = Characters.CustomCharacter;
    if (currentPolitic.GetValueOrDefault() == characters & currentPolitic.HasValue)
      return;
    MapWindowController.ResetGameSpeed();
    List<Cheats> activatedCheats = this.PrepateCheatsList();
    GameStartUtils.LoadGameStateAndGameRulesFromStartSettings(GameStartUtils.ScenarioFromYearAndCountry(this.currentCountry.Value, this.currentYear == 0 ? 1985 : 1991), this.GetCurrentDifficulty(), this.currentPolitic.Value, this.lastHeroActivated, this.currentCountry.Value, activatedCheats);
    CharacterCreationController.characterBeingCreated = Characters.CustomCharacter1;
    SceneLoadManager.inst.LoadScene(5, shouldWaitCallBack: true);
  }

  public void NextScene()
  {
    if (!this.currentPolitic.HasValue || !this.currentCountry.HasValue)
      return;
    MapWindowController.ResetGameSpeed();
    List<Cheats> activatedCheats = this.PrepateCheatsList();
    GameStartUtils.LoadGameStateAndGameRulesFromStartSettings(GameStartUtils.ScenarioFromYearAndCountry(this.currentCountry.Value, this.currentYear == 0 ? 1985 : 1991), this.GetCurrentDifficulty(), this.currentPolitic.Value, this.lastHeroActivated, this.currentCountry.Value, activatedCheats);
    Characters? currentPolitic = this.currentPolitic;
    Characters characters = Characters.CustomCharacter;
    if (currentPolitic.GetValueOrDefault() == characters & currentPolitic.HasValue)
    {
      CharacterCreationController.characterBeingCreated = Characters.CustomCharacter;
      SceneLoadManager.inst.LoadScene(5, 0.0f, true, false);
    }
    else
    {
      GameStartUtils.MakeFinalScenarioPreparations();
      SceneLoadManager.inst.LoadScene(6, shouldWaitCallBack: true);
    }
  }

  public void ChangeLastHero()
  {
    this.lastHeroActivated = !this.lastHeroActivated;
    this.lastHeroButtons[0].SetActive(!this.lastHeroActivated);
    this.lastHeroButtons[1].SetActive(this.lastHeroActivated);
    this.Repaint();
  }

  public void ChangeCheatActivated(int cheatInt)
  {
    Cheats cheats = (Cheats) cheatInt;
    if (this.activatedCheats.Contains(cheats))
      this.activatedCheats.Remove(cheats);
    else
      this.activatedCheats.Add(cheats);
    this.Repaint();
  }

  private void RepaintAchNotification()
  {
    Difficulty difficulty = (Difficulty) (1 + this.difficultySelection.GetSelected());
    bool flag1 = AchievmentUtils.achievementsDifficulties.Contains(difficulty);
    bool isCodeModLoaded = ModsManager.inst.IsCodeModLoaded;
    bool flag2 = ((isCodeModLoaded ? 0 : (this.lastHeroActivated ? 1 : 0)) & (flag1 ? 1 : 0)) != 0;
    this.achNotification.GetComponent<Selectable>().interactable = flag2;
    if (flag2)
    {
      this.achNotification.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(LanguageManager.inst["gamestart", "ach_enabled"], string.Empty);
    }
    else
    {
      StringBuilder stringBuilder = new StringBuilder();
      if (!this.lastHeroActivated)
        stringBuilder.AppendLine(LanguageManager.inst["gamestart", "last_hero_is_needed"]);
      if (!flag1)
        stringBuilder.AppendLine(LanguageManager.inst["gamestart", "wrong_diff"]);
      if (isCodeModLoaded)
        stringBuilder.AppendLine(LanguageManager.inst["gamestart", "mod_activated"]);
      this.achNotification.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(stringBuilder.ToString(), LanguageManager.inst["gamestart", "ach_disabled"]);
    }
  }

  public void Repaint()
  {
    GameObject politicianButton = this.addPoliticianButton;
    int num;
    if (this.currentPolitic.HasValue)
    {
      Characters? currentPolitic = this.currentPolitic;
      Characters characters = Characters.CustomCharacter;
      num = !(currentPolitic.GetValueOrDefault() == characters & currentPolitic.HasValue) ? 1 : 0;
    }
    else
      num = 0;
    politicianButton.SetActive(num != 0);
    if (this.currentPolitic.HasValue && this.currentCountry.HasValue && DLCManager.inst.IfCountryPossibleToPick(this.currentCountry.Value))
    {
      this.nextButton.SetActive(true);
      this.DLCButton.SetActive(false);
    }
    else if (this.currentCountry.HasValue && !DLCManager.inst.IfCountryPossibleToPick(this.currentCountry.Value))
    {
      this.nextButton.SetActive(false);
      this.DLCButton.SetActive(true);
    }
    else
    {
      this.nextButton.SetActive(false);
      this.DLCButton.SetActive(false);
    }
    foreach (FlagEntity flag in this.flags)
      flag.Repaint();
    for (int index = 0; index < this.politicSets.Length; ++index)
      this.politicSets[index].SetActive(this.currentCountry.HasValue && this.politicSetsScenarios[index] == GameStartUtils.ScenarioFromYearAndCountry(this.currentCountry.Value, this.currentYear == 0 ? 1985 : 1991));
    foreach (PoliticEntity politic in this.politics)
      politic.Repaint();
    if (this.currentPolitic.HasValue)
    {
      Characters? currentPolitic = this.currentPolitic;
      Characters characters = Characters.CustomCharacter;
      if (!(currentPolitic.GetValueOrDefault() == characters & currentPolitic.HasValue))
        this.descText.SetText(LanguageManager.inst["politics_long_desc", $"pol{(int) this.currentPolitic.Value}"]);
      else
        this.descText.SetText(LanguageManager.inst["politics_long_desc", "custom"]);
    }
    else if (this.currentCountry.HasValue)
      this.descText.SetText(LanguageManager.inst["scenario_desc", GameStartUtils.ScenarioFromYearAndCountry(this.currentCountry.Value, this.currentYear == 0 ? 1985 : 1991).ToString()]);
    else
      this.descText.SetText(string.Empty);
    this.RepaintAchNotification();
    this.cheatsPanel.SetActive(this.GetCurrentDifficulty() == Difficulty.FreeMode);
    this.doubleIncomeButtons[0].SetActive(!this.activatedCheats.Contains(Cheats.DoubleIncome));
    this.doubleIncomeButtons[1].SetActive(this.activatedCheats.Contains(Cheats.DoubleIncome));
    this.doublePoliticalPowerButtons[0].SetActive(!this.activatedCheats.Contains(Cheats.DoublePoliticalPower));
    this.doublePoliticalPowerButtons[1].SetActive(this.activatedCheats.Contains(Cheats.DoublePoliticalPower));
  }
}
