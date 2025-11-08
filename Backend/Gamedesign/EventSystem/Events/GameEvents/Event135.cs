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

[Event(135)]
public class Event135 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1994, 1, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    List<Country.GovernmentType> governmentTypeList = new List<Country.GovernmentType>()
    {
      Country.GovernmentType.LeftNationalism,
      Country.GovernmentType.ConservativeSocialism,
      Country.GovernmentType.SocialismNationalSpecific,
      Country.GovernmentType.LeftPragmatism
    };
    if (this.IfThisEventWasEverDone(gameState) || (double) gameState.PoliticalPower <= 200.0)
      return false;
    return !gameState.partyStates.Any<KeyValuePair<Factions, MultiPartyClass>>((Func<KeyValuePair<Factions, MultiPartyClass>, bool>) (t => t.Value.nameType == 3)) || gameState.acceptedDecisions.Contains(112 /*0x70*/) || !DoctrineUtils.IsOneParty(gameState) || !governmentTypeList.Contains(gameState.countries[gameState.playerCountry].governmentType.Value) || gameState.activeModificators.ContainsKey(89);
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 7;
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
      conditionsFormatterArray2[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    List<HashSet<Factions>> factionsSetList = new List<HashSet<Factions>>()
    {
      new HashSet<Factions>()
      {
        Factions.Conservative,
        Factions.Moderate,
        Factions.NeoStalinist,
        Factions.Moderate,
        Factions.NeoTrotskyist
      },
      new HashSet<Factions>()
      {
        Factions.NeoTrotskyist,
        Factions.Reformist,
        Factions.LiberalDemocracy,
        Factions.LiberalDemocracy
      },
      new HashSet<Factions>()
      {
        Factions.LiberalDemocracy,
        Factions.NationalLiberal
      },
      new HashSet<Factions>()
      {
        Factions.NeoTrotskyist,
        Factions.Reformist,
        Factions.LiberalDemocracy
      },
      new HashSet<Factions>()
      {
        Factions.NationalLiberal,
        Factions.SocialPatriot,
        Factions.LiberalDemocracy
      },
      new HashSet<Factions>()
      {
        Factions.Reformist,
        Factions.NeoTrotskyist,
        Factions.LiberalDemocracy
      }
    };
    List<List<Factions>> factionsListList1 = new List<List<Factions>>()
    {
      new List<Factions>()
      {
        Factions.Conservative,
        Factions.Moderate
      },
      new List<Factions>(),
      new List<Factions>()
      {
        Factions.LiberalDemocracy,
        Factions.NationalLiberal
      },
      new List<Factions>() { Factions.LiberalDemocracy },
      new List<Factions>()
      {
        Factions.SocialPatriot,
        Factions.NationalLiberal
      },
      new List<Factions>()
    };
    List<List<Factions>> factionsListList2 = new List<List<Factions>>()
    {
      new List<Factions>()
      {
        Factions.Reformist,
        Factions.NeoTrotskyist
      },
      new List<Factions>()
      {
        Factions.LiberalDemocracy,
        Factions.NationalLiberal
      },
      new List<Factions>(),
      new List<Factions>()
      {
        Factions.Reformist,
        Factions.NeoTrotskyist
      },
      new List<Factions>(),
      new List<Factions>()
      {
        Factions.Reformist,
        Factions.NeoTrotskyist,
        Factions.LiberalDemocracy
      }
    };
    List<List<Factions>> factionsListList3 = new List<List<Factions>>()
    {
      new List<Factions>(),
      new List<Factions>()
      {
        Factions.Reformist,
        Factions.NeoTrotskyist
      },
      new List<Factions>(),
      new List<Factions>(),
      new List<Factions>()
      {
        Factions.Conservative,
        Factions.Moderate,
        Factions.Reformist,
        Factions.LiberalDemocracy
      },
      new List<Factions>()
    };
    List<List<Factions>> factionsListList4 = new List<List<Factions>>()
    {
      new List<Factions>(),
      new List<Factions>(),
      new List<Factions>(),
      new List<Factions>()
      {
        Factions.Conservative,
        Factions.Moderate
      },
      new List<Factions>(),
      new List<Factions>()
    };
    List<List<Factions>> factionsListList5 = new List<List<Factions>>()
    {
      new List<Factions>(),
      new List<Factions>()
      {
        Factions.Conservative,
        Factions.Conservative
      },
      new List<Factions>()
      {
        Factions.Reformist,
        Factions.NeoTrotskyist
      },
      new List<Factions>() { Factions.NeoStalinist },
      new List<Factions>(),
      new List<Factions>()
      {
        Factions.SocialPatriot,
        Factions.NeoStalinist,
        Factions.NationalLiberal
      }
    };
    List<List<Factions>> factionsListList6 = new List<List<Factions>>()
    {
      new List<Factions>()
      {
        Factions.LiberalDemocracy,
        Factions.NationalLiberal
      },
      new List<Factions>()
      {
        Factions.SocialPatriot,
        Factions.NeoStalinist
      },
      new List<Factions>()
      {
        Factions.SocialPatriot,
        Factions.NeoStalinist
      },
      new List<Factions>(),
      new List<Factions>(),
      new List<Factions>()
    };
    conditionsFormatterArray1[0].AddDecisionAcceptedCondition(gameState, 112 /*0x70*/, false).AddModifiesActiveCondition(gameState, 89, false);
    conditionsFormatterArray1[2].AddDecisionAcceptedCondition(gameState, 112 /*0x70*/, true).AddModifiesActiveCondition(gameState, 89, true);
    conditionsFormatterArray1[3].AddModifiesActiveCondition(gameState, 53, false);
    conditionsFormatterArray1[4].AddCountryIsInOurCountryCondition(gameState, Countries.Poland, false);
    unitOfWorkArray[5].AddUnityLevel(-5f).AddRadicalsPower(5f).AddLiberalizationLevel(5f).AddSelfFulfillment(-5f).AddSpiritualContentment(-15f).AddReserveAction(15);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index == 1 || index == 3)
      {
        conditionsFormatterArray1[1].AddModifiesActiveCondition(gameState, 46, false);
        conditionsFormatterArray1[1].AddModifiesActiveCondition(gameState, 47, false);
        conditionsFormatterArray1[1].AddModifiesActiveCondition(gameState, 48 /*0x30*/, false);
        if (index == 1)
          conditionsFormatterArray1[1].AddModifiesActiveCondition(gameState, 49, false);
      }
      if (index != 6)
      {
        conditionsFormatterArray1[index].AddPoliticalPowerCondition(gameState, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        conditionsFormatterArray2[index].GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true, true).HasFactionsDominateByList(gameState, factionsSetList[index], 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        unitOfWorkArray[index].AddPoliticalPower(-200f);
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray1[index].Finalize().Item2;
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray2[index].Finalize().Item2;
        if (!conditionsFormatterArray1[index].Finalize().Item1 || !conditionsFormatterArray2[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
        if (factionsListList1[index].Count > 0)
        {
          unitOfWorkArray[index].AddFactionLoyalNumByList(gameState, 20f, factionsListList1[index]);
          unitOfWorkArray[index].AddFactionPowerNumByList(gameState, 30, factionsListList1[index]);
          unitOfWorkArray[index].AddPowerOfPoliticByFactionByList(gameState, 25, factionsListList1[index]);
        }
        if (factionsListList2[index].Count > 0)
        {
          unitOfWorkArray[index].AddFactionLoyalNumByList(gameState, 15f, factionsListList2[index]);
          unitOfWorkArray[index].AddFactionPowerNumByList(gameState, 20, factionsListList2[index]);
          unitOfWorkArray[index].AddPowerOfPoliticByFactionByList(gameState, 20, factionsListList2[index]);
        }
        if (factionsListList3[index].Count > 0)
        {
          unitOfWorkArray[index].AddFactionLoyalNumByList(gameState, 10f, factionsListList3[index]);
          unitOfWorkArray[index].AddFactionPowerNumByList(gameState, 10, factionsListList3[index]);
          unitOfWorkArray[index].AddPowerOfPoliticByFactionByList(gameState, 15, factionsListList3[index]);
        }
        if (factionsListList4[index].Count > 0)
        {
          unitOfWorkArray[index].AddFactionLoyalNumByList(gameState, -10f, factionsListList4[index]);
          unitOfWorkArray[index].AddPowerOfPoliticByFactionByList(gameState, -15, factionsListList4[index]);
        }
        if (factionsListList5[index].Count > 0)
        {
          unitOfWorkArray[index].AddFactionLoyalNumByList(gameState, -15f, factionsListList5[index]);
          unitOfWorkArray[index].AddPowerOfPoliticByFactionByList(gameState, -20, factionsListList5[index]);
        }
        if (factionsListList6[index].Count > 0)
        {
          unitOfWorkArray[index].AddFactionLoyalNumByList(gameState, -20f, factionsListList6[index]);
          unitOfWorkArray[index].AddPowerOfPoliticByFactionByList(gameState, -25, factionsListList6[index]);
        }
      }
      if (index < 6)
        unitOfWorkArray[index].AddDecisionComplete(125);
      else
        unitOfWorkArray[index].AddDecisionAvailable(125, true);
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    if (!this.IfThisEventWasEverDone(gameState))
      this.MarkEventAsDone(gameState, choice);
    else
      gameState.eventsDone[this.Id].choice = choice;
    string positionStringName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) positionStringName, (object) PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter), !gameState.countries[Countries.Poland].activeInGame || gameState.countries[Countries.Poland].puppetType <= Country.PuppetType.EqualState ? (object) "" : (object) LanguageManager.inst["events", "events135Adds0"], (object) PoliticUtils.GetSurname(gameState.gameCharacter, addHyperText: true));
  }
}
