using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(102)]
public class Event102 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 186,
    startDate = new DateTime(1990, 10, 15),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    int num = 0;
    if (gameState.Defcon == 5)
      ++num;
    if (gameState.doctrines[DoctrineType.InternationalDepartment].branch == AbstractDoctrine.DoctrineBranchType.TopRight)
      ++num;
    if (gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      ++num;
    if ((double) gameState.AmericanArmyLevel > (double) gameState.Combatability * 2.0)
      num += 2;
    else if ((double) gameState.AmericanArmyLevel > (double) gameState.Combatability)
      ++num;
    if ((double) gameState.AmericanEconomyLevel / 10.0 > (double) StatisticUtils.GetIPI(gameState) * 2.0)
      num += 2;
    else if ((double) gameState.AmericanEconomyLevel / 10.0 > (double) StatisticUtils.GetIPI(gameState))
      ++num;
    if ((double) gameState.AmericanPopularHappiness > (double) gameState.UnityLevel * 2.0)
      num += 2;
    else if ((double) gameState.AmericanPopularHappiness > (double) gameState.UnityLevel)
      ++num;
    if (gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame)
        return false;
      return c.Value.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON || c.Value.economyAlliance == Country.EconomyAllianceType.COMECON;
    })).Count<KeyValuePair<Countries, Country>>() < 5)
      ++num;
    if (gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact)).Count<KeyValuePair<Countries, Country>>() < 2)
      ++num;
    if (gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (c.Value.activeInGame)
      {
        Countries? puppetOf = c.Value.puppetOf;
        Countries countries = Countries.USSR;
        if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue && c.Value.puppetType == Country.PuppetType.EqualState)
          return gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Top;
      }
      return false;
    })).Count<KeyValuePair<Countries, Country>>() > 4)
      ++num;
    if (gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (c.Value.activeInGame)
      {
        Countries? puppetOf = c.Value.puppetOf;
        Countries countries = Countries.USSR;
        if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue)
          return c.Value.puppetType > Country.PuppetType.EqualState;
      }
      return false;
    })).Count<KeyValuePair<Countries, Country>>() < 12)
      ++num;
    return !this.IfThisEventWasEverDone(gameState) && !gameState.eventsDone.ContainsKey(103) && gameState.countries[Countries.USA].activeInGame && gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO && num > 10;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 5;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    string str = $"{PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President)} {PoliticUtils.GetPoliticFullName(gameState, gameState.politicPositions[PoliticPosition.President].Value, true)}";
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) gameState.date.Year, (object) str, (object) PoliticUtils.GetPoliticFullName(gameState, gameState.politicPositions[PoliticPosition.President].Value, true), (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray3 = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    float[] numArray1 = new float[5]{ 10f, 5f, 10f, 5f, 5f };
    float[] numArray2 = new float[5]
    {
      -5f,
      -15f,
      -10f,
      -5f,
      -10f
    };
    List<List<Traits>> traitsListList1 = new List<List<Traits>>()
    {
      new List<Traits>()
      {
        Traits.Atlantophile,
        Traits.Dissident,
        Traits.Peaceful,
        Traits.Intelligent
      },
      new List<Traits>()
      {
        Traits.Compromise,
        Traits.Peaceful,
        Traits.StrongArm
      },
      new List<Traits>()
      {
        Traits.Idealist,
        Traits.GlasnostActivist,
        Traits.Dissident,
        Traits.Intelligent
      },
      new List<Traits>()
      {
        Traits.Dissident,
        Traits.Compromise,
        Traits.GlasnostActivist,
        Traits.Atlantophile
      },
      new List<Traits>()
      {
        Traits.Atlantophobe,
        Traits.Maoist,
        Traits.StrongArm,
        Traits.Partocrat
      }
    };
    List<List<Traits>> traitsListList2 = new List<List<Traits>>()
    {
      new List<Traits>()
      {
        Traits.Atlantophile,
        Traits.Maoist,
        Traits.StrongArm,
        Traits.Uncompromising
      },
      new List<Traits>()
      {
        Traits.Chauvinist,
        Traits.Radical,
        Traits.Uncompromising
      },
      new List<Traits>()
      {
        Traits.Maoist,
        Traits.Chauvinist,
        Traits.Partocrat,
        Traits.Technocrat
      },
      new List<Traits>()
      {
        Traits.ConspiracyTheorist,
        Traits.Maoist
      },
      new List<Traits>()
      {
        Traits.Atlantophile,
        Traits.Peaceful,
        Traits.Idealist
      }
    };
    List<List<Factions>> factionsListList1 = new List<List<Factions>>()
    {
      new List<Factions>()
      {
        Factions.Moderate,
        Factions.Reformist,
        Factions.LiberalDemocracy
      },
      new List<Factions>()
      {
        Factions.SocialPatriot,
        Factions.NeoStalinist,
        Factions.Conservative
      },
      new List<Factions>()
      {
        Factions.Reformist,
        Factions.LiberalDemocracy
      },
      new List<Factions>() { Factions.Reformist },
      new List<Factions>()
      {
        Factions.SocialPatriot,
        Factions.NeoStalinist,
        Factions.Conservative
      }
    };
    List<List<Factions>> factionsListList2 = new List<List<Factions>>()
    {
      new List<Factions>()
      {
        Factions.NationalLiberal,
        Factions.SocialPatriot
      },
      new List<Factions>(),
      new List<Factions>()
      {
        Factions.NeoStalinist,
        Factions.Conservative
      },
      new List<Factions>() { Factions.LiberalDemocracy },
      new List<Factions>() { Factions.LiberalDemocracy }
    };
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (traitsListList1[index].Count > 0)
        unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(numArray1[index], traitsListList1[index]);
      if (traitsListList2[index].Count > 0)
        unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(numArray2[index], traitsListList2[index]);
      if (factionsListList2[index].Count > 0)
        unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, -5f, factionsListList2[index]);
      if (factionsListList1[index].Count > 0)
        unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, 5f, factionsListList1[index]);
      if (index != 4)
        unitOfWorkArray1[index].AddIntelligentsiaLoyalty(10f);
    }
    unitOfWorkArray1[0].AddCountryLiberalization(gameState, 10f, Countries.USSR, true).AddCountryRelations(gameState, 25f, Countries.USA, change_name: true).AddCountryZoneRelations(5f).AddMilitaryStaffLoyalty(-25f).AddSpecialServicesLoyalty(-25f);
    unitOfWorkArray1[1].AddSubjectRels(gameState, Countries.USSR, 25f).AddAllSubjectPoliticLoyality(gameState, -15f, Countries.USSR, cou2: Countries.Russia).AddAllSubjectPoliticPower(gameState, -5f, Countries.USSR, cou2: Countries.Russia);
    List<Country.GovernmentType> govtype1 = new List<Country.GovernmentType>()
    {
      Country.GovernmentType.LeftNationalism,
      Country.GovernmentType.ConservativeSocialism,
      Country.GovernmentType.SocialismNationalSpecific,
      Country.GovernmentType.LeftPragmatism,
      Country.GovernmentType.LiberalConservative,
      Country.GovernmentType.PopulistConservative,
      Country.GovernmentType.RightPopulism,
      Country.GovernmentType.ReactonaryAuthoritarian,
      Country.GovernmentType.MarketAuthoritarian
    };
    List<Country.GovernmentType> govtype2 = new List<Country.GovernmentType>()
    {
      Country.GovernmentType.DemocraticSocialism,
      Country.GovernmentType.SocialistReformism,
      Country.GovernmentType.SocialDemocracy,
      Country.GovernmentType.LiberalCorporativism,
      Country.GovernmentType.LiberalProgressive,
      Country.GovernmentType.ClassicalLiberalism,
      Country.GovernmentType.Centrism
    };
    unitOfWorkArray1[2].AddCountryGovTypeRelationsByList(-15f, govtype1).AddCountryGovTypeRelationsByList(15f, govtype2);
    unitOfWorkArray1[3].AddCountryMilitaryAllianceRels(gameState, 25f, Country.MilitaryAllianceType.NATO).AddDiplomacyVectorOfMilitaryAlliance(gameState, 5f, Country.MilitaryAllianceType.NATO);
    unitOfWorkArray1[4].AddIntelligentsiaLoyalty(-20f);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
      if (!conditionsFormatterArray[index].Finalize().Item1)
        eventDrawInfo.optionsEnabled[index] = false;
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray1[index].FinalizeInColor()}";
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    if (choice != 4 && !gameState.eventsDone.ContainsKey(105))
      EventManager.inst.ProccessEventImmediately(gameState, 105, true);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    string str = $"{PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President)} {PoliticUtils.GetPoliticFullName(gameState, gameState.politicPositions[PoliticPosition.President].Value, true)}";
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) gameState.date.Year, (object) str, (object) PoliticUtils.GetPoliticFullName(gameState, gameState.politicPositions[PoliticPosition.President].Value, true), (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }
}
