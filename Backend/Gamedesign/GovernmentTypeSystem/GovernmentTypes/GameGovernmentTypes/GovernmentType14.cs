using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;

#nullable disable
namespace Backend.Gamedesign.GovernmentTypeSystem.GovernmentTypes.GameGovernmentTypes;

[GovernmentType(Country.GovernmentType.ReactonaryAuthoritarian)]
public class GovernmentType14 : AbstractGovernmentType
{
  private GovernmentType14.GovernmentEffect GetGovernmentEffects(
    Countries country,
    GameState gameState)
  {
    Country country1 = gameState.countries[country];
    Countries playerCountry = gameState.playerCountry;
    Countries? puppetOf = country1.puppetOf;
    Countries countries = playerCountry;
    bool flag = puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    GovernmentType14.GovernmentEffect governmentEffects = new GovernmentType14.GovernmentEffect();
    Country.GovernmentType? governmentType1 = country1.governmentType;
    Country.GovernmentType? governmentType2 = gameState.countries[playerCountry].governmentType;
    if (governmentType1.GetValueOrDefault() == governmentType2.GetValueOrDefault() & governmentType1.HasValue == governmentType2.HasValue)
    {
      governmentEffects.Relations = flag ? 2f : 1f;
      governmentEffects.Liberalization = flag ? -1f : -0.5f;
      governmentEffects.ForeignDiplomacy = flag ? 0.8f : 0.5f;
    }
    else if (CountryUtils.AreIdeologiesCompatible(gameState, country, playerCountry))
    {
      governmentEffects.Relations = flag ? 1f : 0.5f;
      governmentEffects.Liberalization = flag ? -0.5f : -0.3f;
      governmentEffects.ForeignDiplomacy = flag ? 0.4f : 0.2f;
    }
    else if (CountryUtils.AreIdeologiesFromOneHalf(gameState, country, playerCountry))
    {
      governmentEffects.Relations = flag ? 0.4f : 0.2f;
      governmentEffects.Liberalization = flag ? -0.2f : -0.1f;
      governmentEffects.ForeignDiplomacy = flag ? 0.1f : 0.0f;
    }
    else if (CountryUtils.AreIdeologiesOpposite(gameState, country, playerCountry) || CountryUtils.AreIdeologiesFromOneHalfHorizontal(gameState, country, playerCountry))
    {
      governmentEffects.Relations = flag ? -0.5f : -1f;
      governmentEffects.Liberalization = flag ? 1f : 2f;
      governmentEffects.ForeignDiplomacy = flag ? -0.2f : -0.5f;
    }
    return governmentEffects;
  }

  public override void TickGovernmentType(Countries country, GameState gameState)
  {
    GovernmentType14.GovernmentEffect governmentEffects = this.GetGovernmentEffects(country, gameState);
    Country country1 = gameState.countries[country];
    if (CountryUtils.ShouldRelationsBeDisplayed(gameState, country))
      country1.RelationshipWithPlayer += governmentEffects.Relations;
    if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
      country1.LiberalizationVector += governmentEffects.Liberalization;
    else
      country1.ForeignPolicyVector += governmentEffects.ForeignDiplomacy;
  }

  public override string GetDescription(Countries country, GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    GovernmentType14.GovernmentEffect governmentEffects = this.GetGovernmentEffects(country, gameState);
    bool change_name = gameState.countries[country].puppetType < Country.PuppetType.PuppetOtherState;
    if (Math.Sign(governmentEffects.Relations) != 0 && CountryUtils.ShouldRelationsBeDisplayed(gameState, country))
      textFormatter.AddCountryRelations(gameState, governmentEffects.Relations, country, change_name: change_name);
    if (Math.Sign(governmentEffects.Liberalization) != 0 && CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
      textFormatter.AddCountryLiberalization(gameState, governmentEffects.Liberalization, country, change_name: change_name);
    if (Math.Sign(governmentEffects.ForeignDiplomacy) != 0 && !CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
      textFormatter.AddDiplomacyVector(gameState, country, governmentEffects.ForeignDiplomacy, change_name: change_name);
    string str = textFormatter.Finalize();
    if (country == gameState.playerCountry && country == Countries.USSR)
      str = (string) null;
    if (!string.IsNullOrWhiteSpace(str))
      return $"<color=blue>{LanguageManager.inst["icon_desc", "icon_infl"]}</color>\n{textFormatter.FinalizeInColor()}";
    return $"<color=blue>{LanguageManager.inst["icon_desc", "icon_infl"]}</color>\n<color=red>{LanguageManager.inst["icon_desc", "icon26"]}.</color>";
  }

  private struct GovernmentEffect
  {
    public float Relations;
    public float Liberalization;
    public float ForeignDiplomacy;
  }
}
