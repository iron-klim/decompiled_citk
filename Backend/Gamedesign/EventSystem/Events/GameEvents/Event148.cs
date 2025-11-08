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

[Event(148)]
public class Event148 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 121,
    startDate = new DateTime(1989, 1, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    Country country = gameState.countries[Countries.Litva];
    if (this.IfThisEventWasEverDone(gameState) || !gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].HasValue || !country.activeInGame || country.puppetType >= Country.PuppetType.PuppetOtherState)
      return false;
    if (country.leaderType == Country.LeaderType.Separatist)
      return true;
    if (country.puppetType != Country.PuppetType.EqualState)
      return false;
    return (double) country.ForeignPolicyVector < 50.0 || (double) country.RelationshipWithPlayer < 50.0;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 4;
    Country country = gameState.countries[Countries.Litva];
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
    conditionsFormatterArray1[0].GetDoctrineType(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false).AddKGBLoyalCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray2[0].AddGeneralsLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true);
    if (country.puppetType == Country.PuppetType.EqualState && gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Top)
      unitOfWorkArray[0].AddChangePuppetType(gameState, Countries.Litva, Countries.USSR, gameState.doctrines[DoctrineType.StateStructure].number == 2 ? Country.PuppetType.Autonomy : Country.PuppetType.InnerState);
    if (country.leaderType == Country.LeaderType.Separatist)
      unitOfWorkArray[0].AddChangeLeaderType(gameState, Countries.Litva, Country.LeaderType.Loyal);
    unitOfWorkArray[0].AddPoliticalPower(-50f).AddSpecialServices(-10f).AddCountryRelations(gameState, 25f, Countries.Litva, change_name: true).AddDiplomacyVector(gameState, Countries.Litva, 25f, change_name: true);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      unitOfWorkArray[0].AddCountryMilitaryAllianceRels(gameState, -5f, Country.MilitaryAllianceType.NATO);
    unitOfWorkArray[0].AddSubjectDipVector(gameState, Countries.USSR, 5f, cou2: Countries.Litva).AddSubjectRels(gameState, Countries.USSR, -5f, cou2: Countries.Litva);
    if (gameState.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.homeLand == Countries.Litva)))
      unitOfWorkArray[0].AddSubjectPoliticLoyality(gameState, -15f, Countries.Litva).AddSubjectPoliticPower(gameState, -10f, Countries.Litva);
    unitOfWorkArray[0].AddTraitPoliticLoyalityByList(10f, new List<Traits>()
    {
      Traits.Uncompromising,
      Traits.StrongArm,
      Traits.Voluntarist
    }).AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
    {
      Traits.Chauvinist,
      Traits.Dissident,
      Traits.Intelligent,
      Traits.Compromise,
      Traits.Peaceful
    });
    conditionsFormatterArray1[1].AddCountryIsInOurCountryCondition(gameState, Countries.Belorussia, true);
    conditionsFormatterArray1[1].CheckDoctrine(gameState, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Top, 0, true);
    conditionsFormatterArray1[1].AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray2[1].GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true);
    conditionsFormatterArray2[1].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[1].AddCountryInCountry(gameState, Countries.Litva, Countries.USSR, false, Country.LeaderType.Separatist);
    unitOfWorkArray[1].AddRegionsCountryToCountry(gameState, Regions.Druskininkai, Countries.Belorussia, change_name: true, change_name2: true);
    unitOfWorkArray[1].AddRegionsCountryToCountry(gameState, Regions.Vilnus, Countries.Belorussia, gameState.countries[Countries.Belorussia].puppetType < Country.PuppetType.PuppetOtherState, change_name: true, change_name2: true);
    unitOfWorkArray[1].AddPoliticalPower(-100f);
    unitOfWorkArray[1].AddUnityLevel(-5f).AddRadicalsPower(5f);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      unitOfWorkArray[1].AddCountryMilitaryAllianceRels(gameState, -10f, Country.MilitaryAllianceType.NATO);
    unitOfWorkArray[1].AddSubjectDipVector(gameState, Countries.USSR, -5f, cou2: Countries.Litva).AddSubjectRels(gameState, Countries.USSR, -10f, cou2: Countries.Litva);
    unitOfWorkArray[1].AddFactionLoyalNumByList(gameState, 10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.NationalLiberal
    });
    unitOfWorkArray[1].AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.Moderate,
      Factions.Reformist,
      Factions.LiberalDemocracy
    });
    conditionsFormatterArray1[2].AddPoliticalPowerCondition(gameState, 75, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (gameState.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.homeLand == Countries.Litva)))
      unitOfWorkArray[2].AddSubjectPoliticLoyality(gameState, -10f, Countries.Litva).AddSubjectPoliticPower(gameState, -10f, Countries.Litva);
    unitOfWorkArray[2].AddCountryRelations(gameState, -15f, Countries.Litva, change_name: true).AddDiplomacyVector(gameState, Countries.Litva, 30f, change_name: true);
    unitOfWorkArray[2].AddPoliticalPower(-75f);
    unitOfWorkArray[3].AddCountryRelations(gameState, -10f, Countries.Litva, change_name: true).AddDiplomacyVector(gameState, Countries.Litva, -15f, change_name: true);
    unitOfWorkArray[3].AddSubjectDipVector(gameState, Countries.USSR, -15f, cou2: Countries.Litva).AddSubjectRels(gameState, Countries.USSR, -15f, cou2: Countries.Litva);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 3)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray1[index].Finalize().Item2;
        if (!conditionsFormatterArray1[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      if (index < 2)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray2[index].Finalize().Item2;
        if (!conditionsFormatterArray2[index].Finalize().Item1)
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
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetCountryName(gameState, Countries.Litva, true, true), (object) HighCouncilUtils.GetOfficialParliamentName(gameState, 4), (object) PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true));
  }
}
