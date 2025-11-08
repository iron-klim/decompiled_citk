using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(174)]
public class Event174 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1995, 6, 6),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private string countryName = string.Empty;
  private string parliamentName = string.Empty;
  private string leaderName = string.Empty;
  private string postName = string.Empty;
  private string rulingPartyName = string.Empty;
  private int[] result_number;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    Country country = gameState.countries[Countries.Kyrgizia];
    return !gameState.activeModificators.ContainsKey(97) && PoliticUtils.CheckAllMinisters(gameState) && !this.IfThisEventWasEverDone(gameState) && country.activeInGame && country.puppetType >= Country.PuppetType.PuppetOtherState && (double) country.ForeignPolicyVector < 25.0 && !country.puppetOf.HasValue && gameState.characters[Characters.Akaev].status != CharacterInfo.PoliticStatus.Dead && gameState.countries[Countries.USA].activeInGame && gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO && country.militaryAlliance == Country.MilitaryAllianceType.None && country.hasBase == Country.BasesType.None;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState1);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState1, gameState1.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState1, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState1, gameState1.playerCountry, gameState1.countries[gameState1.playerCountry].rulingPartyName).Item1;
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName);
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    Country country = gameState1.countries[Countries.Kyrgizia];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName);
      Characters? politicPosition;
      switch (index)
      {
        case 0:
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Kyrgizia, -25f);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
          {
            Traits.StrongArm,
            Traits.Atlantophobe,
            Traits.Chauvinist,
            Traits.Uncompromising,
            Traits.Voluntarist
          });
          unitOfWorkArray1[index].AddChangePuppetType(gameState1, Countries.Kyrgizia, Countries.USA, Country.PuppetType.UnderInfluence, change_name2: true);
          unitOfWorkArray1[index].AddCountryMilitaryAlliance(true, gameState1, Countries.Kyrgizia, Country.MilitaryAllianceType.PartnershipNATO);
          unitOfWorkArray1[index].AddAmericanArmyLevel(gameState1, 5f);
          unitOfWorkArray1[index].AddAmericanEconomyLevel(gameState1, 5f);
          break;
        case 1:
          Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter3 = conditionsFormatter2.AddKGBLoyalCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          GameState gameState3 = gameState1;
          politicPosition = gameState1.politicPositions[PoliticPosition.GRU];
          int character1 = (int) politicPosition.Value;
          Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter4 = conditionsFormatter3.AddCharacterLoyalCondition(gameState3, (Characters) character1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          GameState gameState4 = gameState1;
          politicPosition = gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB];
          int character2 = (int) politicPosition.Value;
          conditionsFormatter4.AddCharacterLoyalCondition(gameState4, (Characters) character2, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddKGBPowerCondition(gameState1, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState1, 35, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddSpecialServices(-25f);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 25f, Countries.Kyrgizia);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Kyrgizia, 25f);
          unitOfWorkArray1[index].AddReserveAction(-35);
          if (!country.trade)
            unitOfWorkArray1[index].AddCountryTrade(gameState1, Countries.Kyrgizia, true);
          if (country.leaderType != Country.LeaderType.Loyal)
            unitOfWorkArray1[index].AddChangeLeaderType(gameState1, Countries.Kyrgizia, country.leaderType - 1);
          unitOfWorkArray1[index].AddCountryBase(gameState1, Countries.Kyrgizia, Countries.USSR, true);
          if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
          {
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState1, -10f, Country.MilitaryAllianceType.NATO);
            break;
          }
          break;
        case 2:
          Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter5 = conditionsFormatter2.AddKGBLoyalCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          GameState gameState5 = gameState1;
          politicPosition = gameState1.politicPositions[PoliticPosition.GRU];
          int character3 = (int) politicPosition.Value;
          Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter6 = conditionsFormatter5.AddCharacterLoyalCondition(gameState5, (Characters) character3, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          GameState gameState6 = gameState1;
          politicPosition = gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB];
          int character4 = (int) politicPosition.Value;
          conditionsFormatter6.AddCharacterLoyalCondition(gameState6, (Characters) character4, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddKGBPowerCondition(gameState1, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState1, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddSpecialServices(-25f);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 25f, Countries.Kyrgizia);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Kyrgizia, 25f);
          unitOfWorkArray1[index].AddReserveAction(-25);
          unitOfWorkArray1[index].AddCountryMilitaryAlliance(true, gameState1, Countries.Kyrgizia, Country.MilitaryAllianceType.OfficialNeutrality);
          if (!country.trade)
            unitOfWorkArray1[index].AddCountryTrade(gameState1, Countries.Kyrgizia, true);
          if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState1, -5f, Country.MilitaryAllianceType.NATO);
          unitOfWorkArray1[index].AddCountryIdeology(gameState1, Countries.Kyrgizia, Country.GovernmentType.Centrism);
          break;
        case 3:
          conditionsFormatter1.GetDoctrineType(gameState1, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomLeft, 0, false);
          conditionsFormatter1.GetDoctrineType(gameState1, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1, false);
          Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter7 = conditionsFormatter2.AddGeneralsLoyalCondition(gameState1, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          GameState gameState7 = gameState1;
          politicPosition = gameState1.politicPositions[PoliticPosition.MinisterOfDefense];
          int character5 = (int) politicPosition.Value;
          conditionsFormatter7.AddCharacterLoyalCondition(gameState7, (Characters) character5, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddCombatabilityCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          if (gameState1.countries[Countries.Uzbekistan].puppetType < Country.PuppetType.PuppetOtherState)
            conditionsFormatter1.AddCountryIsInOurCountryCondition(gameState1, Countries.Uzbekistan, true);
          else if (gameState1.countries[Countries.Kazakhstan].puppetType < Country.PuppetType.PuppetOtherState)
            conditionsFormatter1.AddCountryIsInOurCountryCondition(gameState1, Countries.Kazakhstan, true);
          else if (gameState1.countries[Countries.Tajikistan].puppetType < Country.PuppetType.PuppetOtherState)
            conditionsFormatter1.AddCountryIsInOurCountryCondition(gameState1, Countries.Tajikistan, true);
          unitOfWorkArray1[index].AddCountryInCountry(gameState1, Countries.Kyrgizia, Countries.USSR, true);
          unitOfWorkArray1[index].AddCombatability(-15f);
          if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState1, -20f, Country.MilitaryAllianceType.NATO);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
          {
            Traits.Atlantophile,
            Traits.Compromise,
            Traits.Peaceful,
            Traits.Dissident
          }).AddTraitPoliticLoyalityByList(5f, new List<Traits>()
          {
            Traits.StrongArm,
            Traits.Chauvinist,
            Traits.Uncompromising,
            Traits.Voluntarist
          });
          unitOfWorkArray1[index].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => this.ClearDiplomacyButtonsForCountry(gameState2, Countries.Kyrgizia)));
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
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName);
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

  private void ClearDiplomacyButtonsForCountry(GameState gameState, Countries country)
  {
    List<int> intList = new List<int>();
    foreach (int key in gameState.activeDiplomacyButtons.Keys)
    {
      if (gameState.activeDiplomacyButtons[key].ContainsKey(country))
        intList.Add(key);
    }
    foreach (int key in intList)
    {
      gameState.activeDiplomacyButtons[key].Remove(country);
      if (gameState.activeDiplomacyButtons[key].Count == 0)
        gameState.activeDiplomacyButtons.Remove(key);
    }
  }
}
