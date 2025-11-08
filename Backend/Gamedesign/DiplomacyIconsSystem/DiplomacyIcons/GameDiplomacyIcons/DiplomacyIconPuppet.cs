using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyIconsSystem.DiplomacyIcons.GameDiplomacyIcons;

[DiplomacyIcon(4)]
public class DiplomacyIconPuppet : AbstractDiplomacyIcon
{
  private static readonly HashSet<Countries> specialCountries = new HashSet<Countries>()
  {
    Countries.Britain,
    Countries.France,
    Countries.China,
    Countries.USA,
    Countries.USSR
  };

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    if (country1.puppetType == Country.PuppetType.None)
      return false;
    return country1.puppetType != Country.PuppetType.UnderInfluence || !DiplomacyIconPuppet.specialCountries.Contains(country1.puppetOf.Value);
  }

  public override DiplomacyIconDrawInfo GetIconDrawInfo(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    switch (country1.puppetType)
    {
      case Country.PuppetType.Autonomy:
        if (country1.puppetOf.Value == Countries.USSR)
        {
          textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon7"]} {CountryUtils.GetCountryName(gameState, Countries.USSR, true)}", "#006400").AddText("— " + LanguageManager.inst["icon_desc", "icon38"], "#006400").AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: 75", "#006400").AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue").AddPoliticalPower(1f).AddText($"{LanguageManager.inst["icon_desc", "icon8"]} {CountryUtils.GetCountryName(gameState, country, true)}: -1", "#FF0000");
          break;
        }
        break;
      case Country.PuppetType.InnerState:
        if (country1.puppetOf.Value == Countries.USSR)
        {
          textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon9"]} {CountryUtils.GetCountryName(gameState, Countries.USSR, true)}", "#006400").AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: 50", "#006400").AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue").AddCountryRelations(gameState, 0.2f, country, change_name: true).AddText($"{LanguageManager.inst["icon_desc", "icon10"]} 75: {((double) country1.RelationshipWithPlayer > 75.0 ? "<sprite=0>" : "<sprite=1>")}").AddPoliticalPower(1f).AddRadicalsPower(-0.1f).AddLiberalizationLevel(-0.1f).AddText($"{LanguageManager.inst["icon_desc", "icon11"]} 50: {((double) country1.RelationshipWithPlayer < 50.0 ? "<sprite=0>" : "<sprite=1>")}").AddRadicalsPower(0.1f).AddLiberalizationLevel(0.1f).AddPoliticalPower(-1f);
          break;
        }
        break;
      case Country.PuppetType.EqualState:
        if (country1.puppetOf.Value == Countries.USSR)
        {
          if (gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom)
          {
            textFormatter.AddText("— " + LanguageManager.inst["icon_desc", "icon15"], "#FF0000").AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: 25", "#006400").AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue").AddCountryRelations(gameState, -0.5f, country, change_name: true).AddRadicalsPower(0.2f).AddLiberalizationLevel(0.2f).AddPoliticalPower(-3f);
            if (country != Countries.Russia)
              textFormatter.AddText(LanguageManager.inst["icon_desc", "icon14"] + ": -0.5", "#FF0000");
            textFormatter.AddText($"{LanguageManager.inst["icon_desc", "icon12"]} 25: {((double) country1.ForeignPolicyVector > 25.0 ? "<sprite=0>" : "<sprite=1>")}").AddDiplomacyVector(gameState, country, -0.2f).AddText(LanguageManager.inst["icon_desc", "icon44"], "#FF0000");
            break;
          }
          textFormatter.AddText("— " + LanguageManager.inst["icon_desc", "icon15"], "#FF0000").AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: 25", "#006400").AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue").AddText($"{string.Format(LanguageManager.inst["icon_desc", "icon16"], (object) 50, (object) 75)} {((double) country1.RelationshipWithPlayer > 75.0 || (double) country1.ForeignPolicyVector > 50.0 ? "<sprite=0>" : "<sprite=1>")}").AddPoliticalPower(1f).AddUnityLevel(0.1f).AddLiberalizationLevel(-0.1f).AddRadicalsPower(-0.1f).AddText($"{string.Format(LanguageManager.inst["icon_desc", "icon17"], (object) 50, (object) 75)} {((double) country1.RelationshipWithPlayer > 75.0 || (double) country1.ForeignPolicyVector > 50.0 ? "<sprite=1>" : "<sprite=0>")}").AddRadicalsPower(0.1f).AddLiberalizationLevel(0.1f).AddUnityLevel(-0.1f).AddPoliticalPower(-1f);
          break;
        }
        break;
      case Country.PuppetType.PuppetOtherState:
        switch (country1.puppetOf.Value)
        {
          case Countries.USSR:
            if (gameState.playerCountry == Countries.USSR)
            {
              if (!CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
                textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: 75", "#006400");
              textFormatter.AddText("— " + LanguageManager.inst["icon_desc", "icon39"], "#006400");
              textFormatter.AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue").AddCountryRelations(gameState, 0.2f, country);
              if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
              {
                textFormatter.AddCountryLiberalization(gameState, -0.5f, country);
                break;
              }
              break;
            }
            break;
          case Countries.USA:
            textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon3"]}: 25", "#FF0000").AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue");
            if (gameState.countries[Countries.USA].activeInGame)
            {
              textFormatter.AddAmericanArmyLevel(gameState, 1f).AddAmericanEconomyLevel(gameState, 1f).AddAmericanPopularHappiness(gameState, 1f);
              break;
            }
            break;
          default:
            textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon19"]} {CountryUtils.GetCountryName(gameState, country1.puppetOf.Value)}", "#FF0000");
            break;
        }
        break;
      case Country.PuppetType.Occupied:
        switch (country1.puppetOf.Value)
        {
          case Countries.USSR:
            if (gameState.playerCountry == Countries.USSR)
            {
              textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: 100", "#006400").AddText($"— {LanguageManager.inst["icon_desc", "icon2"]}: 100", "#006400");
              textFormatter.AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue").AddUnityLevel(-0.5f).AddCountryMilitaryAllianceRels(gameState, -1f, Country.MilitaryAllianceType.NATO).AddCountryMilitaryAllianceRels(gameState, -1f, Country.MilitaryAllianceType.PartnershipNATO).AddCombatability(-2.5f).AddArmyQuantityLevel(-2.5f).AddPoliticalPower(-25f);
              break;
            }
            textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon19"]} {CountryUtils.GetCountryName(gameState, country1.puppetOf.Value)}", "#FF0000").AddText($"— {LanguageManager.inst["icon_desc", "icon20"]} {CountryUtils.GetCountryName(gameState, country1.puppetOf.Value)}", "#FF0000");
            break;
          case Countries.USA:
            textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon19"]} {CountryUtils.GetCountryName(gameState, country1.puppetOf.Value)}", "#FF0000").AddText($"— {LanguageManager.inst["icon_desc", "icon20"]} {CountryUtils.GetCountryName(gameState, country1.puppetOf.Value)}", "#FF0000").AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue").AddAmericanPopularHappiness(gameState, -0.5f).AddAmericanArmyLevel(gameState, -1f);
            break;
          default:
            textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon19"]} {CountryUtils.GetCountryName(gameState, country1.puppetOf.Value)}", "#FF0000").AddText($"— {LanguageManager.inst["icon_desc", "icon20"]} {CountryUtils.GetCountryName(gameState, country1.puppetOf.Value)}", "#FF0000");
            break;
        }
        break;
    }
    DiplomacyIconDrawInfo iconDrawInfo = new DiplomacyIconDrawInfo();
    string format = LanguageManager.inst["puppet_type_name", country1.puppetType.ToString()];
    GameState gameState1 = gameState;
    int country2 = (int) country1.puppetOf.Value;
    Countries? puppetOf = country1.puppetOf;
    Countries countries1 = Countries.USA;
    int num;
    if (!(puppetOf.GetValueOrDefault() == countries1 & puppetOf.HasValue))
    {
      puppetOf = country1.puppetOf;
      Countries countries2 = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries2 & puppetOf.HasValue))
      {
        num = 0;
        goto label_30;
      }
    }
    num = 1;
label_30:
    string countryName = CountryUtils.GetCountryName(gameState1, (Countries) country2, num != 0);
    iconDrawInfo.header = string.Format(format, (object) countryName);
    iconDrawInfo.description = !string.IsNullOrEmpty(textFormatter.Finalize()) ? textFormatter.Finalize() : (string) null;
    iconDrawInfo.iconId = (int) (country1.puppetType + 18);
    return iconDrawInfo;
  }

  public override void Tick(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    switch (country1.puppetType)
    {
      case Country.PuppetType.Autonomy:
        if (country1.puppetOf.Value != Countries.USSR)
          break;
        gameState.PoliticalPower -= 0.5f;
        using (IEnumerator<KeyValuePair<Characters, CharacterInfo>> enumerator = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => p.Value.status == CharacterInfo.PoliticStatus.Alive && p.Value.homeLand == country && p.Value.homeLand != Countries.Russia && p.Key != gameState.politicPositions[PoliticPosition.President].Value)).GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            KeyValuePair<Characters, CharacterInfo> current = enumerator.Current;
            --gameState.characters[current.Key].RelationsToPlayer;
          }
          break;
        }
      case Country.PuppetType.InnerState:
        if (country1.puppetOf.Value != Countries.USSR)
          break;
        gameState.countries[country].RelationshipWithPlayer += 0.2f;
        if ((double) country1.RelationshipWithPlayer > 75.0)
        {
          ++gameState.PoliticalPower;
          gameState.RadicalsPower -= 0.1f;
          gameState.LiberalizationLevel -= 0.1f;
          break;
        }
        if ((double) country1.RelationshipWithPlayer >= 50.0)
          break;
        gameState.RadicalsPower += 0.1f;
        gameState.LiberalizationLevel += 0.1f;
        --gameState.PoliticalPower;
        break;
      case Country.PuppetType.EqualState:
        if (country1.puppetOf.Value != Countries.USSR)
          break;
        if (gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom)
        {
          gameState.countries[country].RelationshipWithPlayer -= 0.5f;
          gameState.RadicalsPower += 0.2f;
          gameState.LiberalizationLevel += 0.2f;
          gameState.PoliticalPower -= 3f;
          if (country != Countries.Russia)
          {
            foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => p.Value.status == CharacterInfo.PoliticStatus.Alive && p.Value.homeLand != country && p.Key != gameState.politicPositions[PoliticPosition.President].Value)))
              gameState.characters[keyValuePair.Key].RelationsToPlayer -= 0.5f;
          }
          if ((double) country1.ForeignPolicyVector <= 25.0)
            break;
          gameState.countries[country].ForeignPolicyVector -= 0.2f;
          break;
        }
        if ((double) country1.RelationshipWithPlayer > 75.0 || (double) country1.ForeignPolicyVector > 50.0)
        {
          ++gameState.PoliticalPower;
          gameState.UnityLevel += 0.1f;
          gameState.LiberalizationLevel -= 0.1f;
          gameState.RadicalsPower -= 0.1f;
          break;
        }
        --gameState.PoliticalPower;
        gameState.UnityLevel -= 0.1f;
        gameState.LiberalizationLevel += 0.1f;
        gameState.RadicalsPower += 0.1f;
        break;
      case Country.PuppetType.PuppetOtherState:
        switch (country1.puppetOf.Value)
        {
          case Countries.USSR:
            if (gameState.playerCountry != Countries.USSR)
              return;
            country1.RelationshipWithPlayer += 0.2f;
            if (!CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
              return;
            country1.LiberalizationVector -= 0.5f;
            return;
          case Countries.USA:
            ++gameState.AmericanArmyLevel;
            ++gameState.AmericanEconomyLevel;
            ++gameState.AmericanPopularHappiness;
            return;
          default:
            country1.ForeignPolicyVector = gameState.countries[country1.puppetOf.Value].ForeignPolicyVector;
            return;
        }
      case Country.PuppetType.Occupied:
        switch (country1.puppetOf.Value)
        {
          case Countries.USSR:
            if (gameState.playerCountry == Countries.USSR)
            {
              gameState.UnityLevel -= 0.5f;
              gameState.Combatability -= 2.5f;
              gameState.ArmyQuantityLevel -= 2.5f;
              gameState.PoliticalPower -= 25f;
              using (IEnumerator<KeyValuePair<Countries, Country>> enumerator = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
              {
                if (!c.Value.activeInGame)
                  return false;
                Country.MilitaryAllianceType militaryAlliance = c.Value.militaryAlliance;
                return (militaryAlliance == Country.MilitaryAllianceType.NATO ? 0 : (militaryAlliance != Country.MilitaryAllianceType.PartnershipNATO ? 1 : 0)) == 0;
              })).GetEnumerator())
              {
                while (enumerator.MoveNext())
                  --enumerator.Current.Value.RelationshipWithPlayer;
                return;
              }
            }
            country1.ForeignPolicyVector = gameState.countries[country1.puppetOf.Value].ForeignPolicyVector;
            country1.RelationshipWithPlayer = gameState.countries[country1.puppetOf.Value].RelationshipWithPlayer;
            return;
          case Countries.USA:
            country1.ForeignPolicyVector = gameState.countries[country1.puppetOf.Value].ForeignPolicyVector;
            country1.RelationshipWithPlayer = gameState.countries[country1.puppetOf.Value].RelationshipWithPlayer;
            gameState.AmericanPopularHappiness -= 0.5f;
            --gameState.AmericanArmyLevel;
            return;
          default:
            country1.ForeignPolicyVector = gameState.countries[country1.puppetOf.Value].ForeignPolicyVector;
            country1.RelationshipWithPlayer = gameState.countries[country1.puppetOf.Value].RelationshipWithPlayer;
            return;
        }
    }
  }
}
