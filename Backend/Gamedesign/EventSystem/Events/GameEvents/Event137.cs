using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.TechnologiesSystem.Technologies;
using Backend.Gamedesign.TechnologiesSystem.Utils;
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

[Event(137)]
public class Event137 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1986, 10, 7),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private bool[] uslovie = new bool[5];
  private int num;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && gameState.countries[Countries.USA].activeInGame;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    this.num = -1;
    if (gameState1.currentWars.ContainsKey(Wars.AfganWar) && (gameState1.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.TopLeft || gameState1.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.TopRight))
      this.num = 0;
    else if (gameState1.currentWars.ContainsKey(Wars.AfganWar))
      this.num = 1;
    else if (gameState1.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.TopLeft || gameState1.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.TopRight)
      this.num = 2;
    int num = !gameState1.eventsDone.ContainsKey(47) || gameState1.eventsDone[47].choice != 0 ? 1 : 0;
    eventDrawInfo.optionsCount = this.num >= 0 ? 5 : 4;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true), this.num >= 0 ? (object) LanguageManager.inst["events", $"events{this.Id}USA{this.num}"] : (object) "");
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index1 = 0; index1 < eventDrawInfo.optionsCount; ++index1)
    {
      unitOfWorkArray1[index1] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index1] = UnitOfWork.StartCreation();
      conditionsFormatterArray[index1] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index1] = true;
      eventDrawInfo.optionsNames[index1] = LanguageManager.inst["events", index1 <= 0 || index1 >= 4 ? $"events{this.Id}Answer{index1}var{(index1 < 4 ? num : this.num)}" : $"events{this.Id}Answer{index1}"];
      switch (index1)
      {
        case 0:
          conditionsFormatterArray[index1].AddTechCondition(gameState1, ScienceTree.SpaceProgram, 2, true);
          unitOfWorkArray1[index1].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", $"events{this.Id}Adds0"], "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
          {
            if (gameState2.activeModificators.ContainsKey(26))
              gameState2.activeModificators.Remove(26);
            if (gameState2.activeModificators.ContainsKey(27))
              gameState2.activeModificators.Remove(27);
            if (gameState2.activeDecisions.ContainsKey(28))
              gameState2.activeDecisions[28].enabled = false;
            for (int index2 = 24; index2 < 28; ++index2)
            {
              if (gameState2.acceptedDecisions.Contains(index2))
                gameState2.acceptedDecisions.Remove(index2);
            }
            AbstractTechnology technology = TechnologiesManager.inst.GetTechnology(ScienceTree.SpaceProgram);
            for (int number = 0; number < 4; ++number)
            {
              if (gameState2.technologies[ScienceTree.SpaceProgram][number].state == TechnologyStatus.TechnologyState.Completed || gameState2.technologies[ScienceTree.SpaceProgram][number].state == TechnologyStatus.TechnologyState.InProgess)
              {
                if (gameState2.technologies[ScienceTree.SpaceProgram][number].state == TechnologyStatus.TechnologyState.InProgess)
                  technology.CancelResearch(number, gameState2);
                else
                  technology.DeleteResearch(number, gameState2);
              }
            }
          }));
          unitOfWorkArray1[index1].AddCountryRelations(gameState1, 30f, Countries.USA, change_name: true).AddCountryZoneRelations(5f).AddCountryLiberalization(gameState1, 15f, Countries.USSR, true).AddMilitaryStaffLoyalty(-30f).AddCombatability(-15f).AddWarheadsQuantity(-20f).AddAmericanArmyLevel(gameState1, -25f).AddArmyLoyalty(-5f).AddFactionLoyalNumByList(gameState1, 5f, new List<Factions>()
          {
            Factions.NeoTrotskyist,
            Factions.Reformist,
            Factions.LiberalDemocracy
          }).AddFactionLoyalNumByList(gameState1, -5f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.NationalLiberal
          }).AddTraitPoliticLoyalityByList(5f, new List<Traits>()
          {
            Traits.Peaceful,
            Traits.Atlantophile,
            Traits.Dissident,
            Traits.Compromise,
            Traits.Economical,
            Traits.Intelligent
          }).AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.ConspiracyTheorist,
            Traits.Uncompromising,
            Traits.NuclearScientist
          });
          break;
        case 1:
          conditionsFormatterArray[index1].CheckDoctrine(gameState1, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 0, false);
          unitOfWorkArray1[index1].AddCountryLiberalization(gameState1, 15f, Countries.USSR, true).AddSpecialServicesLoyalty(-5f).AddCombatability(-5f).AddAmericanArmyLevel(gameState1, -5f).AddAmericanEconomyLevel(gameState1, 5f).AddRadicalsPower(-5f).AddIntelligentsiaLoyalty(5f).AddWarheadsQuantity(-10f).AddCountryRelations(gameState1, 10f, Countries.USA, change_name: true).AddFactionLoyalNumByList(gameState1, 5f, new List<Factions>()
          {
            Factions.NeoTrotskyist,
            Factions.Reformist,
            Factions.LiberalDemocracy
          }).AddFactionLoyalNumByList(gameState1, -5f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.NationalLiberal
          }).AddTraitPoliticLoyalityByList(5f, new List<Traits>()
          {
            Traits.Peaceful,
            Traits.Atlantophile,
            Traits.Dissident,
            Traits.Compromise,
            Traits.Economical,
            Traits.Intelligent
          }).AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.ConspiracyTheorist,
            Traits.Uncompromising,
            Traits.NuclearScientist
          });
          unitOfWorkArray2[index1].AddRadicalsPower(5f).AddIntelligentsiaLoyalty(-5f).AddCountryRelations(gameState1, -5f, Countries.USA, change_name: true);
          break;
        case 2:
          unitOfWorkArray1[index1].AddCountryLiberalization(gameState1, 15f, Countries.USSR, true).AddMilitaryStaffLoyalty(-5f).AddAmericanArmyLevel(gameState1, -5f).AddAmericanEconomyLevel(gameState1, 5f).AddRadicalsPower(-5f).AddIntelligentsiaLoyalty(5f).AddCountryZoneRelations(3f).AddCountryRelations(gameState1, 10f, Countries.USA, change_name: true).AddCombatability(-5f).AddWarheadsQuantity(-5f).AddFactionLoyalNumByList(gameState1, -5f, new List<Factions>()
          {
            Factions.NeoTrotskyist,
            Factions.Reformist,
            Factions.LiberalDemocracy
          }).AddFactionLoyalNumByList(gameState1, 5f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.NationalLiberal
          }).AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
          {
            Traits.Peaceful,
            Traits.Atlantophile,
            Traits.Dissident,
            Traits.Compromise,
            Traits.Economical,
            Traits.Intelligent
          }).AddTraitPoliticLoyalityByList(5f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.ConspiracyTheorist,
            Traits.Uncompromising,
            Traits.NuclearScientist
          });
          unitOfWorkArray2[index1].AddRadicalsPower(5f).AddIntelligentsiaLoyalty(-5f).AddCountryRelations(gameState1, -5f, Countries.USA, change_name: true);
          break;
        case 3:
          unitOfWorkArray1[index1].AddRadicalsPower(3f).AddSpecialServicesLoyalty(5f).AddIntelligentsiaLoyalty(-5f).AddMilitaryStaffLoyalty(5f).AddFactionLoyalNumByList(gameState1, -10f, new List<Factions>()
          {
            Factions.NeoTrotskyist,
            Factions.Reformist,
            Factions.LiberalDemocracy
          }).AddFactionLoyalNumByList(gameState1, 10f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.NationalLiberal
          }).AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
          {
            Traits.Peaceful,
            Traits.Atlantophile,
            Traits.Dissident,
            Traits.Compromise,
            Traits.Economical,
            Traits.Intelligent
          }).AddTraitPoliticLoyalityByList(10f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.ConspiracyTheorist,
            Traits.Uncompromising,
            Traits.NuclearScientist
          });
          break;
        case 4:
          switch (this.num)
          {
            case 0:
              if (gameState1.doctrines[DoctrineType.MigrationPolicy].branch != AbstractDoctrine.DoctrineBranchType.TopRight || gameState1.doctrines[DoctrineType.MigrationPolicy].number != 0)
                unitOfWorkArray1[index1].AddChangeDoctrine(gameState1, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.TopRight, 0);
              else
                unitOfWorkArray1[index1].AddChangeDoctrine(gameState1, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.Central, 0);
              unitOfWorkArray1[index1].AddWarMoraleToOurSide(gameState1, -5, Wars.AfganWar).AddCountryRelations(gameState1, -15f, Countries.Afghanistan, change_name: true);
              if (gameState1.countries[Countries.China].activeInGame)
                unitOfWorkArray1[index1].AddCountryRelations(gameState1, 5f, Countries.China, change_name: true);
              if (gameState1.countries[Countries.USA].activeInGame)
                unitOfWorkArray1[index1].AddCountryRelations(gameState1, 15f, Countries.USA, change_name: true);
              unitOfWorkArray1[index1].AddTraitPoliticLoyalityByList(10f, new List<Traits>()
              {
                Traits.Atlantophile,
                Traits.Compromise,
                Traits.Peaceful,
                Traits.Dissident
              });
              unitOfWorkArray1[index1].AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
              {
                Traits.StrongArm,
                Traits.Atlantophobe
              });
              unitOfWorkArray1[index1].AddMilitaryStaffLoyalty(-15f);
              continue;
            case 1:
              unitOfWorkArray1[index1].AddWarMoraleToOurSide(gameState1, -5, Wars.AfganWar).AddCountryRelations(gameState1, -15f, Countries.Afghanistan, change_name: true);
              unitOfWorkArray1[index1].AddWarMoraleToOurSide(gameState1, -5, Wars.AfganWar).AddCountryRelations(gameState1, -15f, Countries.Afghanistan, change_name: true);
              if (gameState1.countries[Countries.China].activeInGame)
                unitOfWorkArray1[index1].AddCountryRelations(gameState1, 5f, Countries.China, change_name: true);
              if (gameState1.countries[Countries.USA].activeInGame)
                unitOfWorkArray1[index1].AddCountryRelations(gameState1, 15f, Countries.USA, change_name: true);
              unitOfWorkArray1[index1].AddTraitPoliticLoyalityByList(10f, new List<Traits>()
              {
                Traits.Atlantophile,
                Traits.Compromise,
                Traits.Peaceful,
                Traits.Dissident
              });
              unitOfWorkArray1[index1].AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
              {
                Traits.StrongArm,
                Traits.Atlantophobe
              });
              unitOfWorkArray1[index1].AddMilitaryStaffLoyalty(-15f);
              continue;
            case 2:
              if (gameState1.doctrines[DoctrineType.MigrationPolicy].branch != AbstractDoctrine.DoctrineBranchType.TopRight || gameState1.doctrines[DoctrineType.MigrationPolicy].number != 0)
              {
                unitOfWorkArray1[index1].AddChangeDoctrine(gameState1, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.TopRight, 0);
                continue;
              }
              unitOfWorkArray1[index1].AddChangeDoctrine(gameState1, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.Central, 0);
              continue;
            default:
              continue;
          }
      }
    }
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index == 0)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      if (index > 0 && index < 3)
      {
        eventDrawInfo.optionsNamesAlt[index] = $"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}\n</color>";
        ref string local1 = ref eventDrawInfo.optionsNamesAlt[index];
        local1 = $"{local1}<color=blue>{LanguageManager.inst["events", "events77Adds0"]}\n";
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsNamesAlt[index] += unitOfWorkArray1[index].FinalizeInColor();
        ref string local2 = ref eventDrawInfo.optionsNamesAlt[index];
        local2 = $"{local2}\n<color=blue>{LanguageManager.inst["events", "events77Adds1"]}\n";
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsNamesAlt[index] += unitOfWorkArray2[index].FinalizeInColor();
      }
      else
      {
        ref string local = ref eventDrawInfo.optionsNamesAlt[index];
        local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray1[index].FinalizeInColor()}";
      }
    }
    this.uslovie[1] = gameState1.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState1.Defcon > 3 || gameState1.Defcon == 5;
    this.uslovie[2] = gameState1.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Bottom || gameState1.Defcon == 5 || (double) gameState1.AmericanArmyLevel + (double) gameState1.AmericanEconomyLevel < 90.0;
    unitOfWorkArray1[1] = this.uslovie[1] ? unitOfWorkArray1[1] : unitOfWorkArray2[1];
    unitOfWorkArray1[2] = this.uslovie[2] ? unitOfWorkArray1[2] : unitOfWorkArray2[2];
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    int choice1 = 0;
    switch (choice)
    {
      case 0:
        choice1 = 0;
        break;
      case 1:
        choice1 = this.uslovie[1] ? 1 : 2;
        break;
      case 2:
        choice1 = this.uslovie[2] ? 3 : 4;
        break;
      case 3:
        choice1 = 5;
        break;
      case 4:
        choice1 = 6 + this.num;
        break;
    }
    this.MarkEventAsDone(gameState, choice1);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice1}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true));
  }
}
