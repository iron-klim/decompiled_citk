using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(37)]
public class DiplomacyButton37 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.USA;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    if (this.IsButtonActive(gameState, country))
    {
      gameState.countries[Countries.USA].RelationshipWithPlayer -= 50f;
      gameState.PoliticalPower -= 100f;
      this.DeactivateButton(gameState, country);
    }
    else
    {
      gameState.countries[Countries.USA].RelationshipWithPlayer += 25f;
      gameState.PoliticalPower -= 100f;
      this.ActivateButton(gameState, country);
    }
    base.DoButton(gameState, country);
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    gameState.LiberalizationLevel += 0.5f;
    --gameState.MilitaryStaffLoyalty;
    --gameState.SpecialServicesLoyalty;
    List<Traits> traitsList1 = new List<Traits>()
    {
      Traits.Atlantophile,
      Traits.Peaceful,
      Traits.Dissident,
      Traits.Intelligent,
      Traits.GlasnostActivist,
      Traits.Compromise
    };
    List<Traits> traitsList2 = new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.Uncompromising,
      Traits.StrongArm,
      Traits.NuclearScientist,
      Traits.Schemer,
      Traits.RocketBuilder
    };
    List<Factions> factionsList1 = new List<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Reformist,
      Factions.LiberalDemocracy
    };
    List<Factions> factionsList2 = new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.NationalLiberal
    };
    gameState.countries[Countries.USA].RelationshipWithPlayer += 0.5f;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      keyValuePair.Value.RelationshipWithPlayer += 0.2f;
    foreach (Traits trait in traitsList1)
    {
      PoliticUtils.ChangeLoyalByTrait(gameState, trait, 0.5f);
      PoliticUtils.ChangePoliticalPowerByTrait(gameState, trait, 0.5f);
    }
    foreach (Traits trait in traitsList2)
    {
      PoliticUtils.ChangeLoyalByTrait(gameState, trait, -0.5f);
      PoliticUtils.ChangePoliticalPowerByTrait(gameState, trait, -0.5f);
    }
    foreach (Factions faction in factionsList1)
      PoliticUtils.ChangeLoyalByFaction(gameState, faction, 0.5f);
    foreach (Factions faction in factionsList2)
      PoliticUtils.ChangeLoyalByFaction(gameState, faction, -0.5f);
    if ((double) gameState.WarheadsQuantity > 70.0)
      gameState.WarheadsQuantity = 70f;
    if ((double) gameState.AmericanArmyLevel <= 80.0)
      return;
    gameState.WarheadsQuantity = 80f;
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    List<Traits> trait1 = new List<Traits>()
    {
      Traits.Atlantophile,
      Traits.Peaceful,
      Traits.Dissident,
      Traits.Intelligent,
      Traits.GlasnostActivist,
      Traits.Compromise
    };
    List<Traits> trait2 = new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.Uncompromising,
      Traits.StrongArm,
      Traits.NuclearScientist,
      Traits.Schemer,
      Traits.RocketBuilder
    };
    List<Factions> factions1 = new List<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Reformist,
      Factions.LiberalDemocracy
    };
    List<Factions> factions2 = new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.NationalLiberal
    };
    DiplomacyButtonDrawInfo buttonDrawInfo = new DiplomacyButtonDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    UnitOfWork unitOfWork = UnitOfWork.StartCreation();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    conditionsFormatter1.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (this.IsButtonActive(gameState, country))
    {
      conditionsFormatter1.HasFactionsDominateByList(gameState, new HashSet<Factions>()
      {
        Factions.SocialPatriot,
        Factions.NeoStalinist,
        Factions.Conservative,
        Factions.NationalLiberal
      }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 0, true, true);
      conditionsFormatter2.CheckDoctrine(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.Top, 0, true, true).GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1, true, true);
      textFormatter.AddPoliticalPower(-100f).AddCountryRelations(gameState, -50f, Countries.USA, change_name: true);
    }
    else
    {
      conditionsFormatter2.CheckEvent(gameState, 200, true).AddCheckDateCondition(gameState, 1, 1992, true);
      conditionsFormatter1.HasFactionsDominateByList(gameState, new HashSet<Factions>()
      {
        Factions.NeoTrotskyist,
        Factions.Reformist,
        Factions.LiberalDemocracy
      }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false, true).CheckDoctrine(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.Central, 0, false, true).GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1, false, true);
      conditionsFormatter1.AddDefconCondition(gameState, 3, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
      textFormatter.AddCountryRelations(gameState, 25f, Countries.USA, change_name: true).AddPoliticalPower(-100f);
    }
    unitOfWork.AddText(LanguageManager.inst["events", "events200Adds1"], "#006400").AddText(LanguageManager.inst["events", "events200Adds0"], "#FF0000").AddText(LanguageManager.inst["buttons_desc", "button37var2"], "#006400").AddMilitaryStaffLoyalty(-1f).AddSpecialServices(-1f).AddCountryRelations(gameState, 0.5f, Countries.USA, change_name: true).AddTraitPoliticLoyalityByList(0.5f, trait1).AddTraitPoliticLoyalityByList(-0.5f, trait2).AddTraitPoliticPowerByList(0.5f, trait1).AddTraitPoliticPowerByList(-0.5f, trait2).AddFactionLoyalNumByList(gameState, 0.5f, factions1).AddFactionLoyalNumByList(gameState, -0.5f, factions2);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      unitOfWork.AddCountryMilitaryAllianceRels(gameState, 0.2f, Country.MilitaryAllianceType.NATO);
    string str1 = $"<color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color>\n{unitOfWork.NewFinalizeInColor()}";
    buttonDrawInfo.buttonName = LanguageManager.inst["buttons_names", $"button{this.Id}var{(!this.IsButtonActive(gameState, country) ? 0 : 1)}"];
    buttonDrawInfo.conditionsMet = conditionsFormatter1.Finalize().Item1 && conditionsFormatter2.Finalize().Item1;
    buttonDrawInfo.conditionsText = conditionsFormatter1.Finalize().Item2 + conditionsFormatter2.Finalize().Item2;
    DiplomacyButtonDrawInfo diplomacyButtonDrawInfo1 = buttonDrawInfo;
    DiplomacyButtonDrawInfo diplomacyButtonDrawInfo2 = buttonDrawInfo;
    string[] strArray = new string[5]
    {
      "<color=blue>",
      LanguageManager.inst["buttons_names", "buttons_infl"],
      "</color>\n",
      textFormatter.Finalize(),
      str1
    };
    string str2;
    string str3 = str2 = string.Concat(strArray);
    diplomacyButtonDrawInfo2.buttonDescription = str2;
    string str4 = str3;
    diplomacyButtonDrawInfo1.buttonDescription = str4;
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic;
    buttonDrawInfo.isActive = buttonDrawInfo.conditionsMet;
    return buttonDrawInfo;
  }
}
