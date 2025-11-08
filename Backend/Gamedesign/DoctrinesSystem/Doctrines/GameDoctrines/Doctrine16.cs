using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.ArmyDoctrine)]
public class Doctrine16 : AbstractDoctrine
{
  private Dictionary<DoctrineState, List<DoctrineState>> incidentList = new Dictionary<DoctrineState, List<DoctrineState>>()
  {
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.Top] = new int[3]
    {
      113,
      112 /*0x70*/,
      111
    },
    [AbstractDoctrine.DoctrineBranchType.TopRight] = new int[2]
    {
      172,
      173
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      114
    },
    [AbstractDoctrine.DoctrineBranchType.Bottom] = new int[1]
    {
      115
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
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          textFormatter.AddMilitaryStaffLoyalty(-1f).AddCombatability(-1f).AddEmploymentLevel(-1f).AddOrderLevel(-1f).AddArmyQuantityLevel(-3f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            textFormatter.AddIncomeSource(gameState, -5f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, -5f, true, IncomeSource.HeavyIndustry).AddWarheadsQuantity(1f).AddIntelligentsiaLoyalty(-1f);
            if (gameState.countries[Countries.USA].activeInGame)
              textFormatter.AddCountryRelations(gameState, -1f, Countries.USA, change_name: true);
            if (gameState.countries[Countries.France].activeInGame)
              textFormatter.AddCountryRelations(gameState, -1f, Countries.France);
            if (gameState.countries[Countries.Italy].activeInGame)
            {
              textFormatter.AddCountryRelations(gameState, -1f, Countries.Italy);
              break;
            }
            break;
          case 1:
            textFormatter.AddIncomeSource(gameState, -25f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, -25f, true, IncomeSource.HeavyIndustry);
            if (gameState.countries[Countries.USA].activeInGame)
              textFormatter.AddCountryRelations(gameState, -1f, Countries.USA, change_name: true);
            if (gameState.countries[Countries.France].activeInGame)
              textFormatter.AddCountryRelations(gameState, -1f, Countries.France);
            if (gameState.countries[Countries.Italy].activeInGame)
              textFormatter.AddCountryRelations(gameState, -1f, Countries.Italy);
            textFormatter.AddCombatability(1f).AddUnityLevel(1f).AddMilitaryStaffLoyalty(1f).AddWarheadsQuantity(1f).AddRadicalsPower(1f).AddIntelligentsiaLoyalty(-1f);
            if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
            {
              textFormatter.AddFriendsRelations(gameState, -1f);
              break;
            }
            break;
          case 2:
            textFormatter.AddIncomeSource(gameState, 50f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, 25f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, -25f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, -25f, true, IncomeSource.Services);
            if (gameState.countries[Countries.USA].activeInGame)
              textFormatter.AddCountryRelations(gameState, -3f, Countries.USA, change_name: true);
            if (gameState.countries[Countries.France].activeInGame)
              textFormatter.AddCountryRelations(gameState, -3f, Countries.France);
            if (gameState.countries[Countries.Italy].activeInGame)
              textFormatter.AddCountryRelations(gameState, -3f, Countries.Italy);
            textFormatter.AddCombatability(1f).AddUnityLevel(1f).AddMilitaryStaffLoyalty(3f).AddWarheadsQuantity(15f).AddArmyQuantityLevel(10f).AddRadicalsPower(1f).AddIntelligentsiaLoyalty(-3f).AddFreedomLevel(-1f);
            if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
            {
              textFormatter.AddFriendsRelations(gameState, -3f);
              break;
            }
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        switch (number)
        {
          case 0:
            textFormatter.AddIncomeSource(gameState, -15f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, -5f, true, IncomeSource.HeavyIndustry).AddUnityLevel(1f).AddIntelligentsiaLoyalty(1f).AddRadicalsPower(-1f).AddFreedomLevel(2f).AddCombatability(3f).AddArmyQuantityLevel(-3f).AddMilitaryStaffLoyalty(-3f);
            break;
          case 1:
            textFormatter.AddIncomeSource(gameState, -5f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, -5f, true, IncomeSource.HeavyIndustry).AddCombatability(3f).AddWarheadsQuantity(10f).AddArmyQuantityLevel(3f).AddPoliticalPower(10f).AddUnityLevel(2f);
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
              textFormatter.AddEnemiesRelations(gameState, -3f);
            if (gameState.countries[Countries.USA].activeInGame)
              textFormatter.AddCountryRelations(gameState, -6f, Countries.USA, change_name: true);
            if (gameState.countries[Countries.France].activeInGame)
              textFormatter.AddCountryRelations(gameState, -6f, Countries.France);
            if (gameState.countries[Countries.Italy].activeInGame)
              textFormatter.AddCountryRelations(gameState, -6f, Countries.Italy);
            textFormatter.AddRadicalsPower(2f).AddIntelligentsiaLoyalty(-6f).AddArmyLoyalty(-6f).AddFreedomLevel(-3f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number == 0)
        {
          textFormatter.AddIncomeSource(gameState, 25f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, 25f, true, IncomeSource.HeavyIndustry);
          if (gameState.countries[Countries.USA].activeInGame)
            textFormatter.AddCountryRelations(gameState, 1f, Countries.USA, change_name: true);
          if (gameState.countries[Countries.France].activeInGame)
            textFormatter.AddCountryRelations(gameState, 1f, Countries.France);
          if (gameState.countries[Countries.Italy].activeInGame)
            textFormatter.AddCountryRelations(gameState, 1f, Countries.Italy);
          textFormatter.AddFreedomLevel(2f).AddArmyLoyalty(-5f).AddUnityLevel(-2f).AddMilitaryStaffLoyalty(-5f).AddCombatability(-5f);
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
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.ArmyDoctrine].branch;
    int number = gameState.doctrines[DoctrineType.ArmyDoctrine].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.95f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.95f;
            return;
          case 1:
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.75f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.75f;
            return;
          case 2:
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 1.5f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 1.25f;
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 0.75f;
            incomeByIncomeSources[IncomeSource.Services] *= 0.75f;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        if (number != 0)
        {
          if (number != 1)
            break;
          incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.95f;
          incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.95f;
          break;
        }
        incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.85f;
        incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.95f;
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number != 0)
          break;
        incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 1.25f;
        incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 1.25f;
        break;
    }
  }

  public override void DoInfluence(GameState gameState)
  {
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.ArmyDoctrine].branch;
    int number = gameState.doctrines[DoctrineType.ArmyDoctrine].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        --gameState.MilitaryStaffLoyalty;
        --gameState.Combatability;
        --gameState.EmploymentLevel;
        --gameState.OrderLevel;
        gameState.ArmyQuantityLevel -= 3f;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            --gameState.countries[Countries.USA].RelationshipWithPlayer;
            --gameState.countries[Countries.France].RelationshipWithPlayer;
            --gameState.countries[Countries.Italy].RelationshipWithPlayer;
            ++gameState.WarheadsQuantity;
            --gameState.IntelligentsiaLoyalty;
            return;
          case 1:
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
                --country.Value.RelationshipWithPlayer;
            }
            --gameState.countries[Countries.USA].RelationshipWithPlayer;
            --gameState.countries[Countries.France].RelationshipWithPlayer;
            --gameState.countries[Countries.Italy].RelationshipWithPlayer;
            ++gameState.Combatability;
            ++gameState.UnityLevel;
            ++gameState.RadicalsPower;
            --gameState.IntelligentsiaLoyalty;
            ++gameState.MilitaryStaffLoyalty;
            ++gameState.WarheadsQuantity;
            return;
          case 2:
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
                country.Value.RelationshipWithPlayer -= 3f;
            }
            gameState.countries[Countries.USA].RelationshipWithPlayer -= 3f;
            gameState.countries[Countries.France].RelationshipWithPlayer -= 3f;
            gameState.countries[Countries.Italy].RelationshipWithPlayer -= 3f;
            ++gameState.Combatability;
            gameState.WarheadsQuantity += 15f;
            gameState.ArmyQuantityLevel += 10f;
            ++gameState.UnityLevel;
            ++gameState.RadicalsPower;
            gameState.IntelligentsiaLoyalty -= 3f;
            gameState.MilitaryStaffLoyalty += 3f;
            --gameState.FreedomLevel;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        switch (number)
        {
          case 0:
            gameState.Combatability += 3f;
            gameState.ArmyQuantityLevel -= 3f;
            ++gameState.UnityLevel;
            --gameState.RadicalsPower;
            ++gameState.IntelligentsiaLoyalty;
            gameState.MilitaryStaffLoyalty -= 3f;
            gameState.FreedomLevel += 2f;
            return;
          case 1:
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
              {
                country.Value.RelationshipWithPlayer -= 3f;
                country.Value.LiberalizationVector -= 3f;
              }
            }
            gameState.countries[Countries.USA].RelationshipWithPlayer -= 6f;
            gameState.countries[Countries.France].RelationshipWithPlayer -= 6f;
            gameState.countries[Countries.Italy].RelationshipWithPlayer -= 6f;
            gameState.Combatability += 3f;
            gameState.WarheadsQuantity += 10f;
            gameState.ArmyQuantityLevel += 3f;
            gameState.PoliticalPower += 10f;
            gameState.UnityLevel += 2f;
            gameState.RadicalsPower += 2f;
            gameState.IntelligentsiaLoyalty -= 6f;
            gameState.ArmyLoyalty -= 6f;
            gameState.FreedomLevel -= 3f;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number != 0)
          break;
        gameState.MilitaryStaffLoyalty -= 5f;
        gameState.Combatability -= 5f;
        ++gameState.countries[Countries.USA].RelationshipWithPlayer;
        ++gameState.countries[Countries.France].RelationshipWithPlayer;
        ++gameState.countries[Countries.Italy].RelationshipWithPlayer;
        gameState.ArmyLoyalty -= 5f;
        gameState.UnityLevel -= 2f;
        gameState.FreedomLevel += 2f;
        break;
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
    conditions.Add(((double) gameState.MilitaryStaffLoyalty > 50.0, LanguageManager.inst["statistic_values_names", "MilitaryStaffLoyalty"] + " > 50"));
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.TopRight && newVariant.number == 0)
      conditions.Add((gameState.doctrines[DoctrineType.PolicyOfRecruitment].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.PolicyOfRecruitment].number >= 1, DoctrineUtils.GetNeedDoctrineString(DoctrineType.PolicyOfRecruitment, AbstractDoctrine.DoctrineBranchType.Bottom, 1, false)));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.TopRight && newVariant.number == 1)
    {
      conditions.Add((gameState.doctrines[DoctrineType.InternationalTreaties].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.InternationalTreaties].number >= 1, DoctrineUtils.GetNeedDoctrineString(DoctrineType.InternationalTreaties, AbstractDoctrine.DoctrineBranchType.Top, 1, true)));
    }
    else
    {
      if (newVariant.branch != AbstractDoctrine.DoctrineBranchType.Bottom)
        return;
      conditions.Add((gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.StateStructure].number == 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Top, 1, false, false)));
    }
  }
}
