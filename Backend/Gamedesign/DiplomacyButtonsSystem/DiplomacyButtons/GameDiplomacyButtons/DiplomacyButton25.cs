using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(25)]
public class DiplomacyButton25 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    if (country != gameState.playerCountry && country != Countries.Russia && gameState.countries[country].puppetType == Country.PuppetType.EqualState)
    {
      Countries? puppetOf = gameState.countries[country].puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
        return gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom;
    }
    return false;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    if (this.IsButtonActive(gameState, country))
    {
      this.DeactivateButton(gameState, country);
    }
    else
    {
      this.ActivateButton(gameState, country);
      gameState.PoliticalPower -= 50f;
    }
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    List<Countries>[] countriesListArray = new List<Countries>[4]
    {
      new List<Countries>()
      {
        Countries.Estonia,
        Countries.Latvia,
        Countries.Litva
      },
      new List<Countries>()
      {
        Countries.Moldavia,
        Countries.Russia,
        Countries.Ukraine,
        Countries.Belorussia
      },
      new List<Countries>()
      {
        Countries.Azerbaijan,
        Countries.Armenia,
        Countries.Georgia
      },
      new List<Countries>()
      {
        Countries.Tajikistan,
        Countries.Turkmenia,
        Countries.Kazakhstan,
        Countries.Uzbekistan,
        Countries.Kyrgizia
      }
    };
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.zoneType == Country.ZoneType.SovietZone && c.Value.puppetType < Country.PuppetType.PuppetOtherState)))
    {
      if (keyValuePair.Key == country)
      {
        --keyValuePair.Value.RelationshipWithPlayer;
        keyValuePair.Value.ForeignPolicyVector += 2f;
      }
      else
      {
        foreach (List<Countries> countriesList in countriesListArray)
        {
          if (countriesList.Contains(keyValuePair.Key) && countriesList.Contains(country))
          {
            --keyValuePair.Value.RelationshipWithPlayer;
            break;
          }
        }
      }
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame)))
    {
      if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, keyValuePair.Value))
        keyValuePair.Value.RelationshipWithPlayer -= 0.25f;
      if (CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, keyValuePair.Value))
        keyValuePair.Value.RelationshipWithPlayer -= 0.25f;
    }
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == country)))
      keyValuePair.Value.RelationsToPlayer -= 2f;
    gameState.PoliticalPower -= 10f;
    Countries? puppetOf = gameState.countries[country].puppetOf;
    Countries playerCountry = gameState.playerCountry;
    if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && (double) StatisticUtils.GetIPI(gameState) >= 6.0 && gameState.countries[country].leaderType != Country.LeaderType.Loyal)
      return;
    this.DeactivateButton(gameState, country);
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
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Economic,
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      conditionsText = EventUtils.GenerateConditions(first, second, third),
      buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3, this.IsButtonActive(gameState, country))
    };
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    if (this.IsButtonActive(gameState, country))
      return;
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    conditionFormatter1.AddLeaderTypeCondition(gameState, country, Country.LeaderType.Loyal, false).AddProductionPotentialCondition(gameState, 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    if (!this.IsButtonActive(gameState, country))
      textFormatter1.AddPoliticalPower(-50f);
    GameState gameState1 = gameState;
    int country1 = (int) country;
    textFormatter2.AddDiplomacyVector(gameState1, (Countries) country1, 2f, change_name: true).AddCountryRelations(gameState, -1f, country, change_name: true).AddText($"{LanguageManager.inst["buttons_desc", "button25var0"]} {this.AddStringDecription(gameState, country)}: -1", "#FF0000").AddEnemiesRelations(gameState, -0.25f).AddText(LanguageManager.inst["icon_desc", "icon14"] + ": -2", "#FF0000").AddPoliticalPower(-10f);
    textFormatter3.AddText(LanguageManager.inst["buttons_desc", "button25var1"]);
  }

  private string AddStringDecription(GameState gameState, Countries country)
  {
    List<List<Countries>> regionGroups = new List<List<Countries>>()
    {
      new List<Countries>()
      {
        Countries.Estonia,
        Countries.Latvia,
        Countries.Litva
      },
      new List<Countries>()
      {
        Countries.Moldavia,
        Countries.Russia,
        Countries.Ukraine,
        Countries.Belorussia
      },
      new List<Countries>()
      {
        Countries.Azerbaijan,
        Countries.Armenia,
        Countries.Georgia
      },
      new List<Countries>()
      {
        Countries.Tajikistan,
        Countries.Turkmenia,
        Countries.Kazakhstan,
        Countries.Uzbekistan,
        Countries.Kyrgizia
      }
    };
    return string.Join(", ", gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.zoneType == Country.ZoneType.SovietZone && c.Value.puppetType < Country.PuppetType.PuppetOtherState && c.Key != country && regionGroups.Any<List<Countries>>((Func<List<Countries>, bool>) (group => group.Contains(c.Key) && group.Contains(country))))).Select<KeyValuePair<Countries, Country>, string>((Func<KeyValuePair<Countries, Country>, string>) (c => CountryUtils.GetCountryName(gameState, c.Key, true))));
  }
}
