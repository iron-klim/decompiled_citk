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

[DiplomacyButton(23)]
public class DiplomacyButton23 : AbstractDiplomacyButton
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
    gameState.countries[country].puppetType = Country.PuppetType.InnerState;
    gameState.countries[country].governmentType = gameState.countries[gameState.playerCountry].governmentType;
    gameState.countries[country].rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(gameState.countries[country].governmentType.Value);
    if (gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopLeft && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 2)
      gameState.PoliticalPower -= 125f;
    else
      gameState.PoliticalPower -= 100f;
    if (country == Countries.Russia)
    {
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == country && c.Value.traits.Contains(Traits.Chauvinist))))
      {
        keyValuePair.Value.RelationsToPlayer -= 25f;
        keyValuePair.Value.Power -= 25f;
      }
    }
    else
    {
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == country)))
      {
        keyValuePair.Value.RelationsToPlayer -= 25f;
        keyValuePair.Value.Power -= 25f;
      }
    }
    gameState.Combatability -= 5f;
    gameState.MilitaryStaffLoyalty -= 5f;
    gameState.ArmyLoyalty -= 5f;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame)))
    {
      if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, gameState.countries[keyValuePair.Key]))
      {
        keyValuePair.Value.ForeignPolicyVector -= 5f;
        keyValuePair.Value.RelationshipWithPlayer -= 5f;
      }
      if (CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, gameState.countries[keyValuePair.Key]))
      {
        keyValuePair.Value.ForeignPolicyVector -= 5f;
        keyValuePair.Value.RelationshipWithPlayer -= 5f;
      }
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (c.Value.activeInGame)
      {
        Countries? puppetOf = c.Value.puppetOf;
        Countries playerCountry = gameState.playerCountry;
        if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && c.Value.puppetType < Country.PuppetType.PuppetOtherState)
          return c.Value.leaderType != 0;
      }
      return false;
    })))
      keyValuePair.Value.RelationshipWithPlayer -= 10f;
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
    GameState gameState1 = gameState;
    int country1 = (int) country;
    conditionFormatter1.AddLeaderTypeCondition(gameState1, (Countries) country1, Country.LeaderType.Separatist, true).AddReserveVsDebtCondition(gameState, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater).AddCombatabilityCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddGeneralsLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddSoldiersLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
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
      textFormatter1.AddText($"{LanguageManager.inst["conditions", "Adds18"]} {LanguageManager.inst["trait_titles", $"trait{24}"]} {LanguageManager.inst["icon_desc", "icon53"]} {CountryUtils.GetCountryName(gameState, country, true)}: -25", "#FF0000");
      textFormatter1.AddText($"{LanguageManager.inst["conditions", "Adds9"]} {LanguageManager.inst["trait_titles", $"trait{24}"]} {LanguageManager.inst["icon_desc", "icon53"]} {CountryUtils.GetCountryName(gameState, country, true)}: -25", "#FF0000");
    }
    else
    {
      textFormatter1.AddSubjectPoliticLoyality(gameState, -25f, country);
      textFormatter1.AddSubjectPoliticPower(gameState, -25f, country);
    }
    textFormatter1.AddCombatability(-5f);
    textFormatter1.AddPoliticalPower(-100f).AddMilitaryStaffLoyalty(-5f).AddArmyLoyalty(-5f).AddEnemiesDiplomacyVector(gameState, -5f).AddEnemiesRelations(gameState, -5f).AddText(LanguageManager.inst["buttons_desc", "button23var1"], "#FF0000");
  }
}
