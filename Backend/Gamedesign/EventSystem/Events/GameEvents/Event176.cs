using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(176 /*0xB0*/)]
public class Event176 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1993, 1, 5),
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
    Country country = gameState.countries[Countries.Tajikistan];
    WarEndingInfo warEndingInfo;
    return !gameState.activeModificators.ContainsKey(97) && PoliticUtils.CheckAllMinisters(gameState) && !this.IfThisEventWasEverDone(gameState) && country.activeInGame && country.puppetType > Country.PuppetType.EqualState && country.hasBase == Country.BasesType.None && !country.puppetOf.HasValue && gameState.endedWars.TryGetValue(Wars.AfganWar, out warEndingInfo) && warEndingInfo.warResultStatus == WarInfo.WarResultStatus.SecondSideWin;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState1);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState1, gameState1.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState1, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState1, gameState1.playerCountry, gameState1.countries[gameState1.playerCountry].rulingPartyName).Item1;
    this.postCall = MinisterUtils.GetLeaderCallName(gameState1, true);
    eventDrawInfo.optionsCount = 3;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    Country country = gameState1.countries[Countries.Tajikistan];
    this.result_number[1] = (double) gameState1.Combatability <= 50.0 || (double) gameState1.SpecialServices <= 50.0 ? 2 : 1;
    List<Countries> activeCountries = new List<Countries>()
    {
      Countries.Uzbekistan,
      Countries.Kazakhstan,
      Countries.Kyrgizia,
      Countries.Turkmenia
    }.Where<Countries>((Func<Countries, bool>) (cou => gameState1.countries[cou].activeInGame)).ToList<Countries>();
    string allCountries = string.Join(", ", activeCountries.Select<Countries, string>((Func<Countries, string>) (c => CountryUtils.GetCountryName(gameState1, c, true))));
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
      switch (index)
      {
        case 0:
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -35f, Countries.Tajikistan);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Tajikistan, -35f);
          unitOfWorkArray1[index].AddCountryIdeology(gameState1, Countries.Tajikistan, Country.GovernmentType.RightPopulism, true);
          if (country.leaderType != Country.LeaderType.Separatist)
            unitOfWorkArray1[index].AddChangeLeaderType(gameState1, Countries.Tajikistan, Country.LeaderType.Separatist);
          unitOfWorkArray1[index].AddRadicalsPower(15f);
          unitOfWorkArray1[index].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText($"{LanguageManager.inst["events", $"events{this.Id}Adds0"]} ({allCountries}): -20", "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
          {
            int num = -20;
            foreach (Countries key in activeCountries)
            {
              gameState2.countries[key].RelationshipWithPlayer += (float) num;
              gameState2.countries[key].ForeignPolicyVector += (float) num;
            }
          }));
          break;
        case 1:
          unitOfWorkArray1[index].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText($"{LanguageManager.inst["events", $"events{this.Id}Adds0"]} ({allCountries}): +5", "#006400")), (Action<GameState, GameRules, GameScenario>) ((gameState3, gameRules, gameScenario) =>
          {
            int num = 5;
            foreach (Countries key in activeCountries)
            {
              gameState3.countries[key].RelationshipWithPlayer += (float) num;
              gameState3.countries[key].ForeignPolicyVector += (float) num;
            }
          }));
          conditionsFormatter1.AddReserveCondition(gameState1, 35, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCombatabilityCondition(gameState1, 40f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 5f, Countries.Tajikistan);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Tajikistan, 5f);
          unitOfWorkArray1[index].AddReserveAction(-35);
          if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState1, 5f, Country.MilitaryAllianceType.NATO);
          unitOfWorkArray2[index].AddCountryRelations(gameState1, -35f, Countries.Tajikistan);
          unitOfWorkArray2[index].AddDiplomacyVector(gameState1, Countries.Tajikistan, -35f);
          unitOfWorkArray2[index].AddCountryIdeology(gameState1, Countries.Tajikistan, Country.GovernmentType.RightPopulism, true);
          if (country.leaderType != Country.LeaderType.Separatist)
            unitOfWorkArray2[index].AddChangeLeaderType(gameState1, Countries.Tajikistan, Country.LeaderType.Separatist);
          unitOfWorkArray2[index].AddRadicalsPower(15f);
          unitOfWorkArray2[index].AddReserveAction(-35);
          unitOfWorkArray2[index].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText($"{LanguageManager.inst["events", $"events{this.Id}Adds0"]} ({allCountries}): -35", "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState4, gameRules, gameScenario) =>
          {
            foreach (Countries key in activeCountries)
            {
              gameState4.countries[key].RelationshipWithPlayer -= 35f;
              gameState4.countries[key].ForeignPolicyVector -= 35f;
            }
          }));
          break;
        case 2:
          unitOfWorkArray1[index].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText($"{LanguageManager.inst["events", $"events{this.Id}Adds0"]} ({allCountries}): +15", "#006400")), (Action<GameState, GameRules, GameScenario>) ((gameState5, gameRules, gameScenario) =>
          {
            int num = 15;
            foreach (Countries key in activeCountries)
            {
              gameState5.countries[key].RelationshipWithPlayer += (float) num;
              gameState5.countries[key].ForeignPolicyVector += (float) num;
            }
          }));
          conditionsFormatter2.AddKGBLoyalCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.GRU].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddKGBPowerCondition(gameState1, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddReserveAction(-35);
          unitOfWorkArray1[index].AddSpecialServices(-25f);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 25f, Countries.Tajikistan);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Tajikistan, 25f);
          if (country.leaderType != Country.LeaderType.Loyal)
            unitOfWorkArray1[index].AddChangeLeaderType(gameState1, Countries.Tajikistan, Country.LeaderType.Loyal);
          unitOfWorkArray1[index].AddCountryBase(gameState1, Countries.Tajikistan, Countries.USSR, true);
          if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
          {
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState1, -5f, Country.MilitaryAllianceType.NATO);
            break;
          }
          break;
      }
      eventDrawInfo.optionsConditions[index] = this.GenerateConditions(conditionsFormatter1, conditionsFormatter2);
      eventDrawInfo.optionsEnabled[index] = this.CheckConditions(conditionsFormatter1, conditionsFormatter2);
      eventDrawInfo.optionsNamesAlt[index] = this.GenerateOptionsNamesAlt(unitOfWorkArray1[index], unitOfWorkArray2[index]);
      unitOfWorkArray1[index] = this.ConvertDesctiptinonResult(gameState1, this.result_number[index], unitOfWorkArray1[index], unitOfWorkArray2[index]);
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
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
