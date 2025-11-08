using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(76)]
public class DiplomacyButton76 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return new HashSet<Countries>()
    {
      Countries.California,
      Countries.CSA,
      Countries.Chicago,
      Countries.NorthWestImperative,
      Countries.Texas,
      Countries.NewEngland
    }.Contains(country);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    HashSet<Countries> countriesSet = new HashSet<Countries>();
    countriesSet.Add(Countries.California);
    countriesSet.Add(Countries.CSA);
    countriesSet.Add(Countries.Chicago);
    countriesSet.Add(Countries.NorthWestImperative);
    countriesSet.Add(Countries.Texas);
    countriesSet.Add(Countries.NewEngland);
    Country country1 = gameState.countries[gameState.playerCountry];
    List<Regions> regions1 = new List<Regions>();
    foreach (Countries country2 in countriesSet)
    {
      CountryUtils.DeleteCountry(gameState, country2);
      foreach (Regions regions2 in (IEnumerable<Regions>) gameState.regionsStorage[country2])
        regions1.Add(regions2);
    }
    gameState.activeModificators.Remove(85);
    this.UseCountryParametres(gameState, Countries.NeoUSA, true, regions1, country1.rulingPartyName, country1.governmentType.Value, 100, 100, puppetOf: new Countries?(gameState.playerCountry), puppetType: new Country.PuppetType?(Country.PuppetType.PuppetOtherState));
    gameState.countries[Countries.NeoUSA].economyAlliance = country1.economyAlliance;
    gameState.countries[Countries.NeoUSA].militaryAlliance = country1.militaryAlliance;
    EventManager.inst.ProccessEventImmediately(gameState, 323, true);
    this.AccepteButton(gameState, country);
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
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic,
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
    conditionFormatter1.AddDiplomacyButtonAccepted(gameState, this.Id, country, false);
    HashSet<Countries> source = new HashSet<Countries>()
    {
      Countries.California,
      Countries.CSA,
      Countries.Chicago,
      Countries.NorthWestImperative,
      Countries.Texas,
      Countries.NewEngland
    };
    if (source.Any<Countries>((Func<Countries, bool>) (c => !gameState.countries[c].activeInGame)))
    {
      conditionFormatter1.AddCondition(LanguageManager.inst["buttons_desc", "button69var1"], source.All<Countries>((Func<Countries, bool>) (c => gameState.countries[c].activeInGame)));
    }
    else
    {
      foreach (Countries country1 in source)
        conditionFormatter1.AddCheckUnderOurInfl(gameState, country1);
    }
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddActiveEvent("events323Title");
    textFormatter1.AddCountryOnMap(gameState, Countries.NeoUSA, true);
    textFormatter1.AddChangePuppetType(gameState, Countries.NeoUSA, gameState.playerCountry, Country.PuppetType.PuppetOtherState, change_name2: true);
    if (gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
      textFormatter1.AddCountryEconomyAlliance(true, gameState, Countries.NeoUSA, gameState.countries[gameState.playerCountry].economyAlliance);
    if (gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.None)
      textFormatter1.AddCountryMilitaryAlliance(true, gameState, Countries.NeoUSA, gameState.countries[gameState.playerCountry].militaryAlliance);
    if (!gameState.activeModificators.ContainsKey(85))
      return;
    textFormatter1.AddActiveModifies(gameState, 85, false);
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
