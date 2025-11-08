using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.SeparationOfGovernmentBranches)]
public class Doctrine12 : AbstractDoctrine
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
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.Top] = new int[2]
    {
      85,
      84
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      86
    },
    [AbstractDoctrine.DoctrineBranchType.BottomLeft] = new int[1]
    {
      87
    },
    [AbstractDoctrine.DoctrineBranchType.BottomRight] = new int[1]
    {
      88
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
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          textFormatter.AddPoliticalPower(15f).AddFreedomLevel(-1f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            textFormatter.AddUnityLevel(1f).AddPoliticalPower(25f).AddRadicalsPower(1f).AddIntelligentsiaLoyalty(-1f).AddFreedomLevel(-3f);
            break;
          case 1:
            textFormatter.AddUnityLevel(1f).AddArmyLoyalty(1f).AddMilitaryStaffLoyalty(1f).AddSpecialServicesLoyalty(1f).AddPoliticalPower(50f).AddRadicalsPower(1f);
            if (gameState.countries[Countries.USA].activeInGame)
              textFormatter.AddCountryRelations(gameState, -1f, Countries.USA, change_name: true);
            if (gameState.countries[Countries.France].activeInGame)
              textFormatter.AddCountryRelations(gameState, -1f, Countries.France);
            if (gameState.countries[Countries.Italy].activeInGame)
              textFormatter.AddCountryRelations(gameState, -1f, Countries.Italy);
            textFormatter.AddIntelligentsiaLoyalty(-2f).AddFreedomLevel(-5f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        if (number == 0)
        {
          textFormatter.AddFreedomLevel(1f).AddIntelligentsiaLoyalty(1f);
          if (gameState.countries[Countries.USA].activeInGame)
            textFormatter.AddCountryRelations(gameState, 1f, Countries.USA, change_name: true);
          if (gameState.countries[Countries.France].activeInGame)
            textFormatter.AddCountryRelations(gameState, 1f, Countries.France);
          if (gameState.countries[Countries.Italy].activeInGame)
            textFormatter.AddCountryRelations(gameState, 1f, Countries.Italy);
          textFormatter.AddRadicalsPower(-1f).AddMilitaryStaffLoyalty(-1f).AddSpecialServicesLoyalty(-1f).AddPoliticalPower(-5f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        if (number == 0)
        {
          textFormatter.AddUnityLevel(1f).AddPoliticalPower(10f).AddRadicalsPower(1f).AddIntelligentsiaLoyalty(-1f).AddFreedomLevel(-2f);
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
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch;
    int number = gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        --gameState.FreedomLevel;
        gameState.PoliticalPower += 15f;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        if (number != 0)
        {
          if (number != 1)
            break;
          gameState.FreedomLevel -= 5f;
          --gameState.countries[Countries.USA].RelationshipWithPlayer;
          --gameState.countries[Countries.France].RelationshipWithPlayer;
          --gameState.countries[Countries.Italy].RelationshipWithPlayer;
          gameState.PoliticalPower += 50f;
          ++gameState.ArmyLoyalty;
          ++gameState.MilitaryStaffLoyalty;
          ++gameState.SpecialServicesLoyalty;
          ++gameState.UnityLevel;
          gameState.IntelligentsiaLoyalty -= 2f;
          ++gameState.RadicalsPower;
          break;
        }
        gameState.FreedomLevel -= 3f;
        gameState.PoliticalPower += 25f;
        ++gameState.UnityLevel;
        --gameState.IntelligentsiaLoyalty;
        ++gameState.RadicalsPower;
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        if (number != 0)
          break;
        ++gameState.FreedomLevel;
        ++gameState.countries[Countries.USA].RelationshipWithPlayer;
        ++gameState.countries[Countries.France].RelationshipWithPlayer;
        ++gameState.countries[Countries.Italy].RelationshipWithPlayer;
        gameState.PoliticalPower -= 5f;
        ++gameState.IntelligentsiaLoyalty;
        --gameState.RadicalsPower;
        --gameState.MilitaryStaffLoyalty;
        --gameState.SpecialServicesLoyalty;
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        if (number != 0)
          break;
        gameState.FreedomLevel -= 2f;
        gameState.PoliticalPower += 10f;
        ++gameState.UnityLevel;
        --gameState.IntelligentsiaLoyalty;
        ++gameState.RadicalsPower;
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
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top)
    {
      if (newVariant.number == 1)
      {
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopLeft || gameState.doctrines[DoctrineType.TypeOfGovernment].number <= 0 ? (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft ? 0 : (gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? 1 : 0)) : 1) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[3]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopLeft,
            number = 2
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopLeft,
            number = 1
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
            number = 0
          }
        })));
      }
      else
      {
        if (newVariant.number != 0)
          return;
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopRight ? 0 : (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 1 : (gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? 1 : 0))) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[2]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopRight,
            number = 0
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
            number = 1
          }
        })));
      }
    }
    else
    {
      if (newVariant.branch != AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft)
        return;
      conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopLeft ? 1 : (gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? 1 : 0)) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[2]
      {
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.TopLeft,
          number = 2
        },
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.TopLeft,
          number = 1
        }
      })));
    }
  }
}
