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

[Event(168)]
public class Event168 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1989, 11, 7),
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
    Country country = gameState.countries[Countries.Moldavia];
    if (!gameState.activeModificators.ContainsKey(97) && PoliticUtils.CheckAllMinisters(gameState) && !this.IfThisEventWasEverDone(gameState) && gameState.regionsStorage[Countries.Moldavia].Count<Regions>() > 2 && country.activeInGame && country.puppetType < Country.PuppetType.PuppetOtherState && country.leaderType < Country.LeaderType.Separatist)
    {
      if ((double) ((IEnumerable<float>) new float[5]
      {
        100f - country.ForeignPolicyVector,
        100f - country.RelationshipWithPlayer,
        gameState.RadicalsPower,
        gameState.LiberalizationLevel,
        100f - gameState.SpecialServices
      }).Average() > 50.0 && gameState.countries[Countries.Romania].activeInGame)
        return country.rulingPartyName != Country.PartyName.CentristParty;
    }
    return false;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true);
    eventDrawInfo.optionsCount = 4;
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
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName);
      switch (index)
      {
        case 0:
          Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter3 = conditionsFormatter2.AddGeneralsLoyalCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          GameState gameState1 = gameState;
          Characters? politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfDefense];
          int character1 = (int) politicPosition.Value;
          Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter4 = conditionsFormatter3.AddCharacterLoyalCondition(gameState1, (Characters) character1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          GameState gameState2 = gameState;
          politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs];
          int character2 = (int) politicPosition.Value;
          conditionsFormatter4.AddCharacterLoyalCondition(gameState2, (Characters) character2, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBLoyalCondition(gameState, 65f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.ArmyDoctrine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
          conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
          unitOfWorkArray1[index].AddRadicalsPower(-10f).AddUnityLevel(10f).AddLiberalizationLevel(-10f).AddPoliticalPower(-15f);
          if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState, -5f, Country.MilitaryAllianceType.NATO);
          unitOfWorkArray1[index].AddSubjectRels(gameState, Countries.USSR, 5f, cou2: Countries.Moldavia).AddSubjectDipVector(gameState, Countries.USSR, 5f, cou2: Countries.Moldavia);
          unitOfWorkArray1[index].AddCountryRelations(gameState, 10f, Countries.Moldavia, change_name: true).AddDiplomacyVector(gameState, Countries.Moldavia, 10f, change_name: true).AddSubjectPoliticLoyality(gameState, -10f, Countries.Moldavia);
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.Conservative
          });
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
          {
            Factions.Reformist,
            Factions.NeoTrotskyist,
            Factions.NationalLiberal
          });
          break;
        case 1:
          unitOfWorkArray1[index].AddSubjectRels(gameState, Countries.USSR, -5f, cou2: Countries.Moldavia).AddSubjectDipVector(gameState, Countries.USSR, -5f, cou2: Countries.Moldavia);
          unitOfWorkArray1[index].AddCountryRelations(gameState, -5f, Countries.Moldavia, change_name: true).AddDiplomacyVector(gameState, Countries.Moldavia, -5f, change_name: true).AddSubjectPoliticLoyality(gameState, -5f, Countries.Moldavia);
          unitOfWorkArray1[index].AddRadicalsPower(5f).AddUnityLevel(-5f).AddLiberalizationLevel(5f).AddPoliticalPower(-30f);
          break;
        case 2:
          conditionsFormatter1.HasFactionsDominateByList(gameState, new HashSet<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.Conservative
          }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
          unitOfWorkArray1[index].AddRadicalsPower(10f).AddUnityLevel(-10f).AddLiberalizationLevel(10f);
          unitOfWorkArray1[index].AddSubjectRels(gameState, Countries.USSR, -10f, cou2: Countries.Moldavia).AddSubjectDipVector(gameState, Countries.USSR, -10f, cou2: Countries.Moldavia);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Moldavia, -5f, change_name: true).AddSubjectPoliticLoyality(gameState, 5f, Countries.Moldavia);
          if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState, -5f, Country.MilitaryAllianceType.NATO);
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.Conservative
          });
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
          {
            Factions.Reformist,
            Factions.NeoTrotskyist,
            Factions.NationalLiberal
          });
          break;
        case 3:
          unitOfWorkArray1[index].AddRadicalsPower(20f).AddUnityLevel(-15f).AddLiberalizationLevel(15f);
          unitOfWorkArray1[index].AddCountryRelations(gameState, -25f, Countries.Moldavia, change_name: true).AddDiplomacyVector(gameState, Countries.Moldavia, -25f, change_name: true).AddSubjectPoliticLoyality(gameState, -15f, Countries.Moldavia);
          unitOfWorkArray1[index].AddSubjectRels(gameState, Countries.USSR, -10f, cou2: Countries.Moldavia).AddSubjectDipVector(gameState, Countries.USSR, -10f, cou2: Countries.Moldavia);
          break;
      }
      eventDrawInfo.optionsConditions[index] = this.GenerateConditions(conditionsFormatter1, conditionsFormatter2);
      eventDrawInfo.optionsEnabled[index] = this.CheckConditions(conditionsFormatter1, conditionsFormatter2);
      eventDrawInfo.optionsNamesAlt[index] = this.GenerateOptionsNamesAlt(unitOfWorkArray1[index], unitOfWorkArray2[index]);
      unitOfWorkArray1[index] = this.ConvertDesctiptinonResult(gameState, this.result_number[index], unitOfWorkArray1[index], unitOfWorkArray2[index]);
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    string officialParliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState, 1, true, Countries.Moldavia, !gameState.acceptedDecisions.Contains(112 /*0x70*/) ? "SS" : "PR");
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) officialParliamentName);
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
