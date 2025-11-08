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

[Event(132)]
public class Event132 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1992, 4, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private string partyPolandName = "";
  private string newPolandName = "";
  private string GER_name = "";
  private string SLOV_name = "";

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    List<Country.GovernmentType> governmentTypeList = new List<Country.GovernmentType>()
    {
      Country.GovernmentType.LiberalConservative,
      Country.GovernmentType.PopulistConservative,
      Country.GovernmentType.RightPopulism,
      Country.GovernmentType.ReactonaryAuthoritarian,
      Country.GovernmentType.MarketAuthoritarian,
      Country.GovernmentType.LiberalCorporativism,
      Country.GovernmentType.LiberalProgressive,
      Country.GovernmentType.ClassicalLiberalism,
      Country.GovernmentType.Centrism
    };
    return !this.IfThisEventWasEverDone(gameState) && gameState.countries[Countries.USA].activeInGame && gameState.countries[Countries.FRG].activeInGame && gameState.countries[Countries.Poland].activeInGame && gameState.countries[Countries.Poland].militaryAlliance == Country.MilitaryAllianceType.WarsawPact && !governmentTypeList.Contains(gameState.countries[Countries.Poland].governmentType.Value) && gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].HasValue && gameState.politicPositions[PoliticPosition.MinisterOfDefense].HasValue;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 9;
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
    this.partyPolandName = CountryUtils.GetPartyName(gameState1, Countries.Poland, gameState1.countries[Countries.Poland].rulingPartyName).Item2;
    this.newPolandName = CountryUtils.GetCountryName(gameState1, Countries.Poland);
    Country p = gameState1.countries[Countries.Poland];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray1[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      conditionsFormatterArray2[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    conditionsFormatterArray1[0].HasFactionsDominateByList(gameState1, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState1, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).GetDoctrineType(gameState1, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, false).AddKGBLoyalCondition(gameState1, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState1, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[0].AddCountryLiberalization(gameState1, -25f, Countries.Poland).AddLiberalizationLevel(5f);
    if (gameState1.countries[Countries.USA].activeInGame)
      unitOfWorkArray[0].AddAmericanPopularHappiness(gameState1, 5f);
    unitOfWorkArray[0].AddCountryLiberalization(gameState1, 15f, Countries.USSR, true, cou2: Countries.Poland).AddFactionLoyalNumByList(gameState1, 5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }).AddFactionLoyalNumByList(gameState1, -7f, new List<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.Moderate
    });
    unitOfWorkArray[0].AddCountryIdeology(gameState1, Countries.Poland, Country.GovernmentType.MarketAuthoritarian).AddCountryRelations(gameState1, 100f, Countries.Poland).AddCountryLiberalization(gameState1, -100f, Countries.Poland);
    conditionsFormatterArray1[1].AddReserveCondition(gameState1, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[1].AddReserveAction(-100).AddCountryRelations(gameState1, 100f, Countries.Poland).AddSpecialServices(-25f).AddCountryLiberalization(gameState1, -25f, Countries.USSR, true, cou2: Countries.Poland).AddCountryLiberalization(gameState1, -100f, Countries.Poland);
    if (gameState1.countries[Countries.Poland].puppetType != Country.PuppetType.PuppetOtherState)
      unitOfWorkArray[1].AddChangePuppetType(gameState1, Countries.Poland, Countries.USSR, Country.PuppetType.PuppetOtherState);
    unitOfWorkArray[2].AddCountryRelations(gameState1, -50f, Countries.Poland).AddCountryLiberalization(gameState1, 25f, Countries.USSR, true, cou2: Countries.Poland).AddCountryLiberalization(gameState1, 50f, Countries.Poland).AddCountryIdeology(gameState1, Countries.Poland, Country.GovernmentType.LiberalConservative, true).AddRadicalsPower(5f).AddLiberalizationLevel(5f).AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Uncompromising
    });
    conditionsFormatterArray1[3].AddReserveCondition(gameState1, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState1, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddSovietMilitaryBaseCondition(gameState1, Countries.Poland, true).AddCombatabilityCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddGeneralsLoyalCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.MinisterOfDefense].Value, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).CheckDoctrine(gameState1, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Top, 0, true, true).CheckDoctrine(gameState1, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, true, true).CheckDoctrine(gameState1, DoctrineType.InternationalTreaties, AbstractDoctrine.DoctrineBranchType.Top, 0, true, true).CheckDoctrine(gameState1, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Central, 0, true, true);
    unitOfWorkArray[3].AddCountryInCountry(gameState1, Countries.Poland, Countries.USSR, true, Country.LeaderType.Moderate).AddPoliticalPower(-100f).AddCombatability(-25f).AddReserveAction(-100).AddRadicalsPower(50f).AddCountryEconomyAllianceRels(gameState1, -15f, Country.EconomyAllianceType.COMECON).AddLiberalizationLevel(25f);
    if (gameState1.countries[Countries.Britain].militaryAlliance == Country.MilitaryAllianceType.NATO)
      unitOfWorkArray[3].AddCountryMilitaryAllianceRels(gameState1, -25f, Country.MilitaryAllianceType.NATO);
    unitOfWorkArray[3].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      p.economyAlliance = Country.EconomyAllianceType.None;
      p.trade = false;
      p.militaryAlliance = Country.MilitaryAllianceType.None;
      this.ClearDiplomacyButtonsForCountry(gameState2, Countries.Poland);
    }));
    unitOfWorkArray[4].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState3, gameRules, gameScenario) =>
    {
      p.economyAlliance = Country.EconomyAllianceType.None;
      p.trade = false;
      p.militaryAlliance = Country.MilitaryAllianceType.None;
      p.puppetOf = new Countries?();
      p.puppetType = Country.PuppetType.None;
      this.ClearDiplomacyButtonsForCountry(gameState3, Countries.Poland);
    }));
    unitOfWorkArray[5].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState4, gameRules, gameScenario) => this.ClearDiplomacyButtonsForCountry(gameState4, Countries.Poland)));
    conditionsFormatterArray2[3].GetDoctrineType(gameState1, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true, true).HasFactionsDominateByList(gameState1, new HashSet<Factions>()
    {
      Factions.Moderate,
      Factions.NeoStalinist,
      Factions.Conservative
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray1[4].AddReserveCondition(gameState1, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState1, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).CheckDoctrine(gameState1, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 1, true, true).CheckDoctrine(gameState1, DoctrineType.InternationalTreaties, AbstractDoctrine.DoctrineBranchType.Central, 0, true, true).CheckDoctrine(gameState1, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Top, 0, true, true).AddSovietMilitaryBaseCondition(gameState1, Countries.Poland, true).AddCombatabilityCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddGeneralsLoyalCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddMilitaryAllianceCondition(gameState1, Countries.USSR, true, Country.MilitaryAllianceType.WarsawPact).GetDoctrineType(gameState1, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false, true).GetDoctrineType(gameState1, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, false, true);
    conditionsFormatterArray2[4].GetDoctrineType(gameState1, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true, true).HasFactionsDominateByList(gameState1, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[4].AddCountryOnMap(gameState1, Countries.Poland, false);
    List<Countries> evils = new List<Countries>()
    {
      gameState1.regionsStorage[Regions.MainRussia]
    };
    Countries countries1 = gameState1.regionsStorage[Regions.MainDDR];
    if (gameState1.countries[countries1].activeInGame)
    {
      conditionsFormatterArray1[4].AddMilitaryAllianceCondition(gameState1, countries1, true, Country.MilitaryAllianceType.WarsawPact);
      unitOfWorkArray[4].AddRegionsCountryToCountry(gameState1, Regions.Silezia, countries1, add_text: false).AddRegionsCountryToCountry(gameState1, Regions.Silezia, countries1, add_text: false).AddRegionsCountryToCountry(gameState1, Regions.Pomerania, countries1, add_text: false).AddRegionsCountryToCountry(gameState1, Regions.Kashubia, countries1, add_text: false);
      evils.Add(countries1);
      this.GER_name = CountryUtils.GetCountryName(gameState1, countries1, true);
    }
    if (gameState1.countries[Countries.Czechoslovakia].activeInGame)
    {
      conditionsFormatterArray1[4].AddMilitaryAllianceCondition(gameState1, Countries.Czechoslovakia, true, Country.MilitaryAllianceType.WarsawPact);
      unitOfWorkArray[4].AddRegionsCountryToCountry(gameState1, Regions.WestPolandLemki, Countries.Czechoslovakia, add_text: false).AddRegionsCountryToCountry(gameState1, Regions.EastPolandLemki, Countries.Czechoslovakia, add_text: false);
      evils.Add(Countries.Czechoslovakia);
      this.SLOV_name = CountryUtils.GetCountryName(gameState1, Countries.Czechoslovakia);
    }
    else if (gameState1.countries[Countries.Slovakia].activeInGame)
    {
      conditionsFormatterArray1[4].AddMilitaryAllianceCondition(gameState1, Countries.Slovakia, true, Country.MilitaryAllianceType.WarsawPact);
      unitOfWorkArray[4].AddRegionsCountryToCountry(gameState1, Regions.WestPolandLemki, Countries.Slovakia, add_text: false).AddRegionsCountryToCountry(gameState1, Regions.EastPolandLemki, Countries.Slovakia, add_text: false);
      evils.Add(Countries.Slovakia);
      this.SLOV_name = CountryUtils.GetCountryName(gameState1, Countries.Slovakia);
    }
    else
    {
      unitOfWorkArray[4].AddRegionsCountryToCountry(gameState1, Regions.WestPolandLemki, gameState1.regionsStorage[Regions.MainRussia], add_text: false).AddRegionsCountryToCountry(gameState1, Regions.EastPolandLemki, gameState1.regionsStorage[Regions.MainRussia], add_text: false);
      this.SLOV_name = CountryUtils.GetCountryName(gameState1, gameState1.playerCountry);
    }
    if (gameState1.countries[Countries.Ukraine].activeInGame)
    {
      Countries? puppetOf = gameState1.countries[Countries.Ukraine].puppetOf;
      Countries countries2 = Countries.USSR;
      if (puppetOf.GetValueOrDefault() == countries2 & puppetOf.HasValue)
      {
        evils.Add(Countries.Ukraine);
        unitOfWorkArray[4].AddRegionsCountryToCountry(gameState1, Regions.Zakerzonia, gameState1.regionsStorage[Regions.MainUkraine], add_text: false);
        goto label_20;
      }
    }
    unitOfWorkArray[4].AddRegionsCountryToCountry(gameState1, Regions.Zakerzonia, gameState1.regionsStorage[Regions.MainRussia], add_text: false);
label_20:
    unitOfWorkArray[4].AddRegionsCountryToCountry(gameState1, Regions.MainPoland, gameState1.regionsStorage[Regions.MainRussia], add_text: false);
    unitOfWorkArray[4].AddPoliticalPower(-150f).AddCombatability(-25f).AddReserveAction(-100);
    unitOfWorkArray[4].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", "events132Adds0"] + ": +50", "#006400")), (Action<GameState, GameRules, GameScenario>) ((gameState5, gameRules, gameScenario) =>
    {
      foreach (Countries key in evils)
        gameState5.countries[key].RelationshipWithPlayer += 50f;
    }));
    if (gameState1.countries[Countries.Britain].militaryAlliance == Country.MilitaryAllianceType.NATO)
      unitOfWorkArray[4].AddCountryMilitaryAllianceRels(gameState1, -40f, Country.MilitaryAllianceType.NATO);
    conditionsFormatterArray1[5].AddReserveCondition(gameState1, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState1, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).CheckDoctrine(gameState1, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, true, true).CheckDoctrine(gameState1, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Central, 0, true, true);
    conditionsFormatterArray2[5].GetDoctrineType(gameState1, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true, true).HasFactionsDominateByList(gameState1, new HashSet<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Moderate,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[5].AddPoliticalPower(-150f).AddReserveAction(-100);
    if (gameState1.countries[Countries.Britain].militaryAlliance == Country.MilitaryAllianceType.NATO)
      unitOfWorkArray[5].AddCountryMilitaryAllianceRels(gameState1, -30f, Country.MilitaryAllianceType.NATO);
    unitOfWorkArray[5].AddCountryOnMap(gameState1, Countries.Lemki, true);
    unitOfWorkArray[5].AddCountryOnMap(gameState1, Countries.Kashubia, true);
    unitOfWorkArray[5].AddCountryOnMap(gameState1, Countries.Silezia, true);
    unitOfWorkArray[3].AddFactionLoyalNumByList(gameState1, 10f, new List<Factions>()
    {
      Factions.Moderate,
      Factions.NeoStalinist,
      Factions.Conservative
    });
    unitOfWorkArray[3].AddFactionLoyalNumByList(gameState1, -10f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.NeoTrotskyist,
      Factions.LiberalDemocracy
    });
    unitOfWorkArray[4].AddFactionLoyalNumByList(gameState1, 10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.NationalLiberal
    });
    unitOfWorkArray[4].AddFactionLoyalNumByList(gameState1, -15f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.NeoTrotskyist,
      Factions.LiberalDemocracy
    });
    unitOfWorkArray[5].AddFactionLoyalNumByList(gameState1, 10f, new List<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Moderate,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    });
    unitOfWorkArray[5].AddFactionLoyalNumByList(gameState1, -15f, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.SocialPatriot,
      Factions.NationalLiberal
    });
    unitOfWorkArray[5].AddRegionsCountryToCountry(gameState1, Regions.WestPolandLemki, Countries.Lemki, add_text: false).AddRegionsCountryToCountry(gameState1, Regions.EastPolandLemki, Countries.Lemki, add_text: false);
    unitOfWorkArray[5].AddRegionsCountryToCountry(gameState1, Regions.Kashubia, Countries.Kashubia, add_text: false).AddRegionsCountryToCountry(gameState1, Regions.Pomerania, Countries.Kashubia, add_text: false);
    unitOfWorkArray[5].AddRegionsCountryToCountry(gameState1, Regions.Silezia, Countries.Silezia, add_text: false);
    unitOfWorkArray[5].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState6, gameRules, gameScenario) =>
    {
      foreach (Countries key in new List<Countries>()
      {
        Countries.Lemki,
        Countries.Silezia,
        Countries.Kashubia
      })
      {
        gameState6.countries[key].economyAlliance = gameState6.countries[gameState6.playerCountry].economyAlliance;
        gameState6.countries[key].militaryAlliance = gameState6.countries[gameState6.playerCountry].militaryAlliance;
        gameState6.countries[key].rulingPartyName = gameState6.countries[gameState6.playerCountry].rulingPartyName;
        gameState6.countries[key].governmentType = gameState6.countries[gameState6.playerCountry].governmentType;
        gameState6.countries[key].puppetOf = new Countries?(gameState6.playerCountry);
        gameState6.countries[key].puppetType = Country.PuppetType.PuppetOtherState;
        gameState6.countries[key].RelationshipWithPlayer = 100f;
        gameState6.countries[key].ForeignPolicyVector = 100f;
        gameState6.countries[key].LiberalizationVector = 0.0f;
      }
    }));
    conditionsFormatterArray1[6].AddKGBPowerCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddAveragePolitburoRelationsToCharacterCondition(gameState1, gameState1.gameCharacter, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState1, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[6].AddCountryIdeology(gameState1, Countries.Poland, Country.GovernmentType.SocialismNationalSpecific).AddCountryParty(gameState1, Countries.Poland, Country.PartyName.LeftPragmatismParty).AddSpecialServices(-5f).AddPoliticalPower(-25f).AddCountryRelations(gameState1, 100f, Countries.Poland).AddCountryLiberalization(gameState1, 25f, Countries.Poland);
    conditionsFormatterArray1[7].AddKGBPowerCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddAveragePolitburoRelationsToCharacterCondition(gameState1, gameState1.gameCharacter, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[7].AddCountryIdeology(gameState1, Countries.Poland, Country.GovernmentType.LeftPragmatism).AddCountryParty(gameState1, Countries.Poland, Country.PartyName.SocialDemocracyParty).AddSpecialServicesLoyalty(-25f).AddPoliticalPower(-50f).AddCountryRelations(gameState1, -25f, Countries.Poland).AddCountryLiberalization(gameState1, -25f, Countries.Poland);
    conditionsFormatterArray1[8].AddKGBPowerCondition(gameState1, 80f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddAveragePolitburoRelationsToCharacterCondition(gameState1, gameState1.gameCharacter, 80f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState1, 75, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[8].AddCountryIdeology(gameState1, Countries.Poland, Country.GovernmentType.ConservativeSocialism).AddCountryParty(gameState1, Countries.Poland, Country.PartyName.LeftNationalismParty).AddSpecialServices(-10f).AddPoliticalPower(-75f).AddCountryRelations(gameState1, 25f, Countries.Poland).AddCountryLiberalization(gameState1, 5f, Countries.Poland);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 2)
      {
        if (index > 2 && index < 6)
        {
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray1[index].Finalize().Item2;
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray2[index].Finalize().Item2;
          if (!conditionsFormatterArray1[index].Finalize().Item1 || !conditionsFormatterArray2[index].Finalize().Item1)
            eventDrawInfo.optionsEnabled[index] = false;
        }
        else
        {
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray1[index].Finalize().Item2;
          if (!conditionsFormatterArray1[index].Finalize().Item1)
            eventDrawInfo.optionsEnabled[index] = false;
        }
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
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) this.partyPolandName, (object) this.newPolandName, (object) this.GER_name, (object) this.SLOV_name, (object) CountryUtils.GetMilitaryAllianceName(gameState, Country.MilitaryAllianceType.WarsawPact, hypertext: true));
  }

  private void ClearDiplomacyButtonsForCountry(GameState gameState, Countries country)
  {
    List<int> intList = new List<int>();
    foreach (int key in gameState.activeDiplomacyButtons.Keys)
    {
      if (gameState.activeDiplomacyButtons[key].ContainsKey(country))
        intList.Add(key);
    }
    foreach (int key in intList)
    {
      gameState.activeDiplomacyButtons[key].Remove(country);
      if (gameState.activeDiplomacyButtons[key].Count == 0)
        gameState.activeDiplomacyButtons.Remove(key);
    }
  }
}
