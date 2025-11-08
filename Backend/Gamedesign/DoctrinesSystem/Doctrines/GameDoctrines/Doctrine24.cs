using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.ChambersOfParliament)]
public class Doctrine24 : AbstractDoctrine
{
  private Dictionary<DoctrineState, List<DoctrineState>> incidentList = new Dictionary<DoctrineState, List<DoctrineState>>()
  {
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 2)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 2)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.Top] = new int[1]
    {
      157
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      158
    },
    [AbstractDoctrine.DoctrineBranchType.BottomLeft] = new int[3]
    {
      159,
      160 /*0xA0*/,
      161
    },
    [AbstractDoctrine.DoctrineBranchType.BottomRight] = new int[3]
    {
      162,
      163,
      164
    }
  };

  protected override Dictionary<DoctrineState, List<DoctrineState>> IncidentList
  {
    get => this.incidentList;
  }

  public override bool NeedBottomHorizontalLines => true;

  public override Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> Variants => this.variants;

  public override string GetDescription(GameState gameState, DoctrineState variant)
  {
    int num = this.Variants[variant.branch][variant.number];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    float ipi = StatisticUtils.GetIPI(gameState);
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          textFormatter.AddIntelligentsiaLoyalty(1f).AddPoliticalPower(5f).AddRadicalsPower(-1f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        if (number == 0)
        {
          textFormatter.AddIncomeSource(gameState, ipi).AddOrderLevel(1f).AddPoliticalPower(25f).AddFreedomLevel(-2f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            textFormatter.AddIncomeSource(gameState, -ipi).AddUnityLevel(1f).AddFreedomLevel(4f).AddForgeryLevel(-1f).AddCorruptionLevel(-1f).AddLiberalizationLevel(1f).AddPoliticalPower(-25f);
            break;
          case 1:
            textFormatter.AddIncomeSource(gameState, -5f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, -5f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, -5f, true, IncomeSource.Services).AddIncomeSource(gameState, -5f, true, IncomeSource.Agriculture).AddIntelligentsiaLoyalty(1f);
            if (gameState.countries[Countries.France].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.France);
            if (gameState.countries[Countries.Italy].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.Italy);
            textFormatter.AddFreedomLevel(5f).AddRadicalsPower(1f).AddLiberalizationLevel(3f).AddCorruptionLevel(-1f).AddForgeryLevel(-1f).AddPoliticalPower(-5f);
            break;
          case 2:
            textFormatter.AddSelfFulfillment(1f).AddOrderLevel(1f).AddUnityLevel(1f).AddFreedomLevel(10f).AddRadicalsPower(-1f).AddForgeryLevel(-2f).AddCorruptionLevel(-2f).AddLiberalizationLevel(5f).AddPoliticalPower(-50f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            textFormatter.AddIncomeSource(gameState, -5f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, -5f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, -5f, true, IncomeSource.Services).AddIncomeSource(gameState, -5f, true, IncomeSource.Agriculture).AddSelfFulfillment(1f).AddHealthCareAccess(1f).AddEducationAccess(1f).AddIntelligentsiaLoyalty(1f).AddFreedomLevel(5f).AddLiberalizationLevel(1f).AddPoliticalPower(-5f);
            break;
          case 1:
            textFormatter.AddIncomeSource(gameState, -15f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, -15f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, -15f, true, IncomeSource.Services).AddIncomeSource(gameState, -15f, true, IncomeSource.Agriculture).AddHealthCare(1f).AddEducation(1f).AddEmploymentLevel(1f).AddIntelligentsiaLoyalty(2f).AddEducationAccess(2f).AddHealthCareAccess(2f).AddSelfFulfillment(2f).AddFreedomLevel(8f).AddRadicalsPower(1f).AddLiberalizationLevel(3f).AddUnityLevel(-1f).AddPoliticalPower(-25f);
            break;
          case 2:
            textFormatter.AddIncomeSource(gameState, -25f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, -25f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, -25f, true, IncomeSource.Services).AddIncomeSource(gameState, -25f, true, IncomeSource.Agriculture).AddHealthCare(1f).AddEducation(1f).AddEmploymentLevel(2f).AddSelfFulfillment(3f).AddHealthCareAccess(3f).AddEducationAccess(3f).AddIntelligentsiaLoyalty(3f).AddFreedomLevel(10f).AddRadicalsPower(1f).AddLiberalizationLevel(5f).AddUnityLevel(-2f).AddPoliticalPower(-50f);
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
    float ipi = StatisticUtils.GetIPI(gameState);
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.ChambersOfParliament].branch;
    int number = gameState.doctrines[DoctrineType.ChambersOfParliament].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Top:
        if (number != 0)
          return;
        incomeByIncomeSources[IncomeSource.Base] += ipi;
        return;
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        return;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        if (number != 0)
        {
          if (number != 2)
            return;
          break;
        }
        incomeByIncomeSources[IncomeSource.Base] -= ipi;
        return;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        return;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            break;
          case 1:
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.85f;
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 0.85f;
            incomeByIncomeSources[IncomeSource.Services] *= 0.85f;
            incomeByIncomeSources[IncomeSource.Agriculture] *= 0.85f;
            return;
          case 2:
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.75f;
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 0.75f;
            incomeByIncomeSources[IncomeSource.Services] *= 0.75f;
            incomeByIncomeSources[IncomeSource.Agriculture] *= 0.75f;
            return;
          default:
            return;
        }
        break;
      default:
        return;
    }
    incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.95f;
    incomeByIncomeSources[IncomeSource.LightIndustry] *= 0.95f;
    incomeByIncomeSources[IncomeSource.Services] *= 0.95f;
    incomeByIncomeSources[IncomeSource.Agriculture] *= 0.95f;
  }

  public override void DoInfluence(GameState gameState)
  {
    double ipi = (double) StatisticUtils.GetIPI(gameState);
    CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.ChambersOfParliament].branch;
    int number = gameState.doctrines[DoctrineType.ChambersOfParliament].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        gameState.PoliticalPower += 5f;
        --gameState.RadicalsPower;
        ++gameState.IntelligentsiaLoyalty;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        if (number != 0)
          break;
        gameState.FreedomLevel -= 2f;
        gameState.PoliticalPower += 25f;
        ++gameState.OrderLevel;
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            gameState.FreedomLevel += 4f;
            gameState.PoliticalPower -= 25f;
            --gameState.CorruptionLevel;
            --gameState.ForgeryLevel;
            ++gameState.LiberalizationLevel;
            ++gameState.UnityLevel;
            return;
          case 1:
            gameState.FreedomLevel += 5f;
            gameState.PoliticalPower -= 5f;
            --gameState.CorruptionLevel;
            --gameState.ForgeryLevel;
            gameState.LiberalizationLevel += 3f;
            ++gameState.RadicalsPower;
            ++gameState.IntelligentsiaLoyalty;
            ++gameState.countries[Countries.France].RelationshipWithPlayer;
            ++gameState.countries[Countries.Italy].RelationshipWithPlayer;
            return;
          case 2:
            gameState.FreedomLevel += 10f;
            gameState.PoliticalPower -= 50f;
            ++gameState.SelfFulfillment;
            gameState.CorruptionLevel -= 2f;
            gameState.ForgeryLevel -= 2f;
            gameState.LiberalizationLevel += 5f;
            --gameState.RadicalsPower;
            ++gameState.OrderLevel;
            ++gameState.UnityLevel;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            gameState.FreedomLevel += 5f;
            gameState.PoliticalPower -= 5f;
            ++gameState.SelfFulfillment;
            ++gameState.HealthCareAccess;
            ++gameState.EducationAccess;
            ++gameState.LiberalizationLevel;
            ++gameState.IntelligentsiaLoyalty;
            return;
          case 1:
            gameState.FreedomLevel += 8f;
            gameState.PoliticalPower -= 25f;
            gameState.SelfFulfillment += 2f;
            ++gameState.HealthCare;
            gameState.HealthCareAccess += 2f;
            ++gameState.Education;
            gameState.EducationAccess += 2f;
            gameState.LiberalizationLevel += 3f;
            gameState.IntelligentsiaLoyalty += 2f;
            ++gameState.EmploymentLevel;
            ++gameState.RadicalsPower;
            --gameState.UnityLevel;
            return;
          case 2:
            gameState.FreedomLevel += 10f;
            gameState.PoliticalPower -= 50f;
            gameState.SelfFulfillment += 3f;
            ++gameState.HealthCare;
            gameState.HealthCareAccess += 3f;
            ++gameState.Education;
            gameState.EducationAccess += 3f;
            gameState.LiberalizationLevel += 5f;
            gameState.IntelligentsiaLoyalty += 3f;
            gameState.EmploymentLevel += 2f;
            ++gameState.RadicalsPower;
            gameState.UnityLevel -= 2f;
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
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.BottomRight)
    {
      if (newVariant.number == 1 || newVariant.number == 2)
      {
        conditions.Add((!DoctrineUtils.IsThisDoctrinePlannedEconomy(gameState.doctrines[DoctrineType.TypeOfEconomy]), LanguageManager.inst["doctrines_window", "need_market"] ?? ""));
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? 1 : (gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight ? 1 : 0)) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[4]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Central,
            number = 0
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
            number = 0
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
            number = 0
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
            number = 1
          }
        })));
      }
      conditions.Add(((gameState.doctrines[DoctrineType.TradeUnions].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 1 : (gameState.doctrines[DoctrineType.TradeUnions].number != 2 ? 1 : 0)) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TradeUnions, new DoctrineState[1]
      {
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
          number = 2
        }
      })));
    }
    else
    {
      if (newVariant.branch != AbstractDoctrine.DoctrineBranchType.BottomLeft)
        return;
      if (newVariant.number == 1)
      {
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopLeft && gameState.doctrines[DoctrineType.TypeOfGovernment].number < 2 || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? 1 : (gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.Central ? 1 : 0)) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[5]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopLeft,
            number = 0
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopLeft,
            number = 1
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Central,
            number = 0
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
            number = 0
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
            number = 0
          }
        })));
      }
      else
      {
        if (newVariant.number != 2)
          return;
        conditions.Add((gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.AppointmentOfHeadOfState, AbstractDoctrine.DoctrineBranchType.Central, 0, false, false)));
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopRight && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopLeft ? 1 : (gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.Central ? 1 : 0)) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[3]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopRight,
            number = 0
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopLeft,
            number = 0
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Central,
            number = 0
          }
        })));
      }
    }
  }
}
