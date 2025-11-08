using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Backend.OtherUtils;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.MapSystem.MapModes.GameMapModes;

[MapMode(8)]
public class MapMode8 : AbstractMapMode
{
  public override (string desc, string title)? GetCountryPopUp(
    Countries country,
    GameState gameState,
    GameRules gameRules)
  {
    bool flag = this.HasConditionCompleted(gameState, country);
    if (gameState.countries[country].stateOfEmergency > 0)
      return new (string, string)?((LanguageManager.inst["diplomacy_country_icons", "stateOfEmergency"], LanguageManager.inst["conditions", "Adds39"]));
    return flag ? new (string, string)?((string.Empty, LanguageManager.inst["diplomacy_country_icons", "stateOfEmergency_avaliable"])) : new (string, string)?();
  }

  public override MapBorderType GetBorderType(
    Regions region1,
    Regions region2,
    GameState gameState,
    GameRules gameRules)
  {
    Countries key1 = gameState.regionsStorage[region1];
    Countries key2 = gameState.regionsStorage[region2];
    if (key1 == key2)
      return MapBorderType.None;
    Countries? puppetOf1 = gameState.countries[key1].puppetOf;
    Countries countries1 = key2;
    if (!(puppetOf1.GetValueOrDefault() == countries1 & puppetOf1.HasValue))
    {
      puppetOf1 = gameState.countries[key2].puppetOf;
      Countries countries2 = key1;
      if (!(puppetOf1.GetValueOrDefault() == countries2 & puppetOf1.HasValue))
      {
        puppetOf1 = gameState.countries[key1].puppetOf;
        Countries? puppetOf2 = gameState.countries[key2].puppetOf;
        if (puppetOf1.GetValueOrDefault() == puppetOf2.GetValueOrDefault() & puppetOf1.HasValue == puppetOf2.HasValue && (gameState.countries[key1].puppetType == Country.PuppetType.Occupied && gameState.countries[key2].puppetType == Country.PuppetType.Occupied || gameState.countries[key1].puppetType == Country.PuppetType.Occupied && gameState.countries[key2].puppetType < Country.PuppetType.PuppetOtherState || gameState.countries[key1].puppetType < Country.PuppetType.PuppetOtherState && gameState.countries[key2].puppetType == Country.PuppetType.Occupied || gameState.countries[key1].puppetType < Country.PuppetType.PuppetOtherState && gameState.countries[key2].puppetType < Country.PuppetType.PuppetOtherState))
          return MapBorderType.Semitransparent;
        goto label_8;
      }
    }
    puppetOf1 = gameState.countries[key1].puppetOf;
    Countries countries3 = key2;
    Countries key3 = puppetOf1.GetValueOrDefault() == countries3 & puppetOf1.HasValue ? key1 : key2;
    if (gameState.countries[key3].puppetType == Country.PuppetType.Occupied || gameState.countries[key3].puppetType < Country.PuppetType.PuppetOtherState)
      return MapBorderType.Semitransparent;
label_8:
    return MapBorderType.Opaque;
  }

  private bool HasConditionCompleted(GameState gameState, Countries country)
  {
    if (country == gameState.playerCountry || !CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country) || (double) gameState.PoliticalPower < 25.0 || gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      return false;
    if ((double) gameState.countries[country].ForeignPolicyVector >= 75.0 || gameState.countries[country].leaderType != Country.LeaderType.Separatist)
      return true;
    DoctrineState doctrineState;
    return gameState.doctrines.TryGetValue(DoctrineType.StateStructure, out doctrineState) && doctrineState.branch == AbstractDoctrine.DoctrineBranchType.TopLeft && doctrineState.number == 2;
  }

  public override Color GetCountryRegionsColor(
    Countries country,
    Regions region,
    GameState gameState,
    GameRules gameRules)
  {
    if (gameState.countries[country].stateOfEmergency > 0)
      return gameRules.militaryAllianceColors[Country.MilitaryAllianceType.WarsawPact].FromTupleToColor();
    return this.HasConditionCompleted(gameState, country) ? gameRules.countriesColors[Countries.China].FromTupleToColor() : Color.white;
  }
}
