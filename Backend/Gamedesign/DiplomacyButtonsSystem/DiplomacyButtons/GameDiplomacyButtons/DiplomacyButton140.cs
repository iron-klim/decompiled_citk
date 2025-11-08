using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(140)]
public class DiplomacyButton140 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    HashSet<Country.ZoneType> zoneTypeSet1 = new HashSet<Country.ZoneType>()
    {
      Country.ZoneType.Oceania,
      Country.ZoneType.SouthEastAsia,
      Country.ZoneType.OtherAsia
    };
    HashSet<Countries> countriesSet1 = new HashSet<Countries>()
    {
      Countries.China
    };
    HashSet<Country.ZoneType> zoneTypeSet2 = new HashSet<Country.ZoneType>();
    zoneTypeSet2.Add(Country.ZoneType.WestEurope);
    zoneTypeSet2.Add(Country.ZoneType.EastEurope);
    HashSet<Countries> countriesSet2 = new HashSet<Countries>()
    {
      Countries.NorthYemen,
      Countries.UnitedYemen,
      Countries.Cyprus,
      Countries.TurkCyprus,
      Countries.Libia,
      Countries.Iraq,
      Countries.SouthAfrica,
      Countries.Lesotho,
      Countries.Swaziland,
      Countries.Iran,
      Countries.India,
      Countries.Pakistan,
      Countries.Canada,
      Countries.Australia,
      Countries.NewZealand,
      Countries.Ireland,
      Countries.Thailand,
      Countries.Switzerland,
      Countries.Sweden,
      Countries.Australia,
      Countries.Finland,
      Countries.Japan
    };
    return (zoneTypeSet2.Contains(country1.zoneType) && country1.economyAlliance == Country.EconomyAllianceType.None && country1.militaryAlliance == Country.MilitaryAllianceType.None || gameState.countries[country].militaryAlliance == Country.MilitaryAllianceType.OfficialNeutrality || countriesSet2.Contains(country) || zoneTypeSet1.Contains(gameState.countries[country].zoneType)) && !countriesSet1.Contains(country) && country != gameState.playerCountry;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    gameState.countries[country].RelationshipWithPlayer += 25f;
    gameState.countries[country].ForeignPolicyVector += 25f;
    gameState.SpecialServices -= 10f;
    gameState.Combatability -= 10f;
    gameState.PoliticalPower -= 50f;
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
      buttonName = EventUtils.GetButtonName(gameState, this.Id, country, this.ButtonType),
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
    conditionFormatter1.AddCombatabilityCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBPowerCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddMilitaryAllianceCount(gameState, 0, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal, Country.MilitaryAllianceType.NATO);
    Countries? puppetOf = gameState.countries[country].puppetOf;
    Countries playerCountry = gameState.playerCountry;
    if (!(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue) || gameState.countries[country].militaryAlliance == Country.MilitaryAllianceType.OfficialNeutrality)
      conditionFormatter1.AddCheckUnderOurInfl(gameState, country, false);
    conditionFormatter1.AddEconomyAllianceCondition(gameState, country, false, Country.EconomyAllianceType.EU);
    conditionFormatter1.AddDiplomacyButtonAccepted(gameState, this.Id, country, false);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddCombatability(-10f);
    textFormatter1.AddSpecialServices(-10f);
    textFormatter1.AddPoliticalPower(-50f);
    textFormatter1.AddCountryRelations(gameState, 25f, country, change_name: true);
    textFormatter1.AddDiplomacyVector(gameState, 25f, country, change_name: true);
  }
}
