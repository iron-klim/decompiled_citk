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

[Event(100)]
public class Event100 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 185,
    startDate = new DateTime(1988, 2, 23),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && gameState.countries[Countries.USA].activeInGame && gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO && gameState.Defcon < 5;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      if (index != 2)
        conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    unitOfWorkArray[0].AddCountryRelations(gameState, -35f, Countries.USA, change_name: true);
    if (gameState.countries[Countries.China].activeInGame)
      unitOfWorkArray[0].AddCountryRelations(gameState, -25f, Countries.China, change_name: true);
    unitOfWorkArray[0].AddCountryZoneRelations(-5f).AddAmericanArmyLevel(gameState, 10f).AddAmericanEconomyLevel(gameState, -10f).AddUnityLevel(5f).AddIntelligentsiaLoyalty(-10f).AddRadicalsPower(10f).AddMilitaryStaffLoyalty(10f).AddArmyLoyalty(5f).AddTraitPoliticLoyality(10f, Traits.Atlantophobe).AddTraitPoliticLoyality(-25f, Traits.Atlantophile);
    unitOfWorkArray[1].AddCountryRelations(gameState, -15f, Countries.USA, change_name: true).AddMilitaryStaffLoyalty(5f).AddIntelligentsiaLoyalty(-10f).AddAmericanArmyLevel(gameState, 2f).AddTraitPoliticLoyality(5f, Traits.Atlantophobe).AddTraitPoliticLoyality(-5f, Traits.Atlantophile);
    unitOfWorkArray[2].AddCountryRelations(gameState, 5f, Countries.USA, change_name: true).AddIntelligentsiaLoyalty(5f).AddMilitaryStaffLoyalty(-15f).AddArmyLoyalty(-10f);
    unitOfWorkArray[3].AddCountryRelations(gameState, 15f, Countries.USA, change_name: true).AddIntelligentsiaLoyalty(10f).AddMilitaryStaffLoyalty(-35f).AddArmyLoyalty(-15f).AddUnityLevel(-10f).AddTraitPoliticLoyality(-25f, Traits.Atlantophobe).AddTraitPoliticLoyality(-10f, Traits.Atlantophile);
    conditionsFormatterArray[0].CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 1, true).GetDoctrineType(gameState, DoctrineType.InternationalTreaties, AbstractDoctrine.DoctrineBranchType.Top, 2, true).AddTraitCharacterCondition(gameState, gameState.politicPositions[PoliticPosition.ForeignSecretary].Value, Traits.Atlantophobe, true).HasFactionsDominate(gameState, Factions.SocialPatriot, true).HasFactionsDominate(gameState, Factions.NationalLiberal, true);
    conditionsFormatterArray[1].CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, true).AddTraitCharacterCondition(gameState, gameState.politicPositions[PoliticPosition.ForeignSecretary].Value, Traits.Atlantophile).HasFactionsDominate(gameState, Factions.LiberalDemocracy, false);
    conditionsFormatterArray[3].CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false).CheckDoctrine(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false).AddTraitCharacterCondition(gameState, gameState.politicPositions[PoliticPosition.ForeignSecretary].Value, Traits.Atlantophobe).HasFactionsDominate(gameState, Factions.SocialPatriot, false).HasFactionsDominate(gameState, Factions.NationalLiberal, false);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 2)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }
}
