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

[Event(131)]
public class Event131 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1992, 1, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState);
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 7;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray1 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray2 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatterArray1 = new Backend.Gamedesign.Utils.TextFormatter.TextFormatter[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatterArray2 = new Backend.Gamedesign.Utils.TextFormatter.TextFormatter[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      textFormatterArray1[index] = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
      textFormatterArray2[index] = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
      conditionsFormatterArray1[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      conditionsFormatterArray2[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
      switch (index)
      {
        case 0:
          textFormatterArray1[index].AddUnityLevel(3f, true).AddPoliticalPower(25f, true).AddIntelligentsiaLoyalty(2f, true).AddLiberalizationLevel(-2f, true).AddRadicalsPower(-2f, true).AddSubjectRels(gameState1, Countries.USSR, 1f, true, change_name: true).AddSubjectDipVector(gameState1, Countries.USSR, 1f, gameState1.activeModificators.ContainsKey(57), change_name: true);
          if (gameState1.activeModificators.ContainsKey(57))
            textFormatterArray1[index].AddText(LanguageManager.inst["modif_desc", "modif39var7"] + ": -3");
          textFormatterArray2[index].AddHeavyIndustryEffectiveness(-1f, true).AddFirstNeedsGoods(-0.5f, true).AddPoliticalPower(-10f, true).AddIncomeSource(gameState1, -10f);
          break;
        case 1:
          textFormatterArray1[index].AddUnityLevel(1.5f, true).AddPoliticalPower(10f, true).AddIntelligentsiaLoyalty(1f, true).AddLiberalizationLevel(-1f, true).AddRadicalsPower(-1f, true).AddSubjectRels(gameState1, Countries.USSR, 0.5f, true, change_name: true).AddSubjectDipVector(gameState1, Countries.USSR, 0.5f, gameState1.activeModificators.ContainsKey(57), change_name: true);
          if (gameState1.activeModificators.ContainsKey(57))
            textFormatterArray1[index].AddText(LanguageManager.inst["modif_desc", "modif39var7"] + ": -1");
          textFormatterArray2[index].AddHeavyIndustryEffectiveness(-1f, true).AddFirstNeedsGoods(-0.5f, true).AddPoliticalPower(-10f, true).AddIncomeSource(gameState1, -10f);
          break;
      }
    }
    List<Countries> Christian_Republics = new List<Countries>()
    {
      Countries.Russia,
      Countries.Ukraine,
      Countries.Belorussia,
      Countries.Moldavia,
      Countries.Georgia,
      Countries.Armenia,
      Countries.Finland,
      Countries.Poland,
      Countries.Bulgaria
    };
    List<Countries> list1 = Christian_Republics.ToList<Countries>();
    List<Countries> Muslim_Republics = new List<Countries>()
    {
      Countries.Azerbaijan,
      Countries.Kyrgizia,
      Countries.Kazakhstan,
      Countries.Uzbekistan,
      Countries.Turkmenia,
      Countries.Tajikistan
    };
    List<Countries> list2 = Christian_Republics.ToList<Countries>();
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState1);
    string text_chist = "";
    string text_muslim = "";
    foreach (Countries countries in list1)
    {
      if (!republicsOfPlayerKeys.Contains(countries))
        Christian_Republics.Remove(countries);
    }
    foreach (Countries countries in list2)
    {
      if (!republicsOfPlayerKeys.Contains(countries))
        Muslim_Republics.Remove(countries);
    }
    foreach (Countries country in Christian_Republics)
      text_chist = $"{text_chist} {CountryUtils.GetCountryName(gameState1, country, true)}{","}";
    foreach (Countries country in Muslim_Republics)
      text_muslim = $"{text_muslim} {CountryUtils.GetCountryName(gameState1, country, true)}{","}";
    text_chist = text_chist.Remove(text_chist.Length - 1);
    text_muslim = text_muslim.Remove(text_muslim.Length - 1);
    for (int i = 3; i < 6; i++)
    {
      unitOfWorkArray[i].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText($"{LanguageManager.inst["events", "events123Adds0"]}{text_muslim}: -{(i == 3 ? 10 : 15)}", "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
      {
        foreach (Countries key in Muslim_Republics)
        {
          gameState2.countries[key].RelationshipWithPlayer -= i == 3 ? 10f : 15f;
          gameState2.countries[key].ForeignPolicyVector -= i == 3 ? 10f : 15f;
        }
      }));
      unitOfWorkArray[i].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText($"{LanguageManager.inst["events", "events123Adds0"]}{text_chist}: +{(i == 3 ? 15 : 20)}", "#006400")), (Action<GameState, GameRules, GameScenario>) ((gameState3, gameRules, gameScenario) =>
      {
        foreach (Countries key in Christian_Republics)
        {
          gameState3.countries[key].RelationshipWithPlayer += i == 3 ? 15f : 20f;
          gameState3.countries[key].ForeignPolicyVector += i == 3 ? 15f : 20f;
        }
      }));
    }
    conditionsFormatterArray1[0].AddPoliticalPowerCondition(gameState1, 400, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState1, 300, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddDecisionAcceptedCondition(gameState1, 112 /*0x70*/, false).AddModifiesActiveCondition(gameState1, 89, false).GetDoctrineType(gameState1, DoctrineType.CultOfPersonality, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false).HasFactionsDominateByList(gameState1, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.Moderate
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[0].AddPoliticalPower(-400f).AddReserveAction(-300).AddFactionLoyalNumByList(gameState1, 10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.Moderate
    }).AddFactionLoyalNumByList(gameState1, -15f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    });
    conditionsFormatterArray1[1].AddPoliticalPowerCondition(gameState1, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState1, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddDecisionAcceptedCondition(gameState1, 112 /*0x70*/, false).AddModifiesActiveCondition(gameState1, 89, false).HasFactionsDominateByList(gameState1, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.Conservative,
      Factions.Moderate
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[1].AddPoliticalPower(-250f).AddReserveAction(-200).AddFactionLoyalNumByList(gameState1, 10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.Conservative,
      Factions.Moderate
    }).AddFactionLoyalNumByList(gameState1, -15f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    });
    conditionsFormatterArray1[2].AddReserveCondition(gameState1, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[2].AddReserveAction(-25).AddRadicalsPower(-5f).AddCountryRelations(gameState1, 15f, Countries.Russia, change_name: true).AddDiplomacyVector(gameState1, Countries.Russia, 15f, change_name: true).AddHealthCare(5f).AddHealthCareAccess(5f).AddLiberalizationLevel(-10f);
    conditionsFormatterArray1[3].AddReserveCondition(gameState1, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).HasFactionsDominateByList(gameState1, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray1[3].AddReligionCondition(gameState1, 3, false);
    conditionsFormatterArray1[3].AddReligionCondition(gameState1, 2, false);
    unitOfWorkArray[3].AddReserveAction(-25).AddFactionLoyalNumByList(gameState1, 10f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }).AddFactionLoyalNumByList(gameState1, -15f, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.NeoTrotskyist,
      Factions.Moderate,
      Factions.Conservative
    }).AddRadicalsPower(-10f).AddLiberalizationLevel(-5f).AddFreedomLevel(3f).AddUnityLevel(10f).AddSpiritualContentment(10f);
    conditionsFormatterArray2[3].GetDoctrineType(gameState1, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1, true).CheckDoctrine(gameState1, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false);
    conditionsFormatterArray1[4].AddModifiesActiveCondition(gameState1, 38, true).AddPlannedEconomyCondition(gameState1, false).AddPoliticalPowerCondition(gameState1, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).HasFactionsDominateByList(gameState1, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray1[4].AddReligionCondition(gameState1, 3, false);
    conditionsFormatterArray1[4].AddReligionCondition(gameState1, 2, false);
    conditionsFormatterArray2[4].GetDoctrineType(gameState1, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1, true).CheckDoctrine(gameState1, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false);
    unitOfWorkArray[4].AddPoliticalPower(-150f).AddSelfFulfillment(-10f).AddLightIndustryEffectiveness(-25f).AddServicesEffectiveness(-25f).AddUnityLevel(25f).AddSpiritualContentment(25f).AddRadicalsPower(-25f).AddLiberalizationLevel(-25f).AddFreedomLevel(20f).AddSpecialServicesLoyalty(15f).AddMilitaryStaffLoyalty(15f).AddFactionLoyalNumByList(gameState1, 5f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }).AddFactionLoyalNumByList(gameState1, -20f, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.NeoTrotskyist,
      Factions.Moderate,
      Factions.Conservative
    });
    conditionsFormatterArray1[5].AddReserveCondition(gameState1, 75, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).HasFactionsDominateByList(gameState1, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray1[5].AddReligionCondition(gameState1, 3, false);
    conditionsFormatterArray1[5].AddReligionCondition(gameState1, 2, false);
    conditionsFormatterArray2[5].GetDoctrineType(gameState1, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1, true).CheckDoctrine(gameState1, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false);
    unitOfWorkArray[5].AddPoliticalPower(-50f);
    unitOfWorkArray[5].AddReserveAction(-75).AddUnityLevel(25f).AddSpiritualContentment(25f).AddRadicalsPower(-25f).AddLiberalizationLevel(-25f).AddFreedomLevel(20f).AddSpecialServicesLoyalty(15f).AddMilitaryStaffLoyalty(15f).AddFactionLoyalNumByList(gameState1, 15f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }).AddFactionLoyalNumByList(gameState1, -20f, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.NeoTrotskyist,
      Factions.Moderate,
      Factions.Conservative
    });
    unitOfWorkArray[6].AddDecisionAvailable(122, true);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 6)
      {
        if (index < 3)
        {
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray1[index].Finalize().Item2;
          if (!conditionsFormatterArray1[index].Finalize().Item1)
            eventDrawInfo.optionsEnabled[index] = false;
        }
        else
        {
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray1[index].Finalize().Item2;
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray2[index].Finalize().Item2;
          if (!conditionsFormatterArray1[index].Finalize().Item1 || !conditionsFormatterArray2[index].Finalize().Item1)
            eventDrawInfo.optionsEnabled[index] = false;
        }
      }
      if (index < 2)
      {
        ref string local = ref eventDrawInfo.optionsNamesAlt[index];
        local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}\n{string.Format(LanguageManager.inst["events", $"events{this.Id}Adds0"], (object) (index == 0 ? 24 : 12))}:</color>\n{textFormatterArray1[index].Finalize()}<color=blue>{LanguageManager.inst["events", "events131Adds1"]}:</color>\n{textFormatterArray2[index].Finalize()}<color=blue>{LanguageManager.inst["buttons_names", "buttons_infl"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
      }
      else
      {
        ref string local = ref eventDrawInfo.optionsNamesAlt[index];
        local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
      }
      if (index < 6)
        unitOfWorkArray[index].AddDecisionComplete(122);
      if (index < 2)
        unitOfWorkArray[index].AddActiveModifies(gameState1, 39, true, level: index + 1, progressToNextLevel: index == 0 ? 24f : 12f);
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    if (!gameState.eventsDone.ContainsKey(131))
      this.MarkEventAsDone(gameState, choice);
    else
      gameState.eventsDone[131].choice = choice;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true));
  }
}
