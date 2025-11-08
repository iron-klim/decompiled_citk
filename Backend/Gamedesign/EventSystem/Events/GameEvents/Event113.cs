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

[Event(113)]
public class Event113 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 177,
    startDate = new DateTime(1986, 6, 28),
    endDate = new DateTime(1988, 10, 1),
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private int num;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && gameState.countries[Countries.USA].activeInGame && gameState.Defcon > 3 && gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top;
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
    conditionsFormatterArray[0].HasThreeFactionDominate(gameState, Factions.Reformist, Factions.LiberalDemocracy, Factions.NeoTrotskyist, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
    conditionsFormatterArray[1].HasThreeFactionDominate(gameState, Factions.Reformist, Factions.LiberalDemocracy, Factions.NeoTrotskyist, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[2].HasThreeFactionDominate(gameState, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    List<Traits> trait1 = new List<Traits>()
    {
      Traits.Dissident,
      Traits.Compromise,
      Traits.GlasnostActivist,
      Traits.Atlantophile,
      Traits.Intelligent
    };
    List<Traits> trait2 = new List<Traits>()
    {
      Traits.StrongArm,
      Traits.Atlantophobe,
      Traits.Chauvinist
    };
    unitOfWorkArray[0].AddPoliticalPower(30f).AddFreedomLevel(10f).AddRadicalsPower(5f).AddLiberalizationLevel(5f).AddFactionLoyalNum(gameState, Factions.Moderate, 5f).AddFactionPowerNum(gameState, Factions.Moderate, 5).AddCountryRelations(gameState, 10f, Countries.USA, change_name: true).AddCountryRelations(gameState, 5f, Countries.France, change_name: true);
    unitOfWorkArray[1].AddCountryRelations(gameState, 25f, Countries.USA, change_name: true).AddCountryRelations(gameState, 7f, Countries.France, change_name: true).AddFreedomLevel(15f).AddRadicalsPower(10f).AddLiberalizationLevel(10f).AddSpecialServicesLoyalty(-5f).AddMilitaryStaffLoyalty(-5f).AddTraitPoliticLoyalityByList(5f, trait1).AddTraitPoliticLoyalityByList(-5f, trait2).AddThreeFactionLoyalNum(gameState, 5f, Factions.Reformist, Factions.LiberalDemocracy, Factions.NeoTrotskyist).AddThreeFactionLoyalNum(gameState, -5f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative);
    unitOfWorkArray[2].AddCountryRelations(gameState, -20f, Countries.USA, change_name: true).AddCountryRelations(gameState, -5f, Countries.France, change_name: true).AddFreedomLevel(-10f).AddRadicalsPower(-5f).AddLiberalizationLevel(-10f).AddSpecialServicesLoyalty(10f).AddMilitaryStaffLoyalty(10f).AddTraitPoliticLoyalityByList(-5f, trait1).AddTraitPoliticLoyalityByList(5f, trait2).AddThreeFactionLoyalNum(gameState, -5f, Factions.Reformist, Factions.LiberalDemocracy, Factions.NeoTrotskyist).AddThreeFactionLoyalNum(gameState, 5f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 3)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
        ref string local = ref eventDrawInfo.optionsNamesAlt[index];
        local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
      }
      else
      {
        ref string local = ref eventDrawInfo.optionsNamesAlt[index];
        local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{LanguageManager.inst["events", "events113Adds0"]}";
      }
    }
    List<Characters> powerfulPoliticians = PoliticUtils.GetPowerfulPoliticians(gameState, 25);
    float num1 = 0.0f;
    float num2 = 0.0f;
    float num3 = 0.0f;
    foreach (Characters characters in powerfulPoliticians)
    {
      switch (PoliticUtils.GetFactionFromPolitician(gameState, characters))
      {
        case Factions.SocialPatriot:
        case Factions.NeoStalinist:
        case Factions.Conservative:
          num1 += gameState.characters[characters].Power;
          continue;
        case Factions.NeoTrotskyist:
        case Factions.Reformist:
        case Factions.LiberalDemocracy:
          num2 += gameState.characters[characters].Power;
          continue;
        default:
          num3 += gameState.characters[characters].Power;
          continue;
      }
    }
    this.num = (double) num1 <= (double) num2 + (double) num3 ? ((double) num2 <= (double) num3 ? 0 : 1) : 2;
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{(choice == 3 ? this.num : choice)}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }
}
