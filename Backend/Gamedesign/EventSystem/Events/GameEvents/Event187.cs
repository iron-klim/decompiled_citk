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

[Event(187)]
public class Event187 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1988, 10, 1),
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
  private string GeorgiaLeader = string.Empty;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    Country country = gameState.countries[Countries.Georgia];
    if (gameState.activeModificators.ContainsKey(97) || !PoliticUtils.CheckAllMinisters(gameState) || this.IfThisEventWasEverDone(gameState) || !country.activeInGame || gameState.regionsStorage[Regions.SouthOsetia] != Countries.Georgia || country.puppetType >= Country.PuppetType.PuppetOtherState || country.leaderType == Country.LeaderType.Loyal)
      return false;
    return (double) ((IEnumerable<float>) new float[5]
    {
      100f - country.ForeignPolicyVector,
      100f - country.RelationshipWithPlayer,
      gameState.RadicalsPower,
      gameState.LiberalizationLevel,
      100f - gameState.SpecialServices
    }).Average() > 50.0 || (double) gameState.UnityLevel < 50.0;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState, 4, true);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
    this.postCall = MinisterUtils.GetLeaderCallName(gameState, true);
    this.GeorgiaLeader = gameState.characters[Characters.Gamsakhurdia].status == CharacterInfo.PoliticStatus.Alive ? PoliticUtils.GetPoliticFullName(gameState, Characters.Gamsakhurdia, true) : (gameState.characters[Characters.Gamsakhurdia].status != CharacterInfo.PoliticStatus.Dead ? PoliticUtils.GetPoliticFullName(gameState, Characters.Gamsakhurdia) : LanguageManager.inst["events", $"events{this.Id}Georgian1"] ?? "");
    eventDrawInfo.optionsCount = 5;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall, (object) this.GeorgiaLeader);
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
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
      switch (index)
      {
        case 0:
          unitOfWorkArray1[index].AddRadicalsPower(15f).AddUnityLevel(-15f).AddLiberalizationLevel(15f).AddOrderLevel(-15f);
          unitOfWorkArray1[index].AddCountryRelations(gameState, -40f, Countries.Georgia, change_name: true).AddDiplomacyVector(gameState, Countries.Georgia, -40f, change_name: true);
          unitOfWorkArray1[index].AddSubjectRels(gameState, Countries.USSR, -5f);
          unitOfWorkArray1[index].AddSubjectDipVector(gameState, Countries.USSR, -5f);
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
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Georgia, -25f, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Georgia, -25f, change_name: true);
          unitOfWorkArray1[index].AddSubjectPoliticLoyality(gameState, -25f, Countries.Georgia);
          unitOfWorkArray1[index].AddPoliticalPower(-100f);
          unitOfWorkArray1[index].AddSubjectRels(gameState, Countries.USSR, -3f);
          unitOfWorkArray1[index].AddSubjectDipVector(gameState, Countries.USSR, -3f);
          break;
        case 2:
          conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.ArmyDoctrine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
          conditionsFormatter2.AddGeneralsLoyalCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.MinisterOfDefense].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddCombatabilityCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddCombatability(-10f);
          if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState, -5f, Country.MilitaryAllianceType.NATO);
          unitOfWorkArray1[index].AddCountryRelations(gameState, 25f, Countries.Georgia, change_name: true).AddDiplomacyVector(gameState, Countries.Georgia, 25f, change_name: true);
          unitOfWorkArray1[index].AddRadicalsPower(-10f).AddUnityLevel(5f).AddLiberalizationLevel(-5f).AddOrderLevel(3f);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(5f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.ConspiracyTheorist,
            Traits.Voluntarist,
            Traits.Uncompromising
          });
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.Conservative,
            Factions.NationalLiberal
          });
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
          {
            Factions.Reformist,
            Factions.LiberalDemocracy
          });
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
          {
            Traits.Atlantophile,
            Traits.Compromise,
            Traits.Peaceful,
            Traits.Dissident,
            Traits.Intelligent
          });
          break;
        case 3:
          conditionsFormatter2.HasFactionsDominateByList(gameState, new HashSet<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.NationalLiberal
          }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true);
          conditionsFormatter1.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddSubjectRels(gameState, Countries.USSR, -10f);
          unitOfWorkArray1[index].AddSubjectDipVector(gameState, Countries.USSR, -10f);
          unitOfWorkArray1[index].AddPoliticalPower(-100f);
          unitOfWorkArray1[index].AddRadicalsPower(-5f).AddUnityLevel(5f).AddLiberalizationLevel(-5f).AddOrderLevel(3f);
          unitOfWorkArray1[index].AddCountryRelations(gameState, -50f, Countries.Georgia, change_name: true).AddDiplomacyVector(gameState, Countries.Georgia, -50f, change_name: true);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState, Regions.SouthOsetia, Countries.Russia);
          unitOfWorkArray1[index].AddSubjectPoliticLoyality(gameState, -25f, Countries.Georgia);
          break;
        case 4:
          conditionsFormatter2.AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddAveragePolitburoRelationsToCharacterCondition(gameState, gameState.gameCharacter, 80f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true);
          unitOfWorkArray1[index].AddSubjectRels(gameState, Countries.USSR, -7f);
          unitOfWorkArray1[index].AddSubjectDipVector(gameState, Countries.USSR, -7f);
          unitOfWorkArray1[index].AddPoliticalPower(-50f);
          unitOfWorkArray1[index].AddCountryRelations(gameState, -35f, Countries.Georgia, change_name: true).AddDiplomacyVector(gameState, Countries.Georgia, -35f, change_name: true);
          unitOfWorkArray1[index].AddCountryOnMap(gameState, Countries.SouthOsetia, true);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState, Regions.SouthOsetia, Countries.SouthOsetia);
          unitOfWorkArray1[index].AddCountryInCountry(gameState, Countries.SouthOsetia, Countries.USSR, true);
          unitOfWorkArray1[index].AddRadicalsPower(-5f).AddUnityLevel(5f).AddLiberalizationLevel(-5f).AddOrderLevel(3f);
          unitOfWorkArray1[index].AddSubjectPoliticLoyality(gameState, -25f, Countries.Georgia);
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
    string officialParliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState, 4);
    int republicsOfPlayer = CountryUtils.GetNumberOfRepublicsOfPlayer(gameState);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall, (object) this.GeorgiaLeader, (object) officialParliamentName, (object) republicsOfPlayer);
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
