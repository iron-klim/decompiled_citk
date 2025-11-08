using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.AppointmentOfHeadOfState)]
public class Doctrine18 : AbstractDoctrine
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
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.Top] = new int[1]
    {
      125
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      126
    },
    [AbstractDoctrine.DoctrineBranchType.BottomLeft] = new int[2]
    {
      (int) sbyte.MaxValue,
      128 /*0x80*/
    },
    [AbstractDoctrine.DoctrineBranchType.BottomRight] = new int[2]
    {
      129,
      130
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
    string str = $"<color=#006907>{LanguageManager.inst["doctrines_window", "effects"]}:</color>";
    if (variant.branch == AbstractDoctrine.DoctrineBranchType.Top)
      str = $"{str}\n{LanguageManager.inst["doctrines_window", "noE"]}";
    else if (variant.branch == AbstractDoctrine.DoctrineBranchType.Central)
      str = $"{str}\n{LanguageManager.inst["doctrines_window", "facE"]}";
    else if (variant.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft)
    {
      if (variant.number == 0)
        str = $"{str}\n{LanguageManager.inst["doctrines_window", "parE"]}";
      else if (variant.number == 1)
        str = $"{str}\n{LanguageManager.inst["doctrines_window", "parE"]} {LanguageManager.inst["doctrines_window", "except4"]}\n{LanguageManager.inst["doctrines_window", "yesE"]}";
    }
    else if (variant.branch == AbstractDoctrine.DoctrineBranchType.BottomRight)
    {
      if (variant.number == 0)
        str = $"{str}\n{LanguageManager.inst["doctrines_window", "partyE"]}";
      else if (variant.number == 1)
        str = $"{str}\n{LanguageManager.inst["doctrines_window", "partyE"]} {LanguageManager.inst["doctrines_window", "except4"]}\n{LanguageManager.inst["doctrines_window", "yesE"]}";
    }
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          textFormatter.AddUnityLevel(1f).AddMilitaryStaffLoyalty(1f).AddSpecialServicesLoyalty(1f).AddPoliticalPower(20f).AddRadicalsPower(1f).AddIntelligentsiaLoyalty(-2f).AddFreedomLevel(-3f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        if (number == 0)
        {
          textFormatter.AddUnityLevel(1f).AddMilitaryStaffLoyalty(1f).AddSpecialServicesLoyalty(1f).AddPoliticalPower(50f).AddRadicalsPower(2f);
          if (gameState.countries[Countries.USA].activeInGame)
            textFormatter.AddCountryRelations(gameState, -1f, Countries.USA, change_name: true);
          if (gameState.countries[Countries.France].activeInGame)
            textFormatter.AddCountryRelations(gameState, -1f, Countries.France);
          if (gameState.countries[Countries.Italy].activeInGame)
            textFormatter.AddCountryRelations(gameState, -1f, Countries.Italy);
          textFormatter.AddIntelligentsiaLoyalty(-3f).AddFreedomLevel(-7f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            textFormatter.AddArmyLoyalty(1f).AddPoliticalPower(5f).AddIntelligentsiaLoyalty(-1f);
            break;
          case 1:
            textFormatter.AddArmyLoyalty(1f).AddIntelligentsiaLoyalty(1f);
            if (gameState.countries[Countries.France].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.France);
            if (gameState.countries[Countries.Italy].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.Italy);
            textFormatter.AddFreedomLevel(3f).AddRadicalsPower(-1f).AddLiberalizationLevel(1f).AddPoliticalPower(-5f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            textFormatter.AddArmyLoyalty(1f).AddSpecialServicesLoyalty(1f).AddMilitaryStaffLoyalty(1f).AddPoliticalPower(5f).AddRadicalsPower(1f).AddIntelligentsiaLoyalty(-1f);
            break;
          case 1:
            gameState.FreedomLevel += 3f;
            --gameState.RadicalsPower;
            ++gameState.ArmyLoyalty;
            textFormatter.AddArmyLoyalty(1f).AddFreedomLevel(3f).AddRadicalsPower(-1f);
            break;
        }
        break;
    }
    return $"{str}\n<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num}"]}\n<color=blue><align=center>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter.NewFinalizeInColor()}";
  }

  public override void ChangeVariant(
    GameState gameState,
    DoctrineState newVariant,
    bool prolongedTransition)
  {
    base.ChangeVariant(gameState, newVariant, prolongedTransition);
    if (!gameState.activeModificators.ContainsKey(69))
      return;
    gameState.activeModificators.Remove(69);
    EventManager.inst.ProccessEventImmediately(gameState, 30, true);
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
  }

  public override void DoInfluence(GameState gameState)
  {
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch;
    int number = gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        gameState.FreedomLevel -= 3f;
        ++gameState.UnityLevel;
        ++gameState.MilitaryStaffLoyalty;
        ++gameState.SpecialServicesLoyalty;
        gameState.PoliticalPower += 20f;
        ++gameState.RadicalsPower;
        gameState.IntelligentsiaLoyalty -= 2f;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        if (number != 0)
          break;
        gameState.FreedomLevel -= 7f;
        ++gameState.UnityLevel;
        ++gameState.MilitaryStaffLoyalty;
        ++gameState.SpecialServicesLoyalty;
        --gameState.countries[Countries.USA].RelationshipWithPlayer;
        --gameState.countries[Countries.France].RelationshipWithPlayer;
        --gameState.countries[Countries.Italy].RelationshipWithPlayer;
        gameState.PoliticalPower += 50f;
        gameState.RadicalsPower += 2f;
        gameState.IntelligentsiaLoyalty -= 3f;
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        if (number != 0)
        {
          if (number != 1)
            break;
          gameState.FreedomLevel += 3f;
          gameState.PoliticalPower -= 5f;
          --gameState.RadicalsPower;
          ++gameState.IntelligentsiaLoyalty;
          ++gameState.LiberalizationLevel;
          ++gameState.ArmyLoyalty;
          ++gameState.countries[Countries.France].RelationshipWithPlayer;
          ++gameState.countries[Countries.Italy].RelationshipWithPlayer;
          break;
        }
        gameState.PoliticalPower += 5f;
        --gameState.IntelligentsiaLoyalty;
        ++gameState.ArmyLoyalty;
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        if (number != 0)
        {
          if (number != 1)
            break;
          gameState.FreedomLevel += 3f;
          --gameState.RadicalsPower;
          ++gameState.ArmyLoyalty;
          break;
        }
        gameState.PoliticalPower += 5f;
        ++gameState.ArmyLoyalty;
        ++gameState.SpecialServicesLoyalty;
        ++gameState.MilitaryStaffLoyalty;
        ++gameState.RadicalsPower;
        --gameState.IntelligentsiaLoyalty;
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
      if (newVariant.number != 0)
        return;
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
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Central)
      conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 1 || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 1 ? 0 : (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopRight ? 1 : 0)) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[3]
      {
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
          number = 1
        },
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
          number = 1
        },
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.TopRight,
          number = 0
        }
      })));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && newVariant.number == 1)
    {
      conditions.Add((gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopLeft || gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 0, false)));
    }
    else
    {
      if (newVariant.branch != AbstractDoctrine.DoctrineBranchType.BottomRight)
        return;
      if (newVariant.number == 0)
      {
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 1 || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 1 ? 0 : (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopRight ? 1 : 0)) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[3]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
            number = 1
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
            number = 1
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopRight,
            number = 0
          }
        })));
      }
      else
      {
        if (newVariant.number != 1)
          return;
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.TypeOfGovernment].number != 1 ? (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft ? 1 : (gameState.doctrines[DoctrineType.TypeOfGovernment].number != 1 ? 1 : 0)) : 0) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[2]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
            number = 1
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
            number = 1
          }
        })));
      }
    }
  }
}
