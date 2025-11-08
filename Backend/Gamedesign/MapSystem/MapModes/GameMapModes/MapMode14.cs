using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Managers;
using Backend.OtherUtils;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.MapSystem.MapModes.GameMapModes;

[MapMode(14)]
public class MapMode14 : AbstractMapMode
{
  public override (string desc, string title)? GetCountryPopUp(
    Countries country,
    GameState gameState,
    GameRules gameRules)
  {
    Country country1 = gameState.countries[country];
    (string header, string text) stabilityDescription = CountryUtils.GetStabilityDescription(gameState, country);
    if (country1.isCoupAvailable)
    {
      Countries? puppetOf = country1.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (!(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue) && this.CreateButtonCondition(gameState, country))
        return new (string, string)?((LanguageManager.inst["buttons_desc", "button_coup_available"], $"<b>{stabilityDescription.header}</b>: {country1.Stability:+0.##;-0.##}\n{stabilityDescription.text}"));
    }
    if (country1.isCoupAvailable)
      return new (string, string)?((string.Empty, $"<b>{stabilityDescription.header}</b>: {country1.Stability}\n{stabilityDescription.text}"));
    return country != gameState.playerCountry && country1.puppetType > Country.PuppetType.EqualState && country1.zoneType == Country.ZoneType.SovietZone && this.CreateReintegrationCondition(gameState, country) ? new (string, string)?((string.Empty, LanguageManager.inst["buttons_desc", "button_reintegration_available"])) : new (string, string)?();
  }

  public override MapBorderType GetBorderType(
    Regions region1,
    Regions region2,
    GameState gameState,
    GameRules gameRules)
  {
    return gameState.regionsStorage[region1] == gameState.regionsStorage[region2] ? MapBorderType.None : MapBorderType.Opaque;
  }

  public override Color GetCountryRegionsColor(
    Countries country,
    Regions region,
    GameState gameState,
    GameRules gameRules)
  {
    Country country1 = gameState.countries[country];
    if (CountryUtils.ShouldStabilityBeDisplated(gameState, country))
    {
      Countries? puppetOf = country1.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (!(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue) && this.CreateButtonCondition(gameState, country))
        return gameRules.economyAllianceTypeColors[Country.EconomyAllianceType.COMECON].FromTupleToColor();
    }
    if (country != gameState.playerCountry && country1.puppetType > Country.PuppetType.EqualState && country1.zoneType == Country.ZoneType.SovietZone && this.CreateReintegrationCondition(gameState, country))
      return gameRules.economyAllianceTypeColors[Country.EconomyAllianceType.AssociativeCOMECON].FromTupleToColor();
    return CountryUtils.ShouldStabilityBeDisplated(gameState, country) ? Color.Lerp(Color.blue, (Color) new Color32(byte.MaxValue, (byte) 128 /*0x80*/, (byte) 0, byte.MaxValue), country1.Stability * 0.01f) : Color.white;
  }

  private bool CreateButtonCondition(GameState gameState, Countries country)
  {
    int num = 50;
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatter.AddCheckUnderOurInfl(gameState, country, false);
    conditionsFormatter.AddDiplomacyVectorCondition(gameState, country, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    conditionsFormatter.AddStabilityCondition(gameState, country, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
    conditionsFormatter.AddPoliticalPowerCondition(gameState, num, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    return conditionsFormatter.Finalize().Item1;
  }

  private bool CreateReintegrationCondition(GameState gameState, Countries country)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatter.AddCheckUnderOurInfl(gameState, country).AddSovietMilitaryBaseCondition(gameState, country, true).AddLeaderTypeCondition(gameState, country, Country.LeaderType.Loyal, true).AddRelationsWithCountryCondition(gameState, country, 100f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal).AddDiplomacyVectorCondition(gameState, country, 100f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal).AddCombatabilityCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBLoyalCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    return conditionsFormatter.Finalize().Item1;
  }
}
