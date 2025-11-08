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

[Event(173)]
public class Event173 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1990, 6, 4),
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
    if (!gameState.activeModificators.ContainsKey(97) && PoliticUtils.CheckAllMinisters(gameState) && !this.IfThisEventWasEverDone(gameState) && country.activeInGame && country.puppetType < Country.PuppetType.PuppetOtherState)
    {
      if ((double) ((IEnumerable<float>) new float[5]
      {
        100f - country.ForeignPolicyVector,
        100f - country.RelationshipWithPlayer,
        gameState.RadicalsPower,
        gameState.LiberalizationLevel,
        100f - gameState.SpecialServices
      }).Average() > 50.0 && gameState.regionsStorage[Regions.SouthKyrgizia] == Countries.Kyrgizia)
        return gameState.countries[Countries.Uzbekistan].puppetType < Country.PuppetType.PuppetOtherState;
    }
    return false;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState, 4, true);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
    eventDrawInfo.optionsCount = 5;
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
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName);
      switch (index)
      {
        case 0:
          conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.ArmyDoctrine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
          conditionsFormatter2.AddGeneralsLoyalCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.MinisterOfDefense].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddCombatabilityCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddCountryRelations(gameState, 10f, Countries.Uzbekistan, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Uzbekistan, 10f, change_name: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState, 10f, Countries.Kyrgizia, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Kyrgizia, 10f, change_name: true);
          unitOfWorkArray1[index].AddSubjectPoliticLoyality(gameState, -10f, Countries.Kyrgizia);
          unitOfWorkArray1[index].AddSubjectPoliticLoyality(gameState, -10f, Countries.Uzbekistan);
          unitOfWorkArray1[index].AddRadicalsPower(-15f).AddUnityLevel(-5f).AddLiberalizationLevel(-10f).AddPoliticalPower(-50f).AddCombatability(-5f);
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
          break;
        case 1:
          conditionsFormatter1.AddPoliticalPowerCondition(gameState, 70, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddSubjectPoliticLoyality(gameState, 5f, Countries.Kyrgizia);
          unitOfWorkArray1[index].AddSubjectPoliticLoyality(gameState, 5f, Countries.Uzbekistan);
          unitOfWorkArray1[index].AddPoliticalPower(-70f);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(5f, new List<Traits>()
          {
            Traits.Atlantophile,
            Traits.Compromise,
            Traits.Peaceful,
            Traits.Dissident
          }).AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
          {
            Traits.StrongArm,
            Traits.Chauvinist,
            Traits.Uncompromising,
            Traits.Voluntarist
          });
          unitOfWorkArray1[index].AddRadicalsPower(5f).AddUnityLevel(5f).AddLiberalizationLevel(-5f).AddFreedomLevel(5f);
          break;
        case 2:
          unitOfWorkArray1[index].AddCountryRelations(gameState, -15f, Countries.Kyrgizia, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Kyrgizia, -15f, change_name: true);
          unitOfWorkArray1[index].AddSubjectPoliticLoyality(gameState, -15f, Countries.Kyrgizia);
          unitOfWorkArray1[index].AddSubjectPoliticLoyality(gameState, -15f, Countries.Uzbekistan);
          unitOfWorkArray1[index].AddSubjectDipVector(gameState, Countries.USSR, -5f).AddSubjectRels(gameState, Countries.USSR, -5f);
          unitOfWorkArray1[index].AddRadicalsPower(20f).AddUnityLevel(-15f).AddLiberalizationLevel(20f);
          unitOfWorkArray1[index].AddMilitaryStaffLoyalty(-10f).AddSpecialServicesLoyalty(-10f);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
          {
            Traits.Atlantophile,
            Traits.Compromise,
            Traits.Peaceful,
            Traits.Dissident
          }).AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
          {
            Traits.StrongArm,
            Traits.Chauvinist,
            Traits.Uncompromising,
            Traits.Voluntarist
          });
          break;
        case 3:
          conditionsFormatter1.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddRadicalsPowerCondition(gameState, 30f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddCountryRelations(gameState, -5f, Countries.Uzbekistan, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Uzbekistan, -5f, change_name: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState, -5f, Countries.Kyrgizia, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Kyrgizia, -5f, change_name: true);
          unitOfWorkArray1[index].AddSubjectPoliticLoyality(gameState, -5f, Countries.Kyrgizia);
          unitOfWorkArray1[index].AddSubjectPoliticLoyality(gameState, -5f, Countries.Uzbekistan);
          unitOfWorkArray1[index].AddPoliticalPower(-100f);
          unitOfWorkArray1[index].AddRadicalsPower(-5f).AddUnityLevel(-5f).AddLiberalizationLevel(5f).AddReserveAction(-30);
          break;
        case 4:
          conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
          conditionsFormatter1.AddPoliticalPowerCondition(gameState, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState, Regions.SouthKyrgizia, Countries.Uzbekistan, change_name: true, change_name2: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState, 25f, Countries.Uzbekistan, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Uzbekistan, 25f, change_name: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState, -50f, Countries.Kyrgizia, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Kyrgizia, -50f, change_name: true);
          unitOfWorkArray1[index].AddSubjectPoliticLoyality(gameState, -50f, Countries.Kyrgizia);
          unitOfWorkArray1[index].AddSubjectPoliticLoyality(gameState, 20f, Countries.Uzbekistan);
          unitOfWorkArray1[index].AddRadicalsPower(-10f).AddUnityLevel(-10f).AddLiberalizationLevel(15f);
          unitOfWorkArray1[index].AddPoliticalPower(-150f);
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
}
