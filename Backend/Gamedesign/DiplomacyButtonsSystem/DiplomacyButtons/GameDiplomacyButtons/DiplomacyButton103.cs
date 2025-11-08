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

[DiplomacyButton(103)]
public class DiplomacyButton103 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return gameState.playerCountry != country && gameState.countries[country].economyAlliance == Country.EconomyAllianceType.EU;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    int num = gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.EU ? 1 : 0;
    HashSet<Country.ZoneType> zoneTypes = new HashSet<Country.ZoneType>()
    {
      Country.ZoneType.EastEurope,
      Country.ZoneType.WestEurope,
      Country.ZoneType.SovietZone
    };
    List<Countries> sov = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    if (num != 0)
    {
      gameState.countries[gameState.playerCountry].economyAlliance = Country.EconomyAllianceType.None;
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (!c.Value.activeInGame || c.Value.economyAlliance != Country.EconomyAllianceType.EU)
          return false;
        Countries? puppetOf = c.Value.puppetOf;
        Countries playerCountry = gameState.playerCountry;
        return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue;
      })))
      {
        gameState.countries[keyValuePair.Key].economyAlliance = Country.EconomyAllianceType.None;
        gameState.countries[keyValuePair.Key].trade = true;
        if (!gameState.activeDiplomacyButtons.ContainsKey(2))
          gameState.activeDiplomacyButtons.Add(2, new Dictionary<Countries, DiplomacyButtonState>());
        if (!gameState.activeDiplomacyButtons[2].ContainsKey(keyValuePair.Key))
          gameState.activeDiplomacyButtons[2].Add(keyValuePair.Key, new DiplomacyButtonState());
      }
    }
    else
    {
      if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.COMECON)
      {
        foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == Country.EconomyAllianceType.COMECON && zoneTypes.Contains(c.Value.zoneType) && !sov.Contains(c.Key))))
          gameState.countries[keyValuePair.Key].economyAlliance = Country.EconomyAllianceType.EU;
        foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.COMECON || c.Value.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON)))
          gameState.countries[keyValuePair.Key].economyAlliance = Country.EconomyAllianceType.None;
      }
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.EU && c.Value.activeInGame)))
      {
        gameState.countries[keyValuePair.Key].trade = false;
        Dictionary<Countries, DiplomacyButtonState> dictionary;
        if (gameState.activeDiplomacyButtons.TryGetValue(2, out dictionary) && dictionary.ContainsKey(keyValuePair.Key))
          gameState.activeDiplomacyButtons[2].Remove(keyValuePair.Key);
      }
      gameState.countries[gameState.playerCountry].economyAlliance = Country.EconomyAllianceType.EU;
      DoctrineUtils.ChangeDoctrine(gameState, DoctrineType.COMECON, 1, AbstractDoctrine.DoctrineBranchType.Bottom);
    }
    this.SetTimeout(gameState, country, gameState.date.AddMonths(24));
    base.DoButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    (Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3) = EventUtils.CreateButtonEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    this.CreateButtonCondition(gameState, country, first, second, third);
    this.CreateButtonDescription(gameState, country, textFormatter1, textFormatter2, textFormatter3);
    DiplomacyButtonDrawInfo buttonDrawInfo = new DiplomacyButtonDrawInfo();
    DiplomacyButtonDrawInfo diplomacyButtonDrawInfo = buttonDrawInfo;
    GameState gameState1 = gameState;
    int id = this.Id;
    int country1 = (int) country;
    int buttonType = (int) this.ButtonType;
    string str = $"button{this.Id}var{(gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.EU ? 0 : 1)}";
    bool? IsButtonActive = new bool?();
    string unusialText = str;
    string buttonName = EventUtils.GetButtonName(gameState1, id, (Countries) country1, (Backend.Gamedesign.DiplomacyButtonType) buttonType, IsButtonActive, unusialText: unusialText);
    diplomacyButtonDrawInfo.buttonName = buttonName;
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic;
    buttonDrawInfo.conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0;
    buttonDrawInfo.isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0;
    buttonDrawInfo.conditionsText = EventUtils.GenerateConditions(first, second, third);
    buttonDrawInfo.buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3);
    return buttonDrawInfo;
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    int num = gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.EU ? 1 : 0;
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    if (this.GetTimeout(gameState, country).HasValue)
      conditionFormatter1.AddTimeButtonCondition(gameState, this.Id, country);
    if (num != 0)
    {
      conditionFormatter1.AddEconomyAllianceCondition(gameState, Countries.USSR, true, Country.EconomyAllianceType.EU);
    }
    else
    {
      conditionFormatter3.AddMarketEconomyCondition(gameState, true);
      conditionFormatter3.GetDoctrineType(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1, true);
      conditionFormatter1.AddAllEconomyAllianceMembersRelationsCondition(gameState, 75, Country.EconomyAllianceType.EU);
      conditionFormatter1.AddOnePartySystemCondition(gameState, false);
      conditionFormatter1.GetDoctrineType(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Bottom, 1, true, true);
      if (gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
        conditionFormatter1.GetDoctrineType(gameState, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Bottom, 1, true, true);
      conditionFormatter1.GetDoctrineType(gameState, DoctrineType.TradePolicy, AbstractDoctrine.DoctrineBranchType.Bottom, 0, true, true);
      conditionFormatter1.GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, true, true);
      conditionFormatter1.CheckDoctrine(gameState, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false, true);
      conditionFormatter1.CheckDoctrine(gameState, DoctrineType.InternationalTreaties, AbstractDoctrine.DoctrineBranchType.Top, 0, false, true);
      conditionFormatter1.CheckDoctrine(gameState, DoctrineType.PricingPolicy, AbstractDoctrine.DoctrineBranchType.Central, 0, false, true);
      conditionFormatter1.AddEconomyAllianceCondition(gameState, Countries.USSR, false, Country.EconomyAllianceType.EU);
      if (!gameState.eventsDone.ContainsKey(318))
        conditionFormatter1.AddCheckDateCondition(gameState, 3, 1992, true);
      else
        conditionFormatter1.CheckEvent(gameState, 318, true);
      conditionFormatter2.AddMilitaryAllianceCondition(gameState, gameState.playerCountry, false, Country.MilitaryAllianceType.WarsawPact);
      conditionFormatter2.AddMilitaryAllianceCondition(gameState, Countries.USA, false, Country.MilitaryAllianceType.NATO);
    }
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    int num = gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.EU ? 1 : 0;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddButtonTimer(gameState, 12);
    if (num != 0)
    {
      textFormatter1.AddCountryEconomyAlliance(false, gameState, Countries.USSR, Country.EconomyAllianceType.EU);
      textFormatter1.AddText(LanguageManager.inst["buttons_desc", "button103var2"]);
    }
    else
    {
      textFormatter1.AddCountryEconomyAlliance(true, gameState, Countries.USSR, Country.EconomyAllianceType.EU);
      textFormatter1.AddText(LanguageManager.inst["buttons_desc", "button103var0"]);
      textFormatter1.AddText(LanguageManager.inst["buttons_desc", "button103var1"]);
      textFormatter1.AddText(LanguageManager.inst["buttons_desc", "button103var3"] + ":", "#006400");
      textFormatter1.AddText("– " + LanguageManager.inst["statistic_values_names", "ServicesEffectiveness"]);
      textFormatter1.AddText("– " + LanguageManager.inst["statistic_values_names", "Export"]);
      textFormatter1.AddText("– " + LanguageManager.inst["statistic_values_names", "HeavyIndustryEffectiveness"]);
      EventCompletionState eventCompletionState;
      if (gameState.eventsDone.TryGetValue(316, out eventCompletionState) && eventCompletionState.choice == 0)
        return;
      textFormatter1.AddText(LanguageManager.inst["buttons_desc", "button103var4"] + ":", "#FF0000");
      textFormatter1.AddText("– " + LanguageManager.inst["statistic_values_names", "AgroEffectiveness"]);
      textFormatter1.AddText("– " + LanguageManager.inst["statistic_values_names", "ArmyIndustryEffectiveness"]);
      textFormatter1.AddText("– " + LanguageManager.inst["statistic_values_names", "LightIndustryEffectiveness"]);
    }
  }
}
