using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Gamedesign.WarButtonsSystem;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(169)]
public class Event169 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 111,
    startDate = new DateTime(1988, 1, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private string countryName = string.Empty;
  private string parliamentName = string.Empty;
  private string leaderName = string.Empty;
  private string postName = string.Empty;
  private int[] result_number;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (!gameState.countries[Countries.USA].activeInGame || !PoliticUtils.CheckAllMinisters(gameState) || this.IfThisEventWasEverDone(gameState) || !gameState.currentWars.ContainsKey(Wars.AfganWar))
      return false;
    EventCompletionState eventCompletionState1;
    if (gameState.eventsDone.TryGetValue(137, out eventCompletionState1) && (eventCompletionState1.choice == 6 || eventCompletionState1.choice == 7))
      return true;
    EventCompletionState eventCompletionState2;
    return gameState.eventsDone.TryGetValue(157, out eventCompletionState2) && eventCompletionState2.choice == 4;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState1);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState1, gameState1.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState1, PoliticPosition.President, true);
    eventDrawInfo.optionsCount = 2;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName);
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    for (int index1 = 0; index1 < eventDrawInfo.optionsCount; ++index1)
    {
      unitOfWorkArray1[index1] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index1] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[index1] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index1}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName);
      switch (index1)
      {
        case 0:
          int[] resultNumber = this.result_number;
          int index2 = index1;
          int num;
          if (!gameState1.currentWars.ContainsKey(Wars.KashmirWar))
          {
            Countries? puppetOf = gameState1.countries[Countries.Pakistan].puppetOf;
            Countries countries = Countries.USSR;
            if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) && WarsUtils.GetTotalWarControl(gameState1, Wars.AfganWar) >= 10)
            {
              num = 2;
              goto label_6;
            }
          }
          num = 1;
label_6:
          resultNumber[index2] = num;
          unitOfWorkArray1[index1].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", $"events{this.Id}Adds0"] ?? "", "#006400")), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.currentWars[Wars.AfganWar].secondSideSupporters.Remove(Countries.USA)));
          unitOfWorkArray1[index1].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", $"events{this.Id}Adds1"] ?? "", "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState3, gameRules, gameScenario) => gameState3.currentWars[Wars.AfganWar].activateButtons.Remove(WarButtonsTypes.IntroduceTroops)));
          unitOfWorkArray1[index1].AddAmericanArmyLevel(gameState1, -15f);
          unitOfWorkArray1[index1].AddDiplomacyVector(gameState1, Countries.Pakistan, 10f).AddWarMoraleToOurSide(gameState1, 15, Wars.AfganWar).AddWarMoraleToEnemySide(gameState1, -15, Wars.AfganWar);
          unitOfWorkArray1[index1].AddMilitaryStaffLoyalty(5f).AddSpecialServicesLoyalty(5f);
          if (gameState1.countries[Countries.Afghanistan].hasBase == Country.BasesType.Soviet)
            unitOfWorkArray1[index1].AddCountryBase(gameState1, Countries.Afghanistan, Countries.USSR, change_name: true);
          unitOfWorkArray2[index1].AddWarMoraleToEnemySide(gameState1, 10, Wars.AfganWar).AddWarMoraleToOurSide(gameState1, -15, Wars.AfganWar).AddWarControlToAllRegions(gameState1, -7, Wars.AfganWar, 1).AddMilitaryStaffLoyalty(-15f).AddTraitPoliticPowerByList(-10f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.Uncompromising,
            Traits.Voluntarist
          });
          unitOfWorkArray2[index1].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", $"events{this.Id}Adds1"] ?? "", "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState4, gameRules, gameScenario) => gameState4.currentWars[Wars.AfganWar].activateButtons.Remove(WarButtonsTypes.IntroduceTroops)));
          if (gameState1.countries[Countries.Afghanistan].hasBase == Country.BasesType.Soviet)
          {
            unitOfWorkArray2[index1].AddCountryBase(gameState1, Countries.Afghanistan, Countries.USSR, change_name: true);
            break;
          }
          break;
        case 1:
          unitOfWorkArray1[index1].AddUnityLevel(-5f).AddRadicalsPower(5f).AddLiberalizationLevel(5f);
          unitOfWorkArray1[index1].AddCountryRelations(gameState1, -25f, Countries.USA, change_name: true);
          unitOfWorkArray1[index1].AddCountryRelations(gameState1, -25f, Countries.Pakistan);
          unitOfWorkArray1[index1].AddCountryRelations(gameState1, -25f, Countries.Afghanistan);
          unitOfWorkArray1[index1].AddDiplomacyVector(gameState1, Countries.Afghanistan, 15f).AddWarMoraleToOurSide(gameState1, -5, Wars.AfganWar);
          unitOfWorkArray1[index1].AddTraitPoliticPowerByList(10f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.Uncompromising,
            Traits.Voluntarist
          }).AddTraitPoliticLoyalityByList(-15f, new List<Traits>()
          {
            Traits.Compromise,
            Traits.Atlantophile,
            Traits.Dissident,
            Traits.Idealist
          });
          break;
      }
      eventDrawInfo.optionsConditions[index1] = this.GenerateConditions(firstCondition, secondCondition);
      eventDrawInfo.optionsEnabled[index1] = this.CheckConditions(firstCondition, secondCondition);
      eventDrawInfo.optionsNamesAlt[index1] = this.GenerateOptionsNamesAlt(unitOfWorkArray1[index1], unitOfWorkArray2[index1]);
      unitOfWorkArray1[index1] = this.ConvertDesctiptinonResult(gameState1, this.result_number[index1], unitOfWorkArray1[index1], unitOfWorkArray2[index1]);
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName);
  }

  private UnitOfWork ConvertDesctiptinonResult(
    GameState gameState,
    int number,
    UnitOfWork desc,
    UnitOfWork desc2)
  {
    if (number > 0)
      desc = number == 1 ? desc : desc2;
    return desc;
  }

  private string GenerateConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    string conditions = (string) null;
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2 + secondCondition.Finalize().Item2;
    else if (firstCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2;
    else if (secondCondition.HasConditions)
      conditions = secondCondition.Finalize().Item2;
    return conditions;
  }

  private bool CheckConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      return firstCondition.Finalize().Item1 && secondCondition.Finalize().Item1;
    if (firstCondition.HasConditions)
      return firstCondition.Finalize().Item1;
    return !secondCondition.HasConditions || secondCondition.Finalize().Item1;
  }

  private string GenerateOptionsNamesAlt(UnitOfWork desc, UnitOfWork desc2)
  {
    string optionsNamesAlt = string.Empty;
    if (desc.HasFormattedTexts && desc2.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n<color=blue>{LanguageManager.inst["events", "events77Adds0"]}</color>\n{desc.FinalizeInColor()}\n<color=blue>{LanguageManager.inst["events", "events77Adds1"]}</color>\n{desc2.FinalizeInColor()}\n";
    else if (desc.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n{desc.FinalizeInColor()}";
    else if (desc2.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n{desc2.FinalizeInColor()}";
    return optionsNamesAlt;
  }
}
