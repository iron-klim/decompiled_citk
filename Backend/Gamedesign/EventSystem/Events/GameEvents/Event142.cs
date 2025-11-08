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

[Event(142)]
public class Event142 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1989, 11, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    Country country = gameState.countries[Countries.Uzbekistan];
    if (this.IfThisEventWasEverDone(gameState) || !gameState.countries[Countries.Uzbekistan].activeInGame || gameState.countries[Countries.Uzbekistan].puppetType >= Country.PuppetType.PuppetOtherState || !gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs].HasValue || (gameState.regionsStorage[Regions.Crimea] != Countries.Ukraine || !gameState.countries[Countries.Ukraine].activeInGame || gameState.countries[Countries.Ukraine].puppetType >= Country.PuppetType.PuppetOtherState) && gameState.regionsStorage[Regions.Crimea] != Countries.Russia || gameState.doctrines[DoctrineType.StateStructure].number == 2)
      return false;
    return (double) ((IEnumerable<float>) new float[5]
    {
      100f - country.ForeignPolicyVector,
      100f - country.RelationshipWithPlayer,
      gameState.RadicalsPower,
      gameState.LiberalizationLevel,
      100f - gameState.SpecialServices
    }).Average() > 50.0;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    Countries country = gameState.regionsStorage[Regions.Crimea] == Countries.Russia ? Countries.Russia : Countries.Ukraine;
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray1 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray2 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray1[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      conditionsFormatterArray2[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    conditionsFormatterArray2[1].AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs].Value, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBLoyalCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[0].AddCountryRelations(gameState, -10f, Countries.Uzbekistan, change_name: true).AddCountryRelations(gameState, -5f, Countries.Russia, change_name: true).AddCountryRelations(gameState, -5f, Countries.Ukraine, change_name: true).AddOrderLevel(-5f).AddLiberalizationLevel(5f).AddRadicalsPower(5f).AddUnityLevel(-10f);
    if (gameState.countries[Countries.USA].activeInGame)
      unitOfWorkArray[0].AddCountryRelations(gameState, -10f, Countries.USA, change_name: true);
    unitOfWorkArray[0].AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
    {
      Traits.Compromise,
      Traits.Dissident,
      Traits.StrongArm,
      Traits.Intelligent,
      Traits.GlasnostActivist,
      Traits.Radical
    });
    unitOfWorkArray[1].AddSpecialServices(-15f).AddRadicalsPower(-5f).AddLiberalizationLevel(-5f).AddOrderLevel(5f).AddUnityLevel(-15f);
    if (gameState.countries[Countries.USA].activeInGame)
      unitOfWorkArray[1].AddCountryRelations(gameState, -10f, Countries.USA, change_name: true);
    unitOfWorkArray[1].AddTraitPoliticPowerByList(5f, new List<Traits>()
    {
      Traits.Chauvinist,
      Traits.Uncompromising,
      Traits.StrongArm
    }).AddTraitPoliticPowerByList(-10f, new List<Traits>()
    {
      Traits.Compromise,
      Traits.Dissident,
      Traits.Intelligent,
      Traits.Peaceful
    }).AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist
    }).AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.Moderate
    });
    conditionsFormatterArray1[2].HasFactionsDominate(gameState, Factions.NeoStalinist, false).HasFactionsDominate(gameState, Factions.SocialPatriot, false).AddPoliticalPowerCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Moderate,
      Factions.Reformist,
      Factions.LiberalDemocracy
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[2].AddPoliticalPower(-25f).AddCountryRelations(gameState, -10f, Countries.Uzbekistan, change_name: true).AddCountryRelations(gameState, -5f, country, change_name: true).AddDiplomacyVector(gameState, country, -10f, change_name: true).AddRadicalsPower(10f).AddLiberalizationLevel(-5f).AddFreedomLevel(5f).AddUnityLevel(-5f).AddMilitaryStaffLoyalty(-5f).AddSpecialServicesLoyalty(-5f).AddHousingLevel(-5f).AddSelfFulfillment(5f);
    if (gameState.countries[Countries.USA].activeInGame)
      unitOfWorkArray[2].AddCountryRelations(gameState, 5f, Countries.USA, change_name: true);
    unitOfWorkArray[2].AddTraitPoliticPowerByList(-10f, new List<Traits>()
    {
      Traits.Chauvinist,
      Traits.Uncompromising,
      Traits.StrongArm
    }).AddTraitPoliticPowerByList(5f, new List<Traits>()
    {
      Traits.Compromise,
      Traits.Dissident,
      Traits.Intelligent,
      Traits.Peaceful
    }).AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist
    }).AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.Moderate
    });
    conditionsFormatterArray1[3].HasFactionsDominate(gameState, Factions.NeoStalinist, false).HasFactionsDominate(gameState, Factions.SocialPatriot, false).AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState, 30, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Reformist,
      Factions.LiberalDemocracy
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[3].AddReserveAction(-30).AddPoliticalPower(-50f).AddCountryRelations(gameState, -15f, Countries.Uzbekistan, change_name: true).AddCountryRelations(gameState, -15f, country, change_name: true).AddDiplomacyVector(gameState, country, -15f, change_name: true).AddRadicalsPower(15f).AddLiberalizationLevel(-10f).AddFreedomLevel(10f).AddUnityLevel(-8f).AddMilitaryStaffLoyalty(-10f).AddSpecialServicesLoyalty(-10f).AddHousingLevel(-10f).AddSelfFulfillment(5f).AddEmploymentLevel(-5f);
    if (gameState.countries[Countries.USA].activeInGame)
      unitOfWorkArray[3].AddCountryRelations(gameState, 10f, Countries.USA, change_name: true);
    unitOfWorkArray[3].AddTraitPoliticPowerByList(-8f, new List<Traits>()
    {
      Traits.Chauvinist,
      Traits.Uncompromising,
      Traits.StrongArm
    }).AddTraitPoliticPowerByList(8f, new List<Traits>()
    {
      Traits.Compromise,
      Traits.Dissident,
      Traits.Intelligent,
      Traits.Peaceful
    }).AddFactionLoyalNumByList(gameState, -25f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist
    }).AddFactionLoyalNumByList(gameState, 10f, new List<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Reformist,
      Factions.LiberalDemocracy
    });
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      switch (index)
      {
        case 0:
          ref string local = ref eventDrawInfo.optionsNamesAlt[index];
          local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
          continue;
        case 1:
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray2[index].Finalize().Item2;
          if (!conditionsFormatterArray2[index].Finalize().Item1)
          {
            eventDrawInfo.optionsEnabled[index] = false;
            goto case 0;
          }
          goto case 0;
        default:
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray1[index].Finalize().Item2;
          if (!conditionsFormatterArray1[index].Finalize().Item1)
          {
            eventDrawInfo.optionsEnabled[index] = false;
            goto case 0;
          }
          goto case 0;
      }
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) HighCouncilUtils.GetOfficialParliamentName(gameState));
  }
}
