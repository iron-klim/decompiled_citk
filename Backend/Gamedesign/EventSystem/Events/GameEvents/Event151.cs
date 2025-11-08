using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(151)]
public class Event151 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 121,
    startDate = DateTime.MinValue,
    endDate = new DateTime(1994, 10, 1),
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private string leader_full_name;
  private string leader_surname;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && gameState.countries[Countries.FRG].activeInGame && !gameState.countries[Countries.DDR].activeInGame;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    int num1 = 0;
    if (gameState.eventsDone.ContainsKey(86))
    {
      int? variantOfChoice = gameState.eventsDone[86].variantOfChoice;
      int num2 = 1;
      if (variantOfChoice.GetValueOrDefault() == num2 & variantOfChoice.HasValue)
      {
        num1 = 5;
      }
      else
      {
        variantOfChoice = gameState.eventsDone[86].variantOfChoice;
        int num3 = 2;
        if (variantOfChoice.GetValueOrDefault() == num3 & variantOfChoice.HasValue)
          num1 = 6;
      }
    }
    this.leader_surname = LanguageManager.inst["events", $"events15DDRLeader{num1}"].Split(' ', StringSplitOptions.None)[1];
    this.leader_full_name = LanguageManager.inst["events", $"events15DDRLeader{num1}"];
    string str = LanguageManager.inst["events", $"events15DDRLeader{num1}_1"];
    eventDrawInfo.optionsCount = 2;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) str, (object) CountryUtils.GetCountryName(gameState, Countries.FRG, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    unitOfWorkArray[0].AddCountryRelations(gameState, -15f, Countries.FRG, change_name: true);
    unitOfWorkArray[0].AddUnityLevel(5f).AddRadicalsPower(-5f).AddLiberalizationLevel(-5f).AddSpecialServicesLoyalty(5f).AddReserveAction(-5).AddMilitaryStaffLoyalty(5f).AddPoliticalPower(-10f);
    if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.COMECON)
    {
      unitOfWorkArray[0].AddCountryLiberalizationAlliance(gameState, -5f, econtype: Country.EconomyAllianceType.COMECON);
      unitOfWorkArray[0].AddCountryEconomyAllianceRels(gameState, 5f, Country.EconomyAllianceType.COMECON);
    }
    unitOfWorkArray[0].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.Moderate
    });
    unitOfWorkArray[0].AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    });
    unitOfWorkArray[1].AddCountryRelations(gameState, 10f, Countries.FRG, change_name: true);
    unitOfWorkArray[1].AddUnityLevel(-5f).AddSpecialServicesLoyalty(-5f).AddMilitaryStaffLoyalty(-5f).AddIntelligentsiaLoyalty(5f).AddRadicalsPower(-5f).AddPoliticalPower(15f);
    if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.COMECON)
    {
      unitOfWorkArray[1].AddCountryLiberalizationAlliance(gameState, 5f, econtype: Country.EconomyAllianceType.COMECON);
      unitOfWorkArray[1].AddCountryEconomyAllianceRels(gameState, -10f, Country.EconomyAllianceType.COMECON);
    }
    unitOfWorkArray[1].AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.Moderate
    });
    unitOfWorkArray[1].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    });
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    List<Country.GovernmentType> governmentTypeList1 = new List<Country.GovernmentType>()
    {
      Country.GovernmentType.LeftNationalism,
      Country.GovernmentType.ConservativeSocialism,
      Country.GovernmentType.SocialismNationalSpecific,
      Country.GovernmentType.LeftPragmatism
    };
    List<Country.GovernmentType> governmentTypeList2 = new List<Country.GovernmentType>()
    {
      Country.GovernmentType.DemocraticSocialism,
      Country.GovernmentType.SocialistReformism,
      Country.GovernmentType.SocialDemocracy,
      Country.GovernmentType.ConstructingCommunism
    };
    int num = 0;
    this.MarkEventAsDone(gameState, choice);
    if (gameState.countries[Countries.Chile].activeInGame)
    {
      Countries? puppetOf = gameState.countries[Countries.Chile].puppetOf;
      Countries countries = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) && (governmentTypeList1.Contains(gameState.countries[Countries.Chile].governmentType.Value) || governmentTypeList2.Contains(gameState.countries[Countries.Chile].governmentType.Value)))
        num = 1;
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", choice == 0 ? $"events{this.Id}Result{choice}" : $"events{this.Id}Result{choice}var{num}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) this.leader_full_name, (object) this.leader_surname, (object) CountryUtils.GetCountryName(gameState, Countries.FRG, true), (object) CountryUtils.GetCountryName(gameState, Countries.Chile, true));
  }
}
