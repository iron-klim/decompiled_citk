using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.CultOfPersonality)]
public class Doctrine14 : AbstractDoctrine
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
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 2)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.Top] = new int[2]
    {
      98,
      97
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      99
    },
    [AbstractDoctrine.DoctrineBranchType.BottomLeft] = new int[3]
    {
      100,
      101,
      102
    },
    [AbstractDoctrine.DoctrineBranchType.BottomRight] = new int[3]
    {
      103,
      104,
      105
    }
  };

  protected override Dictionary<DoctrineState, List<DoctrineState>> IncidentList
  {
    get => this.incidentList;
  }

  public override Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> Variants => this.variants;

  public override bool NeedBottomHorizontalLines => true;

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
          textFormatter.AddUnityLevel(1f).AddPoliticalPower(25f).AddRadicalsPower(1f).AddEducation(-1f).AddFreedomLevel(-3f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            textFormatter.AddArmyLoyalty(1f).AddUnityLevel(2f).AddPoliticalPower(50f).AddLiberalizationLevel(2f).AddEducation(-1f).AddIntelligentsiaLoyalty(-2f).AddFreedomLevel(-5f);
            break;
          case 1:
            textFormatter.AddArmyLoyalty(1f).AddSpiritualContentment(1f).AddUnityLevel(3f).AddPoliticalPower(75f).AddLiberalizationLevel(-2f).AddRadicalsPower(2f).AddEducation(-2f).AddFreedomLevel(-7f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            textFormatter.AddUnityLevel(1f).AddPoliticalPower(15f).AddMilitaryStaffLoyalty(1f).AddSpecialServicesLoyalty(1f).AddIntelligentsiaLoyalty(-2f).AddEducation(-1f).AddFreedomLevel(-2f);
            break;
          case 1:
            textFormatter.AddPoliticalPower(5f).AddMilitaryStaffLoyalty(1f).AddSpecialServicesLoyalty(1f).AddIntelligentsiaLoyalty(-2f).AddFreedomLevel(-1f);
            break;
          case 2:
            textFormatter.AddMilitaryStaffLoyalty(1f).AddSpecialServicesLoyalty(1f).AddFreedomLevel(-1f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            if (gameState.countries[Countries.USA].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.USA, change_name: true);
            if (gameState.countries[Countries.France].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.France);
            if (gameState.countries[Countries.Italy].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.Italy);
            textFormatter.AddIntelligentsiaLoyalty(2f).AddRadicalsPower(-1f).AddFreedomLevel(-1f).AddUnityLevel(-1f).AddPoliticalPower(-5f);
            break;
          case 1:
            if (gameState.countries[Countries.USA].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.USA, change_name: true);
            if (gameState.countries[Countries.France].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.France);
            if (gameState.countries[Countries.Italy].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.Italy);
            textFormatter.AddCountryRelations(gameState, 1f, Countries.France).AddCountryRelations(gameState, 1f, Countries.Italy).AddIntelligentsiaLoyalty(1f).AddFreedomLevel(3f).AddCorruptionLevel(-1f).AddRadicalsPower(-2f).AddUnityLevel(-1f).AddPoliticalPower(-25f);
            break;
          case 2:
            textFormatter.AddIntelligentsiaLoyalty(2f).AddSpecialServices(2f).AddCorruptionLevel(-1f).AddRadicalsPower(-2f).AddLiberalizationLevel(-2f).AddFreedomLevel(-1f).AddUnityLevel(-2f).AddPoliticalPower(-50f);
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
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.CultOfPersonality].branch;
    int number = gameState.doctrines[DoctrineType.CultOfPersonality].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        gameState.FreedomLevel -= 3f;
        ++gameState.RadicalsPower;
        ++gameState.UnityLevel;
        --gameState.Education;
        gameState.PoliticalPower += 25f;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        if (number != 0)
        {
          if (number != 1)
            break;
          gameState.FreedomLevel -= 7f;
          gameState.UnityLevel += 3f;
          ++gameState.SpiritualContentment;
          ++gameState.ArmyLoyalty;
          gameState.RadicalsPower += 2f;
          gameState.LiberalizationLevel -= 2f;
          gameState.Education -= 2f;
          gameState.PoliticalPower += 75f;
          break;
        }
        gameState.FreedomLevel -= 5f;
        gameState.UnityLevel += 2f;
        ++gameState.ArmyLoyalty;
        gameState.IntelligentsiaLoyalty -= 2f;
        gameState.LiberalizationLevel += 2f;
        --gameState.Education;
        gameState.PoliticalPower += 50f;
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            gameState.FreedomLevel -= 2f;
            ++gameState.UnityLevel;
            --gameState.FreedomLevel;
            ++gameState.MilitaryStaffLoyalty;
            gameState.IntelligentsiaLoyalty -= 2f;
            --gameState.Education;
            gameState.PoliticalPower += 15f;
            return;
          case 1:
            --gameState.FreedomLevel;
            gameState.IntelligentsiaLoyalty -= 2f;
            --gameState.FreedomLevel;
            ++gameState.MilitaryStaffLoyalty;
            gameState.PoliticalPower += 5f;
            return;
          case 2:
            --gameState.FreedomLevel;
            ++gameState.MilitaryStaffLoyalty;
            ++gameState.SpecialServicesLoyalty;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            --gameState.FreedomLevel;
            --gameState.UnityLevel;
            --gameState.RadicalsPower;
            gameState.IntelligentsiaLoyalty += 2f;
            ++gameState.countries[Countries.USA].RelationshipWithPlayer;
            ++gameState.countries[Countries.France].RelationshipWithPlayer;
            ++gameState.countries[Countries.Italy].RelationshipWithPlayer;
            gameState.PoliticalPower -= 5f;
            return;
          case 1:
            gameState.FreedomLevel += 3f;
            --gameState.UnityLevel;
            gameState.RadicalsPower -= 2f;
            ++gameState.IntelligentsiaLoyalty;
            --gameState.CorruptionLevel;
            ++gameState.countries[Countries.USA].RelationshipWithPlayer;
            ++gameState.countries[Countries.France].RelationshipWithPlayer;
            ++gameState.countries[Countries.Italy].RelationshipWithPlayer;
            gameState.PoliticalPower -= 25f;
            return;
          case 2:
            --gameState.FreedomLevel;
            gameState.UnityLevel -= 2f;
            gameState.RadicalsPower -= 2f;
            gameState.IntelligentsiaLoyalty += 2f;
            --gameState.CorruptionLevel;
            gameState.LiberalizationLevel -= 2f;
            gameState.SpecialServices += 2f;
            gameState.PoliticalPower -= 50f;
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
      if (newVariant.number == 1)
      {
        conditions.Add((gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopLeft && gameState.doctrines[DoctrineType.TypeOfGovernment].number > 0 || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 1, true)));
      }
      else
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
    }
    else
    {
      if (newVariant.branch != AbstractDoctrine.DoctrineBranchType.BottomRight)
        return;
      if (newVariant.number == 0)
      {
        conditions.Add((!gameState.activeModificators.ContainsKey(46) && !gameState.activeModificators.ContainsKey(47) && !gameState.activeModificators.ContainsKey(48 /*0x30*/) && !gameState.activeModificators.ContainsKey(49), LanguageManager.inst["doctrines_window", "noCults"] ?? ""));
      }
      else
      {
        if (newVariant.number != 2)
          return;
        conditions.Add(((gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch == AbstractDoctrine.DoctrineBranchType.Top ? 1 : (gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch == AbstractDoctrine.DoctrineBranchType.Central ? 1 : 0)) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.AppointmentOfHeadOfState, new DoctrineState[2]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Top,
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
