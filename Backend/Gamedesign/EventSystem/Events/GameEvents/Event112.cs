using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(112 /*0x70*/)]
public class Event112 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 178,
    startDate = new DateTime(1986, 7, 7),
    endDate = new DateTime(1987, 1, 1),
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Dialog
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && gameState.countries[Countries.Israel].activeInGame && (gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.TopLeft || gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.TopRight) && gameState.politicPositions[PoliticPosition.ForeignSecretary].HasValue;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.character = gameState1.politicPositions[PoliticPosition.ForeignSecretary];
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true));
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
    List<Countries> countries = new List<Countries>()
    {
      Countries.Iraq,
      Countries.Syria,
      Countries.Oman,
      Countries.Libia,
      Countries.NorthYemen,
      Countries.SaudiArabia,
      Countries.Jordan,
      Countries.Qatar,
      Countries.Kuwait
    };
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
      Traits.Chauvinist,
      Traits.Atlantophobe,
      Traits.ConspiracyTheorist
    };
    if (gameState1.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.TopLeft || gameState1.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.TopRight)
      unitOfWorkArray[0].ChangeDoctrineToOnePoint(gameState1, DoctrineType.MigrationPolicy, false);
    unitOfWorkArray[0].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", "events103Adds1"] + ": -3", "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Countries key in countries)
      {
        if (gameState2.countries[key].activeInGame)
        {
          gameState2.countries[key].RelationshipWithPlayer -= 3f;
          gameState2.countries[key].ForeignPolicyVector -= 3f;
        }
      }
    }));
    unitOfWorkArray[1].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", "events103Adds1"] + ": +3", "#006400")), (Action<GameState, GameRules, GameScenario>) ((gameState3, gameRules, gameScenario) =>
    {
      foreach (Countries key in countries)
      {
        if (gameState3.countries[key].activeInGame)
        {
          gameState3.countries[key].RelationshipWithPlayer += 3f;
          gameState3.countries[key].ForeignPolicyVector += 3f;
        }
      }
    }));
    unitOfWorkArray[3].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", "events103Adds1"] + ": +3", "#006400")), (Action<GameState, GameRules, GameScenario>) ((gameState4, gameRules, gameScenario) =>
    {
      foreach (Countries key in countries)
      {
        if (gameState4.countries[key].activeInGame)
        {
          gameState4.countries[key].RelationshipWithPlayer += 3f;
          gameState4.countries[key].ForeignPolicyVector += 3f;
        }
      }
    }));
    unitOfWorkArray[0].AddCountryRelations(gameState1, 10f, Countries.USA, change_name: true).AddCountryZoneRelations(3f).AddCountryRelations(gameState1, 10f, Countries.Israel).AddTraitPoliticLoyalityByList(5f, trait1).AddTraitPoliticLoyalityByList(-5f, trait2).AddIntelligentsiaLoyalty(5f).AddRadicalsPower(-5f).AddPoliticalPower(-50f).AddFreedomLevel(3f);
    unitOfWorkArray[1].AddCountryRelations(gameState1, -5f, Countries.USA, change_name: true).AddCountryZoneRelations(-4f).AddCountryRelations(gameState1, -15f, Countries.Israel).AddUnityLevel(-5f).AddRadicalsPower(5f).AddTraitPoliticLoyalityByList(-5f, trait1).AddTraitPoliticLoyalityByList(5f, trait2);
    conditionsFormatterArray[2].AddReserveCondition(gameState1, 30, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[2].AddReserveAction(-30).AddCountryRelations(gameState1, -5f, Countries.USA, change_name: true).AddCountryZoneRelations(-2f).AddCountryRelations(gameState1, -5f, Countries.Israel).AddAgroEffectiveness(5f).AddServicesEffectiveness(5f).AddSelfFulfillment(5f).AddUnityLevel(5f).AddLiberalizationLevel(-5f).AddIntelligentsiaLoyalty(-5f).AddTraitPoliticLoyalityByList(-3f, trait1);
    conditionsFormatterArray[3].AddReserveCondition(gameState1, 75, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[3].AddPoliticalPowerCondition(gameState1, 75, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[3].AddCountryRelations(gameState1, -15f, Countries.USA, change_name: true).AddCountryZoneRelations(-5f).AddCountryRelations(gameState1, -15f, Countries.Israel).AddTraitPoliticLoyalityByList(-10f, trait1).AddTraitPoliticLoyalityByList(10f, trait2).AddUnityLevel(-5f).AddRadicalsPower(5f).AddFreedomLevel(-5f).AddLiberalizationLevel(-15f).AddPoliticalPower(-75f);
    if (gameState1.characters[Characters.Evseev].status != CharacterInfo.PoliticStatus.Dead)
      unitOfWorkArray[3].AddCharacter(gameState1, Characters.Evseev).AddPoliticPower(25, Characters.Evseev);
    if (gameState1.characters[Characters.Yemelyanov].status != CharacterInfo.PoliticStatus.Dead)
      unitOfWorkArray[3].AddCharacter(gameState1, Characters.Yemelyanov).AddPoliticPower(25, Characters.Yemelyanov);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index > 1)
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
