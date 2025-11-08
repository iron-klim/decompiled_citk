using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(45)]
public class DiplomacyButton45 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.USA;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    if (gameState.countries[Countries.USSR].militaryAlliance != Country.MilitaryAllianceType.PartnershipNATO)
    {
      gameState.countries[gameState.playerCountry].militaryAlliance = Country.MilitaryAllianceType.PartnershipNATO;
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact)))
        keyValuePair.Value.militaryAlliance = Country.MilitaryAllianceType.PartnershipNATO;
      this.SetTimeout(gameState, country, gameState.date.AddMonths(24));
      if (gameState.countries[Countries.China].activeInGame)
        gameState.countries[Countries.China].RelationshipWithPlayer -= 50f;
      EventManager.inst.ProccessEventImmediately(gameState, 217, true);
    }
    else
    {
      gameState.countries[gameState.playerCountry].militaryAlliance = Country.MilitaryAllianceType.None;
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (!c.Value.activeInGame || c.Value.militaryAlliance != Country.MilitaryAllianceType.PartnershipNATO && c.Value.militaryAlliance != Country.MilitaryAllianceType.NATO)
          return false;
        Countries? puppetOf = c.Value.puppetOf;
        Countries countries = Countries.USSR;
        return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
      })))
        keyValuePair.Value.militaryAlliance = Country.MilitaryAllianceType.None;
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (!c.Value.activeInGame)
          return false;
        return c.Value.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO || c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO;
      })))
        keyValuePair.Value.RelationshipWithPlayer -= 25f;
    }
    base.DoButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    Country country2 = gameState.countries[gameState.playerCountry];
    DiplomacyButtonDrawInfo buttonDrawInfo = new DiplomacyButtonDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    if (gameState.countries[Countries.USSR].militaryAlliance != Country.MilitaryAllianceType.PartnershipNATO)
    {
      conditionsFormatter1.CheckEvent(gameState, 214, true);
      conditionsFormatter1.AddMilitaryAllianceCondition(gameState, Countries.USA, true, Country.MilitaryAllianceType.NATO);
      conditionsFormatter1.AddMilitaryAllianceCondition(gameState, gameState.playerCountry, false, Country.MilitaryAllianceType.PartnershipNATO);
      if (country1.militaryAlliance != Country.MilitaryAllianceType.None)
        conditionsFormatter1.AddMilitaryAllianceCondition(gameState, gameState.playerCountry, false, country2.militaryAlliance);
      conditionsFormatter1.AddDefconCondition(gameState, 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal);
      conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Bottom, 1, true, true);
      conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, true, true);
      conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.InternationalTreaties, AbstractDoctrine.DoctrineBranchType.Bottom, 1, true, true);
      conditionsFormatter1.AddModifiesActiveCondition(gameState, 3, false);
      conditionsFormatter1.AddCheckAllMinisterCondition(gameState);
      conditionsFormatter1.AddCondition(LanguageManager.inst["buttons_desc", $"button{this.Id}var0"], !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO && (double) c.Value.RelationshipWithPlayer < 75.0)));
      conditionsFormatter2.GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true);
      conditionsFormatter2.HasFactionsDominateByList(gameState, new HashSet<Factions>()
      {
        Factions.Reformist,
        Factions.LiberalDemocracy,
        Factions.NeoTrotskyist
      }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      textFormatter.AddActiveEvent("events217Title");
      textFormatter.AddButtonTimer(gameState, 12);
      textFormatter.AddCountryMilitaryAlliance(true, gameState, gameState.playerCountry, Country.MilitaryAllianceType.PartnershipNATO);
    }
    else
    {
      conditionsFormatter1.AddMilitaryAllianceCondition(gameState, gameState.playerCountry, true, Country.MilitaryAllianceType.PartnershipNATO);
      if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
        conditionsFormatter1.AddDefconCondition(gameState, 3, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
      if (this.GetTimeout(gameState, country).HasValue)
        conditionsFormatter1.AddTimeButtonCondition(gameState, this.Id, country);
      textFormatter.AddCountryMilitaryAlliance(false, gameState, gameState.playerCountry, Country.MilitaryAllianceType.PartnershipNATO);
      textFormatter.AddCountryMilitaryAllianceRels(gameState, -25f, Country.MilitaryAllianceType.NATO);
      textFormatter.AddCountryMilitaryAllianceRels(gameState, -25f, Country.MilitaryAllianceType.PartnershipNATO);
      if (gameState.countries[Countries.China].activeInGame)
        textFormatter.AddCountryRelations(gameState, -50f, Countries.China, change_name: true);
    }
    buttonDrawInfo.buttonName = string.Format(LanguageManager.inst["buttons_names", $"button{this.Id}var{(gameState.countries[Countries.USSR].militaryAlliance != Country.MilitaryAllianceType.PartnershipNATO ? 0 : 1)}"]);
    buttonDrawInfo.conditionsMet = this.CheckConditions(conditionsFormatter1, conditionsFormatter2);
    buttonDrawInfo.conditionsText = this.GenerateConditions(conditionsFormatter1, conditionsFormatter2);
    buttonDrawInfo.buttonDescription = $"<color=blue>{LanguageManager.inst["buttons_names", "buttons_infl"]}</color>\n{textFormatter.Finalize()}";
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Military;
    buttonDrawInfo.isActive = buttonDrawInfo.conditionsMet;
    return buttonDrawInfo;
  }

  private string GenerateConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    string conditions = (string) null;
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2 + secondCondition.Finalize().Item2;
    else if (firstCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2;
    else if (secondCondition.HasConditions)
      conditions = secondCondition.Finalize().Item2;
    return conditions;
  }

  private bool CheckConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      return firstCondition.Finalize().Item1 && secondCondition.Finalize().Item1;
    if (firstCondition.HasConditions)
      return firstCondition.Finalize().Item1;
    return !secondCondition.HasConditions || secondCondition.Finalize().Item1;
  }
}
