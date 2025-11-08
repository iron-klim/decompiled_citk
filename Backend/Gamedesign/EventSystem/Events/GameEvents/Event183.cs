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

[Event(183)]
public class Event183 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1990, 1, 20),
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
    Country country1 = gameState.countries[Countries.Azerbaijan];
    Country country2 = gameState.countries[Countries.Armenia];
    if (!gameState.activeModificators.ContainsKey(97) && gameState.eventsDone.ContainsKey(182) && PoliticUtils.CheckAllMinisters(gameState) && !this.IfThisEventWasEverDone(gameState) && country1.activeInGame && country1.puppetType < Country.PuppetType.PuppetOtherState && gameState.regionsStorage[Regions.NagornoKarabakh] == Countries.Azerbaijan && country1.leaderType == Country.LeaderType.Separatist)
    {
      if ((double) StatisticUtils.GetIPI(gameState) >= 6.0)
      {
        if ((double) ((IEnumerable<float>) new float[5]
        {
          100f - country1.ForeignPolicyVector,
          100f - country1.RelationshipWithPlayer,
          gameState.RadicalsPower,
          gameState.LiberalizationLevel,
          100f - gameState.SpecialServices
        }).Average() <= 50.0 && (double) gameState.FirstNeedsGoods + (double) gameState.LuxuryGoodsLevel >= 140.0)
          goto label_5;
      }
      if (country2.activeInGame && country2.puppetType < Country.PuppetType.PuppetOtherState)
        return gameState.doctrines[DoctrineType.ArmyDoctrine].branch != AbstractDoctrine.DoctrineBranchType.Bottom;
    }
label_5:
    return false;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState, 4, true);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
    this.postCall = MinisterUtils.GetLeaderCallName(gameState, true);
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
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      Country country1 = gameState.countries[Countries.Azerbaijan];
      Country country2 = gameState.countries[Countries.Armenia];
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
      switch (index)
      {
        case 0:
          conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.ArmyDoctrine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false).AddCombatabilityCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.AddGeneralsLoyalCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.MinisterOfDefense].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddCombatability(-10f);
          unitOfWorkArray1[index].AddRadicalsPower(-10f);
          unitOfWorkArray1[index].AddIntelligentsiaLoyalty(-10f);
          unitOfWorkArray1[index].AddArmyLoyalty(-10f);
          unitOfWorkArray1[index].AddOrderLevel(5f);
          unitOfWorkArray1[index].AddSubjectPoliticLoyality(gameState, -15f, Countries.Azerbaijan);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Azerbaijan, 10f, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Armenia, 10f, change_name: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState, 10f, Countries.Azerbaijan, change_name: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState, 10f, Countries.Armenia, change_name: true);
          unitOfWorkArray1[index].AddSubjectRels(gameState, Countries.USSR, 5f);
          unitOfWorkArray1[index].AddSubjectDipVector(gameState, Countries.USSR, 5f);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(5f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.ConspiracyTheorist,
            Traits.Voluntarist,
            Traits.Uncompromising
          }, true);
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.Conservative,
            Factions.NationalLiberal
          }, true);
          if (country1.leaderType == Country.LeaderType.Separatist)
            unitOfWorkArray1[index].AddChangeLeaderType(gameState, Countries.Azerbaijan, country1.leaderType - 1);
          if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
          {
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState, -5f, Country.MilitaryAllianceType.NATO);
            break;
          }
          break;
        case 1:
          conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false).AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs].Value, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddOrderLevel(-10f);
          unitOfWorkArray1[index].AddRadicalsPower(5f);
          unitOfWorkArray1[index].AddArmyLoyalty(-5f);
          unitOfWorkArray1[index].AddSpecialServicesLoyalty(-5f);
          unitOfWorkArray1[index].AddMilitaryStaffLoyalty(-5f);
          unitOfWorkArray1[index].AddIntelligentsiaLoyalty(-5f);
          unitOfWorkArray1[index].AddUnityLevel(-5f);
          unitOfWorkArray1[index].AddSpecialServices(-15f);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Azerbaijan, -5f, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Armenia, -5f, change_name: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState, -10f, Countries.Azerbaijan, change_name: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState, -10f, Countries.Armenia, change_name: true);
          unitOfWorkArray1[index].AddPoliticalPower(-90f);
          if (gameState.countries[Countries.USA].activeInGame)
          {
            unitOfWorkArray1[index].AddCountryRelations(gameState, -5f, Countries.USA, change_name: true);
            break;
          }
          break;
        case 2:
          unitOfWorkArray1[index].AddOrderLevel(-10f);
          if (country2.leaderType != Country.LeaderType.Separatist)
            unitOfWorkArray1[index].AddChangeLeaderType(gameState, Countries.Armenia, country2.leaderType + 1);
          unitOfWorkArray1[index].AddRadicalsPower(10f);
          unitOfWorkArray1[index].AddArmyLoyalty(-5f);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Azerbaijan, -25f, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Armenia, -25f, change_name: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState, -25f, Countries.Azerbaijan, change_name: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState, -25f, Countries.Armenia, change_name: true);
          unitOfWorkArray1[index].AddSpecialServicesLoyalty(-15f);
          unitOfWorkArray1[index].AddMilitaryStaffLoyalty(-15f);
          unitOfWorkArray1[index].AddIntelligentsiaLoyalty(-15f);
          unitOfWorkArray1[index].AddUnityLevel(-15f);
          unitOfWorkArray1[index].AddSubjectRels(gameState, Countries.USSR, -5f);
          unitOfWorkArray1[index].AddSubjectDipVector(gameState, Countries.USSR, -5f);
          unitOfWorkArray1[index].AddSubjectPoliticLoyality(gameState, -15f, Countries.Armenia);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.ConspiracyTheorist,
            Traits.Voluntarist,
            Traits.Uncompromising
          }, true);
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.Conservative,
            Factions.NationalLiberal
          }, true);
          if (gameState.countries[Countries.USA].activeInGame)
          {
            unitOfWorkArray1[index].AddCountryRelations(gameState, -25f, Countries.USA, change_name: true);
            break;
          }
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
