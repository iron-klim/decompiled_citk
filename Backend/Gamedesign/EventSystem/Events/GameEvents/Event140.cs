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

[Event(140)]
public class Event140 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1987, 3, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (this.IfThisEventWasEverDone(gameState))
      return false;
    return gameState.doctrines[DoctrineType.FreedomInArt].branch != AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.FreedomInArt].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.FreedomInArt].branch != AbstractDoctrine.DoctrineBranchType.BottomRight;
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
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    conditionsFormatterArray[0].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.LiberalDemocracy,
      Factions.Reformist
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[1].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.Moderate,
      Factions.Reformist,
      Factions.NeoTrotskyist
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[2].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[0].CheckDoctrine(gameState, DoctrineType.ControlOfMedia, AbstractDoctrine.DoctrineBranchType.Central, 0, false);
    conditionsFormatterArray[1].CheckDoctrine(gameState, DoctrineType.ControlOfMedia, AbstractDoctrine.DoctrineBranchType.Top, 0, false);
    conditionsFormatterArray[2].CheckDoctrine(gameState, DoctrineType.ControlOfMedia, AbstractDoctrine.DoctrineBranchType.Top, 1, true);
    conditionsFormatterArray[3].GetDoctrineType(gameState, DoctrineType.ControlOfMedia, AbstractDoctrine.DoctrineBranchType.BottomLeft, 0, true);
    conditionsFormatterArray[3].GetDoctrineType(gameState, DoctrineType.ControlOfMedia, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, true);
    if (conditionsFormatterArray[0].Finalize().Item1 || conditionsFormatterArray[1].Finalize().Item1 || conditionsFormatterArray[2].Finalize().Item1)
      conditionsFormatterArray[3].HasFactionsDominate(gameState, Factions.LiberalDemocracy, false);
    unitOfWorkArray[0].AddFreedomLevel(10f).AddLiberalizationLevel(5f).AddSpiritualContentment(5f).AddRadicalsPower(-5f).AddUnityLevel(-10f).AddEducation(15f).AddIntelligentsiaLoyalty(15f);
    if (gameState.activeModificators.ContainsKey(57))
      unitOfWorkArray[0].AddLevelModifies(gameState, 57, 1, true, "#FF0000");
    if (gameState.activeModificators.ContainsKey(61))
      unitOfWorkArray[0].AddLevelModifies(gameState, 61, 1, true, "#FF0000");
    if (gameState.doctrines[DoctrineType.ControlOfMedia].branch != AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.ControlOfMedia].branch != AbstractDoctrine.DoctrineBranchType.Central)
    {
      if (gameState.doctrines[DoctrineType.FreedomInArt].branch != AbstractDoctrine.DoctrineBranchType.Bottom)
        unitOfWorkArray[0].ChangeDoctrineToOnePoint(gameState, DoctrineType.FreedomInArt, false);
    }
    else
      unitOfWorkArray[0].ChangeDoctrineToOnePoint(gameState, DoctrineType.ControlOfMedia, false);
    unitOfWorkArray[0].AddFactionLoyalNumByList(gameState, 10f, new List<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.LiberalDemocracy,
      Factions.Reformist
    }).AddFactionPowerNumByList(gameState, 5, new List<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.LiberalDemocracy,
      Factions.Reformist
    }).AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative
    }).AddTraitPoliticLoyalityByList(5f, new List<Traits>()
    {
      Traits.Atlantophile,
      Traits.Intelligent,
      Traits.Dissident,
      Traits.GlasnostActivist,
      Traits.Idealist
    }).AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Partocrat
    });
    unitOfWorkArray[1].AddFreedomLevel(5f).AddLiberalizationLevel(2f).AddSpiritualContentment(2.5f).AddRadicalsPower(-2.5f).AddUnityLevel(-5f).AddEducation(7f).AddIntelligentsiaLoyalty(7f).AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.Moderate,
      Factions.Reformist,
      Factions.NeoTrotskyist
    }).AddFactionPowerNumByList(gameState, 5, new List<Factions>()
    {
      Factions.Moderate,
      Factions.Reformist,
      Factions.NeoTrotskyist
    }).AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative
    });
    unitOfWorkArray[2].AddFreedomLevel(-10f).AddLiberalizationLevel(-10f).AddSpiritualContentment(-10f).AddEducation(-10f).AddEducationAccess(-10f).AddIntelligentsiaLoyalty(-10f).AddUnityLevel(5f).AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.Moderate,
      Factions.Reformist,
      Factions.NeoTrotskyist
    }).AddFactionPowerNumByList(gameState, 10, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative
    }).AddFactionLoyalNumByList(gameState, 10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative
    });
    if (gameState.doctrines[DoctrineType.ControlOfMedia].branch != AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.ControlOfMedia].branch != AbstractDoctrine.DoctrineBranchType.Central)
      unitOfWorkArray[2].ChangeDoctrineToOnePoint(gameState, DoctrineType.ControlOfMedia, true);
    else if (gameState.doctrines[DoctrineType.FreedomInArt].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      unitOfWorkArray[2].ChangeDoctrineToOnePoint(gameState, DoctrineType.FreedomInArt, true);
    unitOfWorkArray[3].AddIntelligentsiaLoyalty(-5f).AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.Moderate,
      Factions.Reformist,
      Factions.NeoTrotskyist
    }).AddFactionPowerNumByList(gameState, 5, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative
    }).AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative
    });
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index < 3)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      else if (conditionsFormatterArray[0].Finalize().Item1 || conditionsFormatterArray[1].Finalize().Item1 || conditionsFormatterArray[2].Finalize().Item1)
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
