using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.WarButtonsSystem;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(3)]
public class DiplomacyButton3 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    HashSet<Countries> countriesSet = new HashSet<Countries>()
    {
      Countries.BurkinaFaso,
      Countries.Algeria,
      Countries.Angola,
      Countries.Ethiopia,
      Countries.Somali
    };
    Country country1 = gameState.countries[country];
    bool flag1 = CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country1);
    bool flag2 = country == Countries.Cuba || country == Countries.Vietnam || country == Countries.Ethiopia || country == Countries.SouthYemen || countriesSet.Contains(country);
    bool flag3 = country1.hasBase == Country.BasesType.Soviet || country1.zoneType == Country.ZoneType.SovietZone;
    return country != gameState.playerCountry && ((!(flag1 | flag2) ? 0 : (country1.puppetType > Country.PuppetType.EqualState ? 1 : 0)) | (flag3 ? 1 : 0)) != 0 && !republicsOfPlayerKeys.Contains(country);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    gameState.PoliticalPower -= 50f;
    gameState.Reserve -= 25;
    if (gameState.countries[country].hasBase == Country.BasesType.Soviet)
    {
      foreach (KeyValuePair<Wars, WarInfo> keyValuePair in gameState.currentWars.Where<KeyValuePair<Wars, WarInfo>>((Func<KeyValuePair<Wars, WarInfo>, bool>) (c =>
      {
        if (!c.Value.activateButtons.Contains(WarButtonsTypes.IntroduceTroops))
          return false;
        return c.Value.firstSideMapCountry == country || c.Value.secondSideMapCountry == country;
      })))
        gameState.currentWars[keyValuePair.Key].activateButtons.Remove(WarButtonsTypes.IntroduceTroops);
      gameState.countries[country].hasBase = Country.BasesType.None;
      gameState.countries[country].RelationshipWithPlayer -= 25f;
    }
    else
    {
      foreach (KeyValuePair<Wars, WarInfo> keyValuePair in gameState.currentWars.Where<KeyValuePair<Wars, WarInfo>>((Func<KeyValuePair<Wars, WarInfo>, bool>) (c =>
      {
        if (!c.Value.activateButtons.Contains(WarButtonsTypes.IntroduceTroops))
          return false;
        return c.Value.firstSideMapCountry == country || c.Value.secondSideMapCountry == country;
      })))
        gameState.currentWars[keyValuePair.Key].activateButtons.Add(WarButtonsTypes.IntroduceTroops);
      gameState.countries[country].hasBase = Country.BasesType.Soviet;
    }
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    (Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3) = EventUtils.CreateButtonEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    this.CreateButtonCondition(gameState, country, first, second, third);
    this.CreateButtonDescription(gameState, country, textFormatter1, textFormatter2, textFormatter3);
    DiplomacyButtonDrawInfo buttonDrawInfo = new DiplomacyButtonDrawInfo();
    DiplomacyButtonDrawInfo diplomacyButtonDrawInfo = buttonDrawInfo;
    GameState gameState1 = gameState;
    int id = this.Id;
    int country1 = (int) country;
    string str = $"button3var{(gameState.countries[country].hasBase == Country.BasesType.Soviet ? 1 : 0)}";
    bool? IsButtonActive = new bool?();
    string unusialText = str;
    string buttonName = EventUtils.GetButtonName(gameState1, id, (Countries) country1, Backend.Gamedesign.DiplomacyButtonType.OneTimeButton, IsButtonActive, unusialText: unusialText);
    diplomacyButtonDrawInfo.buttonName = buttonName;
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Military;
    buttonDrawInfo.conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0;
    buttonDrawInfo.isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0;
    buttonDrawInfo.conditionsText = EventUtils.GenerateConditions(first, second, third);
    buttonDrawInfo.buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3);
    return buttonDrawInfo;
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    conditionFormatter1.AddReserveCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (gameState.countries[country].hasBase != Country.BasesType.Soviet)
    {
      conditionFormatter1.AddCheckUnderOurInfl(gameState, country);
      if (gameState.countries[country].militaryAlliance == Country.MilitaryAllianceType.OfficialNeutrality)
        conditionFormatter1.AddMilitaryAllianceCondition(gameState, country, false, Country.MilitaryAllianceType.OfficialNeutrality);
      else if (gameState.countries[country].militaryAlliance != gameState.countries[gameState.playerCountry].militaryAlliance && gameState.countries[country].militaryAlliance != Country.MilitaryAllianceType.None)
        conditionFormatter1.AddMilitaryAllianceCondition(gameState, country, false, gameState.countries[country].militaryAlliance);
      conditionFormatter1.GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false);
      conditionFormatter1.GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, false);
      conditionFormatter1.AddAmericanMilitaryBaseCondition(gameState, country, false);
      this.AddCountrySpecificConditionsWarsawPact(gameState, country, conditionFormatter1);
    }
    else
    {
      if (gameState.countries[country].puppetType != Country.PuppetType.Occupied)
        return;
      conditionFormatter1.AddCondition(LanguageManager.inst["buttons_desc", "button146var1"], gameState.countries[country].puppetType != Country.PuppetType.Occupied);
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
    textFormatter1.AddCountryBase(gameState, country, Countries.USSR, gameState.countries[country].hasBase != Country.BasesType.Soviet);
    textFormatter1.AddReserveAction(-25f);
    textFormatter1.AddPoliticalPower(-50f);
    textFormatter2.AddText("— " + LanguageManager.inst["icon_desc", "icon0"], "#006400");
    textFormatter2.AddCombatability(0.2f);
    if (CountryUtils.ShouldRelationsBeDisplayed(gameState, country))
      textFormatter2.AddCountryRelations(gameState, 1f, country);
    if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
      textFormatter2.AddCountryLiberalization(gameState, -1f, country);
    else
      textFormatter2.AddDiplomacyVector(gameState, country, 1f);
    textFormatter2.AddDiplomacyExpences(2f);
    if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
    {
      switch (gameState.countries[country].zoneType)
      {
        case Country.ZoneType.NorthAmerica:
        case Country.ZoneType.SouthAmerica:
          textFormatter2.AddCountryRelations(gameState, -0.25f, Countries.USA, change_name: true);
          break;
      }
    }
    if (!gameState.countries[Countries.China].activeInGame)
      return;
    Countries? puppetOf = gameState.countries[Countries.China].puppetOf;
    Countries countries = Countries.USSR;
    if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue || gameState.countries[country].zoneType != Country.ZoneType.SouthEastAsia)
      return;
    textFormatter2.AddCountryRelations(gameState, -0.25f, Countries.China, change_name: true);
  }

  private void AddCountrySpecificConditionsWarsawPact(
    GameState gameState,
    Countries country,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter usl)
  {
    if (!new HashSet<Countries>()
    {
      Countries.BurkinaFaso,
      Countries.Algeria,
      Countries.Angola,
      Countries.Ethiopia,
      Countries.Somali
    }.Contains(country) || gameState.countries[country].isCoupAvailable)
      return;
    switch (country)
    {
      case Countries.Ethiopia:
        usl.AddCheckEndedWar(gameState, Wars.EthiopianWar);
        break;
      case Countries.Somali:
        usl.AddCheckEndedWar(gameState, Wars.SomaliWar);
        break;
      case Countries.Algeria:
        usl.AddCheckEndedWar(gameState, Wars.AlgerianWar);
        break;
      case Countries.BurkinaFaso:
        usl.AddCheckDateCondition(gameState, 1, 1988, true);
        break;
      case Countries.Angola:
        usl.AddCheckEndedWar(gameState, Wars.AngolanWar);
        break;
    }
  }
}
