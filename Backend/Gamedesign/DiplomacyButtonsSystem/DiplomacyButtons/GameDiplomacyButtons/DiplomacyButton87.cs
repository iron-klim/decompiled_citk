using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(87)]
public class DiplomacyButton87 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.SouthKorea || country == Countries.NorthKorea;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[Countries.UnitedKorea];
    Country country2 = gameState.countries[gameState.playerCountry];
    CountryUtils.DeleteCountry(gameState, Countries.SouthKorea);
    CountryUtils.DeleteCountry(gameState, Countries.NorthKorea);
    gameState.Reserve -= 50;
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
    {
      GameState gameState1 = gameState;
      List<Regions> regions = new List<Regions>();
      regions.Add(Regions.MainNorthKorea);
      regions.Add(Regions.MainSouthKorea);
      Countries? puppetOf = new Countries?();
      Country.PuppetType? puppetType = new Country.PuppetType?(Country.PuppetType.None);
      this.UseCountryParametres(gameState1, Countries.UnitedKorea, true, regions, governmentType: Country.GovernmentType.Centrism, dip_vector: 50, relations: 100, puppetOf: puppetOf, puppetType: puppetType);
      country1.militaryAlliance = Country.MilitaryAllianceType.OfficialNeutrality;
    }
    else
    {
      GameState gameState2 = gameState;
      List<Regions> regions = new List<Regions>();
      regions.Add(Regions.MainNorthKorea);
      regions.Add(Regions.MainSouthKorea);
      int rulingPartyName = (int) country2.rulingPartyName;
      int num = (int) country2.governmentType.Value;
      Countries? puppetOf = new Countries?(Countries.USSR);
      Country.PuppetType? puppetType = new Country.PuppetType?(Country.PuppetType.PuppetOtherState);
      this.UseCountryParametres(gameState2, Countries.UnitedKorea, true, regions, (Country.PartyName) rulingPartyName, (Country.GovernmentType) num, 100, 100, puppetOf: puppetOf, puppetType: puppetType);
      country1.militaryAlliance = country2.militaryAlliance;
      country1.economyAlliance = country2.economyAlliance;
    }
    this.AccepteButton(gameState, Countries.UnitedKorea);
    EventManager.inst.ProccessEventImmediately(gameState, 298, true);
    base.DoButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    (Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3) = EventUtils.CreateButtonEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    this.CreateButtonCondition(gameState, country, first, second, third);
    this.CreateButtonDescription(gameState, country, textFormatter1, textFormatter2, textFormatter3);
    return new DiplomacyButtonDrawInfo()
    {
      buttonName = EventUtils.GetButtonName(gameState, this.Id, country, Backend.Gamedesign.DiplomacyButtonType.OneTimeButton),
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Military,
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      conditionsText = EventUtils.GenerateConditions(first, second, third),
      buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3)
    };
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    conditionFormatter1.AddKGBPowerCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddReserveCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCheckCountry(gameState, Countries.NorthKorea, true);
    conditionFormatter1.AddCheckCountry(gameState, Countries.SouthKorea, true);
    conditionFormatter1.CheckWarActive(gameState, Wars.KoreanWar, false);
    conditionFormatter1.AddCheckUnderOurInfl(gameState, Countries.NorthKorea);
    conditionFormatter2.AddCheckUnderOurInfl(gameState, Countries.SouthKorea);
    conditionFormatter2.AddCheckUnderOurInfl(gameState, Countries.Japan);
    conditionFormatter2.HasCountryLeft(gameState, Countries.SouthKorea, true);
    conditionFormatter3.AddMilitaryAllianceCount(gameState, 0, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal, Country.MilitaryAllianceType.NATO);
    conditionFormatter3.AddMilitaryAllianceCondition(gameState, Countries.USSR, true, Country.MilitaryAllianceType.PartnershipNATO);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Country country1 = gameState.countries[gameState.playerCountry];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddActiveEvent("events298Title");
    textFormatter1.AddReserveAction(-50f);
    textFormatter1.AddCountryOnMap(gameState, Countries.UnitedKorea, true);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
    {
      textFormatter1.AddCountryIdeology(gameState, Countries.UnitedKorea, Country.GovernmentType.Centrism);
      textFormatter1.AddCountryMilitaryAlliance(true, gameState, Countries.UnitedKorea, Country.MilitaryAllianceType.OfficialNeutrality);
    }
    else
    {
      textFormatter1.AddCountryIdeology(gameState, Countries.UnitedKorea, country1.governmentType.Value);
      textFormatter1.AddChangePuppetType(gameState, Countries.UnitedKorea, gameState.playerCountry, Country.PuppetType.PuppetOtherState, change_name2: true);
    }
  }

  private void UseCountryParametres(
    GameState gameState,
    Countries cou1,
    bool yes,
    List<Regions> regions,
    Country.PartyName partyName = Country.PartyName.None,
    Country.GovernmentType governmentType = Country.GovernmentType.ConstructingCommunism,
    int dip_vector = 0,
    int relations = 0,
    int proAmerican = 0,
    Country couInfo = null,
    Countries? puppetOf = null,
    Country.PuppetType? puppetType = null)
  {
    Country country = gameState.countries[cou1];
    if (couInfo == null)
    {
      country.activeInGame = yes;
      if (partyName != Country.PartyName.None)
        country.rulingPartyName = partyName;
      if (governmentType != Country.GovernmentType.ConstructingCommunism)
        country.governmentType = new Country.GovernmentType?(governmentType);
      if (relations > 0)
        country.RelationshipWithPlayer = (float) relations;
      if (dip_vector > 0)
        country.ForeignPolicyVector = (float) dip_vector;
      if (proAmerican > 0)
        country.treasonTimer = proAmerican;
      if (puppetOf.HasValue)
        country.puppetOf = puppetOf;
      if (puppetType.HasValue)
        country.puppetType = puppetType.Value;
    }
    else
    {
      country.activeInGame = couInfo.activeInGame;
      country.rulingPartyName = couInfo.rulingPartyName;
      country.governmentType = new Country.GovernmentType?(couInfo.governmentType.Value);
      country.RelationshipWithPlayer = couInfo.RelationshipWithPlayer;
      country.ForeignPolicyVector = couInfo.ForeignPolicyVector;
      country.treasonTimer = couInfo.treasonTimer;
      country.puppetOf = couInfo.puppetOf;
      country.puppetType = couInfo.puppetType;
      country.militaryAlliance = couInfo.militaryAlliance;
      country.economyAlliance = couInfo.economyAlliance;
      country.trade = couInfo.trade;
      CountryUtils.ClearDiplomacyButtonsForCountry(gameState, cou1);
    }
    foreach (Regions region in regions)
      CountryUtils.TransferRegion(gameState, region, cou1);
    if (yes)
      return;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf1 = c.Value.puppetOf;
      Countries countries = cou1;
      return puppetOf1.GetValueOrDefault() == countries & puppetOf1.HasValue;
    })))
    {
      keyValuePair.Value.puppetOf = new Countries?();
      keyValuePair.Value.puppetType = Country.PuppetType.None;
    }
  }
}
