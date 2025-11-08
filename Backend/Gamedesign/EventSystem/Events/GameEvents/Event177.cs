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

[Event(177)]
public class Event177 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1989, 11, 17),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private string countryName = string.Empty;
  private string parliamentName = string.Empty;
  private string leaderName = string.Empty;
  private string postName = string.Empty;
  private string rulingPartyName = string.Empty;
  private string postCall = string.Empty;
  private int[] result_number = Array.Empty<int>();

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    Country country = gameState.countries[Countries.Panama];
    return PoliticUtils.CheckAllMinisters(gameState) && !this.IfThisEventWasEverDone(gameState) && gameState.countries[Countries.USA].activeInGame && gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO && (double) gameState.AmericanArmyLevel > 70.0 && country.activeInGame && !country.puppetOf.HasValue && country.economyAlliance == Country.EconomyAllianceType.None;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
    this.postCall = MinisterUtils.GetLeaderCallName(gameState, true);
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
      switch (index)
      {
        case 0:
          unitOfWorkArray1[index].AddLiberalizationLevel(5f).AddRadicalsPower(5f);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Panama, -50f);
          unitOfWorkArray1[index].AddCountryBase(gameState, Countries.Panama, Countries.USA, true);
          unitOfWorkArray1[index].AddAmericanArmyLevel(gameState, 3f).AddAmericanArmyLevel(gameState, 3f);
          unitOfWorkArray1[index].AddCountryLiberalization(gameState, 5f, Countries.USSR, true);
          unitOfWorkArray1[index].AddChangePuppetType(gameState, Countries.Panama, Countries.USA, Country.PuppetType.UnderInfluence, change_name2: true);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.ConspiracyTheorist,
            Traits.Voluntarist,
            Traits.Uncompromising
          });
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.Conservative,
            Factions.NationalLiberal
          });
          break;
        case 1:
          conditionsFormatter1.AddReserveCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddKGBLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddKGBPowerCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddReserveAction(-25).AddSpecialServices(-10f).AddCombatability(-10f).AddArmyQuantityLevel(-5f);
          unitOfWorkArray1[index].AddCountryRelations(gameState, -80f, Countries.USA, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Panama, 30f);
          unitOfWorkArray1[index].AddCountryTrade(gameState, Countries.Panama, true);
          unitOfWorkArray1[index].AddCountryRelations(gameState, -25f, Countries.USA);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(5f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.ConspiracyTheorist,
            Traits.Voluntarist,
            Traits.Uncompromising
          });
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.Conservative,
            Factions.NationalLiberal
          });
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
          {
            Factions.Reformist,
            Factions.LiberalDemocracy
          });
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
          {
            Traits.Atlantophile,
            Traits.Compromise,
            Traits.Peaceful,
            Traits.Dissident,
            Traits.Intelligent
          });
          break;
        case 2:
          unitOfWorkArray1[index].AddCountryRelations(gameState, -50f, Countries.USA, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Panama, 10f);
          unitOfWorkArray1[index].AddCountryRelations(gameState, 10f, Countries.Panama);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(10f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.ConspiracyTheorist,
            Traits.Voluntarist,
            Traits.Uncompromising
          });
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, 10f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.Conservative,
            Factions.NationalLiberal
          });
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, -15f, new List<Factions>()
          {
            Factions.Reformist,
            Factions.LiberalDemocracy
          });
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(-15f, new List<Traits>()
          {
            Traits.Atlantophile,
            Traits.Compromise,
            Traits.Peaceful,
            Traits.Dissident,
            Traits.Intelligent
          });
          break;
        case 3:
          textFormatter.AddActiveModifies(gameState, 44, true);
          textFormatter.AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "blue");
          textFormatter.AddIncomeSource(gameState, 15f, needParagraph: true);
          if (gameState.countries[Countries.USA].activeInGame)
          {
            textFormatter.AddAmericanArmyLevel(gameState, -2f, true);
            textFormatter.AddAmericanPopularHappiness(gameState, -2f, true);
            textFormatter.AddAmericanEconomyLevel(gameState, -2f);
          }
          conditionsFormatter1.AddReserveCondition(gameState, 30, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddGeneralsLoyalCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddKGBLoyalCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddKGBPowerCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddCombatabilityCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false);
          conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, false);
          conditionsFormatter2.HasFactionsDominateByList(gameState, new HashSet<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.Conservative,
            Factions.NationalLiberal
          }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true);
          conditionsFormatter2.CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 0, true);
          unitOfWorkArray1[index].AddReserveAction(-30, true);
          if (gameState.Defcon > 1)
            unitOfWorkArray1[index].AddDefcon(-1, true);
          else
            unitOfWorkArray1[index].AddCountryRelations(gameState, -100f, Countries.USA, true, change_name: true);
          unitOfWorkArray1[index].AddArmyQuantityLevel(-10f, true).AddCombatability(15f, true).AddRadicalsPower(20f, true).AddSpecialServices(-20f, true).AddIntelligentsiaLoyalty(-25f, true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Panama, 100f, needParagraph: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState, 100f, Countries.Panama, true);
          unitOfWorkArray1[index].AddChangePuppetType(gameState, Countries.Panama, Countries.USSR, Country.PuppetType.UnderInfluence, change_name2: true);
          if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.COMECON)
            unitOfWorkArray1[index].AddCountryEconomyAlliance(true, gameState, Countries.Panama, Country.EconomyAllianceType.COMECON);
          else
            unitOfWorkArray1[index].AddCountryTrade(gameState, Countries.Panama, true);
          unitOfWorkArray1[index].AddCountryBase(gameState, Countries.Panama, Countries.USSR, true);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(20f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.ConspiracyTheorist,
            Traits.Voluntarist,
            Traits.Uncompromising
          }, true);
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, 20f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.Conservative,
            Factions.NationalLiberal
          }, true);
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, -30f, new List<Factions>()
          {
            Factions.Reformist,
            Factions.LiberalDemocracy
          }, true);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(-30f, new List<Traits>()
          {
            Traits.Atlantophile,
            Traits.Compromise,
            Traits.Peaceful,
            Traits.Dissident,
            Traits.Intelligent
          }, true);
          eventDrawInfo.optionsNamesAlt[index] = textFormatter.Finalize();
          break;
      }
      eventDrawInfo.optionsConditions[index] = this.GenerateConditions(conditionsFormatter1, conditionsFormatter2);
      eventDrawInfo.optionsEnabled[index] = this.CheckConditions(conditionsFormatter1, conditionsFormatter2);
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[index] += this.GenerateOptionsNamesAlt(unitOfWorkArray1[index], unitOfWorkArray2[index]);
      unitOfWorkArray1[index] = this.ConvertDesctiptinonResult(gameState, this.result_number[index], unitOfWorkArray1[index], unitOfWorkArray2[index]);
    }
    unitOfWorkArray1[3].AddActiveModifies(gameState, 44, true);
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    string str = string.Empty;
    if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.COMECON)
      str = string.Format(LanguageManager.inst["events", $"events{this.Id}Adds0"], (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.COMECON), (object) this.countryName);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall, (object) str);
  }

  private UnitOfWork ConvertDesctiptinonResult(
    GameState gameState,
    int number,
    UnitOfWork desc,
    UnitOfWork desc2)
  {
    if (number > 0)
      desc = number == 1 ? desc : desc2;
    return desc;
  }

  private string GenerateConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    string conditions = (string) null;
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2 + secondCondition.Finalize().Item2;
    else if (firstCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2;
    else if (secondCondition.HasConditions)
      conditions = secondCondition.Finalize().Item2;
    return conditions;
  }

  private bool CheckConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      return firstCondition.Finalize().Item1 && secondCondition.Finalize().Item1;
    if (firstCondition.HasConditions)
      return firstCondition.Finalize().Item1;
    return !secondCondition.HasConditions || secondCondition.Finalize().Item1;
  }

  private string GenerateOptionsNamesAlt(UnitOfWork desc, UnitOfWork desc2)
  {
    string optionsNamesAlt = string.Empty;
    if (desc.HasFormattedTexts && desc2.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n<color=blue>{LanguageManager.inst["events", "events77Adds0"]}</color>\n{desc.FinalizeInColor()}\n<color=blue>{LanguageManager.inst["events", "events77Adds1"]}</color>\n{desc2.FinalizeInColor()}\n";
    else if (desc.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n{desc.FinalizeInColor()}";
    else if (desc2.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n{desc2.FinalizeInColor()}";
    return optionsNamesAlt;
  }
}
