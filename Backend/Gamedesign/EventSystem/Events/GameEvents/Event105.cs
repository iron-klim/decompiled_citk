using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(105)]
public class Event105 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 183,
    startDate = new DateTime(1989, 8, 1),
    endDate = new DateTime(1987, 1, 1),
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState) => false;

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 5;
    eventDrawInfo.image = 102;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    Factions factionFromPolitician = PoliticUtils.GetFactionFromPolitician(gameState.characters[gameState.gameCharacter]);
    unitOfWorkArray[0].AddUnityLevel(10f).AddFreedomLevel(5f).AddPoliticalPower(300f).AddFactionLoyalNum(gameState, factionFromPolitician, 25f).AddFactionPowerNum(gameState, factionFromPolitician, 30).AddPowerOfPoliticByFaction(gameState, factionFromPolitician, 15f);
    unitOfWorkArray[1].AddSelfFulfillment(5f).AddHealthCare(10f).AddHealthCareAccess(10f).AddEducation(10f).AddEducationAccess(10f).AddEcology(10f).AddSubjectRels(gameState, Countries.USSR, 10f).AddSubjectDipVector(gameState, Countries.USSR, 10f).AddRadicalsPower(10f).AddLiberalizationLevel(10f);
    unitOfWorkArray[2].AddCountryZoneDiplomacyVector(15f, Country.ZoneType.Africa).AddUnityLevel(-10f).AddAllSubjectPoliticLoyality(gameState, -10f, Countries.USSR);
    unitOfWorkArray[3].AddReserveAction(50).AddPoliticLoyalty(35, gameState.politicPositions[PoliticPosition.MinisterOfFinance].Value);
    unitOfWorkArray[4].AddPoliticalPower(-100f);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    List<List<Traits>> traitsListList1 = new List<List<Traits>>()
    {
      new List<Traits>()
      {
        Traits.Dissident,
        Traits.Intelligent,
        Traits.Atlantophile,
        Traits.GlasnostActivist
      },
      new List<Traits>()
      {
        Traits.Ascetic,
        Traits.Peaceful,
        Traits.Economical
      },
      new List<Traits>() { Traits.Maoist, Traits.Atlantophobe },
      new List<Traits>() { Traits.Economical },
      new List<Traits>()
      {
        Traits.InefficientManager,
        Traits.Hedonist
      }
    };
    List<List<Traits>> traitsListList2 = new List<List<Traits>>()
    {
      new List<Traits>() { Traits.ConspiracyTheorist },
      new List<Traits>(),
      new List<Traits>(),
      new List<Traits>(),
      new List<Traits>()
      {
        Traits.Atlantophile,
        Traits.Dissident,
        Traits.Intelligent
      }
    };
    List<List<Factions>> factionsListList1 = new List<List<Factions>>()
    {
      new List<Factions>(),
      new List<Factions>(),
      new List<Factions>(),
      new List<Factions>(),
      new List<Factions>()
    };
    List<List<Factions>> factionsListList2 = new List<List<Factions>>()
    {
      new List<Factions>(),
      new List<Factions>(),
      new List<Factions>(),
      new List<Factions>(),
      new List<Factions>()
    };
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (traitsListList1[index].Count > 0)
        unitOfWorkArray[index].AddTraitPoliticLoyalityByList(5f, traitsListList1[index]);
      if (traitsListList2[index].Count > 0)
        unitOfWorkArray[index].AddTraitPoliticLoyalityByList(-5f, traitsListList2[index]);
      if (factionsListList2[index].Count > 0)
        unitOfWorkArray[index].AddFactionLoyalNumByList(gameState, -5f, factionsListList2[index]);
      if (factionsListList1[index].Count > 0)
        unitOfWorkArray[index].AddFactionLoyalNumByList(gameState, 5f, factionsListList1[index]);
    }
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    string surname = PoliticUtils.GetSurname(gameState.gameCharacter, addHyperText: true);
    this.MarkEventAsDone(gameState, choice);
    string positionStringName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) surname, (object) positionStringName, (object) PoliticUtils.GetPoliticFullName(gameState, gameState.politicPositions[PoliticPosition.President].Value, true));
  }
}
