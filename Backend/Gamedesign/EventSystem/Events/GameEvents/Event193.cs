using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(193)]
public class Event193 : AbstractEvent
{
  private readonly EventInfo _eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = DateTime.MinValue,
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private int[] _resultNumbers = Array.Empty<int>();
  private List<string> _additionalAttributes;
  private Wars warId;
  private string warName = string.Empty;
  private string winnerName = string.Empty;
  private Countries warCountry = Countries.Afghanistan;
  private string leaderCountryName = string.Empty;
  private string addText = string.Empty;

  public override EventInfo EventInfo => this._eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return PoliticUtils.CheckAllMinisters(gameState) && gameState.currentWars.Any<KeyValuePair<Wars, WarInfo>>((Func<KeyValuePair<Wars, WarInfo>, bool>) (c => c.Value.warResultStatus != 0));
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.addText = (string) null;
    int OptionsCount = 1;
    this._resultNumbers = new int[OptionsCount];
    this._additionalAttributes = EventUtils.CreateEventsParametres(gameState);
    this.warId = gameState.currentWars.FirstOrDefault<KeyValuePair<Wars, WarInfo>>((Func<KeyValuePair<Wars, WarInfo>, bool>) (c => c.Value.warResultStatus != 0)).Key;
    WarInfo currentWar = gameState.currentWars[this.warId];
    int num = currentWar.warResultStatus == WarInfo.WarResultStatus.StatusQuo ? 0 : 1;
    this.warName = LanguageManager.inst["wars", $"war{this.warId}"];
    this.winnerName = LanguageManager.inst["war_sides_names", $"war_{this.warId}_side{(currentWar.warResultStatus == WarInfo.WarResultStatus.FirstSideWin ? 1 : 2)}"];
    this._additionalAttributes.Add(this.warName);
    this._additionalAttributes.Add(this.winnerName);
    string eventTitle = EventUtils.FormatTitleDescription(this.Id, (string) null, this._additionalAttributes.ToArray());
    int id = this.Id;
    string[] array = this._additionalAttributes.ToArray();
    string customKey = $"events{this.Id}Desc{num}";
    string[] strArray = array;
    string eventDesc = EventUtils.FormatEventDescription(id, customKey, strArray);
    EventUtils.SetupEventDrawInfo(eventDrawInfo, this.Id, this._eventInfo, OptionsCount, eventTitle, eventDesc);
    List<UnitOfWork[]> descriptionVariants = EventUtils.PrepareDescriptionVariants(5, OptionsCount);
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[OptionsCount];
    for (int index = 0; index < OptionsCount; ++index)
    {
      this._resultNumbers[index] = this.CalculateResultNumber(index, gameState);
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      this.SetupOption(gameState, eventDrawInfo, index, descriptionVariants, unitOfWorkArray[index]);
    }
    return unitOfWorkArray;
  }

  private void SetupOption(
    GameState gameState,
    EventDrawInfo eventDrawInfo,
    int optionIndex,
    List<UnitOfWork[]> descriptionVariants,
    UnitOfWork description)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter3 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    UnitOfWork unitOfWork1 = descriptionVariants[0][optionIndex];
    UnitOfWork unitOfWork2 = descriptionVariants[1][optionIndex];
    UnitOfWork unitOfWork3 = descriptionVariants[2][optionIndex];
    UnitOfWork unitOfWork4 = descriptionVariants[3][optionIndex];
    eventDrawInfo.optionsNames[optionIndex] = EventUtils.FormatOptionName(this.Id, optionIndex, (string) null, this._additionalAttributes.ToArray());
    this.GetWarResult(gameState, this.warId, description);
    eventDrawInfo.optionsConditions[optionIndex] = EventUtils.GenerateConditions(conditionsFormatter1, conditionsFormatter2, conditionsFormatter3);
    eventDrawInfo.optionsEnabled[optionIndex] = (EventUtils.CheckConditions(conditionsFormatter1, conditionsFormatter2, conditionsFormatter3) ? 1 : 0) != 0;
    eventDrawInfo.optionsNamesAlt[optionIndex] = EventUtils.GenerateOptionDescription(descriptionVariants, optionIndex, description);
    EventUtils.FinalizeDescription(descriptionVariants, optionIndex, description, this._resultNumbers);
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    WarEndingInfo endedWar = gameState.endedWars[this.warId];
    this._additionalAttributes.RemoveRange(this._additionalAttributes.Count - 2, 2);
    this._additionalAttributes.Add(CountryUtils.GetPartyName(gameState, this.warCountry, gameState.countries[this.warCountry].rulingPartyName).Item1);
    this._additionalAttributes.Add(this.leaderCountryName);
    this._additionalAttributes.Add(this.addText);
    if (this.warId == Wars.AlgerianWar)
    {
      Countries? puppetOf = gameState.countries[Countries.Algeria].puppetOf;
      Countries countries = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
        gameState.countries[Countries.Algeria].isCoupAvailable = true;
    }
    if (this.warId == Wars.AngolanWar)
    {
      Countries? puppetOf = gameState.countries[Countries.Angola].puppetOf;
      Countries countries = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
        gameState.countries[Countries.Angola].isCoupAvailable = true;
    }
    if (this.warId == Wars.EthiopianWar)
    {
      Countries? puppetOf = gameState.countries[Countries.Ethiopia].puppetOf;
      Countries countries = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
        gameState.countries[Countries.Ethiopia].isCoupAvailable = true;
    }
    if (this.warId == Wars.SomaliWar)
    {
      Countries? puppetOf = gameState.countries[Countries.Somali].puppetOf;
      Countries countries = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
        gameState.countries[Countries.Somali].isCoupAvailable = true;
    }
    EventUtils.ExecuteEventEffects(gameState, this.Id, choice);
    EventUtils.UpdateCountryBoundaries(gameState);
    return EventUtils.FormatEventOutcome(gameState, this.Id, choice, this._resultNumbers, $"events193{this.warId}_{endedWar.warResultStatus}_{endedWar.endingNum}", $"events193{this.warId}_{endedWar.warResultStatus}_{endedWar.endingNum}_Outcome", true, true, this._additionalAttributes.ToArray());
  }

  private int CalculateResultNumber(int choiceIndex, GameState gameState) => 0;

  private void GetWarResult(GameState gameState, Wars war, UnitOfWork description)
  {
    WarInfo currentWar = gameState.currentWars[war];
    Countries firstSideMapCountry = currentWar.firstSideMapCountry;
    Countries secondSideMapCountry = currentWar.secondSideMapCountry;
    Country country1 = gameState.countries[currentWar.firstSideMapCountry];
    Country country2 = gameState.countries[currentWar.secondSideMapCountry];
    bool flag1 = currentWar.firstSideSupporters.Contains(gameState.playerCountry);
    bool flag2 = currentWar.secondSideSupporters.Contains(gameState.playerCountry);
    int message = 0;
    Country.GovernmentType govtype1 = Country.GovernmentType.SocialismNationalSpecific;
    Debug.Log((object) (currentWar.FirstSideBalance > 50));
    int num1 = currentWar.FirstSideBalance > 50 ? 1 : 0;
    bool flag3 = currentWar.FirstSideBalance > 50;
    Debug.Log((object) currentWar.FirstSideBalance);
    switch (war)
    {
      case Wars.AfganWar:
        int choice = gameState.eventsDone.ContainsKey(153) ? gameState.eventsDone[153].choice : 0;
        this.leaderCountryName = LanguageManager.inst["events", $"events191AfganLeaderName{choice}"];
        switch (currentWar.warResultStatus)
        {
          case WarInfo.WarResultStatus.FirstSideWin:
            int num2;
            switch (choice)
            {
              case 0:
                num2 = num1;
                break;
              case 1:
                num2 = 2 + num1;
                break;
              case 2:
                num2 = 4 + num1;
                break;
              case 3:
                num2 = 6 + num1;
                break;
              case 4:
                num2 = 8 + num1;
                break;
              case 5:
                num2 = 10 + num1;
                break;
              default:
                num2 = 0;
                break;
            }
            message = num2;
            Country.GovernmentType governmentType1;
            switch (choice)
            {
              case 0:
                governmentType1 = flag3 ? Country.GovernmentType.SocialismNationalSpecific : Country.GovernmentType.ConservativeSocialism;
                break;
              case 1:
                governmentType1 = flag3 ? Country.GovernmentType.LeftPragmatism : Country.GovernmentType.SocialistReformism;
                break;
              case 2:
                governmentType1 = flag3 ? Country.GovernmentType.SocialistReformism : Country.GovernmentType.ConservativeSocialism;
                break;
              case 3:
                governmentType1 = flag3 ? Country.GovernmentType.ConservativeSocialism : Country.GovernmentType.SocialismNationalSpecific;
                break;
              case 4:
                governmentType1 = flag3 ? Country.GovernmentType.DemocraticSocialism : Country.GovernmentType.PopulistConservative;
                break;
              case 5:
                governmentType1 = flag3 ? Country.GovernmentType.SocialismNationalSpecific : Country.GovernmentType.LeftNationalism;
                break;
              default:
                governmentType1 = govtype1;
                break;
            }
            Country.GovernmentType govtype2 = governmentType1;
            description.AddCountryIdeology(gameState, firstSideMapCountry, govtype2);
            break;
          case WarInfo.WarResultStatus.SecondSideWin:
            message = 0;
            description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.RightPopulism, partyName: new Country.PartyName?(Country.PartyName.RightPopulismParty));
            description.AddEventTimerWithoutText(194, 18, 3);
            if (gameState.countries[Countries.USA].activeInGame && gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
            {
              description.AddChangePuppetType(gameState, firstSideMapCountry, Countries.USA, Country.PuppetType.UnderInfluence);
              if (gameState.countries[firstSideMapCountry].hasBase == Country.BasesType.Soviet)
                description.AddCountryBase(gameState, firstSideMapCountry, Countries.USSR);
              description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 35f, firstSideMapCountry, equal: true);
              break;
            }
            if (country1.puppetOf.HasValue)
            {
              description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
              break;
            }
            break;
          case WarInfo.WarResultStatus.StatusQuo:
            message = flag3 ? 1 : 0;
            Countries? puppetOf1 = country1.puppetOf;
            Countries playerCountry1 = gameState.playerCountry;
            if (!(puppetOf1.GetValueOrDefault() == playerCountry1 & puppetOf1.HasValue))
              description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
            description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LeftPragmatism);
            if (gameState.countries[firstSideMapCountry].hasBase == Country.BasesType.Soviet)
              description.AddCountryBase(gameState, firstSideMapCountry, Countries.USSR);
            description.AddDiplomacyVector(gameState, 60f, firstSideMapCountry, equal: true);
            break;
        }
        break;
      case Wars.KoreanWar:
        switch (currentWar.warResultStatus)
        {
          case WarInfo.WarResultStatus.FirstSideWin:
            description.AddCountryOnMap(gameState, secondSideMapCountry, false);
            description.AddRegionsCountryToCountry(gameState, Regions.MainSouthKorea, firstSideMapCountry);
            if (!flag1)
              message = 0;
            else if (currentWar.FirstSideBalance > 60)
            {
              message = 1;
              govtype1 = Country.GovernmentType.SocialismNationalSpecific;
            }
            else if (currentWar.FirstSideBalance > 40)
            {
              message = 2;
              govtype1 = Country.GovernmentType.RightPopulism;
            }
            else if (currentWar.FirstSideBalance > 20)
            {
              message = 3;
              govtype1 = Country.GovernmentType.LeftNationalism;
            }
            else
            {
              message = 4;
              govtype1 = Country.GovernmentType.SocialistReformism;
            }
            description.AddCountryIdeology(gameState, firstSideMapCountry, govtype1);
            break;
          case WarInfo.WarResultStatus.SecondSideWin:
            description.AddCountryOnMap(gameState, firstSideMapCountry, false);
            description.AddRegionsCountryToCountry(gameState, Regions.MainNorthKorea, secondSideMapCountry);
            if (!flag2)
            {
              if (gameState.countries[Countries.China].activeInGame && gameState.regionsStorage[Regions.MainTaiwan] == Countries.China || gameState.currentWars.ContainsKey(Wars.ChineseWar))
              {
                govtype1 = Country.GovernmentType.LiberalConservative;
                message = 0;
                if (country2.puppetOf.HasValue)
                  description.AddChangePuppetType(gameState, secondSideMapCountry, country2.puppetOf.Value, country2.puppetType, false);
                description.AddCountryRelations(gameState, 50f, secondSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 50f, secondSideMapCountry, equal: true);
                description.AddCountryMilitaryAlliance(true, gameState, secondSideMapCountry, Country.MilitaryAllianceType.OfficialNeutrality);
                if (country2.hasBase == Country.BasesType.American)
                {
                  description.AddCountryBase(gameState, secondSideMapCountry, Countries.USA);
                  this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.KoreanWar}0"];
                }
              }
              else if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
              {
                govtype1 = Country.GovernmentType.MarketAuthoritarian;
                message = 1;
                if (country2.puppetOf.HasValue)
                  description.AddChangePuppetType(gameState, secondSideMapCountry, Countries.USA, Country.PuppetType.PuppetOtherState);
                description.AddCountryRelations(gameState, 20f, secondSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 0.0f, secondSideMapCountry, equal: true);
                if (country2.hasBase != Country.BasesType.American)
                  description.AddCountryBase(gameState, secondSideMapCountry, Countries.USA, true);
              }
              else
              {
                govtype1 = Country.GovernmentType.MarketAuthoritarian;
                message = 2;
                if (country2.puppetOf.HasValue)
                  description.AddChangePuppetType(gameState, secondSideMapCountry, country2.puppetOf.Value, country2.puppetType, false);
                description.AddCountryRelations(gameState, 50f, secondSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 50f, secondSideMapCountry, equal: true);
                if (country2.hasBase == Country.BasesType.American)
                  description.AddCountryBase(gameState, secondSideMapCountry, Countries.USA);
              }
            }
            description.AddCountryIdeology(gameState, secondSideMapCountry, govtype1);
            break;
        }
        break;
      case Wars.NicaraguanWar:
        switch (currentWar.warResultStatus)
        {
          case WarInfo.WarResultStatus.FirstSideWin:
            if (currentWar.FirstSideBalance > 70)
            {
              message = 0;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.ConservativeSocialism, partyName: new Country.PartyName?(Country.PartyName.SocialistParty));
              Countries? puppetOf2 = country1.puppetOf;
              Countries playerCountry2 = gameState.playerCountry;
              if (!(puppetOf2.GetValueOrDefault() == playerCountry2 & puppetOf2.HasValue))
                description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
              if (GameStateManager.inst.GameRules.authoritarian_left.Contains(gameState.countries[Countries.USSR].governmentType.Value))
              {
                description.AddCountryRelations(gameState, 100f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 100f, firstSideMapCountry, equal: true);
                if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.COMECON)
                {
                  this.addText += LanguageManager.inst["events", "events193NicaraguanWarAdds0"];
                  description.AddCountryEconomyAlliance(true, gameState, firstSideMapCountry, Country.EconomyAllianceType.COMECON);
                  break;
                }
                if (country1.trade)
                {
                  description.AddCountryTrade(gameState, firstSideMapCountry, false);
                  break;
                }
                break;
              }
              if (GameStateManager.inst.GameRules.liberal_left.Contains(gameState.countries[Countries.USSR].governmentType.Value))
              {
                description.AddCountryRelations(gameState, 75f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 75f, firstSideMapCountry, equal: true);
                puppetOf2 = country1.puppetOf;
                Countries playerCountry3 = gameState.playerCountry;
                if (!(puppetOf2.GetValueOrDefault() == playerCountry3 & puppetOf2.HasValue))
                  description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
                if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.COMECON)
                {
                  this.addText += LanguageManager.inst["events", "events193NicaraguanWarAdds1"];
                  description.AddCountryEconomyAlliance(true, gameState, firstSideMapCountry, Country.EconomyAllianceType.AssociativeCOMECON);
                  break;
                }
                if (country1.trade)
                {
                  description.AddCountryTrade(gameState, firstSideMapCountry, false);
                  break;
                }
                break;
              }
              description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 50f, firstSideMapCountry, equal: true);
              puppetOf2 = country1.puppetOf;
              Countries playerCountry4 = gameState.playerCountry;
              if (puppetOf2.GetValueOrDefault() == playerCountry4 & puppetOf2.HasValue && country1.puppetOf.HasValue)
                description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, country1.puppetType, false);
              if (country1.economyAlliance != Country.EconomyAllianceType.None)
                description.AddCountryEconomyAlliance(false, gameState, firstSideMapCountry, country1.economyAlliance);
              else if (country1.trade)
                description.AddCountryTrade(gameState, firstSideMapCountry, false);
              this.addText += LanguageManager.inst["events", "events193NicaraguanWarAdds2"];
              break;
            }
            if (currentWar.FirstSideBalance > 30)
            {
              message = 1;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.SocialismNationalSpecific, partyName: new Country.PartyName?(Country.PartyName.SocialistParty));
              description.AddCountryRelations(gameState, 75f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 75f, firstSideMapCountry, equal: true);
              Countries? puppetOf3 = country1.puppetOf;
              Countries playerCountry5 = gameState.playerCountry;
              if (!(puppetOf3.GetValueOrDefault() == playerCountry5 & puppetOf3.HasValue))
                description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
              if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.COMECON)
              {
                this.addText += LanguageManager.inst["events", "events193NicaraguanWarAdds1"];
                description.AddCountryEconomyAlliance(true, gameState, firstSideMapCountry, Country.EconomyAllianceType.AssociativeCOMECON);
                break;
              }
              if (country1.trade)
              {
                description.AddCountryTrade(gameState, firstSideMapCountry, false);
                break;
              }
              break;
            }
            message = 2;
            description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LeftPragmatism, partyName: new Country.PartyName?(Country.PartyName.SocialistParty));
            description.AddCountryRelations(gameState, 75f, firstSideMapCountry, equal: true);
            description.AddDiplomacyVector(gameState, 75f, firstSideMapCountry, equal: true);
            Countries? puppetOf4 = country1.puppetOf;
            Countries playerCountry6 = gameState.playerCountry;
            if (!(puppetOf4.GetValueOrDefault() == playerCountry6 & puppetOf4.HasValue))
              description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
            if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.COMECON)
            {
              this.addText += LanguageManager.inst["events", "events193NicaraguanWarAdds1"];
              description.AddCountryEconomyAlliance(true, gameState, firstSideMapCountry, Country.EconomyAllianceType.AssociativeCOMECON);
              break;
            }
            if (country1.trade)
            {
              description.AddCountryTrade(gameState, firstSideMapCountry, false);
              break;
            }
            break;
          case WarInfo.WarResultStatus.SecondSideWin:
            message = 0;
            description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.MarketAuthoritarian, partyName: new Country.PartyName?(Country.PartyName.None));
            if (gameState.countries[Countries.USA].activeInGame)
            {
              description.AddCountryRelations(gameState, 20f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 0.0f, firstSideMapCountry, equal: true);
              description.AddChangePuppetType(gameState, firstSideMapCountry, Countries.USA, Country.PuppetType.PuppetOtherState);
              break;
            }
            description.AddDiplomacyVector(gameState, 20f, firstSideMapCountry, equal: true);
            Countries? puppetOf5 = country1.puppetOf;
            Countries playerCountry7 = gameState.playerCountry;
            if (puppetOf5.GetValueOrDefault() == playerCountry7 & puppetOf5.HasValue)
            {
              description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, country1.puppetType, false);
              break;
            }
            break;
        }
        break;
      case Wars.IranIraqWar:
        switch (currentWar.warResultStatus)
        {
          case WarInfo.WarResultStatus.FirstSideWin:
            description.AddPLOPower(gameState, 1);
            if (gameState.currentWars.ContainsKey(Wars.AfganWar))
            {
              description.AddWarControlToAllRegions(gameState, 5, Wars.AfganWar, 1);
              description.AddWarMoraleToEnemySide(gameState, -5, Wars.AfganWar);
            }
            if (!gameState.eventsDone.ContainsKey(223))
              description.AddEventTimerWithoutText(223, 12);
            if (!gameState.eventsDone.ContainsKey(221))
              description.AddEventTimerWithoutText(221, 16 /*0x10*/);
            description.AddRegionsCountryToCountry(gameState, Regions.Huzestan, firstSideMapCountry);
            description.AddCountryIdeology(gameState, secondSideMapCountry, Country.GovernmentType.DemocraticSocialism, partyName: new Country.PartyName?(Country.PartyName.None));
            description.AddCountryMilitaryAlliance(true, gameState, secondSideMapCountry, Country.MilitaryAllianceType.OfficialNeutrality);
            if (country2.economyAlliance != Country.EconomyAllianceType.None)
              description.AddCountryEconomyAlliance(false, gameState, secondSideMapCountry, country2.economyAlliance);
            if (country2.underOurSanctions)
              description.AddCountrySanctions(gameState, secondSideMapCountry, false);
            if (GameStateManager.inst.GameRules.authoritarian_left.Contains(gameState.countries[gameState.playerCountry].governmentType.Value) || GameStateManager.inst.GameRules.authoritarian_right.Contains(gameState.countries[gameState.playerCountry].governmentType.Value))
            {
              description.AddCountryRelations(gameState, 75f, secondSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 75f, secondSideMapCountry, equal: true);
            }
            else
            {
              description.AddCountryRelations(gameState, 50f, secondSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 50f, secondSideMapCountry, equal: true);
            }
            if (!flag1)
            {
              message = 0;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LeftNationalism, partyName: new Country.PartyName?(Country.PartyName.LeftNationalismParty));
              if (country1.economyAlliance < Country.EconomyAllianceType.WAFT)
                description.AddCountryEconomyAlliance(false, gameState, firstSideMapCountry, country1.economyAlliance);
              if (country1.trade)
                description.AddCountryTrade(gameState, firstSideMapCountry, false);
              description.AddCountryRelations(gameState, -40f, firstSideMapCountry);
              description.AddDiplomacyVector(gameState, -25f, firstSideMapCountry);
              if (country1.puppetOf.HasValue)
              {
                description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
                break;
              }
              break;
            }
            if (currentWar.FirstSideBalance > 60)
            {
              message = 1;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.SocialismNationalSpecific, partyName: new Country.PartyName?(Country.PartyName.LeftNationalismParty));
              break;
            }
            if (currentWar.FirstSideBalance > 40)
            {
              message = 2;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LeftNationalism, partyName: new Country.PartyName?(Country.PartyName.LeftNationalismParty));
              break;
            }
            message = 3;
            description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.RightPopulism, partyName: new Country.PartyName?(Country.PartyName.LeftNationalismParty));
            break;
          case WarInfo.WarResultStatus.SecondSideWin:
            description.AddHamasPower(gameState, 1);
            description.AddPLOPower(gameState, -1);
            description.AddRegionsCountryToCountry(gameState, Regions.ShiiteIraq, secondSideMapCountry);
            description.AddCountryIdeology(gameState, secondSideMapCountry, country2.governmentType.Value, partyName: new Country.PartyName?(Country.PartyName.None));
            description.AddCountryIdeology(gameState, firstSideMapCountry, country2.governmentType.Value, partyName: new Country.PartyName?(Country.PartyName.None));
            description.AddChangePuppetType(gameState, firstSideMapCountry, secondSideMapCountry, Country.PuppetType.PuppetOtherState);
            if (country1.economyAlliance != Country.EconomyAllianceType.None)
              description.AddCountryEconomyAlliance(false, gameState, firstSideMapCountry, country1.economyAlliance);
            message = flag2 ? (currentWar.SecondSideBalance <= 80 /*0x50*/ ? (currentWar.SecondSideBalance <= 50 ? 3 : 2) : 1) : 0;
            break;
        }
        break;
      case Wars.IsraelWar:
        switch (currentWar.warResultStatus)
        {
          case WarInfo.WarResultStatus.FirstSideWin:
            if (gameState.countries[Countries.Israel].nuclearPower)
              description.AddNuclearPower(gameState, Countries.Israel, false);
            if (!flag1)
            {
              message = 0;
              if (gameState.countries[Countries.Syria].activeInGame && gameState.regionsStorage[Regions.GolanHeights] != Countries.Syria)
                description.AddRegionsCountryToCountry(gameState, Regions.GolanHeights, Countries.Syria);
              UnitOfWork unitOfWork = description;
              GameState gameState1 = gameState;
              List<Regions> regions = new List<Regions>();
              regions.Add(Regions.GazaStrip);
              regions.Add(Regions.Palestina);
              Countries? puppetOf6 = new Countries?();
              Country.PuppetType? puppetType = new Country.PuppetType?(Country.PuppetType.None);
              unitOfWork.AddCountryOnMapWithRegions(gameState1, Countries.Palestina, true, regions, Country.PartyName.LiberalConservativeParty, Country.GovernmentType.LiberalConservative, 75, 50, puppetOf: puppetOf6, puppetType: puppetType);
              if (!gameState.countries[Countries.Iran].puppetOf.HasValue)
              {
                Country.GovernmentType? governmentType2 = gameState.countries[Countries.Iran].governmentType;
                Country.GovernmentType governmentType3 = Country.GovernmentType.ReactonaryAuthoritarian;
                if (governmentType2.GetValueOrDefault() == governmentType3 & governmentType2.HasValue)
                {
                  description.AddChangePuppetType(gameState, Countries.Palestina, Countries.Iran, Country.PuppetType.PuppetOtherState);
                  goto label_435;
                }
              }
              this.addText += LanguageManager.inst["events", "events193IsraelWarAdds0"];
              description.AddCountryMilitaryAlliance(true, gameState, Countries.Palestina, Country.MilitaryAllianceType.OfficialNeutrality);
              description.AddCountryRelations(gameState, 25f, Countries.Palestina, equal: true);
label_435:
              description.AddCountryIdeology(gameState, Countries.Israel, Country.GovernmentType.Centrism, partyName: new Country.PartyName?(Country.PartyName.PopulistConservativeParty));
              break;
            }
            if (currentWar.FirstSideBalance > 80 /*0x50*/)
            {
              message = 4;
              if (gameState.countries[Countries.Syria].activeInGame && gameState.regionsStorage[Regions.GolanHeights] != Countries.Syria)
                description.AddRegionsCountryToCountry(gameState, Regions.GolanHeights, Countries.Syria);
              UnitOfWork unitOfWork = description;
              GameState gameState2 = gameState;
              List<Regions> regions = new List<Regions>();
              regions.Add(Regions.GazaStrip);
              regions.Add(Regions.Palestina);
              Countries? puppetOf7 = new Countries?();
              Country.PuppetType? puppetType = new Country.PuppetType?(Country.PuppetType.None);
              unitOfWork.AddCountryOnMapWithRegions(gameState2, Countries.Palestina, true, regions, Country.PartyName.ReactonaryAuthoritarianParty, Country.GovernmentType.ReactonaryAuthoritarian, 75, 50, puppetOf: puppetOf7, puppetType: puppetType);
              if (!gameState.countries[Countries.Iran].puppetOf.HasValue)
              {
                Country.GovernmentType? governmentType4 = gameState.countries[Countries.Iran].governmentType;
                Country.GovernmentType governmentType5 = Country.GovernmentType.ReactonaryAuthoritarian;
                if (governmentType4.GetValueOrDefault() == governmentType5 & governmentType4.HasValue)
                {
                  description.AddChangePuppetType(gameState, Countries.Palestina, Countries.Iran, Country.PuppetType.PuppetOtherState);
                  goto label_445;
                }
              }
              ModificatorState modificatorState;
              if (gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 2)
              {
                description.AddChangePuppetType(gameState, Countries.Palestina, Countries.USSR, Country.PuppetType.PuppetOtherState);
              }
              else
              {
                description.AddCountryMilitaryAlliance(true, gameState, Countries.Palestina, Country.MilitaryAllianceType.OfficialNeutrality);
                description.AddCountryRelations(gameState, 25f, Countries.Palestina, equal: true);
              }
label_445:
              description.AddCountryIdeology(gameState, Countries.Israel, Country.GovernmentType.RightPopulism, partyName: new Country.PartyName?(Country.PartyName.None));
              this.addText += LanguageManager.inst["events", "events193IsraelWarAdds4"];
              break;
            }
            if (currentWar.FirstSideBalance > 50)
            {
              message = 3;
              if (gameState.countries[Countries.Syria].activeInGame && gameState.regionsStorage[Regions.GolanHeights] != Countries.Syria)
                description.AddRegionsCountryToCountry(gameState, Regions.GolanHeights, Countries.Syria);
              UnitOfWork unitOfWork = description;
              GameState gameState3 = gameState;
              List<Regions> regions = new List<Regions>();
              regions.Add(Regions.GazaStrip);
              regions.Add(Regions.Palestina);
              Countries? puppetOf8 = new Countries?();
              Country.PuppetType? puppetType = new Country.PuppetType?(Country.PuppetType.None);
              unitOfWork.AddCountryOnMapWithRegions(gameState3, Countries.Palestina, true, regions, Country.PartyName.LiberalConservativeParty, Country.GovernmentType.LiberalConservative, 75, 50, puppetOf: puppetOf8, puppetType: puppetType);
              if (!gameState.countries[Countries.Iran].puppetOf.HasValue)
              {
                Country.GovernmentType? governmentType6 = gameState.countries[Countries.Iran].governmentType;
                Country.GovernmentType governmentType7 = Country.GovernmentType.ReactonaryAuthoritarian;
                if (governmentType6.GetValueOrDefault() == governmentType7 & governmentType6.HasValue)
                {
                  description.AddChangePuppetType(gameState, Countries.Palestina, Countries.Iran, Country.PuppetType.PuppetOtherState);
                  this.addText += LanguageManager.inst["events", "events193IsraelWarAdds0"];
                  goto label_455;
                }
              }
              ModificatorState modificatorState;
              if (gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 2)
              {
                description.AddChangePuppetType(gameState, Countries.Palestina, Countries.USSR, Country.PuppetType.PuppetOtherState);
                this.addText += LanguageManager.inst["events", "events193IsraelWarAdds1"];
              }
              else
              {
                description.AddCountryMilitaryAlliance(true, gameState, Countries.Palestina, Country.MilitaryAllianceType.OfficialNeutrality);
                description.AddCountryRelations(gameState, 25f, Countries.Palestina, equal: true);
                this.addText += LanguageManager.inst["events", "events193IsraelWarAdds2"];
              }
label_455:
              description.AddCountryIdeology(gameState, Countries.Israel, Country.GovernmentType.Centrism, partyName: new Country.PartyName?(Country.PartyName.PopulistConservativeParty));
              if (gameState.countries[Countries.Israel].hasBase == Country.BasesType.American)
                description.AddCountryBase(gameState, Countries.Israel, Countries.USA, change_name: true);
              Countries? puppetOf9 = gameState.countries[Countries.Israel].puppetOf;
              Countries countries = Countries.USA;
              if (puppetOf9.GetValueOrDefault() == countries & puppetOf9.HasValue)
                description.AddChangePuppetType(gameState, Countries.Israel, Countries.USA, country2.puppetType, false, change_name2: true);
              this.addText += LanguageManager.inst["events", "events193IsraelWarAdds3"];
              break;
            }
            if (currentWar.FirstSideBalance > 20)
            {
              message = 2;
              if (gameState.countries[Countries.Syria].activeInGame && gameState.regionsStorage[Regions.GolanHeights] != Countries.Syria)
              {
                description.AddIncomeSource(gameState, 15f, true, IncomeSource.Oil);
                description.AddRegionsCountryToCountry(gameState, Regions.GolanHeights, Countries.Syria);
              }
              description.AddCountryOnMap(gameState, Countries.Israel, false);
              description.AddCountryOnMapWithRegions(gameState, Countries.UnitedIsraelAndPalestina, true, gameState.regionsStorage[Countries.Israel].ToList<Regions>(), governmentType: Country.GovernmentType.SocialismNationalSpecific, dip_vector: 75, relations: 75, puppetOf: new Countries?(gameState.playerCountry), puppetType: new Country.PuppetType?(Country.PuppetType.UnderInfluence));
              if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.COMECON)
              {
                description.AddCountryEconomyAlliance(true, gameState, Countries.UnitedIsraelAndPalestina, Country.EconomyAllianceType.COMECON);
                break;
              }
              break;
            }
            message = 1;
            description.AddCountryBase(gameState, Countries.Palestina, Countries.USSR, true, true);
            description.AddCountryOnMap(gameState, Countries.Israel, false);
            if (gameState.countries[Countries.USSR].militaryAlliance != Country.MilitaryAllianceType.None)
              description.AddCountryMilitaryAllianceRels(gameState, -50f, gameState.countries[Countries.USSR].militaryAlliance);
            description.AddCountryZoneRelations(-25f);
            description.AddCountryZoneRelations(-25f, Country.ZoneType.NorthAmerica);
            description.AddCountryOnMapWithRegions(gameState, Countries.Palestina, true, gameState.regionsStorage[Countries.Israel].ToList<Regions>(), governmentType: Country.GovernmentType.LeftNationalism, dip_vector: 75, relations: 75, puppetOf: new Countries?(gameState.playerCountry), puppetType: new Country.PuppetType?(Country.PuppetType.PuppetOtherState));
            if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.COMECON)
            {
              description.AddCountryEconomyAlliance(true, gameState, Countries.USSR, Country.EconomyAllianceType.COMECON);
              break;
            }
            break;
          case WarInfo.WarResultStatus.SecondSideWin:
            if (!flag2)
            {
              message = 0;
              description.AddCountryIdeology(gameState, Countries.Israel, Country.GovernmentType.RightPopulism, partyName: new Country.PartyName?(Country.PartyName.None));
              break;
            }
            if (currentWar.SecondSideBalance > 80 /*0x50*/)
            {
              message = 4;
              description.AddCountryIdeology(gameState, Countries.Israel, Country.GovernmentType.RightPopulism, partyName: new Country.PartyName?(Country.PartyName.None));
              break;
            }
            if (currentWar.SecondSideBalance > 65)
            {
              message = 3;
              description.AddCountryIdeology(gameState, Countries.Israel, Country.GovernmentType.LiberalConservative, partyName: new Country.PartyName?(Country.PartyName.PopulistConservativeParty));
              break;
            }
            if (currentWar.SecondSideBalance > 50)
            {
              message = 2;
              description.AddCountryOnMap(gameState, Countries.Israel, false);
              description.AddCountryOnMapWithRegions(gameState, Countries.UnitedIsraelAndPalestina, true, gameState.regionsStorage[Countries.Israel].ToList<Regions>(), governmentType: Country.GovernmentType.ClassicalLiberalism, dip_vector: 50, relations: 50, puppetType: new Country.PuppetType?(Country.PuppetType.None));
              description.AddCountryMilitaryAlliance(true, gameState, Countries.UnitedIsraelAndPalestina, Country.MilitaryAllianceType.OfficialNeutrality);
              break;
            }
            message = 1;
            description.AddCountryOnMap(gameState, Countries.Israel, false);
            description.AddCountryOnMapWithRegions(gameState, Countries.UnitedIsraelAndPalestina, true, gameState.regionsStorage[Countries.Israel].ToList<Regions>(), governmentType: Country.GovernmentType.PopulistConservative, dip_vector: 50, relations: 50, puppetType: new Country.PuppetType?(Country.PuppetType.None));
            description.AddCountryMilitaryAlliance(true, gameState, Countries.UnitedIsraelAndPalestina, Country.MilitaryAllianceType.OfficialNeutrality);
            break;
        }
        break;
      case Wars.AngolanWar:
        switch (currentWar.warResultStatus)
        {
          case WarInfo.WarResultStatus.FirstSideWin:
            description.AddCountryRelations(gameState, 90f, secondSideMapCountry, equal: true);
            description.AddDiplomacyVector(gameState, 90f, secondSideMapCountry, equal: true);
            if (!country1.trade)
              description.AddCountryTrade(gameState, firstSideMapCountry, true);
            Countries? puppetOf10 = country1.puppetOf;
            Countries playerCountry8 = gameState.playerCountry;
            if (puppetOf10.GetValueOrDefault() == playerCountry8 & puppetOf10.HasValue)
              description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
            if (gameState.currentWars[this.warId].FirstSideBalance > 50)
            {
              message = 0;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.ConservativeSocialism, partyName: new Country.PartyName?(Country.PartyName.CommunistParty));
              break;
            }
            if (gameState.currentWars[this.warId].FirstSideBalance > 25)
            {
              message = 1;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LeftPragmatism, partyName: new Country.PartyName?(Country.PartyName.CommunistParty));
              break;
            }
            message = 2;
            description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LeftNationalism, partyName: new Country.PartyName?(Country.PartyName.CommunistParty));
            break;
          case WarInfo.WarResultStatus.SecondSideWin:
            if (gameState.countries[Countries.USA].activeInGame)
            {
              message = 0;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.MarketAuthoritarian, partyName: new Country.PartyName?(Country.PartyName.LiberalConservativeParty));
              description.AddCountryRelations(gameState, 20f, secondSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 0.0f, secondSideMapCountry, equal: true);
              description.AddChangePuppetType(gameState, firstSideMapCountry, Countries.USA, Country.PuppetType.UnderInfluence);
              break;
            }
            message = 1;
            description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.Centrism, partyName: new Country.PartyName?(Country.PartyName.LiberalConservativeParty));
            description.AddCountryRelations(gameState, 50f, secondSideMapCountry, equal: true);
            description.AddDiplomacyVector(gameState, 40f, secondSideMapCountry, equal: true);
            Countries? puppetOf11 = country1.puppetOf;
            Countries playerCountry9 = gameState.playerCountry;
            if (puppetOf11.GetValueOrDefault() == playerCountry9 & puppetOf11.HasValue)
            {
              description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence, false);
              break;
            }
            break;
        }
        break;
      case Wars.KashmirWar:
        switch (currentWar.warResultStatus)
        {
          case WarInfo.WarResultStatus.FirstSideWin:
            description.AddRegionsCountryToCountry(gameState, Regions.GilgitBaltistan, firstSideMapCountry);
            Debug.Log((object) currentWar.FirstSideBalance);
            Countries? puppetOf12 = country1.puppetOf;
            Countries playerCountry10 = gameState.playerCountry;
            if (!(puppetOf12.GetValueOrDefault() == playerCountry10 & puppetOf12.HasValue))
              description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
            if (currentWar.FirstSideBalance >= 80 /*0x50*/)
            {
              message = 3;
              description.AddDiplomacyVector(gameState, 70f, secondSideMapCountry, equal: true);
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.RightPopulism, partyName: new Country.PartyName?(Country.PartyName.RightPopulismParty));
              if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON)
              {
                description.AddCountryEconomyAlliance(true, gameState, firstSideMapCountry, Country.EconomyAllianceType.AssociativeCOMECON);
                this.addText += LanguageManager.inst["events", "events193KashmirWarAdds1"];
              }
            }
            else if (currentWar.FirstSideBalance > 50)
            {
              message = 2;
              description.AddDiplomacyVector(gameState, 60f, secondSideMapCountry, equal: true);
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.PopulistConservative, partyName: new Country.PartyName?(Country.PartyName.PopulistConservativeParty));
              if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON)
              {
                description.AddCountryEconomyAlliance(true, gameState, firstSideMapCountry, Country.EconomyAllianceType.AssociativeCOMECON);
                this.addText += LanguageManager.inst["events", "events193KashmirWarAdds1"];
              }
            }
            else if (currentWar.FirstSideBalance > 20)
            {
              message = 1;
              description.AddDiplomacyVector(gameState, 80f, secondSideMapCountry, equal: true);
              description.AddCountryIdeology(gameState, firstSideMapCountry, country1.governmentType.Value, partyName: new Country.PartyName?(Country.PartyName.SocialistParty));
              if (gameState.countries[Countries.China].activeInGame)
              {
                description.AddCountryRelations(gameState, 15f, Countries.China, change_name: true);
                description.AddDiplomacyVector(gameState, 10f, Countries.China, change_name: true);
              }
              description.AddCountryMilitaryAlliance(true, gameState, firstSideMapCountry, Country.MilitaryAllianceType.OfficialNeutrality);
              if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON)
              {
                description.AddCountryEconomyAlliance(true, gameState, firstSideMapCountry, Country.EconomyAllianceType.AssociativeCOMECON);
                this.addText += LanguageManager.inst["events", "events193KashmirWarAdds1"];
              }
            }
            else
            {
              message = 0;
              description.AddDiplomacyVector(gameState, 80f, secondSideMapCountry, equal: true);
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LeftNationalism, partyName: new Country.PartyName?(Country.PartyName.SocialistParty));
              if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON)
              {
                description.AddCountryEconomyAlliance(true, gameState, firstSideMapCountry, Country.EconomyAllianceType.COMECON);
                this.addText += LanguageManager.inst["events", "events193KashmirWarAdds0"];
              }
            }
            puppetOf12 = country2.puppetOf;
            Countries countries1 = Countries.USSR;
            if (!(puppetOf12.GetValueOrDefault() == countries1 & puppetOf12.HasValue))
            {
              Country.GovernmentType? governmentType8 = country2.governmentType;
              Country.GovernmentType governmentType9 = Country.GovernmentType.MarketAuthoritarian;
              if (governmentType8.GetValueOrDefault() == governmentType9 & governmentType8.HasValue)
              {
                description.AddCountryIdeology(gameState, secondSideMapCountry, Country.GovernmentType.LiberalProgressive, partyName: new Country.PartyName?(Country.PartyName.LeftNationalismParty));
                this.addText += LanguageManager.inst["events", "events193KashmirWarAdds2"];
                break;
              }
              break;
            }
            break;
          case WarInfo.WarResultStatus.SecondSideWin:
            message = 0;
            description.AddRegionsCountryToCountry(gameState, Regions.JammuKashmir, secondSideMapCountry);
            description.AddCountryRelations(gameState, 40f, secondSideMapCountry, equal: true);
            description.AddDiplomacyVector(gameState, 40f, secondSideMapCountry, equal: true);
            Countries? puppetOf13 = country1.puppetOf;
            Countries playerCountry11 = gameState.playerCountry;
            if (!(puppetOf13.GetValueOrDefault() == playerCountry11 & puppetOf13.HasValue))
              description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, country1.puppetType, false);
            if (country1.economyAlliance != Country.EconomyAllianceType.None)
              description.AddCountryEconomyAlliance(false, gameState, firstSideMapCountry, country1.economyAlliance);
            if (country1.militaryAlliance != Country.MilitaryAllianceType.None)
              description.AddCountryMilitaryAlliance(false, gameState, firstSideMapCountry, country1.militaryAlliance);
            if (gameState.countries[Countries.USA].activeInGame)
            {
              Countries? puppetOf14 = country1.puppetOf;
              Countries countries2 = Countries.USA;
              if (!(puppetOf14.GetValueOrDefault() == countries2 & puppetOf14.HasValue))
                description.AddChangePuppetType(gameState, firstSideMapCountry, Countries.USA, Country.PuppetType.UnderInfluence, false);
            }
            else
            {
              Countries? puppetOf15 = country1.puppetOf;
              Countries playerCountry12 = gameState.playerCountry;
              if (puppetOf15.GetValueOrDefault() == playerCountry12 & puppetOf15.HasValue)
                description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, country1.puppetType, false);
            }
            if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
            {
              if (!c.Value.activeInGame)
                return false;
              return c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO || c.Value.militaryAlliance == Country.MilitaryAllianceType.AACS;
            })))
            {
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LiberalCorporativism, partyName: new Country.PartyName?(Country.PartyName.LiberalProgressiveParty));
              this.addText += LanguageManager.inst["events", "events193KashmirWarAdds3"];
              break;
            }
            UnitOfWork unitOfWork1 = description;
            GameState gameState4 = gameState;
            int country3 = (int) firstSideMapCountry;
            Country.GovernmentType? governmentType10 = country1.governmentType;
            Country.GovernmentType governmentType11 = Country.GovernmentType.RightPopulism;
            int govtype3 = governmentType10.GetValueOrDefault() == governmentType11 & governmentType10.HasValue ? 9 : 12;
            governmentType10 = country1.governmentType;
            Country.GovernmentType governmentType12 = Country.GovernmentType.RightPopulism;
            Country.PartyName? partyName = new Country.PartyName?(governmentType10.GetValueOrDefault() == governmentType12 & governmentType10.HasValue ? Country.PartyName.LeftPragmatismParty : Country.PartyName.RightPopulismParty);
            unitOfWork1.AddCountryIdeology(gameState4, (Countries) country3, (Country.GovernmentType) govtype3, partyName: partyName);
            break;
        }
        if (gameState.currentWars.ContainsKey(Wars.AfganWar))
        {
          description.AddWarControlToAllRegions(gameState, 20, Wars.AfganWar, currentWar.warResultStatus == WarInfo.WarResultStatus.FirstSideWin ? 1 : 2);
          description.AddWarMorale(gameState, 10, Wars.AfganWar, currentWar.warResultStatus == WarInfo.WarResultStatus.FirstSideWin ? 1 : 2);
          description.AddWarMorale(gameState, -10, Wars.AfganWar, currentWar.warResultStatus == WarInfo.WarResultStatus.FirstSideWin ? 1 : 1);
          break;
        }
        break;
      case Wars.ChineseWar:
        switch (currentWar.warResultStatus)
        {
          case WarInfo.WarResultStatus.FirstSideWin:
            if (flag2)
            {
              if (gameState.activeDiplomacyButtons.ContainsKey(60))
                description.AddActivateDiplomacyButton(gameState, Countries.China, 60, false);
              if (country1.economyAlliance == Country.EconomyAllianceType.COMECON)
                description.AddCountryEconomyAlliance(false, gameState, Countries.China, Country.EconomyAllianceType.COMECON);
              else if (country1.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON)
                description.AddCountryEconomyAlliance(false, gameState, Countries.China, Country.EconomyAllianceType.AssociativeCOMECON);
            }
            description.AddDiplomacyButtonAvailable(gameState, Countries.China, 64 /*0x40*/);
            if (!flag1)
            {
              message = 0;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.Centrism, partyName: new Country.PartyName?(Country.PartyName.CentristParty));
              description.AddActiveEvent("events281Title", 281, false);
              break;
            }
            if (currentWar.FirstSideBalance > 50)
            {
              message = 1;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LiberalProgressive, partyName: new Country.PartyName?(Country.PartyName.LiberalProgressiveParty));
              if (gameState.regionsStorage[Regions.KVZHD] == Countries.China)
              {
                UnitOfWork unitOfWork2 = description;
                GameState gameState5 = gameState;
                Country countryInfo = this.GetCountryInfo(gameState, Countries.Manchuria);
                List<Regions> regions = new List<Regions>();
                regions.Add(Regions.Manchuria);
                regions.Add(Regions.KVZHD);
                Country couInfo = countryInfo;
                Countries? puppetOf16 = new Countries?();
                Country.PuppetType? puppetType = new Country.PuppetType?();
                unitOfWork2.AddCountryOnMapWithRegions(gameState5, Countries.Manchuria, true, regions, couInfo: couInfo, puppetOf: puppetOf16, puppetType: puppetType);
              }
              else
              {
                UnitOfWork unitOfWork3 = description;
                GameState gameState6 = gameState;
                Country countryInfo = this.GetCountryInfo(gameState, Countries.Manchuria);
                List<Regions> regions = new List<Regions>();
                regions.Add(Regions.Manchuria);
                Country couInfo = countryInfo;
                Countries? puppetOf17 = new Countries?();
                Country.PuppetType? puppetType = new Country.PuppetType?();
                unitOfWork3.AddCountryOnMapWithRegions(gameState6, Countries.Manchuria, true, regions, couInfo: couInfo, puppetOf: puppetOf17, puppetType: puppetType);
              }
              UnitOfWork unitOfWork4 = description;
              GameState gameState7 = gameState;
              Country countryInfo1 = this.GetCountryInfo(gameState, Countries.InnerMongolia);
              List<Regions> regions1 = new List<Regions>();
              regions1.Add(Regions.InnerMongolia);
              Country couInfo1 = countryInfo1;
              Countries? puppetOf18 = new Countries?();
              Country.PuppetType? puppetType1 = new Country.PuppetType?();
              unitOfWork4.AddCountryOnMapWithRegions(gameState7, Countries.InnerMongolia, true, regions1, couInfo: couInfo1, puppetOf: puppetOf18, puppetType: puppetType1);
              UnitOfWork unitOfWork5 = description;
              GameState gameState8 = gameState;
              Country countryInfo2 = this.GetCountryInfo(gameState, Countries.Uyghuristan);
              List<Regions> regions2 = new List<Regions>();
              regions2.Add(Regions.Uyghuristan);
              Country couInfo2 = countryInfo2;
              Countries? puppetOf19 = new Countries?();
              Country.PuppetType? puppetType2 = new Country.PuppetType?();
              unitOfWork5.AddCountryOnMapWithRegions(gameState8, Countries.Uyghuristan, true, regions2, couInfo: couInfo2, puppetOf: puppetOf19, puppetType: puppetType2);
              UnitOfWork unitOfWork6 = description;
              GameState gameState9 = gameState;
              Country countryInfo3 = this.GetCountryInfo(gameState, Countries.Tibet);
              List<Regions> regions3 = new List<Regions>();
              regions3.Add(Regions.Tibet);
              Country couInfo3 = countryInfo3;
              Countries? puppetOf20 = new Countries?();
              Country.PuppetType? puppetType3 = new Country.PuppetType?();
              unitOfWork6.AddCountryOnMapWithRegions(gameState9, Countries.Tibet, true, regions3, couInfo: couInfo3, puppetOf: puppetOf20, puppetType: puppetType3);
              UnitOfWork unitOfWork7 = description;
              GameState gameState10 = gameState;
              Country countryInfo4 = this.GetCountryInfo(gameState, Countries.Quinghai);
              List<Regions> regions4 = new List<Regions>();
              regions4.Add(Regions.Qinghai);
              Country couInfo4 = countryInfo4;
              Countries? puppetOf21 = new Countries?();
              Country.PuppetType? puppetType4 = new Country.PuppetType?();
              unitOfWork7.AddCountryOnMapWithRegions(gameState10, Countries.Quinghai, true, regions4, couInfo: couInfo4, puppetOf: puppetOf21, puppetType: puppetType4);
              description.AddDiplomacyButtonAvailable(gameState, Countries.China, 62);
              description.AddText(this.GetCOMECONDescription(gameState, 2), notNeedLine: true);
              break;
            }
            message = 2;
            description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.Centrism, partyName: new Country.PartyName?(Country.PartyName.CentristParty));
            description.AddActiveEvent("events281Title", 281, false);
            break;
          case WarInfo.WarResultStatus.SecondSideWin:
            description.AddDiplomacyButtonAvailable(gameState, Countries.China, 64 /*0x40*/);
            if (flag1)
            {
              if (gameState.activeDiplomacyButtons.ContainsKey(60))
                description.AddActivateDiplomacyButton(gameState, Countries.China, 60, false);
              if (country1.economyAlliance == Country.EconomyAllianceType.COMECON)
                description.AddCountryEconomyAlliance(false, gameState, Countries.China, Country.EconomyAllianceType.COMECON);
              else if (country1.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON)
                description.AddCountryEconomyAlliance(false, gameState, Countries.China, Country.EconomyAllianceType.AssociativeCOMECON);
            }
            if (!flag2)
            {
              message = 0;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.MarketAuthoritarian, partyName: new Country.PartyName?(Country.PartyName.None));
              description.AddText(this.GetCOMECONDescription(gameState, 1), notNeedLine: true);
              break;
            }
            if (currentWar.SecondSideBalance > 50)
            {
              message = 1;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.MarketAuthoritarian, partyName: new Country.PartyName?(Country.PartyName.None));
              description.AddText(this.GetCOMECONDescription(gameState, 1), notNeedLine: true);
              break;
            }
            message = 2;
            description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LeftPragmatism, partyName: new Country.PartyName?(Country.PartyName.CommunistParty));
            description.AddText(this.GetCOMECONDescription(gameState, 0), notNeedLine: true);
            break;
        }
        break;
      case Wars.EthiopianWar:
        switch (currentWar.warResultStatus)
        {
          case WarInfo.WarResultStatus.FirstSideWin:
            if (!flag1)
            {
              message = 0;
              Countries? puppetOf22 = country1.puppetOf;
              Countries playerCountry13 = gameState.playerCountry;
              if (puppetOf22.GetValueOrDefault() == playerCountry13 & puppetOf22.HasValue)
                description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
              description.AddCountryRelations(gameState, -25f, firstSideMapCountry);
              description.AddDiplomacyVector(gameState, -25f, firstSideMapCountry);
              break;
            }
            if (currentWar.FirstSideBalance > 60)
            {
              message = 1;
              description.AddCountryRelations(gameState, 15f, firstSideMapCountry);
              description.AddDiplomacyVector(gameState, 15f, firstSideMapCountry);
              break;
            }
            if (currentWar.FirstSideBalance > 40)
            {
              message = 2;
              description.AddCountryRelations(gameState, 10f, firstSideMapCountry);
              description.AddDiplomacyVector(gameState, 10f, firstSideMapCountry);
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.SocialismNationalSpecific);
              break;
            }
            message = 3;
            description.AddCountryRelations(gameState, -10f, firstSideMapCountry);
            description.AddDiplomacyVector(gameState, -15f, firstSideMapCountry);
            description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LeftPragmatism);
            break;
          case WarInfo.WarResultStatus.SecondSideWin:
            if (!flag2)
            {
              message = 0;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.MarketAuthoritarian, partyName: new Country.PartyName?(Country.PartyName.SocialistParty));
              UnitOfWork unitOfWork8 = description;
              GameState gameState11 = gameState;
              List<Regions> regions5 = new List<Regions>();
              regions5.Add(Regions.Erithrea);
              Countries? puppetOf23 = new Countries?();
              Country.PuppetType? puppetType5 = new Country.PuppetType?();
              unitOfWork8.AddCountryOnMapWithRegions(gameState11, Countries.Erithrea, true, regions5, puppetOf: puppetOf23, puppetType: puppetType5);
              if (gameState.countries[Countries.Somali].activeInGame && !gameState.currentWars.ContainsKey(Wars.SomaliWar))
              {
                description.AddRegionsCountryToCountry(gameState, Regions.Ogaden, Countries.Somali);
                this.addText += LanguageManager.inst["events", "events193EthiopianWar2"];
              }
              else
              {
                UnitOfWork unitOfWork9 = description;
                GameState gameState12 = gameState;
                List<Regions> regions6 = new List<Regions>();
                regions6.Add(Regions.Ogaden);
                Countries? puppetOf24 = new Countries?(gameState.playerCountry);
                Country.PuppetType? puppetType6 = new Country.PuppetType?(Country.PuppetType.UnderInfluence);
                unitOfWork9.AddCountryOnMapWithRegions(gameState12, Countries.Ogaden, true, regions6, puppetOf: puppetOf24, puppetType: puppetType6);
                this.addText += LanguageManager.inst["events", "events193EthiopianWar3"];
              }
              if (country1.hasBase == Country.BasesType.Soviet)
              {
                description.AddCountryBase(gameState, firstSideMapCountry, Countries.USSR);
                this.addText += LanguageManager.inst["events", "events193EthiopianWar5"];
              }
              if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
              {
                description.AddCountryRelations(gameState, 40f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 40f, firstSideMapCountry, equal: true);
                Countries? puppetOf25 = country1.puppetOf;
                Countries countries3 = Countries.USA;
                if (!(puppetOf25.GetValueOrDefault() == countries3 & puppetOf25.HasValue))
                  description.AddChangePuppetType(gameState, firstSideMapCountry, Countries.USA, Country.PuppetType.UnderInfluence);
                this.addText += LanguageManager.inst["events", "events193EthiopianWar0"];
                break;
              }
              description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 50f, firstSideMapCountry, equal: true);
              if (country1.puppetOf.HasValue)
                description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
              this.addText += LanguageManager.inst["events", "events193EthiopianWar1"];
              break;
            }
            if (currentWar.SecondSideBalance > 40)
            {
              message = 1;
              UnitOfWork unitOfWork10 = description;
              GameState gameState13 = gameState;
              List<Regions> regions7 = new List<Regions>();
              regions7.Add(Regions.Erithrea);
              Countries? puppetOf26 = new Countries?();
              Country.PuppetType? puppetType7 = new Country.PuppetType?();
              unitOfWork10.AddCountryOnMapWithRegions(gameState13, Countries.Erithrea, true, regions7, puppetOf: puppetOf26, puppetType: puppetType7);
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.RightPopulism, partyName: new Country.PartyName?(Country.PartyName.LiberalConservativeParty));
              if (gameState.countries[Countries.Somali].activeInGame && !gameState.currentWars.ContainsKey(Wars.SomaliWar))
              {
                description.AddRegionsCountryToCountry(gameState, Regions.Ogaden, Countries.Somali);
                this.addText += LanguageManager.inst["events", "events193EthiopianWar2"];
              }
              else
              {
                UnitOfWork unitOfWork11 = description;
                GameState gameState14 = gameState;
                List<Regions> regions8 = new List<Regions>();
                regions8.Add(Regions.Ogaden);
                Countries? puppetOf27 = new Countries?(gameState.playerCountry);
                Country.PuppetType? puppetType8 = new Country.PuppetType?(Country.PuppetType.UnderInfluence);
                unitOfWork11.AddCountryOnMapWithRegions(gameState14, Countries.Ogaden, true, regions8, puppetOf: puppetOf27, puppetType: puppetType8);
                this.addText += LanguageManager.inst["events", "events193EthiopianWar3"];
              }
              ModificatorState modificatorState;
              if (gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 1)
              {
                Countries? puppetOf28 = country1.puppetOf;
                Countries playerCountry14 = gameState.playerCountry;
                if (!(puppetOf28.GetValueOrDefault() == playerCountry14 & puppetOf28.HasValue))
                  description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
                description.AddCountryRelations(gameState, 60f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 60f, firstSideMapCountry, equal: true);
                this.addText += LanguageManager.inst["events", "events193EthiopianWar4"];
                break;
              }
              if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
              {
                description.AddCountryRelations(gameState, 40f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 40f, firstSideMapCountry, equal: true);
                Countries? puppetOf29 = country1.puppetOf;
                Countries countries4 = Countries.USA;
                if (!(puppetOf29.GetValueOrDefault() == countries4 & puppetOf29.HasValue))
                  description.AddChangePuppetType(gameState, firstSideMapCountry, Countries.USA, Country.PuppetType.UnderInfluence);
                this.addText += LanguageManager.inst["events", "events193EthiopianWar0"];
                description.AddCountryBase(gameState, firstSideMapCountry, Countries.USA);
                this.addText += LanguageManager.inst["events", "events193EthiopianWar5"];
                break;
              }
              if (country1.hasBase == Country.BasesType.Soviet)
              {
                description.AddCountryBase(gameState, firstSideMapCountry, Countries.USSR);
                this.addText += LanguageManager.inst["events", "events193EthiopianWar5"];
              }
              description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 50f, firstSideMapCountry, equal: true);
              if (country1.puppetOf.HasValue)
                description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
              this.addText += LanguageManager.inst["events", "events193EthiopianWar1"];
              break;
            }
            if (flag2 && (GameStateManager.inst.GameRules.authoritarian_left.Contains(gameState.countries[Countries.USSR].governmentType.Value) || GameStateManager.inst.GameRules.liberal_left.Contains(gameState.countries[Countries.USSR].governmentType.Value)) || !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            {
              message = 2;
              description.AddCountryRelations(gameState, 70f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 70f, firstSideMapCountry, equal: true);
              Countries? puppetOf30 = country1.puppetOf;
              Countries playerCountry15 = gameState.playerCountry;
              if (!(puppetOf30.GetValueOrDefault() == playerCountry15 & puppetOf30.HasValue))
                description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.SocialismNationalSpecific, partyName: new Country.PartyName?(Country.PartyName.SocialistParty));
            }
            else
            {
              message = 3;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.MarketAuthoritarian, partyName: new Country.PartyName?(Country.PartyName.SocialistParty));
              if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
              {
                Countries? puppetOf31 = country1.puppetOf;
                Countries countries5 = Countries.USA;
                if (!(puppetOf31.GetValueOrDefault() == countries5 & puppetOf31.HasValue))
                  description.AddChangePuppetType(gameState, firstSideMapCountry, Countries.USA, Country.PuppetType.UnderInfluence);
                description.AddCountryRelations(gameState, 40f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 40f, firstSideMapCountry, equal: true);
                if (country1.hasBase == Country.BasesType.Soviet)
                {
                  description.AddCountryBase(gameState, firstSideMapCountry, Countries.USSR);
                  this.addText += LanguageManager.inst["events", "events193EthiopianWar5"];
                }
                this.addText += LanguageManager.inst["events", "events193EthiopianWar0"];
              }
              else
              {
                if (country1.puppetOf.HasValue)
                  description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
                description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 50f, firstSideMapCountry, equal: true);
                this.addText += LanguageManager.inst["events", "events193EthiopianWar1"];
                if (country1.hasBase == Country.BasesType.Soviet)
                {
                  description.AddCountryBase(gameState, firstSideMapCountry, Countries.USSR);
                  this.addText += LanguageManager.inst["events", "events193EthiopianWar5"];
                }
              }
            }
            Debug.Log((object) message);
            break;
        }
        break;
      case Wars.SomaliWar:
        Country country4 = gameState.countries[Countries.Somaliland];
        switch (currentWar.warResultStatus)
        {
          case WarInfo.WarResultStatus.FirstSideWin:
            if (!flag1)
            {
              message = 0;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LeftNationalism, partyName: new Country.PartyName?(Country.PartyName.LeftNationalismParty));
              if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
              {
                Countries? puppetOf32 = country1.puppetOf;
                Countries countries6 = Countries.USA;
                if (!(puppetOf32.GetValueOrDefault() == countries6 & puppetOf32.HasValue))
                  description.AddChangePuppetType(gameState, firstSideMapCountry, Countries.USA, Country.PuppetType.UnderInfluence);
                description.AddCountryRelations(gameState, 40f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 20f, firstSideMapCountry, equal: true);
                this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.SomaliWar}0"];
                break;
              }
              description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 50f, firstSideMapCountry, equal: true);
              if (country1.puppetOf.HasValue)
                description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
              this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.SomaliWar}1"];
              break;
            }
            Countries? puppetOf33 = country1.puppetOf;
            Countries countries7 = Countries.USSR;
            if (!(puppetOf33.GetValueOrDefault() == countries7 & puppetOf33.HasValue))
              description.AddChangePuppetType(gameState, firstSideMapCountry, Countries.USSR, Country.PuppetType.UnderInfluence);
            description.AddCountryRelations(gameState, 80f, firstSideMapCountry, equal: true);
            description.AddDiplomacyVector(gameState, 80f, firstSideMapCountry, equal: true);
            this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.SomaliWar}2"];
            if (currentWar.FirstSideBalance > 60)
            {
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.ReactonaryAuthoritarian, partyName: new Country.PartyName?(Country.PartyName.LeftNationalismParty));
              message = 1;
              break;
            }
            if (currentWar.FirstSideBalance > 40)
            {
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LeftNationalism, partyName: new Country.PartyName?(Country.PartyName.LeftNationalismParty));
              message = 2;
              break;
            }
            description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LeftNationalism, partyName: new Country.PartyName?(Country.PartyName.LeftNationalismParty));
            message = 3;
            break;
          case WarInfo.WarResultStatus.SecondSideWin:
            if (!flag2)
            {
              message = 0;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.ReactonaryAuthoritarian, partyName: new Country.PartyName?(Country.PartyName.ReactonaryAuthoritarianParty));
              UnitOfWork unitOfWork12 = description;
              GameState gameState15 = gameState;
              List<Regions> regions = new List<Regions>();
              regions.Add(Regions.Somalilend);
              Countries? puppetOf34 = new Countries?();
              Country.PuppetType? puppetType = new Country.PuppetType?();
              unitOfWork12.AddCountryOnMapWithRegions(gameState15, Countries.Somaliland, true, regions, Country.PartyName.PopulistConservativeParty, Country.GovernmentType.PopulistConservative, 50, 50, puppetOf: puppetOf34, puppetType: puppetType);
              if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
              {
                Countries? puppetOf35 = country1.puppetOf;
                Countries countries8 = Countries.USA;
                if (!(puppetOf35.GetValueOrDefault() == countries8 & puppetOf35.HasValue))
                  description.AddChangePuppetType(gameState, firstSideMapCountry, Countries.USA, Country.PuppetType.UnderInfluence);
                description.AddCountryRelations(gameState, 40f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 20f, firstSideMapCountry, equal: true);
                this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.SomaliWar}3"];
                break;
              }
              description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 50f, firstSideMapCountry, equal: true);
              this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.SomaliWar}4"];
              break;
            }
            if (currentWar.SecondSideBalance > 60)
            {
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LiberalConservative, partyName: new Country.PartyName?(Country.PartyName.LiberalConservativeParty));
              message = 1;
              ModificatorState modificatorState;
              if (gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 2)
              {
                Countries? puppetOf36 = country1.puppetOf;
                Countries countries9 = Countries.USSR;
                if (!(puppetOf36.GetValueOrDefault() == countries9 & puppetOf36.HasValue))
                  description.AddChangePuppetType(gameState, firstSideMapCountry, Countries.USSR, Country.PuppetType.UnderInfluence);
                description.AddCountryRelations(gameState, 80f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 80f, firstSideMapCountry, equal: true);
                this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.SomaliWar}2"];
                break;
              }
              if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
              {
                Countries? puppetOf37 = country1.puppetOf;
                Countries countries10 = Countries.USA;
                if (!(puppetOf37.GetValueOrDefault() == countries10 & puppetOf37.HasValue))
                  description.AddChangePuppetType(gameState, firstSideMapCountry, Countries.USA, Country.PuppetType.UnderInfluence);
                description.AddCountryRelations(gameState, 40f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 20f, firstSideMapCountry, equal: true);
                this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.SomaliWar}0"];
                break;
              }
              description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 50f, firstSideMapCountry, equal: true);
              if (country1.puppetOf.HasValue)
                description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
              this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.SomaliWar}1"];
              break;
            }
            if (currentWar.SecondSideBalance > 40)
            {
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.ReactonaryAuthoritarian, partyName: new Country.PartyName?(Country.PartyName.MarketAuthoritarianParty));
              message = 2;
              UnitOfWork unitOfWork13 = description;
              GameState gameState16 = gameState;
              List<Regions> regions = new List<Regions>();
              regions.Add(Regions.Somalilend);
              Countries? puppetOf38 = new Countries?();
              Country.PuppetType? puppetType = new Country.PuppetType?();
              unitOfWork13.AddCountryOnMapWithRegions(gameState16, Countries.Somaliland, true, regions, Country.PartyName.PopulistConservativeParty, Country.GovernmentType.PopulistConservative, 80 /*0x50*/, 80 /*0x50*/, puppetOf: puppetOf38, puppetType: puppetType);
              if (country1.puppetOf.HasValue)
                description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
              description.AddChangePuppetType(gameState, Countries.Somaliland, gameState.playerCountry, Country.PuppetType.UnderInfluence);
              description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 50f, firstSideMapCountry, equal: true);
              this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.SomaliWar}5"];
              break;
            }
            description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LeftPragmatism, partyName: new Country.PartyName?(Country.PartyName.LeftPragmatismParty));
            message = 3;
            description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
            description.AddCountryRelations(gameState, 80f, firstSideMapCountry, equal: true);
            description.AddDiplomacyVector(gameState, 80f, firstSideMapCountry, equal: true);
            this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.SomaliWar}2"];
            break;
        }
        break;
      case Wars.AlgerianWar:
        switch (currentWar.warResultStatus)
        {
          case WarInfo.WarResultStatus.FirstSideWin:
            Country.GovernmentType govtype4;
            if (!flag1)
            {
              message = 0;
              govtype4 = Country.GovernmentType.RightPopulism;
              description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 50f, firstSideMapCountry, equal: true);
              if (country1.puppetOf.HasValue)
                description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
              if (country1.militaryAlliance != Country.MilitaryAllianceType.None)
                description.AddCountryMilitaryAlliance(false, gameState, firstSideMapCountry, country1.militaryAlliance);
              if (country1.hasBase == Country.BasesType.Soviet)
                description.AddCountryBase(gameState, firstSideMapCountry, gameState.playerCountry);
            }
            else if (currentWar.FirstSideBalance > 80 /*0x50*/)
            {
              message = 1;
              govtype4 = Country.GovernmentType.SocialismNationalSpecific;
            }
            else if (currentWar.FirstSideBalance > 60)
            {
              message = 2;
              govtype4 = Country.GovernmentType.RightPopulism;
            }
            else if (currentWar.FirstSideBalance > 20)
            {
              message = 3;
              govtype4 = Country.GovernmentType.MarketAuthoritarian;
            }
            else
            {
              message = 4;
              govtype4 = Country.GovernmentType.Centrism;
            }
            description.AddCountryIdeology(gameState, firstSideMapCountry, govtype4, partyName: new Country.PartyName?(Country.PartyName.LeftNationalismParty));
            break;
          case WarInfo.WarResultStatus.SecondSideWin:
            message = 0;
            description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.ReactonaryAuthoritarian, partyName: new Country.PartyName?(Country.PartyName.None));
            if (country1.hasBase == Country.BasesType.Soviet)
              description.AddCountryBase(gameState, firstSideMapCountry, gameState.playerCountry);
            if (country1.trade)
              description.AddCountryTrade(gameState, firstSideMapCountry, false);
            if (country1.puppetOf.HasValue)
              description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
            if (country1.militaryAlliance != Country.MilitaryAllianceType.None)
              description.AddCountryMilitaryAlliance(false, gameState, firstSideMapCountry, country1.militaryAlliance);
            description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
            description.AddDiplomacyVector(gameState, 50f, firstSideMapCountry, equal: true);
            break;
        }
        break;
      case Wars.YemeniteWar:
        switch (currentWar.warResultStatus)
        {
          case WarInfo.WarResultStatus.FirstSideWin:
            description.AddCountryOnMap(gameState, secondSideMapCountry, false);
            description.AddRegionsCountryToCountry(gameState, Regions.MainSouthYemen, firstSideMapCountry);
            if (!flag1)
            {
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.MarketAuthoritarian);
              message = 0;
              if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
              {
                Countries? puppetOf39 = country1.puppetOf;
                Countries countries11 = Countries.USA;
                if (!(puppetOf39.GetValueOrDefault() == countries11 & puppetOf39.HasValue))
                  description.AddChangePuppetType(gameState, firstSideMapCountry, Countries.USA, Country.PuppetType.UnderInfluence);
                description.AddCountryRelations(gameState, 20f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 20f, firstSideMapCountry, equal: true);
                this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.YemeniteWar}2"];
                break;
              }
              if (country1.puppetOf.HasValue)
                description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
              description.AddCountryMilitaryAlliance(true, gameState, firstSideMapCountry, Country.MilitaryAllianceType.OfficialNeutrality);
              description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 50f, firstSideMapCountry, equal: true);
              this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.YemeniteWar}3"];
              break;
            }
            if (currentWar.FirstSideBalance > 60)
            {
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.MarketAuthoritarian);
              message = 1;
              if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON)
              {
                description.AddCountryEconomyAlliance(true, gameState, firstSideMapCountry, Country.EconomyAllianceType.AssociativeCOMECON);
                this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.YemeniteWar}1"];
              }
              else if (!country1.trade)
                description.AddCountryTrade(gameState, firstSideMapCountry, true);
              description.AddCountryRelations(gameState, 80f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 80f, firstSideMapCountry, equal: true);
              if (country1.puppetOf.HasValue)
              {
                Countries? puppetOf40 = country1.puppetOf;
                Countries playerCountry16 = gameState.playerCountry;
                if (!(puppetOf40.GetValueOrDefault() == playerCountry16 & puppetOf40.HasValue))
                  description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
              }
              if (country1.militaryAlliance != Country.MilitaryAllianceType.None)
              {
                description.AddCountryMilitaryAlliance(false, gameState, firstSideMapCountry, country1.militaryAlliance);
                break;
              }
              break;
            }
            if (currentWar.FirstSideBalance > 40)
            {
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.PopulistConservative, partyName: new Country.PartyName?(Country.PartyName.PopulistConservativeParty));
              message = 2;
              ModificatorState modificatorState;
              if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON && gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 1)
              {
                description.AddCountryEconomyAlliance(true, gameState, firstSideMapCountry, Country.EconomyAllianceType.COMECON);
                this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.YemeniteWar}1"];
              }
              else if (!country1.trade)
                description.AddCountryTrade(gameState, firstSideMapCountry, true);
              description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 70f, firstSideMapCountry, equal: true);
              if (country1.puppetOf.HasValue)
              {
                Countries? puppetOf41 = country1.puppetOf;
                Countries playerCountry17 = gameState.playerCountry;
                if (!(puppetOf41.GetValueOrDefault() == playerCountry17 & puppetOf41.HasValue))
                  description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
              }
              description.AddCountryMilitaryAlliance(true, gameState, firstSideMapCountry, Country.MilitaryAllianceType.OfficialNeutrality);
              break;
            }
            description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.ReactonaryAuthoritarian, partyName: new Country.PartyName?(Country.PartyName.None));
            if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON)
            {
              description.AddCountryEconomyAlliance(true, gameState, firstSideMapCountry, Country.EconomyAllianceType.COMECON);
              this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.YemeniteWar}1"];
            }
            else if (!country1.trade)
              description.AddCountryTrade(gameState, firstSideMapCountry, true);
            description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
            description.AddDiplomacyVector(gameState, 70f, firstSideMapCountry, equal: true);
            if (country1.puppetOf.HasValue)
            {
              Countries? puppetOf42 = country1.puppetOf;
              Countries playerCountry18 = gameState.playerCountry;
              if (!(puppetOf42.GetValueOrDefault() == playerCountry18 & puppetOf42.HasValue))
                description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
            }
            description.AddCountryMilitaryAlliance(true, gameState, firstSideMapCountry, Country.MilitaryAllianceType.OfficialNeutrality);
            break;
          case WarInfo.WarResultStatus.SecondSideWin:
            description.AddCountryOnMap(gameState, firstSideMapCountry, false);
            description.AddRegionsCountryToCountry(gameState, Regions.MainNorthYemen, secondSideMapCountry);
            if (!flag2)
            {
              message = 0;
              description.AddCountryIdeology(gameState, secondSideMapCountry, Country.GovernmentType.ConservativeSocialism);
              if (gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
              {
                description.AddCountryEconomyAlliance(false, gameState, secondSideMapCountry, country2.economyAlliance);
                this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.YemeniteWar}0"];
              }
              else if (country2.trade)
                description.AddCountryTrade(gameState, secondSideMapCountry, false);
              if (country2.puppetOf.HasValue)
                description.AddChangePuppetType(gameState, secondSideMapCountry, country2.puppetOf.Value, country2.puppetType, false);
              description.AddCountryMilitaryAlliance(true, gameState, secondSideMapCountry, Country.MilitaryAllianceType.OfficialNeutrality);
              description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 25f, firstSideMapCountry, equal: true);
              if (country2.hasBase == Country.BasesType.Soviet)
                description.AddCountryBase(gameState, secondSideMapCountry, gameState.playerCountry);
              this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.YemeniteWar}3"];
              break;
            }
            if (currentWar.SecondSideBalance > 60)
            {
              message = 1;
              description.AddCountryIdeology(gameState, secondSideMapCountry, Country.GovernmentType.LeftPragmatism);
              if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON)
              {
                description.AddCountryEconomyAlliance(true, gameState, secondSideMapCountry, Country.EconomyAllianceType.COMECON);
                this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.YemeniteWar}0"];
              }
              else if (!country2.trade)
                description.AddCountryTrade(gameState, secondSideMapCountry, true);
              description.AddCountryRelations(gameState, 100f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 90f, firstSideMapCountry, equal: true);
              Countries? puppetOf43 = country2.puppetOf;
              Countries playerCountry19 = gameState.playerCountry;
              if (!(puppetOf43.GetValueOrDefault() == playerCountry19 & puppetOf43.HasValue))
                description.AddChangePuppetType(gameState, secondSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
              if (country2.militaryAlliance != Country.MilitaryAllianceType.None)
              {
                description.AddCountryMilitaryAlliance(false, gameState, secondSideMapCountry, country2.militaryAlliance);
                break;
              }
              break;
            }
            if (currentWar.SecondSideBalance > 40)
            {
              message = 2;
              description.AddCountryIdeology(gameState, secondSideMapCountry, Country.GovernmentType.LeftPragmatism);
              if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON)
              {
                description.AddCountryEconomyAlliance(true, gameState, secondSideMapCountry, Country.EconomyAllianceType.AssociativeCOMECON);
                this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.YemeniteWar}1"];
              }
              else if (!country2.trade)
                description.AddCountryTrade(gameState, secondSideMapCountry, true);
              description.AddCountryRelations(gameState, 80f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 80f, firstSideMapCountry, equal: true);
              Countries? puppetOf44 = country2.puppetOf;
              Countries playerCountry20 = gameState.playerCountry;
              if (!(puppetOf44.GetValueOrDefault() == playerCountry20 & puppetOf44.HasValue))
                description.AddChangePuppetType(gameState, secondSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
              if (country2.militaryAlliance != Country.MilitaryAllianceType.None)
              {
                description.AddCountryMilitaryAlliance(false, gameState, secondSideMapCountry, country2.militaryAlliance);
                break;
              }
              break;
            }
            message = 3;
            description.AddCountryIdeology(gameState, secondSideMapCountry, Country.GovernmentType.SocialDemocracy, partyName: new Country.PartyName?(Country.PartyName.None));
            if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON)
            {
              description.AddCountryEconomyAlliance(true, gameState, secondSideMapCountry, Country.EconomyAllianceType.AssociativeCOMECON);
              this.addText += LanguageManager.inst["events", $"events193{(Enum) Wars.YemeniteWar}1"];
            }
            else if (!country2.trade)
              description.AddCountryTrade(gameState, secondSideMapCountry, true);
            description.AddCountryRelations(gameState, 70f, firstSideMapCountry, equal: true);
            description.AddDiplomacyVector(gameState, 70f, firstSideMapCountry, equal: true);
            Countries? puppetOf45 = country2.puppetOf;
            Countries playerCountry21 = gameState.playerCountry;
            if (!(puppetOf45.GetValueOrDefault() == playerCountry21 & puppetOf45.HasValue))
              description.AddChangePuppetType(gameState, secondSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
            if (country2.militaryAlliance != Country.MilitaryAllianceType.None)
            {
              description.AddCountryMilitaryAlliance(false, gameState, secondSideMapCountry, country2.militaryAlliance);
              break;
            }
            break;
        }
        break;
      case Wars.AfganCivilWar:
        switch (currentWar.warResultStatus)
        {
          case WarInfo.WarResultStatus.FirstSideWin:
            message = 0;
            if (country1.puppetOf.HasValue)
              description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
            description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.ReactonaryAuthoritarian, partyName: new Country.PartyName?(Country.PartyName.ReactonaryAuthoritarianParty));
            if (country1.hasBase != Country.BasesType.None)
              description.AddCountryBase(gameState, firstSideMapCountry, country1.hasBase == Country.BasesType.American ? Countries.USA : Countries.USSR);
            if (country1.economyAlliance != Country.EconomyAllianceType.None)
              description.AddCountryEconomyAlliance(false, gameState, firstSideMapCountry, country1.economyAlliance);
            if (country1.militaryAlliance != Country.MilitaryAllianceType.None)
              description.AddCountryMilitaryAlliance(false, gameState, firstSideMapCountry, country1.militaryAlliance);
            description.AddCountryRelations(gameState, 0.0f, firstSideMapCountry, equal: true);
            description.AddDiplomacyVector(gameState, 50f, firstSideMapCountry, equal: true);
            if (country1.trade)
            {
              description.AddCountryTrade(gameState, firstSideMapCountry, false);
              break;
            }
            break;
          case WarInfo.WarResultStatus.SecondSideWin:
            if (currentWar.SecondSideBalance > 70)
            {
              message = 0;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.MarketAuthoritarian, partyName: new Country.PartyName?(Country.PartyName.MarketAuthoritarianParty));
              ModificatorState modificatorState;
              if (gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 2)
              {
                description.AddCountryRelations(gameState, 75f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 75f, firstSideMapCountry, equal: true);
                description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
                break;
              }
              if (gameState.currentWars[Wars.AfganCivilWar].secondSideSupporters.Count == 1 && (gameState.doctrines[DoctrineType.RelationToReligion].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.RelationToReligion].branch == AbstractDoctrine.DoctrineBranchType.BottomRight))
              {
                description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
                description.AddCountryRelations(gameState, 75f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 75f, firstSideMapCountry, equal: true);
                break;
              }
              if (gameState.countries[Countries.USA].activeInGame)
              {
                description.AddChangePuppetType(gameState, firstSideMapCountry, Countries.USA, Country.PuppetType.UnderInfluence);
                description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 25f, firstSideMapCountry, equal: true);
                break;
              }
              break;
            }
            if (currentWar.SecondSideBalance > 50)
            {
              message = 1;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.LiberalConservative, partyName: new Country.PartyName?(Country.PartyName.LiberalConservativeParty));
              ModificatorState modificatorState;
              if (gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 2)
              {
                description.AddCountryRelations(gameState, 75f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 75f, firstSideMapCountry, equal: true);
                description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
                break;
              }
              if (gameState.currentWars[Wars.AfganCivilWar].secondSideSupporters.Count == 1 && (gameState.doctrines[DoctrineType.RelationToReligion].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.RelationToReligion].branch == AbstractDoctrine.DoctrineBranchType.BottomRight))
              {
                description.AddChangePuppetType(gameState, firstSideMapCountry, gameState.playerCountry, Country.PuppetType.UnderInfluence);
                description.AddCountryRelations(gameState, 75f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 75f, firstSideMapCountry, equal: true);
                break;
              }
              if (gameState.countries[Countries.USA].activeInGame)
              {
                description.AddChangePuppetType(gameState, firstSideMapCountry, Countries.USA, Country.PuppetType.UnderInfluence);
                description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
                description.AddDiplomacyVector(gameState, 25f, firstSideMapCountry, equal: true);
                break;
              }
              break;
            }
            if (currentWar.SecondSideBalance > 40)
            {
              message = 2;
              description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.RightPopulism, partyName: new Country.PartyName?(Country.PartyName.RightPopulismParty));
              if (country1.puppetOf.HasValue)
                description.AddChangePuppetType(gameState, firstSideMapCountry, country1.puppetOf.Value, country1.puppetType, false);
              description.AddCountryRelations(gameState, 50f, firstSideMapCountry, equal: true);
              description.AddDiplomacyVector(gameState, 50f, firstSideMapCountry, equal: true);
              break;
            }
            message = 3;
            description.AddCountryIdeology(gameState, firstSideMapCountry, Country.GovernmentType.Centrism, partyName: new Country.PartyName?(Country.PartyName.CentristParty));
            description.AddChangePuppetType(gameState, firstSideMapCountry, Countries.USA, Country.PuppetType.UnderInfluence);
            description.AddCountryRelations(gameState, 75f, firstSideMapCountry, equal: true);
            description.AddDiplomacyVector(gameState, 75f, firstSideMapCountry, equal: true);
            if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.COMECON)
            {
              description.AddCountryEconomyAlliance(true, gameState, firstSideMapCountry, Country.EconomyAllianceType.COMECON);
              break;
            }
            break;
        }
        break;
    }
    description.StartWar(this.warId, false, warEndingInfo: new WarEndingInfo()
    {
      endingNum = message,
      warResultStatus = currentWar.warResultStatus
    });
  }

  private Country GetCountryInfo(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    Country country2 = gameState.countries[gameState.playerCountry];
    country1.activeInGame = true;
    country1.leaderType = Country.LeaderType.Separatist;
    country1.zoneType = Country.ZoneType.SovietZone;
    country1.economyAlliance = Country.EconomyAllianceType.None;
    country1.militaryAlliance = Country.MilitaryAllianceType.None;
    country1.governmentType = new Country.GovernmentType?(Country.GovernmentType.Centrism);
    country1.rulingPartyName = Country.PartyName.CentristParty;
    country1.puppetOf = new Countries?(Countries.China);
    country1.puppetType = Country.PuppetType.UnderInfluence;
    country1.ForeignPolicyVector = 50f;
    country1.RelationshipWithPlayer = 50f;
    country1.TradeValue = 3;
    country1.needRelations = true;
    return country1;
  }

  private string GetCOMECONDescription(GameState gameState, int indexOfVariant)
  {
    StringBuilder stringBuilder = new StringBuilder();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    stringBuilder.AppendLine(LanguageManager.inst["events", "events279COMECON"] + ":");
    switch (indexOfVariant)
    {
      case 0:
        conditionsFormatter.AddProductionPotentialCondition(gameState, 8, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        conditionsFormatter.HasCountryAuthoritarianLeft(gameState, gameState.playerCountry, true);
        break;
      case 1:
        conditionsFormatter.AddProductionPotentialCondition(gameState, 8, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        conditionsFormatter.HasCountryAuthoritarianRight(gameState, gameState.playerCountry, true);
        break;
      case 2:
        conditionsFormatter.AddPuppetCondition(gameState, Countries.China, Country.PuppetType.PuppetOtherState);
        break;
    }
    string str = string.Join("\n", ((IEnumerable<string>) conditionsFormatter.Finalize().Item2.Split('\n', StringSplitOptions.None)).Skip<string>(1));
    stringBuilder.Append(str);
    return stringBuilder.ToString().Replace("-", "");
  }
}
