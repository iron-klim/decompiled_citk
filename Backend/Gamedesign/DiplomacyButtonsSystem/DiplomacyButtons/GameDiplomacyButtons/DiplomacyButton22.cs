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

[DiplomacyButton(22)]
public class DiplomacyButton22 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    if (country != gameState.playerCountry && gameState.countries[country].puppetType == Country.PuppetType.EqualState)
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
    Country country1 = gameState.countries[country];
    country1.RelationshipWithPlayer -= 15f;
    gameState.RadicalsPower += 7f;
    gameState.LiberalizationLevel += 5f;
    country1.puppetType = Country.PuppetType.InnerState;
    country1.governmentType = gameState.countries[gameState.playerCountry].governmentType;
    country1.rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(country1.governmentType.Value);
    gameState.PoliticalPower -= country1.leaderType == Country.LeaderType.Loyal ? 50f : 75f;
    if (country == Countries.Russia)
    {
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == country && c.Value.traits.Contains(Traits.Chauvinist))))
      {
        keyValuePair.Value.RelationsToPlayer -= 10f;
        keyValuePair.Value.Power -= 10f;
      }
    }
    else
    {
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == country)))
      {
        keyValuePair.Value.RelationsToPlayer -= 10f;
        keyValuePair.Value.Power -= 10f;
      }
    }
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
    GameState gameState1 = gameState;
    int cou = (int) country;
    double num = gameState.countries[country].leaderType == Country.LeaderType.Loyal ? 50.0 : 75.0;
    conditionFormatter1.AddDiplomacyVectorCondition(gameState1, (Countries) cou, (float) num, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddRelationsWithCountryCondition(gameState, country, gameState.countries[country].leaderType == Country.LeaderType.Loyal ? 50f : 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddLeaderTypeCondition(gameState, country, Country.LeaderType.Separatist, false);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddChangePuppetType(gameState, country, gameState.playerCountry, Country.PuppetType.InnerState).AddText(LanguageManager.inst["icon_desc", "icon9"], "#006400");
    if (country == Countries.Russia)
    {
      textFormatter1.AddText($"{LanguageManager.inst["conditions", "Adds18"]} {LanguageManager.inst["trait_titles", $"trait{24}"]} {LanguageManager.inst["icon_desc", "icon53"]} {CountryUtils.GetCountryName(gameState, country, true)}: -10", "#FF0000");
      textFormatter1.AddText($"{LanguageManager.inst["conditions", "Adds9"]} {LanguageManager.inst["trait_titles", $"trait{24}"]} {LanguageManager.inst["icon_desc", "icon53"]} {CountryUtils.GetCountryName(gameState, country, true)}: -10", "#FF0000");
    }
    else
    {
      textFormatter1.AddSubjectPoliticLoyality(gameState, -10f, country);
      textFormatter1.AddSubjectPoliticPower(gameState, -10f, country);
    }
    textFormatter1.AddPoliticalPower(gameState.countries[country].leaderType == Country.LeaderType.Loyal ? -50f : -75f);
    textFormatter1.AddLiberalizationLevel(5f).AddRadicalsPower(7f).AddCountryRelations(gameState, -15f, country);
  }
}
