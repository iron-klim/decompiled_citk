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

[DiplomacyButton(88)]
public class DiplomacyButton88 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.Israel;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    HashSet<Countries> notNeeded = new HashSet<Countries>()
    {
      Countries.Kurdistan,
      Countries.NorthYemen,
      Countries.SouthYemen,
      Countries.UnitedYemen,
      Countries.Israel,
      Countries.IranAzerbaijan,
      Countries.GilanMazendaran
    };
    foreach (Countries key in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame || c.Value.hasBase == Country.BasesType.Soviet || notNeeded.Contains(c.Key) || c.Value.zoneType != Country.ZoneType.MiddleEast)
        return false;
      Countries? puppetOf = c.Value.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      return !(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue) || c.Value.puppetType >= Country.PuppetType.Occupied || c.Value.economyAlliance == Country.EconomyAllianceType.COMECON || c.Value.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON;
    })).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (c => c.Key)).ToList<Countries>())
    {
      Country country1 = gameState.countries[key];
      country1.puppetOf = new Countries?();
      country1.puppetType = Country.PuppetType.None;
      country1.economyAlliance = Country.EconomyAllianceType.None;
      country1.trade = false;
      Dictionary<Countries, DiplomacyButtonState> dictionary;
      if (gameState.activeDiplomacyButtons.TryGetValue(2, out dictionary) && dictionary.ContainsKey(key))
        gameState.activeDiplomacyButtons[2].Remove(key);
    }
    gameState.countries[Countries.Israel].RelationshipWithPlayer += 25f;
    gameState.countries[Countries.USA].RelationshipWithPlayer += 25f;
    this.AccepteButton(gameState, Countries.Israel);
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
      buttonDescription = $"{LanguageManager.inst["buttons_desc", "button88var0"]}\n{EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3)}"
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
    int id = this.Id;
    conditionFormatter1.AddDiplomacyButtonAccepted(gameState1, id, Countries.Israel, false);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact)))
      conditionFormatter2.AddAllMilitaryAllianceRelationsCondition(gameState, 90, Country.MilitaryAllianceType.WarsawPact);
    conditionFormatter2.AddMilitaryAllianceCount(gameState, 1, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.LessOE, Country.MilitaryAllianceType.WarsawPact);
    conditionFormatter2.AddMilitaryAllianceCondition(gameState, gameState.playerCountry, true, Country.MilitaryAllianceType.PartnershipNATO);
    conditionFormatter3.GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true, true);
    conditionFormatter3.HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    HashSet<Countries> notNeeded = new HashSet<Countries>()
    {
      Countries.Kurdistan,
      Countries.NorthYemen,
      Countries.SouthYemen,
      Countries.UnitedYemen,
      Countries.Israel,
      Countries.IranAzerbaijan,
      Countries.GilanMazendaran
    };
    List<Countries> list = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame || c.Value.hasBase == Country.BasesType.Soviet || notNeeded.Contains(c.Key) || c.Value.zoneType != Country.ZoneType.MiddleEast)
        return false;
      Countries? puppetOf = c.Value.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      return !(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue) || c.Value.puppetType >= Country.PuppetType.Occupied || c.Value.economyAlliance == Country.EconomyAllianceType.COMECON || c.Value.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON;
    })).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (c => c.Key)).ToList<Countries>();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddCountryRelations(gameState, 25f, Countries.Israel);
    textFormatter1.AddCountryRelations(gameState, 25f, Countries.USA);
    textFormatter1.AddText(LanguageManager.inst["events", "events103Adds1"] + ": -40", "#FF0000");
    textFormatter1.AddText($"{LanguageManager.inst["buttons_desc", "button88"]}: {string.Join(", ", list.Select<Countries, string>((Func<Countries, string>) (r => CountryUtils.GetCountryName(gameState, r))))}");
    if (country != Countries.Israel)
      return;
    textFormatter1.AddCountryModifies(Countries.Israel, 0, false);
  }
}
