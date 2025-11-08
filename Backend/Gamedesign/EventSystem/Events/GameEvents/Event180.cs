using Backend.Gamedesign.DoctrinesSystem.Doctrines;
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

[Event(180)]
public class Event180 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1994, 6, 1),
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
    Country country = gameState.countries[Countries.Uzbekistan];
    return !gameState.activeModificators.ContainsKey(97) && PoliticUtils.CheckAllMinisters(gameState) && !this.IfThisEventWasEverDone(gameState) && country.activeInGame && gameState.regionsStorage[Regions.FerghanaValley] == Countries.Uzbekistan && country.puppetType > Country.PuppetType.EqualState && gameState.countries[Countries.USA].activeInGame && country.hasBase == Country.BasesType.None;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState1, 4, true);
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
    WarEndingInfo warEndingInfo;
    if (!gameState1.endedWars.TryGetValue(Wars.AfganWar, out warEndingInfo) || warEndingInfo.warResultStatus != WarInfo.WarResultStatus.SecondSideWin)
    {
      if (gameState1.countries[Countries.Iran].activeInGame)
      {
        Country.GovernmentType? governmentType1 = gameState1.countries[Countries.Iran].governmentType;
        Country.GovernmentType governmentType2 = Country.GovernmentType.LiberalConservative;
        if (!(governmentType1.GetValueOrDefault() == governmentType2 & governmentType1.HasValue))
        {
          Country.GovernmentType? governmentType3 = gameState1.countries[Countries.Iran].governmentType;
          Country.GovernmentType governmentType4 = Country.GovernmentType.ReactonaryAuthoritarian;
          if (governmentType3.GetValueOrDefault() == governmentType4 & governmentType3.HasValue)
            goto label_4;
        }
        else
          goto label_4;
      }
      this.result_number[2] = 2;
      goto label_6;
    }
label_4:
    this.result_number[2] = 1;
label_6:
    List<Countries> activeCountries = new List<Countries>()
    {
      Countries.Tajikistan,
      Countries.Kazakhstan,
      Countries.Kyrgizia,
      Countries.Turkmenia
    }.Where<Countries>((Func<Countries, bool>) (cou => gameState1.countries[cou].activeInGame)).ToList<Countries>();
    string allCountries = string.Join(", ", activeCountries.Select<Countries, string>((Func<Countries, string>) (c => CountryUtils.GetCountryName(gameState1, c, true))));
    Country country = gameState1.countries[Countries.Uzbekistan];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
      Characters? politicPosition;
      switch (index)
      {
        case 0:
          conditionsFormatter1.AddReserveCondition(gameState1, 30, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddKGBPowerCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter3 = conditionsFormatter2;
          GameState gameState5 = gameState1;
          politicPosition = gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB];
          int character1 = (int) politicPosition.Value;
          conditionsFormatter3.AddCharacterLoyalCondition(gameState5, (Characters) character1, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter4 = conditionsFormatter2;
          GameState gameState6 = gameState1;
          politicPosition = gameState1.politicPositions[PoliticPosition.GRU];
          int character2 = (int) politicPosition.Value;
          conditionsFormatter4.AddCharacterLoyalCondition(gameState6, (Characters) character2, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.AddKGBLoyalCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.AddPoliticalPowerCondition(gameState1, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddReserveAction(-30).AddPoliticalPower(-50f);
          unitOfWorkArray1[index].AddSpecialServices(-15f);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 30f, Countries.Uzbekistan, change_name: true).AddDiplomacyVector(gameState1, Countries.Uzbekistan, 15f, change_name: true);
          unitOfWorkArray1[index].AddCountryBase(gameState1, Countries.Uzbekistan, Countries.USSR, true);
          if (!country.trade)
            unitOfWorkArray1[index].AddCountryTrade(gameState1, Countries.Uzbekistan, true);
          if (country.leaderType != Country.LeaderType.Loyal)
            unitOfWorkArray1[index].AddChangeLeaderType(gameState1, Countries.Uzbekistan, country.leaderType - 1);
          unitOfWorkArray1[index].AddAmericanArmyLevel(gameState1, -5f);
          unitOfWorkArray1[index].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText($"{LanguageManager.inst["events", "events176Adds0"]} ({allCountries}): -5", "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
          {
            int num = -5;
            foreach (Countries key in activeCountries)
            {
              gameState2.countries[key].RelationshipWithPlayer += (float) num;
              gameState2.countries[key].ForeignPolicyVector += (float) num;
            }
          }));
          break;
        case 1:
          if (gameState1.countries[Countries.Kyrgizia].puppetType < Country.PuppetType.PuppetOtherState)
            conditionsFormatter1.AddCountryIsInOurCountryCondition(gameState1, Countries.Kyrgizia, true);
          else
            conditionsFormatter1.AddCountryIsInOurCountryCondition(gameState1, Countries.Tajikistan, true);
          conditionsFormatter1.GetDoctrineType(gameState1, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false);
          conditionsFormatter1.GetDoctrineType(gameState1, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, false);
          Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter5 = conditionsFormatter2.AddGeneralsLoyalCondition(gameState1, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          GameState gameState7 = gameState1;
          politicPosition = gameState1.politicPositions[PoliticPosition.MinisterOfDefense];
          int character3 = (int) politicPosition.Value;
          conditionsFormatter5.AddCharacterLoyalCondition(gameState7, (Characters) character3, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddCombatabilityCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddCombatability(-25f);
          unitOfWorkArray1[index].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText($"{LanguageManager.inst["events", "events176Adds0"]} ({allCountries}): +10", "#006400")), (Action<GameState, GameRules, GameScenario>) ((gameState3, gameRules, gameScenario) =>
          {
            int num = 10;
            foreach (Countries key in activeCountries)
            {
              gameState3.countries[key].RelationshipWithPlayer += (float) num;
              gameState3.countries[key].ForeignPolicyVector += (float) num;
            }
          }));
          if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState1, -15f, Country.MilitaryAllianceType.NATO);
          unitOfWorkArray1[index].AddCountryInCountry(gameState1, Countries.Uzbekistan, Countries.USSR, true);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(5f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.ConspiracyTheorist,
            Traits.Voluntarist,
            Traits.Uncompromising
          }, true);
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState1, 5f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.Conservative,
            Factions.NationalLiberal
          }, true);
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState1, -5f, new List<Factions>()
          {
            Factions.Reformist,
            Factions.LiberalDemocracy
          }, true);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
          {
            Traits.Atlantophile,
            Traits.Compromise,
            Traits.Peaceful,
            Traits.Dissident,
            Traits.Intelligent
          }, true);
          break;
        case 2:
          unitOfWorkArray1[index].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText($"{LanguageManager.inst["events", "events176Adds0"]} ({allCountries}): -25", "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState4, gameRules, gameScenario) =>
          {
            int num = -25;
            foreach (Countries key in activeCountries)
            {
              gameState4.countries[key].RelationshipWithPlayer += (float) num;
              gameState4.countries[key].ForeignPolicyVector += (float) num;
            }
          }));
          if (country.trade)
            unitOfWorkArray1[index].AddCountryTrade(gameState1, Countries.Uzbekistan, false);
          if (country.leaderType != Country.LeaderType.Separatist)
            unitOfWorkArray1[index].AddChangeLeaderType(gameState1, Countries.Uzbekistan, Country.LeaderType.Separatist);
          if ((double) country.ForeignPolicyVector > 50.0)
            unitOfWorkArray1[index].AddCountryRelations(gameState1, (float) (100.0 - (50.0 - (double) country.ForeignPolicyVector)), Countries.Uzbekistan, change_name: true);
          unitOfWorkArray1[index].AddCountryIdeology(gameState1, Countries.Uzbekistan, Country.GovernmentType.ReactonaryAuthoritarian, true);
          unitOfWorkArray1[index].AddAmericanArmyLevel(gameState1, 3f);
          unitOfWorkArray1[index].AddUnityLevel(-10f);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Uzbekistan, -30f, change_name: true);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(-15f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.ConspiracyTheorist,
            Traits.Voluntarist,
            Traits.Uncompromising
          }, true);
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState1, -15f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.Conservative,
            Factions.NationalLiberal
          }, true);
          unitOfWorkArray1[index].AddRadicalsPower(15f);
          unitOfWorkArray2[index].AddCountryRelations(gameState1, -5f, Countries.Uzbekistan, change_name: true).AddDiplomacyVector(gameState1, Countries.Uzbekistan, -5f, change_name: true);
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
