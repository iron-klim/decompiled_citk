using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DiplomacyIconsSystem.DiplomacyIcons.GameDiplomacyIcons;

[DiplomacyIcon(2)]
public class DiplomacyIconBase : AbstractDiplomacyIcon
{
  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return gameState.countries[country].hasBase != Country.BasesType.None;
  }

  public override DiplomacyIconDrawInfo GetIconDrawInfo(GameState gameState, Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[gameState.playerCountry];
    Country country2 = gameState.countries[country];
    switch (gameState.countries[country].hasBase)
    {
      case Country.BasesType.American:
        Dictionary<Countries, DiplomacyButtonState> dictionary;
        if (!gameState.activeDiplomacyButtons.TryGetValue(37, out dictionary) || !dictionary.ContainsKey(Countries.USA))
          textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon1"]}: 75", "#FF0000");
        textFormatter.AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue").AddAmericanEconomyLevel(gameState, -0.2f).AddAmericanArmyLevel(gameState, 0.1f);
        break;
      case Country.BasesType.Soviet:
        if (gameState.playerCountry == Countries.USSR)
        {
          textFormatter.AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue");
          textFormatter.AddText("— " + LanguageManager.inst["icon_desc", "icon0"], "#006400");
          textFormatter.AddCombatability(0.2f);
          if (CountryUtils.ShouldRelationsBeDisplayed(gameState, country))
            textFormatter.AddCountryRelations(gameState, 1f, country);
          if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
            textFormatter.AddCountryLiberalization(gameState, -1f, country);
          else
            textFormatter.AddDiplomacyVector(gameState, country, 1f);
          textFormatter.AddDiplomacyExpences(2f);
          if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
          {
            switch (country2.zoneType)
            {
              case Country.ZoneType.NorthAmerica:
              case Country.ZoneType.SouthAmerica:
                textFormatter.AddCountryRelations(gameState, -0.25f, Countries.USA, change_name: true);
                break;
            }
          }
          if (gameState.countries[Countries.China].activeInGame)
          {
            Countries? puppetOf = gameState.countries[Countries.China].puppetOf;
            Countries countries = Countries.USSR;
            if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) && gameState.countries[country].zoneType == Country.ZoneType.SouthEastAsia)
            {
              textFormatter.AddCountryRelations(gameState, -0.25f, Countries.China, change_name: true);
              break;
            }
            break;
          }
          break;
        }
        break;
    }
    return new DiplomacyIconDrawInfo()
    {
      header = string.Format(LanguageManager.inst["map_left_panel_ui", "military_base"], (object) CountryUtils.GetCountryName(gameState, gameState.countries[country].hasBase == Country.BasesType.American ? Countries.USA : Countries.USSR, true)),
      description = !string.IsNullOrEmpty(textFormatter.Finalize()) ? textFormatter.NewFinalizeInColor() : (string) null,
      iconId = (int) (gameState.countries[country].hasBase + 11)
    };
  }

  public override int GetExpenses(GameState gameState, Countries country)
  {
    return gameState.countries[country].hasBase == Country.BasesType.Soviet ? 2 : 0;
  }

  public override void Tick(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[gameState.playerCountry];
    Country country2 = gameState.countries[country];
    switch (gameState.countries[country].hasBase)
    {
      case Country.BasesType.American:
        gameState.AmericanArmyLevel += 0.1f;
        gameState.AmericanEconomyLevel -= 0.2f;
        break;
      case Country.BasesType.Soviet:
        if (gameState.playerCountry != Countries.USSR)
          break;
        gameState.Combatability += 0.2f;
        if (CountryUtils.ShouldRelationsBeDisplayed(gameState, country))
          ++country2.RelationshipWithPlayer;
        if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
          --country2.LiberalizationVector;
        else
          ++country2.ForeignPolicyVector;
        if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
        {
          switch (country2.zoneType)
          {
            case Country.ZoneType.NorthAmerica:
            case Country.ZoneType.SouthAmerica:
              gameState.countries[Countries.USA].RelationshipWithPlayer -= 0.25f;
              break;
          }
        }
        if (!gameState.countries[Countries.China].activeInGame)
          break;
        Countries? puppetOf = gameState.countries[Countries.China].puppetOf;
        Countries countries = Countries.USSR;
        if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue || gameState.countries[country].zoneType != Country.ZoneType.SouthEastAsia)
          break;
        gameState.countries[Countries.China].RelationshipWithPlayer -= 0.25f;
        break;
    }
  }
}
