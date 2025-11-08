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

[DiplomacyButton(40)]
public class DiplomacyButton40 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.NorthKorea && !gameState.currentWars.ContainsKey(Wars.KoreanWar) && !gameState.endedWars.ContainsKey(Wars.KoreanWar);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    WarInfo warInfo1 = new WarInfo();
    warInfo1.region = WarRegions.Korea;
    warInfo1.FirstSideBalance = 50;
    warInfo1.firstSideSupporters.Add(Countries.China);
    warInfo1.firstSideSupporters.Add(Countries.USSR);
    warInfo1.secondSideSupporters.Add(Countries.USA);
    warInfo1.secondSideSupporters.Add(Countries.France);
    warInfo1.secondSideSupporters.Add(Countries.Britain);
    warInfo1.firstSideMapCountry = Countries.NorthKorea;
    warInfo1.secondSideMapCountry = Countries.SouthKorea;
    warInfo1.sectors = new WarInfo.WarSectorInfo[8]
    {
      new WarInfo.WarSectorInfo()
      {
        Control = 0.0f,
        FirstSideMorale = 80f,
        SecondSideMorale = 60f
      },
      new WarInfo.WarSectorInfo()
      {
        Control = 0.0f,
        FirstSideMorale = 80f,
        SecondSideMorale = 60f
      },
      new WarInfo.WarSectorInfo()
      {
        Control = 0.0f,
        FirstSideMorale = 80f,
        SecondSideMorale = 60f
      },
      new WarInfo.WarSectorInfo()
      {
        Control = 20f,
        FirstSideMorale = 80f,
        SecondSideMorale = 80f
      },
      new WarInfo.WarSectorInfo()
      {
        Control = 80f,
        FirstSideMorale = 80f,
        SecondSideMorale = 80f
      },
      new WarInfo.WarSectorInfo()
      {
        Control = 100f,
        FirstSideMorale = 60f,
        SecondSideMorale = 80f
      },
      new WarInfo.WarSectorInfo()
      {
        Control = 100f,
        FirstSideMorale = 60f,
        SecondSideMorale = 80f
      },
      new WarInfo.WarSectorInfo()
      {
        Control = 100f,
        FirstSideMorale = 60f,
        SecondSideMorale = 80f
      }
    };
    WarInfo warInfo2 = warInfo1;
    gameState.currentWars.Add(Wars.KoreanWar, warInfo2);
    if (gameState.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.NATO || !gameState.countries[Countries.USA].activeInGame)
      gameState.currentWars[Wars.KoreanWar].secondSideSupporters.Remove(Countries.USA);
    if (gameState.countries[Countries.Britain].militaryAlliance != Country.MilitaryAllianceType.NATO || !gameState.countries[Countries.Britain].activeInGame)
      gameState.currentWars[Wars.KoreanWar].secondSideSupporters.Remove(Countries.Britain);
    Countries? puppetOf = gameState.countries[Countries.China].puppetOf;
    Countries countries = Countries.USSR;
    if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue || gameState.countries[Countries.China].economyAlliance == Country.EconomyAllianceType.COMECON || !gameState.countries[Countries.China].activeInGame || gameState.currentWars.ContainsKey(Wars.ChineseWar) || gameState.endedWars.ContainsKey(Wars.ChineseWar))
      gameState.currentWars[Wars.KoreanWar].secondSideSupporters.Remove(Countries.China);
    if (gameState.countries[Countries.France].militaryAlliance != Country.MilitaryAllianceType.NATO || !gameState.countries[Countries.France].activeInGame)
      gameState.currentWars[Wars.KoreanWar].secondSideSupporters.Remove(Countries.France);
    gameState.PoliticalPower -= 100f;
    gameState.Combatability -= 15f;
    base.DoButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    DiplomacyButtonDrawInfo buttonDrawInfo = new DiplomacyButtonDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    conditionsFormatter2.AddCheckCountry(gameState, Countries.China, false);
    if (gameState.countries[Countries.China].activeInGame)
      conditionsFormatter2.AddDiplomacyButtonActive(gameState, 60, Countries.China, true, true);
    conditionsFormatter2.CheckWarActive(gameState, Wars.ChineseWar, true);
    conditionsFormatter2.AddCondition(LanguageManager.inst["buttons_desc", $"button{this.Id}var2"], gameState.regionsStorage[Countries.China].Count <= 3);
    if (gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.WarsawPact)
      conditionsFormatter1.AddMilitaryAllianceCondition(gameState, gameState.playerCountry, true, Country.MilitaryAllianceType.WarsawPact);
    else if (gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Key != gameState.playerCountry && c.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact)) < 3)
      conditionsFormatter1.AddMilitaryAllianceCount(gameState, 2, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater, Country.MilitaryAllianceType.WarsawPact);
    else
      conditionsFormatter1.AddCondition(string.Format(LanguageManager.inst["buttons_desc", $"button{this.Id}var1"], (object) CountryUtils.GetMilitaryAllianceName(gameState, Country.MilitaryAllianceType.WarsawPact)), !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Key != gameState.playerCountry && c.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact && (double) c.Value.RelationshipWithPlayer < 70.0)));
    conditionsFormatter1.AddSoldiersLoyalCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater).AddGeneralsLoyalCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater).AddCombatabilityCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater).AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater).CheckWarActive(gameState, Wars.KoreanWar, false);
    conditionsFormatter1.AddAveragePolitburoRelationsToCharacterCondition(gameState, gameState.gameCharacter, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopLeft || gameState.doctrines[DoctrineType.TypeOfGovernment].number != 2)
      conditionsFormatter1.HasFactionsDominateByList(gameState, new HashSet<Factions>()
      {
        Factions.SocialPatriot,
        Factions.NeoStalinist,
        Factions.NationalLiberal
      }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    Characters? politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfDefense];
    if (!politicPosition.HasValue)
    {
      conditionsFormatter1.AddCheckMinisterCondition(gameState, PoliticPosition.MinisterOfDefense, true);
    }
    else
    {
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter3 = conditionsFormatter1;
      GameState gameState1 = gameState;
      politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfDefense];
      int character = (int) politicPosition.Value;
      conditionsFormatter3.AddCharacterLoyalCondition(gameState1, (Characters) character, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    }
    politicPosition = gameState.politicPositions[PoliticPosition.GRU];
    if (!politicPosition.HasValue)
    {
      conditionsFormatter1.AddCheckMinisterCondition(gameState, PoliticPosition.GRU, true);
    }
    else
    {
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter4 = conditionsFormatter1;
      GameState gameState2 = gameState;
      politicPosition = gameState.politicPositions[PoliticPosition.GRU];
      int character = (int) politicPosition.Value;
      conditionsFormatter4.AddCharacterLoyalCondition(gameState2, (Characters) character, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    }
    politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
    if (!politicPosition.HasValue)
    {
      conditionsFormatter1.AddCheckMinisterCondition(gameState, PoliticPosition.SecondSecretary, true);
    }
    else
    {
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter5 = conditionsFormatter1;
      GameState gameState3 = gameState;
      politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
      int character = (int) politicPosition.Value;
      conditionsFormatter5.AddCharacterLoyalCondition(gameState3, (Characters) character, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    }
    conditionsFormatter1.CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 1, true, true);
    conditionsFormatter1.CheckDoctrine(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.Top, 0, true, true);
    textFormatter.StartWar(Wars.KoreanWar, true).AddWarSide(gameState, Countries.USSR, Wars.KoreanWar, 1, true, true).AddPoliticalPower(-100f).AddCombatability(-25f);
    buttonDrawInfo.buttonName = string.Format(LanguageManager.inst["buttons_names", $"button{this.Id}"]);
    buttonDrawInfo.conditionsMet = conditionsFormatter1.Finalize().Item1 && conditionsFormatter2.Finalize().Item1;
    buttonDrawInfo.conditionsText = conditionsFormatter1.Finalize().Item2 + conditionsFormatter2.Finalize().Item2;
    string str1;
    string str2 = str1 = $"<color=blue>{LanguageManager.inst["buttons_names", "buttons_infl"]}</color>\n{textFormatter.Finalize()}";
    buttonDrawInfo.buttonDescription = str1;
    buttonDrawInfo.buttonDescription = str2;
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Military;
    buttonDrawInfo.isActive = buttonDrawInfo.conditionsMet;
    return buttonDrawInfo;
  }
}
