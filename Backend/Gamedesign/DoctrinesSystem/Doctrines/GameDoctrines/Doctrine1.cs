using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.InternationalTreaties)]
public class Doctrine1 : AbstractDoctrine
{
  private Dictionary<DoctrineState, List<DoctrineState>> incidentList = new Dictionary<DoctrineState, List<DoctrineState>>()
  {
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.Top] = new int[3]
    {
      8,
      7,
      6
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      9
    },
    [AbstractDoctrine.DoctrineBranchType.Bottom] = new int[2]
    {
      10,
      11
    }
  };

  protected override Dictionary<DoctrineState, List<DoctrineState>> IncidentList
  {
    get => this.incidentList;
  }

  public override Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> Variants => this.variants;

  public override string GetDescription(GameState gameState, DoctrineState variant)
  {
    int num = this.Variants[variant.branch][variant.number];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country = gameState.countries[gameState.playerCountry];
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          textFormatter.AddIntelligentsiaLoyalty(1f);
          textFormatter.AddRadicalsPower(-1f);
          if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
            textFormatter.AddEnemiesRelations(gameState, 2f);
          textFormatter.AddCountryZoneRelations(2f);
          textFormatter.AddLiberalizationLevel(-1f);
          textFormatter.AddMilitaryStaffLoyalty(-1f);
          textFormatter.AddSpecialServices(-1f);
          textFormatter.AddArmyQuantityLevel(-1f);
          textFormatter.AddSpecialServicesLoyalty(-2f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            textFormatter.AddMilitaryStaffLoyalty(-1f);
            textFormatter.AddArmyIndustryEffectiveness(-1f);
            textFormatter.AddText($"{LanguageManager.inst["doctrines_window", "if"]} {LanguageManager.inst["statistic_values_names", "Combatability"]} {LanguageManager.inst["doctrines_window", "doctrine_required_only_harsher"]} 50: {((double) gameState.Combatability > 50.0 ? "<sprite=0>" : "<sprite=1>")}", "blue");
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
              textFormatter.AddEnemiesRelations(gameState, 1f);
            textFormatter.AddIntelligentsiaLoyalty(1f);
            textFormatter.AddRadicalsPower(-1f);
            break;
          case 1:
            textFormatter.AddMilitaryStaffLoyalty(2f);
            textFormatter.AddCombatability(2f);
            textFormatter.AddArmyLoyalty(-2f);
            textFormatter.AddText($"{LanguageManager.inst["doctrines_window", "if"]} {LanguageManager.inst["statistic_values_names", "SpecialServices"]} {LanguageManager.inst["doctrines_window", "doctrine_required_only_lenient"]} 50: {((double) gameState.SpecialServices < 70.0 ? "<sprite=0>" : "<sprite=1>")}", "blue");
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
              textFormatter.AddEnemiesRelations(gameState, -2f);
            textFormatter.AddCountryZoneRelations(-2f);
            textFormatter.AddCountryZoneRelations(-2f, Country.ZoneType.EastEurope);
            textFormatter.AddCountryRelations(gameState, -2f, Countries.China);
            textFormatter.AddIntelligentsiaLoyalty(-3f);
            textFormatter.AddRadicalsPower(3f);
            break;
          case 2:
            textFormatter.AddMilitaryStaffLoyalty(2f);
            textFormatter.AddCombatability(5f);
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
              textFormatter.AddEnemiesRelations(gameState, -2f);
            textFormatter.AddCountryZoneRelations(-2f);
            textFormatter.AddCountryZoneRelations(-2f, Country.ZoneType.EastEurope);
            textFormatter.AddCountryRelations(gameState, -2f, Countries.China);
            textFormatter.AddArmyLoyalty(-2f);
            textFormatter.AddIntelligentsiaLoyalty(-5f);
            textFormatter.AddRadicalsPower(5f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            textFormatter.AddIntelligentsiaLoyalty(1f);
            textFormatter.AddRadicalsPower(-1f);
            textFormatter.AddText(LanguageManager.inst["conditions", "Adds30"] + ": +1", "#006400");
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
              textFormatter.AddEnemiesRelations(gameState, 3f);
            textFormatter.AddCountryZoneRelations(3f);
            textFormatter.AddMilitaryStaffLoyalty(-1f);
            textFormatter.AddSpecialServices(-1f);
            textFormatter.AddArmyQuantityLevel(-1f);
            textFormatter.AddLiberalizationLevel(1f);
            textFormatter.AddSpecialServicesLoyalty(-2f);
            textFormatter.AddCountryLiberalization(gameState, 2f, Countries.USSR, true);
            break;
          case 1:
            textFormatter.AddExport(1f);
            textFormatter.AddIntelligentsiaLoyalty(3f);
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
              textFormatter.AddEnemiesRelations(gameState, 5f);
            textFormatter.AddSpecialServices(-1f);
            textFormatter.AddArmyQuantityLevel(-1f);
            textFormatter.AddWarheadsQuantity(-3f);
            textFormatter.AddLiberalizationLevel(3f);
            textFormatter.AddRadicalsPower(3f);
            textFormatter.AddMilitaryStaffLoyalty(-5f);
            textFormatter.AddSpecialServicesLoyalty(-5f);
            textFormatter.AddCountryLiberalization(gameState, 2f, Countries.USSR, true);
            break;
        }
        break;
    }
    return $"<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num}"]}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter.NewFinalizeInColor()}";
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
  }

  public override void DoInfluence(GameState gameState)
  {
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.InternationalTreaties].branch;
    int number = gameState.doctrines[DoctrineType.InternationalTreaties].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        foreach (KeyValuePair<Countries, Country> country in gameState.countries)
        {
          if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value))
            country.Value.RelationshipWithPlayer += 2f;
          else if (country.Value.zoneType == Country.ZoneType.WestEurope || country.Value.zoneType == Country.ZoneType.EastEurope)
            country.Value.RelationshipWithPlayer += 2f;
        }
        ++gameState.IntelligentsiaLoyalty;
        --gameState.MilitaryStaffLoyalty;
        --gameState.RadicalsPower;
        --gameState.SpecialServices;
        ++gameState.LiberalizationLevel;
        gameState.SpecialServicesLoyalty -= 2f;
        --gameState.ArmyQuantityLevel;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            if ((double) gameState.Combatability > 50.0)
            {
              foreach (KeyValuePair<Countries, Country> country in gameState.countries)
              {
                if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value))
                  ++country.Value.RelationshipWithPlayer;
              }
              ++gameState.IntelligentsiaLoyalty;
              --gameState.RadicalsPower;
            }
            --gameState.MilitaryStaffLoyalty;
            --gameState.ArmyIndustryEffectiveness;
            return;
          case 1:
            if ((double) gameState.SpecialServices < 70.0)
            {
              foreach (KeyValuePair<Countries, Country> country in gameState.countries)
              {
                if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
                  country.Value.RelationshipWithPlayer -= 2f;
                else if (country.Value.zoneType == Country.ZoneType.WestEurope || country.Value.zoneType == Country.ZoneType.EastEurope)
                  country.Value.RelationshipWithPlayer -= 2f;
              }
              gameState.countries[Countries.China].RelationshipWithPlayer -= 2f;
              gameState.IntelligentsiaLoyalty -= 3f;
              gameState.RadicalsPower += 3f;
            }
            gameState.MilitaryStaffLoyalty += 2f;
            gameState.Combatability += 2f;
            gameState.ArmyLoyalty -= 2f;
            return;
          case 2:
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
                country.Value.RelationshipWithPlayer -= 2f;
              else if (country.Value.zoneType == Country.ZoneType.WestEurope || country.Value.zoneType == Country.ZoneType.EastEurope)
                country.Value.RelationshipWithPlayer -= 2f;
            }
            gameState.countries[Countries.China].RelationshipWithPlayer -= 2f;
            gameState.MilitaryStaffLoyalty += 2f;
            gameState.Combatability += 5f;
            gameState.ArmyLoyalty -= 2f;
            gameState.IntelligentsiaLoyalty -= 5f;
            gameState.RadicalsPower += 5f;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
                country.Value.LiberalizationVector += 2f;
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value))
                country.Value.RelationshipWithPlayer += 3f;
              else if (country.Value.zoneType == Country.ZoneType.WestEurope || country.Value.zoneType == Country.ZoneType.EastEurope)
                country.Value.RelationshipWithPlayer += 3f;
              if (country.Value.zoneType == Country.ZoneType.WestEurope && (double) country.Value.RelationshipWithPlayer > 70.0)
                ++country.Value.ForeignPolicyVector;
            }
            ++gameState.IntelligentsiaLoyalty;
            --gameState.MilitaryStaffLoyalty;
            --gameState.RadicalsPower;
            --gameState.SpecialServices;
            ++gameState.LiberalizationLevel;
            gameState.SpecialServicesLoyalty -= 2f;
            --gameState.ArmyQuantityLevel;
            return;
          case 1:
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
                country.Value.LiberalizationVector += 3f;
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value))
                country.Value.RelationshipWithPlayer += 5f;
            }
            gameState.IntelligentsiaLoyalty += 3f;
            gameState.MilitaryStaffLoyalty -= 5f;
            gameState.RadicalsPower += 3f;
            --gameState.SpecialServices;
            gameState.LiberalizationLevel += 3f;
            gameState.SpecialServicesLoyalty -= 5f;
            --gameState.ArmyQuantityLevel;
            gameState.WarheadsQuantity -= 3f;
            ++gameState.Export;
            return;
          default:
            return;
        }
    }
  }

  public override void GetConditions(
    GameState gameState,
    GameRules gameRules,
    DoctrineState newVariant,
    List<(bool, string)> conditions,
    bool needOnlyDoctrReqs = false)
  {
    base.GetConditions(gameState, gameRules, newVariant, conditions);
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top)
    {
      if (newVariant.number >= 1)
        conditions.Add(((gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top ? 0 : (gameState.doctrines[DoctrineType.DiplomacyLine].number > 0 ? 1 : 0)) != 0, $"{LanguageManager.inst["doctrines_window", "doctrine_required"]} {LanguageManager.inst["doctrine_type_names", "doctrine0"]}: {LanguageManager.inst["doctrine_variant_names", "var1"]} {LanguageManager.inst["doctrines_window", "doctrine_required_harsher"]}"));
      else if (newVariant.number == 0)
        conditions.Add(((gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top ? 1 : (gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top ? 0 : (gameState.doctrines[DoctrineType.DiplomacyLine].number <= 1 ? 1 : 0))) != 0, $"{LanguageManager.inst["doctrines_window", "doctrine_required"]} {LanguageManager.inst["doctrine_type_names", "doctrine0"]}: {LanguageManager.inst["doctrine_variant_names", "var1"]} {LanguageManager.inst["doctrines_window", "doctrine_required_lenient"]}"));
      ModificatorState modificatorState;
      conditions.Add((!gameState.activeModificators.TryGetValue(53, out modificatorState) || modificatorState.level != 1, $"{LanguageManager.inst["notifications_names", "notification27"]}: {LanguageManager.inst["modif_desc", "modif53var1"]}"));
    }
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Central)
      conditions.Add(((gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top ? 1 : (gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top ? 0 : (gameState.doctrines[DoctrineType.DiplomacyLine].number <= 0 ? 1 : 0))) != 0, $"{LanguageManager.inst["doctrines_window", "doctrine_required"]} {LanguageManager.inst["doctrine_type_names", "doctrine0"]}: {LanguageManager.inst["doctrine_variant_names", "var2"]} {LanguageManager.inst["doctrines_window", "doctrine_required_lenient"]}"));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Bottom)
    {
      if (newVariant.number == 0)
        conditions.Add(((gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Bottom ? 0 : (gameState.doctrines[DoctrineType.DiplomacyLine].number >= 0 ? 1 : 0)) != 0, $"{LanguageManager.inst["doctrines_window", "doctrine_required"]} {LanguageManager.inst["doctrine_type_names", "doctrine0"]}: {LanguageManager.inst["doctrine_variant_names", "var4"]} {LanguageManager.inst["doctrines_window", "doctrine_required_lenient"]}"));
      else if (newVariant.number == 1)
        conditions.Add(((gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Bottom ? 0 : (gameState.doctrines[DoctrineType.DiplomacyLine].number == 1 ? 1 : 0)) != 0, $"{LanguageManager.inst["doctrines_window", "doctrine_required"]} {LanguageManager.inst["doctrine_type_names", "doctrine0"]}: {LanguageManager.inst["doctrine_variant_names", "var5"]}"));
    }
    EventCompletionState eventCompletionState;
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top && newVariant.number > 0 && gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.EU && (!gameState.eventsDone.TryGetValue(316, out eventCompletionState) || eventCompletionState.choice != 0))
      conditions.Add((gameState.countries[gameState.playerCountry].economyAlliance != 0, string.Format(LanguageManager.inst[nameof (conditions), "StateIsNoMilitaryAlliance"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.EU)) ?? ""));
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top && newVariant.number >= 1)
      return;
    conditions.Add(((gameState.doctrines[DoctrineType.ArmyDoctrine].branch != AbstractDoctrine.DoctrineBranchType.TopRight ? 1 : (gameState.doctrines[DoctrineType.ArmyDoctrine].number != 1 ? 1 : 0)) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.ArmyDoctrine, new DoctrineState[1]
    {
      new DoctrineState()
      {
        branch = AbstractDoctrine.DoctrineBranchType.TopRight,
        number = 1
      }
    })));
  }
}
