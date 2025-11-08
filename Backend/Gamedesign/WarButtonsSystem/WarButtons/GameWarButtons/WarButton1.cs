using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.WarButtonsSystem.WarButtons.GameWarButtons;

[WarButton(WarButtonsTypes.NapalmStrike)]
public class WarButton1 : AbstractWarButton
{
  public override AbstractWarButton.WarButtonType ButtonDisplayType
  {
    get => AbstractWarButton.WarButtonType.OneTimeButton;
  }

  public override AbstractWarButton.WarButtonPosition ButtonPositionType
  {
    get => AbstractWarButton.WarButtonPosition.OpponentSide;
  }

  public override AbstractWarButton.WarButtonScope ButtonScope
  {
    get => AbstractWarButton.WarButtonScope.Sector;
  }

  public override WarButtonDrawInfo GetButtonDrawInfo(
    GameState gameState,
    Wars war,
    int sectorNumber)
  {
    WarButtonDrawInfo buttonDrawInfo = base.GetButtonDrawInfo(gameState, war, sectorNumber);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    WarInfo currentWar = gameState.currentWars[war];
    conditionsFormatter.AddGeneralsLoyalCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatter.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (gameState.politicPositions[PoliticPosition.ForeignSecretary].HasValue)
      conditionsFormatter.AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.ForeignSecretary].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    else
      conditionsFormatter.AddCheckThisMinisterCondition(gameState, PoliticPosition.ForeignSecretary);
    conditionsFormatter.GetDoctrineType(gameState, DoctrineType.InternationalTreaties, AbstractDoctrine.DoctrineBranchType.Top, 2, true, true);
    conditionsFormatter.GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false, true);
    conditionsFormatter.GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, false, true);
    conditionsFormatter.UsedNapalm(currentWar.sectors[sectorNumber]);
    conditionsFormatter.RegionNotUnderOurSide(currentWar.sectors[sectorNumber], currentWar.PlayersSide(gameState).Value);
    (bool, string) tuple = conditionsFormatter.Finalize();
    Country.MilitaryAllianceType militaryAlliance = gameState.countries[gameState.playerCountry].militaryAlliance;
    buttonDrawInfo.title = LanguageManager.inst["wars_buttons_name", $"var{(int) this.Type}Set"] ?? "";
    buttonDrawInfo.canBeActivated = tuple.Item1;
    textFormatter.AddOnPressInfluenceText().AddPoliticalPower(-100f).AddRadicalsPower(5f).AddIntelligentsiaLoyalty(-15f).AddEnemiesRelations(gameState, -15f).AddCountryMilitaryAllianceRels(gameState, 5f, militaryAlliance).AddCountryLiberalizationAlliance(gameState, 15f, militaryAlliance).DestroyWarBuildingsInRegion().AddWarMoraleToEnemySide(gameState, -15f, war).AddWarControlToTheEnemyRegion(gameState, -5f, war);
    buttonDrawInfo.description = $"{LanguageManager.inst["wars_buttons_desc", $"var{(int) this.Type}"]}\n{tuple.Item2}{textFormatter.Finalize()}";
    return buttonDrawInfo;
  }

  public override void ProcessPress(GameState gameState, Wars war, int sectorNumber)
  {
    Country country1 = gameState.countries[gameState.playerCountry];
    WarInfo currentWar = gameState.currentWars[war];
    gameState.PoliticalPower -= 100f;
    gameState.RadicalsPower += 5f;
    gameState.IntelligentsiaLoyalty -= 15f;
    currentWar.sectors[sectorNumber].wasDestroyed = true;
    currentWar.sectors[sectorNumber].napalmAttacked = true;
    currentWar.AddEnemySideSectorsMorale(gameState, -15f);
    currentWar.sectors[sectorNumber].Control -= currentWar.PlayersSide(gameState).Value == 1 ? 5f : -5f;
    if (country1.militaryAlliance != Country.MilitaryAllianceType.WarsawPact && country1.economyAlliance != Country.EconomyAllianceType.COMECON && country1.economyAlliance != Country.EconomyAllianceType.AssociativeCOMECON && country1.militaryAlliance != Country.MilitaryAllianceType.OfficialNeutrality)
    {
      foreach (KeyValuePair<Countries, Country> country2 in gameState.countries)
      {
        if (country2.Value.economyAlliance == Country.EconomyAllianceType.COMECON || country2.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact)
          country2.Value.RelationshipWithPlayer -= 15f;
        else if (country2.Value.economyAlliance == country1.economyAlliance || country2.Value.militaryAlliance == country1.militaryAlliance)
        {
          country2.Value.RelationshipWithPlayer += 5f;
          country2.Value.LiberalizationVector += 15f;
        }
      }
    }
    if (country1.militaryAlliance != Country.MilitaryAllianceType.WarsawPact && country1.economyAlliance != Country.EconomyAllianceType.COMECON && country1.economyAlliance != Country.EconomyAllianceType.AssociativeCOMECON && country1.militaryAlliance != Country.MilitaryAllianceType.OfficialNeutrality)
      return;
    foreach (KeyValuePair<Countries, Country> country3 in gameState.countries)
    {
      if (country3.Value.economyAlliance == Country.EconomyAllianceType.EU || country3.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
        country3.Value.RelationshipWithPlayer -= 15f;
      else if (country3.Value.economyAlliance == country1.economyAlliance || country3.Value.militaryAlliance == country1.militaryAlliance)
      {
        country3.Value.RelationshipWithPlayer += 5f;
        country3.Value.LiberalizationVector += 15f;
      }
    }
  }
}
