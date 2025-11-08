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

[DiplomacyButton(41)]
public class DiplomacyButton41 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    EventCompletionState eventCompletionState;
    return (country == Countries.NorthYemen || country == Countries.SouthYemen) && !gameState.currentWars.ContainsKey(Wars.YemeniteWar) && !gameState.endedWars.ContainsKey(Wars.YemeniteWar) && gameState.eventsDone.TryGetValue(210, out eventCompletionState) && eventCompletionState.choice == 1 && !gameState.regionsStorage[gameState.regionsStorage[Regions.MainSouthYemen]].Contains<Regions>(Regions.MainNorthYemen);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[Countries.NorthYemen];
    Country country2 = gameState.countries[Countries.SouthYemen];
    switch (country)
    {
      case Countries.NorthYemen:
        country1.ForeignPolicyVector += 15f;
        country1.RelationshipWithPlayer += 25f;
        country2.ForeignPolicyVector -= 35f;
        country2.RelationshipWithPlayer -= 75f;
        country2.puppetType = Country.PuppetType.None;
        country2.puppetOf = new Countries?();
        country2.trade = false;
        WarInfo warInfo1 = new WarInfo();
        warInfo1.region = WarRegions.Yemen;
        warInfo1.FirstSideBalance = 80 /*0x50*/;
        warInfo1.firstSideSupporters.Add(Countries.USSR);
        warInfo1.firstSideSupporters.Add(Countries.France);
        warInfo1.firstSideSupporters.Add(Countries.Britain);
        warInfo1.secondSideSupporters.Add(Countries.China);
        warInfo1.firstSideMapCountry = Countries.NorthYemen;
        warInfo1.secondSideMapCountry = Countries.SouthYemen;
        warInfo1.sectors = new WarInfo.WarSectorInfo[7]
        {
          new WarInfo.WarSectorInfo()
          {
            Control = 0.0f,
            FirstSideMorale = 80f,
            SecondSideMorale = 20f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 0.0f,
            FirstSideMorale = 80f,
            SecondSideMorale = 20f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 0.0f,
            FirstSideMorale = 80f,
            SecondSideMorale = 20f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 60f,
            FirstSideMorale = 80f,
            SecondSideMorale = 80f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 90f,
            FirstSideMorale = 60f,
            SecondSideMorale = 80f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 100f,
            FirstSideMorale = 20f,
            SecondSideMorale = 80f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 100f,
            FirstSideMorale = 20f,
            SecondSideMorale = 80f
          }
        };
        WarInfo warInfo2 = warInfo1;
        gameState.currentWars.Add(Wars.YemeniteWar, warInfo2);
        if (gameState.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.NATO || !gameState.countries[Countries.USA].activeInGame)
          gameState.currentWars[Wars.YemeniteWar].firstSideSupporters.Remove(Countries.USA);
        if (gameState.countries[Countries.Britain].militaryAlliance != Country.MilitaryAllianceType.NATO || !gameState.countries[Countries.Britain].activeInGame)
          gameState.currentWars[Wars.YemeniteWar].firstSideSupporters.Remove(Countries.Britain);
        Countries? puppetOf = gameState.countries[Countries.China].puppetOf;
        Countries countries = Countries.USSR;
        if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue || gameState.countries[Countries.China].economyAlliance == Country.EconomyAllianceType.COMECON || !gameState.countries[Countries.China].activeInGame || gameState.currentWars.ContainsKey(Wars.ChineseWar) || gameState.endedWars.ContainsKey(Wars.ChineseWar))
          gameState.currentWars[Wars.YemeniteWar].secondSideSupporters.Remove(Countries.China);
        if (gameState.countries[Countries.France].militaryAlliance != Country.MilitaryAllianceType.NATO || !gameState.countries[Countries.France].activeInGame)
        {
          gameState.currentWars[Wars.YemeniteWar].firstSideSupporters.Remove(Countries.France);
          break;
        }
        break;
      case Countries.SouthYemen:
        country1.RelationshipWithPlayer -= 25f;
        country1.puppetType = Country.PuppetType.None;
        country1.puppetOf = new Countries?();
        country2.ForeignPolicyVector += 15f;
        country2.RelationshipWithPlayer += 25f;
        WarInfo warInfo3 = new WarInfo();
        warInfo3.region = WarRegions.Yemen;
        warInfo3.SecondSideBalance = 40;
        warInfo3.firstSideSupporters.Add(Countries.USA);
        warInfo3.firstSideSupporters.Add(Countries.Britain);
        warInfo3.firstSideSupporters.Add(Countries.France);
        warInfo3.secondSideSupporters.Add(Countries.USSR);
        warInfo3.firstSideMapCountry = Countries.NorthYemen;
        warInfo3.secondSideMapCountry = Countries.SouthYemen;
        warInfo3.sectors = new WarInfo.WarSectorInfo[7]
        {
          new WarInfo.WarSectorInfo()
          {
            Control = 0.0f,
            FirstSideMorale = 80f,
            SecondSideMorale = 20f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 20f,
            FirstSideMorale = 80f,
            SecondSideMorale = 80f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 10f,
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
            FirstSideMorale = 20f,
            SecondSideMorale = 80f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 100f,
            FirstSideMorale = 20f,
            SecondSideMorale = 80f
          }
        };
        WarInfo warInfo4 = warInfo3;
        gameState.currentWars.Add(Wars.YemeniteWar, warInfo4);
        if (gameState.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.NATO || !gameState.countries[Countries.USA].activeInGame)
          gameState.currentWars[Wars.YemeniteWar].firstSideSupporters.Remove(Countries.USA);
        if (gameState.countries[Countries.Britain].militaryAlliance != Country.MilitaryAllianceType.NATO || !gameState.countries[Countries.Britain].activeInGame)
          gameState.currentWars[Wars.YemeniteWar].firstSideSupporters.Remove(Countries.Britain);
        if (gameState.countries[Countries.France].militaryAlliance != Country.MilitaryAllianceType.NATO || !gameState.countries[Countries.France].activeInGame)
        {
          gameState.currentWars[Wars.YemeniteWar].firstSideSupporters.Remove(Countries.France);
          break;
        }
        break;
    }
    this.ClearDiplomacyButtonsForCountry(gameState, Countries.NorthYemen);
    this.ClearDiplomacyButtonsForCountry(gameState, Countries.SouthYemen);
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
    Country country2 = gameState.countries[Countries.NorthYemen];
    Country country3 = gameState.countries[Countries.SouthYemen];
    if (gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.WarsawPact)
      conditionsFormatter1.AddMilitaryAllianceCondition(gameState, gameState.playerCountry, true, Country.MilitaryAllianceType.WarsawPact);
    else if (gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Key != gameState.playerCountry && c.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact)) < 3)
      conditionsFormatter1.AddMilitaryAllianceCount(gameState, 2, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater, Country.MilitaryAllianceType.WarsawPact);
    else
      conditionsFormatter1.AddCondition(string.Format(LanguageManager.inst["buttons_desc", "button40var1"], (object) CountryUtils.GetMilitaryAllianceName(gameState, Country.MilitaryAllianceType.WarsawPact)), !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Key != gameState.playerCountry && c.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact && (double) c.Value.RelationshipWithPlayer < 70.0)));
    conditionsFormatter1.AddSoldiersLoyalCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater).AddGeneralsLoyalCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater).AddCombatabilityCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater).AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater).CheckWarActive(gameState, Wars.YemeniteWar, false);
    conditionsFormatter1.AddCondition(string.Format(LanguageManager.inst["buttons_desc", "button40var1"], (object) HighCouncilUtils.GetPolitburoName(gameState, gameState.playerCountry)), !gameState.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && gameState.politBuro.Contains(c.Key) && c.Key != gameState.gameCharacter && PoliticUtils.CalculateBotToPlayerRelations(c.Key, gameState, GameStateManager.inst.GameRules) < 70)));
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
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = conditionsFormatter1;
      GameState gameState1 = gameState;
      politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfDefense];
      int character = (int) politicPosition.Value;
      conditionsFormatter2.AddCharacterLoyalCondition(gameState1, (Characters) character, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    }
    politicPosition = gameState.politicPositions[PoliticPosition.GRU];
    if (!politicPosition.HasValue)
    {
      conditionsFormatter1.AddCheckMinisterCondition(gameState, PoliticPosition.GRU, true);
    }
    else
    {
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter3 = conditionsFormatter1;
      GameState gameState2 = gameState;
      politicPosition = gameState.politicPositions[PoliticPosition.GRU];
      int character = (int) politicPosition.Value;
      conditionsFormatter3.AddCharacterLoyalCondition(gameState2, (Characters) character, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    }
    politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
    if (!politicPosition.HasValue)
    {
      conditionsFormatter1.AddCheckMinisterCondition(gameState, PoliticPosition.SecondSecretary, true);
    }
    else
    {
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter4 = conditionsFormatter1;
      GameState gameState3 = gameState;
      politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
      int character = (int) politicPosition.Value;
      conditionsFormatter4.AddCharacterLoyalCondition(gameState3, (Characters) character, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    }
    conditionsFormatter1.CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 1, true, true);
    conditionsFormatter1.CheckDoctrine(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.Top, 0, true, true);
    conditionsFormatter1.AddSovietMilitaryBaseCondition(gameState, Countries.SouthYemen, country != Countries.NorthYemen);
    textFormatter.StartWar(Wars.YemeniteWar, true).AddWarSide(gameState, Countries.USSR, Wars.YemeniteWar, country == Countries.NorthYemen ? 1 : 2, true, true).AddPoliticalPower(-100f).AddCombatability(-25f);
    switch (country)
    {
      case Countries.NorthYemen:
        textFormatter.AddCountryRelations(gameState, 25f, Countries.NorthYemen, change_name: true);
        textFormatter.AddDiplomacyVector(gameState, Countries.NorthYemen, 15f, change_name: true);
        textFormatter.AddCountryRelations(gameState, -75f, Countries.SouthYemen, change_name: true);
        textFormatter.AddDiplomacyVector(gameState, Countries.SouthYemen, -35f, change_name: true);
        textFormatter.AddChangePuppetType(gameState, Countries.SouthYemen, Countries.USSR, country3.puppetType, false, true, true);
        break;
      case Countries.SouthYemen:
        textFormatter.AddCountryRelations(gameState, -25f, Countries.NorthYemen, change_name: true);
        textFormatter.AddCountryRelations(gameState, 25f, Countries.SouthYemen, change_name: true);
        textFormatter.AddDiplomacyVector(gameState, Countries.SouthYemen, 15f, change_name: true);
        break;
    }
    buttonDrawInfo.buttonName = string.Format(LanguageManager.inst["buttons_names", $"button{this.Id}"]);
    buttonDrawInfo.conditionsMet = conditionsFormatter1.Finalize().Item1;
    buttonDrawInfo.conditionsText = conditionsFormatter1.Finalize().Item2;
    buttonDrawInfo.buttonDescription = buttonDrawInfo.buttonDescription = $"<color=blue>{LanguageManager.inst["buttons_names", "buttons_infl"]}</color>\n{textFormatter.FinalizeInColor()}";
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Military;
    buttonDrawInfo.isActive = buttonDrawInfo.conditionsMet;
    return buttonDrawInfo;
  }

  private void ClearDiplomacyButtonsForCountry(GameState gameState, Countries country)
  {
    List<int> intList = new List<int>();
    foreach (int key in gameState.activeDiplomacyButtons.Keys)
    {
      if (gameState.activeDiplomacyButtons[key].ContainsKey(country))
        intList.Add(key);
    }
    foreach (int key in intList)
    {
      gameState.activeDiplomacyButtons[key].Remove(country);
      if (gameState.activeDiplomacyButtons[key].Count == 0)
        gameState.activeDiplomacyButtons.Remove(key);
    }
  }
}
