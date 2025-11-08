using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(153)]
public class Event153 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 121,
    startDate = new DateTime(1986, 5, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && gameState.currentWars.ContainsKey(Wars.AfganWar);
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
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    unitOfWorkArray[0].AddMilitaryStaffLoyalty(-10f).AddArmyLoyalty(-5f).AddCombatability(-5f).AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
    {
      Traits.StrongArm,
      Traits.Dissident
    });
    unitOfWorkArray[1].AddSpecialServices(-10f).AddWarFactionLoyalty(gameState, 15, Wars.AfganWar, 1).AddWarMoraleToOurSide(gameState, 5, Wars.AfganWar);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      unitOfWorkArray[1].AddCountryMilitaryAllianceRels(gameState, 5f, Country.MilitaryAllianceType.NATO);
    unitOfWorkArray[1].AddCountryRelations(gameState, 5f, Countries.China);
    unitOfWorkArray[1].AddCountryRelations(gameState, 5f, Countries.Pakistan);
    unitOfWorkArray[1].AddTraitPoliticLoyalityByList(5f, new List<Traits>()
    {
      Traits.Compromise,
      Traits.Peaceful,
      Traits.Atlantophile
    });
    unitOfWorkArray[1].AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
    {
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.Atlantophobe
    });
    unitOfWorkArray[2].AddSpecialServices(-10f).AddWarFactionLoyalty(gameState, 35, Wars.AfganWar, 2).AddWarControlToAllRegions(gameState, 1, Wars.AfganWar, 1);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      unitOfWorkArray[2].AddCountryMilitaryAllianceRels(gameState, -5f, Country.MilitaryAllianceType.NATO);
    unitOfWorkArray[2].AddCountryRelations(gameState, -5f, Countries.China);
    unitOfWorkArray[2].AddCountryRelations(gameState, -5f, Countries.Pakistan);
    unitOfWorkArray[2].AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
    {
      Traits.Compromise,
      Traits.Peaceful,
      Traits.Atlantophile
    });
    unitOfWorkArray[2].AddTraitPoliticLoyalityByList(5f, new List<Traits>()
    {
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.Atlantophobe
    });
    unitOfWorkArray[3].AddSpecialServices(-10f).AddWarFactionLoyalty(gameState, 50, Wars.AfganWar, 2).AddWarControlToAllRegions(gameState, 3, Wars.AfganWar, 1).AddWarMoraleToOurSide(gameState, -5, Wars.AfganWar);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      unitOfWorkArray[3].AddCountryMilitaryAllianceRels(gameState, -10f, Country.MilitaryAllianceType.NATO);
    unitOfWorkArray[3].AddCountryRelations(gameState, -15f, Countries.China);
    unitOfWorkArray[3].AddCountryRelations(gameState, -15f, Countries.Pakistan);
    unitOfWorkArray[3].AddCountryRelations(gameState, -15f, Countries.Iran);
    unitOfWorkArray[3].AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
    {
      Traits.Compromise,
      Traits.Peaceful,
      Traits.Atlantophile
    });
    unitOfWorkArray[3].AddTraitPoliticLoyalityByList(10f, new List<Traits>()
    {
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.Atlantophobe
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
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }
}
