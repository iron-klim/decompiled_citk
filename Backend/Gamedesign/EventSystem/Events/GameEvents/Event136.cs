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

[Event(136)]
public class Event136 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1989, 6, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private Characters minister;
  private int[] result_number;
  private string full = string.Empty;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (!this.IfThisEventWasEverDone(gameState))
    {
      Characters? politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfIndustry];
      if (politicPosition.HasValue)
      {
        politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs];
        if (politicPosition.HasValue && (double) gameState.RadicalsPower + (double) gameState.LiberalizationLevel > 50.0)
          return (double) gameState.FirstNeedsGoods < 50.0 || (double) gameState.SelfFulfillment < 50.0;
      }
    }
    return false;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 6;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    this.minister = gameState.politicPositions[PoliticPosition.MinisterOfIndustry].Value;
    this.full = PoliticUtils.GetPoliticFullName(gameState, this.minister, true);
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc{((double) gameState.SelfFulfillment < 50.0 ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) this.full, (object) LanguageManager.inst["events", $"events{this.Id}Requirement{(!DoctrineUtils.IsPlannedEconomy(gameState) ? 0 : 1)}"]);
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      if (index != 2)
        unitOfWorkArray1[index].AddCharacter(gameState, Characters.Tuleev);
      switch (index)
      {
        case 0:
          this.result_number[0] = (double) gameState.SelfFulfillment < 50.0 ? 1 : 2;
          if (this.result_number[5] == 1)
          {
            conditionsFormatterArray[index].AddReserveCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
            unitOfWorkArray1[index].AddReserveAction(-25).AddSelfFulfillment(10f).AddOrderLevel(5f).AddRadicalsPower(-5f).AddLiberalizationLevel(-5f);
            break;
          }
          conditionsFormatterArray[index].AddLeaderTypeCondition(gameState, Countries.Russia, Country.LeaderType.Separatist, false);
          if (gameState.countries[Countries.Russia].puppetType == Country.PuppetType.EqualState)
            conditionsFormatterArray[index].AddCountryPuppetCondition(gameState, Countries.Russia, Countries.USSR, Country.PuppetType.InnerState);
          else if (gameState.countries[Countries.Russia].puppetType == Country.PuppetType.InnerState)
            conditionsFormatterArray[index].AddCountryPuppetCondition(gameState, Countries.Russia, Countries.USSR, Country.PuppetType.InnerState);
          else if (gameState.countries[Countries.Russia].puppetType == Country.PuppetType.Autonomy)
            conditionsFormatterArray[index].AddCountryPuppetCondition(gameState, Countries.Russia, Countries.USSR, Country.PuppetType.Autonomy);
          unitOfWorkArray1[index].AddFirstNeedsGoods(-15f).AddCountryRelations(gameState, -25f, Countries.Russia, change_name: true).AddOrderLevel(5f).AddRadicalsPower(-5f).AddLiberalizationLevel(-5f);
          break;
        case 1:
          unitOfWorkArray1[index].AddRadicalsPower(10f).AddOrderLevel(-15f).AddUnityLevel(-15f).AddLiberalizationLevel(10f).AddHeavyIndustryEffectiveness(-25f).AddCountryRelations(gameState, -20f, Countries.Russia, change_name: true);
          break;
        case 2:
          conditionsFormatterArray[index].AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddPoliticalPower(-50f).AddOrderLevel(15f).AddSelfFulfillment(5f).AddLiberalizationLevel(-10f).AddRadicalsPower(-10f).AddUnityLevel(-15f).AddCountryRelations(gameState, -25f, Countries.Russia, change_name: true);
          break;
        case 3:
          conditionsFormatterArray[index].AddPoliticalPowerCondition(gameState, 15, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddCharacterTakesPost(gameState, this.minister, PoliticPosition.MinisterOfIndustry, false).AddPoliticLoyalty(-20, this.minister).AddPoliticPower((int) -(double) gameState.characters[this.minister].Power / 2, this.minister).AddPoliticalPower(-15f).AddRadicalsPower(-5f).AddUnityLevel(-5f).AddLiberalizationLevel(-5f);
          break;
        case 4:
          conditionsFormatterArray[index].AddPlannedEconomyCondition(gameState, false).AddPoliticalPowerCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddPoliticalPower(-25f).AddEmploymentLevel(-10f).AddHeavyIndustryEffectiveness(-35f).AddSelfFulfillment(-15f).AddRadicalsPower(15f).AddLiberalizationLevel(15f).AddUnityLevel(-20f).AddReserveAction(50).AddOrderLevel(-10f);
          break;
        case 5:
          this.result_number[5] = !DoctrineUtils.IsPlannedEconomy(gameState) ? 1 : 2;
          eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc{((double) gameState.SelfFulfillment < 50.0 ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) this.full, (object) LanguageManager.inst["events", $"events{this.Id}Requirement{this.result_number[index] - 1}"]);
          if (this.result_number[5] == 1)
          {
            conditionsFormatterArray[index].CheckDoctrine(gameState, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Top, 0, false).HasFactionsDominateByList(gameState, new HashSet<Factions>()
            {
              Factions.LiberalDemocracy,
              Factions.NationalLiberal
            }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
            unitOfWorkArray1[index].AddCountryRelations(gameState, 25f, Countries.Russia, change_name: true).AddUnityLevel(-5f).AddLiberalizationLevel(-5f).AddRadicalsPower(-5f).AddOrderLevel(10f).AddHeavyIndustryEffectiveness(-10f).AddReserveAction(-10);
            break;
          }
          conditionsFormatterArray[index].CheckDoctrine(gameState, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Top, 0, false).HasFactionsDominateByList(gameState, new HashSet<Factions>()
          {
            Factions.Reformist,
            Factions.LiberalDemocracy,
            Factions.NationalLiberal
          }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddCountryRelations(gameState, 25f, Countries.Russia, change_name: true).AddUnityLevel(-5f).AddLiberalizationLevel(-5f).AddRadicalsPower(-5f).AddOrderLevel(10f).AddHeavyIndustryEffectiveness(-10f).AddReserveAction(-10).ChangeDoctrineToOnePoint(gameState, DoctrineType.TypeOfEconomy, false, AbstractDoctrine.DoctrineBranchType.BottomLeft);
          break;
      }
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", index <= 0 || index >= 5 ? $"events{this.Id}Answer{index}var{this.result_number[index] - 1}" : $"events{this.Id}Answer{index}"], (object) PoliticUtils.GetPoliticFullName(gameState, gameState.politicPositions[PoliticPosition.MinisterOfIndustry].Value));
    }
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 1)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray1[index].FinalizeInColor()}";
    }
    unitOfWorkArray1[0] = (double) gameState.SelfFulfillment < 50.0 ? unitOfWorkArray1[0] : unitOfWorkArray2[0];
    unitOfWorkArray1[5] = !DoctrineUtils.IsPlannedEconomy(gameState) ? unitOfWorkArray1[5] : unitOfWorkArray2[5];
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice] - 1}" : $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) this.full, (object) PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true));
  }
}
