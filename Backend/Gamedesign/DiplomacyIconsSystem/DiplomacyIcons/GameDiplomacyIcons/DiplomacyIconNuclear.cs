using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyIconsSystem.DiplomacyIcons.GameDiplomacyIcons;

[DiplomacyIcon(7)]
public class DiplomacyIconNuclear : AbstractDiplomacyIcon
{
  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return gameState.countries[country].hasNuclearWeapon || gameState.countries[country].nuclearPower;
  }

  public override DiplomacyIconDrawInfo GetIconDrawInfo(GameState gameState, Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[country];
    int defcon = gameState.countries[Countries.USA].activeInGame ? gameState.Defcon : 0;
    float bonus = this.GetBonus(gameState);
    bool debuff = this.ShouldApplyDebuff(gameState, bonus);
    this.IsNuclearWeaponActive(gameState, country, textFormatter);
    if (gameState.countries[country].nuclearPower)
    {
      if (country != Countries.USA)
      {
        textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon3"]}: 90", "#FF0000");
        textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: 10", "#006400");
      }
      else
        textFormatter.AddText(LanguageManager.inst["conditions", "NoEffects"], "red");
    }
    else if (country == gameState.regionsStorage[Regions.MainRussia])
      textFormatter.AddText(LanguageManager.inst["conditions", "NoEffects"], "red");
    else if (!this.IsSovietRepublic(gameState, country) && country1.hasNuclearWeapon)
      this.ApplyNegativeEffects(textFormatter, gameState, country);
    else if (country1.hasNuclearWeapon)
      this.ApplyNuclearEffects(textFormatter, gameState, country, defcon, debuff);
    return new DiplomacyIconDrawInfo()
    {
      header = LanguageManager.inst["map_left_panel_ui", gameState.countries[country].nuclearPower ? "nuclear_Power" : "nuclear_weapon"] ?? "",
      description = $"<color=blue>{LanguageManager.inst["icon_desc", "icon_infl"]}</color>\n{textFormatter.NewFinalizeInColor()}",
      iconId = 28
    };
  }

  private void IsNuclearWeaponActive(GameState gameState, Countries country, Backend.Gamedesign.Utils.TextFormatter.TextFormatter opis)
  {
    if (!CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country))
      return;
    if (!gameState.countries[country].isNuclearWeaponActive || (double) gameState.WarheadsQuantity < 5.0)
      opis.AddText($"{LanguageManager.inst["conditions", "status"]}: {LanguageManager.inst["conditions", "disactive_nw"]}");
    else
      opis.AddText($"{LanguageManager.inst["conditions", "status"]}: {LanguageManager.inst["conditions", "active_nw"]}");
  }

  public override void Tick(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    float bonus = this.GetBonus(gameState);
    bool debuff = this.ShouldApplyDebuff(gameState, bonus);
    int defcon = gameState.countries[Countries.USA].activeInGame ? gameState.Defcon : 0;
    country1.isNuclearWeaponActive = (double) gameState.WarheadsQuantity >= 5.0;
    if (country == Countries.Russia)
      return;
    if (!this.IsSovietRepublic(gameState, country) && country1.hasNuclearWeapon)
    {
      this.ApplyNegativeEffects(gameState, country);
    }
    else
    {
      if (!country1.hasNuclearWeapon)
        return;
      this.ApplyNuclearEffects(gameState, country, defcon, debuff);
    }
  }

  private float GetBonus(GameState gameState)
  {
    return gameState.doctrines[DoctrineType.InternationalTreaties].branch != AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.InternationalTreaties].number != 1 ? 10f : 20f;
  }

  private bool ShouldApplyDebuff(GameState gameState, float bonus)
  {
    int num = (int) Math.Floor((double) gameState.WarheadsQuantity / (double) bonus);
    return gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.hasNuclearWeapon && CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(c.Key))) > num;
  }

  private bool IsSovietRepublic(GameState gameState, Countries country)
  {
    return CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country);
  }

  private void ApplyNegativeEffects(Backend.Gamedesign.Utils.TextFormatter.TextFormatter opis, GameState gameState, Countries country)
  {
    opis.AddCountryRelations(gameState, -1f, country, change_name: true);
    opis.AddMilitaryStaffLoyalty(-0.5f);
    opis.AddWarheadsQuantity(-0.5f);
    opis.AddPoliticalPower(-10f);
  }

  private void ApplyNegativeEffects(GameState gameState, Countries country)
  {
    --gameState.countries[country].RelationshipWithPlayer;
    gameState.MilitaryStaffLoyalty -= 0.5f;
    gameState.WarheadsQuantity -= 0.5f;
    gameState.PoliticalPower -= 10f;
  }

  private void ApplyNuclearEffects(
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter opis,
    GameState gameState,
    Countries country,
    int defcon,
    bool debuff)
  {
    Country country1 = gameState.countries[country];
    if (country == gameState.regionsStorage[Regions.MainRussia])
      return;
    if (!country1.isNuclearWeaponActive || (double) gameState.WarheadsQuantity < 5.0)
    {
      opis.AddCountryRelations(gameState, -1f, country, change_name: true);
      opis.AddMilitaryStaffLoyalty(-0.5f);
      opis.AddSpecialServicesLoyalty(-0.5f);
      opis.AddPoliticalPower(-10f);
    }
    else
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.activeInGame && cou.Key != gameState.playerCountry && cou.Value.nuclearPower)))
        opis.AddCountryRelations(gameState, debuff ? (float) ((0.6000000238418579 - (double) defcon / 10.0) / 2.0) : (float) (0.6000000238418579 - (double) defcon / 10.0), keyValuePair.Key, change_name: true);
      opis.AddSubjectPoliticLoyality(gameState, debuff ? -0.5f : 1f, country);
      opis.AddCountryRelations(gameState, debuff ? -0.4f : 0.2f, country, change_name: true);
      opis.AddPoliticalPower(debuff ? -10f : -5f);
      opis.AddText("— " + LanguageManager.inst["buttons_desc", "button43var0"], "#FF0000");
    }
  }

  private void ApplyNuclearEffects(
    GameState gameState,
    Countries country,
    int defcon,
    bool debuff)
  {
    Country couInfo = gameState.countries[country];
    if (couInfo.isNuclearWeaponActive)
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.activeInGame && cou.Key != gameState.playerCountry && cou.Value.nuclearPower)))
        gameState.countries[keyValuePair.Key].RelationshipWithPlayer += debuff ? (float) ((0.6000000238418579 - (double) defcon / 10.0) / 2.0) : (float) (0.6000000238418579 - (double) defcon / 10.0);
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Value.homeLand == country && couInfo.activeInGame)))
        keyValuePair.Value.RelationsToPlayer += debuff ? -0.5f : 1f;
      gameState.PoliticalPower += debuff ? -10f : -5f;
    }
    else
    {
      --couInfo.RelationshipWithPlayer;
      gameState.MilitaryStaffLoyalty -= 0.5f;
      gameState.SpecialServicesLoyalty -= 0.5f;
      gameState.PoliticalPower -= 10f;
    }
  }
}
