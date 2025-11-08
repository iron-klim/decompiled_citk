using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Gamedesign.WarButtonsSystem;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(195)]
public class Event195 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1986, 2, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private string countryName = string.Empty;
  private string parliamentName = string.Empty;
  private string leaderName = string.Empty;
  private string postName = string.Empty;
  private string rulingPartyName = string.Empty;
  private string postCall = string.Empty;
  private int[] result_number = Array.Empty<int>();

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return PoliticUtils.CheckAllMinisters(gameState) && !this.IfThisEventWasEverDone(gameState) && gameState.currentWars.ContainsKey(Wars.IranIraqWar);
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState1, 4, true);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState1, gameState1.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState1, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState1, gameState1.playerCountry, gameState1.countries[gameState1.playerCountry].rulingPartyName).Item1;
    this.postCall = MinisterUtils.GetLeaderCallName(gameState1, true);
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    if (this.IfThisEventWasEverDone(gameState1))
      eventDrawInfo.eventDesc = LanguageManager.inst["events", "events5Adds0"] + "\n";
    eventDrawInfo.eventDesc += string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      WarInfo currentWar = gameState1.currentWars[Wars.IranIraqWar];
      int[] numArray = new int[0];
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
      switch (index)
      {
        case 0:
          conditionsFormatter.AddCountryUnderSanctionsCondition(gameState1, Countries.Iraq).AddCombatabilityCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState1, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddWarSide(gameState1, Countries.USSR, Wars.IranIraqWar, 1, true, true);
          int[] sectors1 = new int[4]{ 0, 2, 3, 5 };
          unitOfWorkArray1[index].AddWarControlToAllRegions(gameState1, 5, Wars.IranIraqWar, 1, sectors1);
          unitOfWorkArray1[index].AddWarMorale(gameState1, 25, Wars.IranIraqWar, 1);
          unitOfWorkArray1[index].AddReserveAction(-25).AddArmyIndustryEffectiveness(-5f).AddCombatability(-15f);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 10f, Countries.Iraq);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -100f, Countries.Iran);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Iraq, 5f);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Iran, -5f);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 10f, Countries.USA, change_name: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 5f, Countries.SaudiArabia);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 5f, Countries.UAE);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 5f, Countries.Qatar);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 5f, Countries.Britain);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 5f, Countries.FRG);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 5f, Countries.Italy);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 5f, Countries.France);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 5f, Countries.Egypt);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 5f, Countries.Jordan);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -40f, Countries.Israel);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -40f, Countries.Pakistan);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -40f, Countries.Syria);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -40f, Countries.Libia);
          break;
        case 1:
          conditionsFormatter.AddCountryUnderSanctionsCondition(gameState1, Countries.Iran).CheckDoctrine(gameState1, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.Central, 0, false).CheckDoctrine(gameState1, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 0, true).AddCombatabilityCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddWarSide(gameState1, Countries.USSR, Wars.IranIraqWar, 2, true, true);
          int[] sectors2 = new int[7]
          {
            0,
            2,
            3,
            5,
            6,
            9,
            10
          };
          unitOfWorkArray1[index].AddWarControlToAllRegions(gameState1, 50, Wars.IranIraqWar, 2, sectors2);
          unitOfWorkArray1[index].AddWarMorale(gameState1, 100, Wars.IranIraqWar, 2);
          unitOfWorkArray1[index].AddWarMorale(gameState1, -100, Wars.IranIraqWar, 1);
          unitOfWorkArray1[index].AddReserveAction(-50).AddArmyIndustryEffectiveness(-5f).AddCombatability(-5f);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -100f, Countries.Iraq);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 10f, Countries.Iran);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Iraq, -100f);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Iran, 5f);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -100f, Countries.USA, change_name: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -15f, Countries.Britain);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -15f, Countries.FRG);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -15f, Countries.Italy);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -15f, Countries.France);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -15f, Countries.Egypt);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -15f, Countries.Jordan);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 15f, Countries.Israel);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 15f, Countries.Pakistan);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 15f, Countries.Syria);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 15f, Countries.Libia);
          if (gameState1.countries[Countries.Iraq].economyAlliance != Country.EconomyAllianceType.None)
            unitOfWorkArray1[index].AddCountryEconomyAlliance(false, gameState1, Countries.Iraq, gameState1.countries[Countries.Iraq].economyAlliance);
          if (gameState1.countries[Countries.Iran].economyAlliance == Country.EconomyAllianceType.None)
          {
            unitOfWorkArray1[index].AddCountryEconomyAlliance(true, gameState1, Countries.Iran, Country.EconomyAllianceType.AssociativeCOMECON);
            break;
          }
          break;
        case 2:
          unitOfWorkArray1[index].AddMilitaryStaffLoyalty(5f);
          unitOfWorkArray1[index].AddSpecialServicesLoyalty(5f).AddReserveAction(-5).AddArmyIndustryEffectiveness(-5f);
          unitOfWorkArray1[index].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", "events195Adds1"], "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
          {
            DateTime date = gameState2.date;
            Wars key1 = Wars.IranIraqWar;
            foreach (WarButtonsTypes key2 in Enum.GetValues(typeof (WarButtonsTypes)))
            {
              switch (key2)
              {
                case WarButtonsTypes.SecretSupport:
                case WarButtonsTypes.HumanitarianAid:
                  continue;
                default:
                  gameState2.currentWars[key1].dateEndButtons[key2] = !gameState2.currentWars[key1].dateEndButtons.ContainsKey(key2) ? date.AddYears(10) : gameState2.currentWars[key1].dateEndButtons[key2].AddYears(10);
                  continue;
              }
            }
          }));
          unitOfWorkArray1[index].AddCombatability(-5f);
          int[] sectors3 = new int[7]
          {
            0,
            2,
            3,
            5,
            6,
            9,
            10
          };
          unitOfWorkArray1[index].AddWarControlToAllRegions(gameState1, -10, Wars.IranIraqWar, 1, sectors3);
          unitOfWorkArray1[index].AddWarMorale(gameState1, 5, Wars.IranIraqWar, 1);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -15f, Countries.Israel);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -15f, Countries.Pakistan);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -15f, Countries.Syria);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -15f, Countries.Libia);
          break;
        case 3:
          unitOfWorkArray1[index].AddText(LanguageManager.inst["events", $"events{this.Id}Adds0"], "#006400");
          if (!this.IfThisEventWasEverDone(gameState1))
          {
            unitOfWorkArray1[index].AddWarControlToAllRegions(gameState1, -25, Wars.IranIraqWar, 1);
            break;
          }
          break;
      }
      eventDrawInfo.optionsConditions[index] = this.GenerateConditions(conditionsFormatter, secondCondition);
      eventDrawInfo.optionsEnabled[index] = this.CheckConditions(conditionsFormatter, secondCondition);
      eventDrawInfo.optionsNamesAlt[index] = this.GenerateOptionsNamesAlt(unitOfWorkArray1[index], unitOfWorkArray2[index]);
      unitOfWorkArray1[index] = this.ConvertDesctiptinonResult(gameState1, this.result_number[index], unitOfWorkArray1[index], unitOfWorkArray2[index]);
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    if (!this.IfThisEventWasEverDone(gameState))
      this.MarkEventAsDone(gameState, choice);
    else
      gameState.eventsDone[this.Id].choice = choice;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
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
