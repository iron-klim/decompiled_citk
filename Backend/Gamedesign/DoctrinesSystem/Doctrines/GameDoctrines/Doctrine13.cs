using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.RelationToReligion)]
public class Doctrine13 : AbstractDoctrine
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
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 2)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.Top] = new int[3]
    {
      91,
      90,
      89
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      92
    },
    [AbstractDoctrine.DoctrineBranchType.BottomLeft] = new int[3]
    {
      93,
      94,
      175
    },
    [AbstractDoctrine.DoctrineBranchType.BottomRight] = new int[3]
    {
      95,
      96 /*0x60*/,
      176 /*0xB0*/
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
    int num1 = this.Variants[variant.branch][variant.number];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    int num2 = 0;
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          textFormatter.AddPoliticalPower(5f).AddLiberalizationLevel(1f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            textFormatter.AddPoliticalPower(15f).AddEducation(1f).AddEducationAccess(1f).AddHealthCareAccess(1f).AddRadicalsPower(1f).AddLiberalizationLevel(2f).AddFreedomLevel(-1f).AddIntelligentsiaLoyalty(-1f).AddSpiritualContentment(-1f);
            break;
          case 1:
            textFormatter.AddUnityLevel(1f).AddEducationAccess(1f).AddHealthCareAccess(1f).AddEducation(3f).AddPoliticalPower(40f).AddLiberalizationLevel(1f).AddRadicalsPower(2f).AddIntelligentsiaLoyalty(-2f).AddFreedomLevel(-3f).AddSpiritualContentment(-3f).AddSubjectRels(gameState, Countries.USSR, -3f, change_name: true);
            break;
          case 2:
            textFormatter.AddUnityLevel(1f).AddOrderLevel(1f).AddMilitaryStaffLoyalty(1f).AddSpecialServicesLoyalty(1f).AddSpecialServices(1f).AddSpiritualContentment(3f).AddPoliticalPower(15f).AddRadicalsPower(-1f).AddLiberalizationLevel(-2f).AddIntelligentsiaLoyalty(-1f).AddEducation(-1f).AddSubjectRels(gameState, Countries.USSR, -1f, change_name: true).AddFreedomLevel(-5f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            textFormatter.AddIntelligentsiaLoyalty(1f).AddFreedomLevel(5f).AddRadicalsPower(-1f).AddLiberalizationLevel(3f).AddPoliticalPower(-15f);
            break;
          case 1:
            if (gameState.countries[Countries.USA].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.USA, change_name: true);
            if (gameState.countries[Countries.France].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.France);
            if (gameState.countries[Countries.Italy].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.Italy);
            textFormatter.AddIntelligentsiaLoyalty(2f).AddFreedomLevel(3f).AddRadicalsPower(-1f).AddLiberalizationLevel(-2f).AddUnityLevel(-1f).AddOrderLevel(-2f).AddPoliticalPower(-15f);
            break;
          case 2:
            if (gameState.countries[Countries.Britain].activeInGame)
              textFormatter.AddCountryRelations(gameState, 3f, Countries.Britain, change_name: true);
            if (gameState.countries[Countries.France].activeInGame)
              textFormatter.AddCountryRelations(gameState, 3f, Countries.France);
            if (gameState.countries[Countries.Italy].activeInGame)
              textFormatter.AddCountryRelations(gameState, 3f, Countries.Italy);
            textFormatter.AddIntelligentsiaLoyalty(-2f).AddRadicalsPower(-4f).AddLiberalizationLevel(2f).AddUnityLevel(2f).AddOrderLevel(2f).AddPoliticalPower(-25f).AddFreedomLevel(-1f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            num2 = -3;
            textFormatter.AddActiveEvent("events48Title").AddOrderLevel(1f).AddSpiritualContentment(2f).AddPoliticalPower(15f).AddHealthCare(-2f).AddEducation(-2f).AddFreedomLevel(-3f);
            break;
          case 1:
            num2 = -4;
            textFormatter.AddActiveEvent("events48Title").AddOrderLevel(2f).AddSpiritualContentment(4f).AddPoliticalPower(25f).AddFreedomLevel(-5f).AddEducation(-5f).AddHealthCare(-5f);
            break;
          case 2:
            num2 = -4;
            textFormatter.AddActiveEvent("events48Title").AddOrderLevel(4f).AddSpiritualContentment(6f).AddRadicalsPower(-1f).AddPoliticalPower(40f).AddLiberalizationLevel(-1f).AddFreedomLevel(-5f).AddEducation(-5f).AddHealthCare(-5f).AddCorruptionLevel(1f);
            break;
        }
        break;
    }
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifDoctrineInfl"] + ":", "blue", align: true);
    textFormatter.AddText($"— «{LanguageManager.inst["modif_names", "modif57"]}»: {num2:+0.##;-0.##}", num2 < 0 ? "#006400" : "#FF0000");
    return $"<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num1}"]}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter.NewFinalizeInColor()}";
  }

  public override void ChangeVariant(
    GameState gameState,
    DoctrineState newVariant,
    bool prolongedTransition)
  {
    base.ChangeVariant(gameState, newVariant, prolongedTransition);
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.BottomRight)
    {
      if (gameState.activeModificators.ContainsKey(68))
        return;
      EventManager.inst.ProccessEventImmediately(gameState, 48 /*0x30*/, true);
    }
    else
    {
      if (!gameState.activeModificators.ContainsKey(68))
        return;
      gameState.activeModificators.Remove(68);
    }
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
  }

  public override void DoInfluence(GameState gameState)
  {
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.RelationToReligion].branch;
    int number = gameState.doctrines[DoctrineType.RelationToReligion].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        ++gameState.LiberalizationLevel;
        gameState.PoliticalPower += 5f;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            --gameState.FreedomLevel;
            gameState.PoliticalPower += 15f;
            ++gameState.RadicalsPower;
            gameState.LiberalizationLevel += 2f;
            --gameState.IntelligentsiaLoyalty;
            ++gameState.Education;
            ++gameState.EducationAccess;
            ++gameState.HealthCareAccess;
            --gameState.SpiritualContentment;
            return;
          case 1:
            gameState.FreedomLevel -= 3f;
            ++gameState.UnityLevel;
            gameState.RadicalsPower += 2f;
            gameState.IntelligentsiaLoyalty -= 2f;
            gameState.Education += 3f;
            ++gameState.EducationAccess;
            ++gameState.HealthCareAccess;
            gameState.SpiritualContentment -= 3f;
            gameState.PoliticalPower += 40f;
            ++gameState.LiberalizationLevel;
            using (List<Countries>.Enumerator enumerator = republicsOfPlayerKeys.GetEnumerator())
            {
              while (enumerator.MoveNext())
              {
                Countries current = enumerator.Current;
                gameState.countries[current].RelationshipWithPlayer -= 3f;
              }
              return;
            }
          case 2:
            gameState.FreedomLevel -= 5f;
            ++gameState.UnityLevel;
            --gameState.RadicalsPower;
            --gameState.IntelligentsiaLoyalty;
            ++gameState.MilitaryStaffLoyalty;
            ++gameState.SpecialServicesLoyalty;
            gameState.ArmyLoyalty += 3f;
            ++gameState.SpecialServices;
            --gameState.Education;
            gameState.SpiritualContentment += 3f;
            gameState.PoliticalPower += 15f;
            ++gameState.OrderLevel;
            gameState.LiberalizationLevel -= 2f;
            using (List<Countries>.Enumerator enumerator = republicsOfPlayerKeys.GetEnumerator())
            {
              while (enumerator.MoveNext())
              {
                Countries current = enumerator.Current;
                --gameState.countries[current].RelationshipWithPlayer;
              }
              return;
            }
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            gameState.FreedomLevel += 5f;
            gameState.LiberalizationLevel += 3f;
            --gameState.RadicalsPower;
            ++gameState.IntelligentsiaLoyalty;
            gameState.PoliticalPower -= 15f;
            return;
          case 1:
            gameState.FreedomLevel += 3f;
            --gameState.UnityLevel;
            gameState.LiberalizationLevel -= 2f;
            --gameState.RadicalsPower;
            gameState.IntelligentsiaLoyalty += 2f;
            gameState.PoliticalPower -= 15f;
            gameState.OrderLevel -= 2f;
            ++gameState.countries[Countries.USA].RelationshipWithPlayer;
            ++gameState.countries[Countries.France].RelationshipWithPlayer;
            ++gameState.countries[Countries.Italy].RelationshipWithPlayer;
            return;
          case 2:
            --gameState.FreedomLevel;
            gameState.UnityLevel += 2f;
            gameState.LiberalizationLevel += 2f;
            gameState.RadicalsPower -= 4f;
            gameState.IntelligentsiaLoyalty -= 2f;
            gameState.PoliticalPower -= 25f;
            gameState.OrderLevel += 2f;
            gameState.countries[Countries.Britain].RelationshipWithPlayer += 3f;
            gameState.countries[Countries.France].RelationshipWithPlayer += 3f;
            gameState.countries[Countries.Italy].RelationshipWithPlayer += 3f;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            gameState.FreedomLevel -= 3f;
            ++gameState.OrderLevel;
            gameState.Education -= 2f;
            gameState.HealthCare -= 2f;
            gameState.SpiritualContentment += 2f;
            gameState.PoliticalPower += 15f;
            return;
          case 1:
            gameState.FreedomLevel -= 5f;
            gameState.OrderLevel += 2f;
            gameState.Education -= 5f;
            gameState.HealthCare -= 5f;
            gameState.SpiritualContentment += 4f;
            gameState.PoliticalPower += 25f;
            return;
          case 2:
            gameState.FreedomLevel -= 5f;
            gameState.OrderLevel += 4f;
            gameState.Education -= 5f;
            gameState.HealthCare -= 5f;
            gameState.SpiritualContentment += 6f;
            --gameState.LiberalizationLevel;
            ++gameState.CorruptionLevel;
            --gameState.RadicalsPower;
            gameState.PoliticalPower += 40f;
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
      if (newVariant.number == 2)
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
      else if (newVariant.number == 1)
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft ? (gameState.doctrines[DoctrineType.TypeOfGovernment].number != 1 ? 1 : 0) : 1) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[2]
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
      ModificatorState modificatorState;
      conditions.Add((!gameState.activeModificators.TryGetValue(53, out modificatorState) || modificatorState.level != 0, $"{LanguageManager.inst["notifications_names", "notification27"]}: {LanguageManager.inst["modif_desc", "modif53var0"]}"));
    }
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Central)
    {
      ModificatorState modificatorState;
      conditions.Add((!gameState.activeModificators.TryGetValue(53, out modificatorState) || modificatorState.level != 0, $"{LanguageManager.inst["notifications_names", "notification27"]}: {LanguageManager.inst["modif_desc", "modif53var0"]}"));
    }
    else
    {
      if (newVariant.branch != AbstractDoctrine.DoctrineBranchType.BottomRight || newVariant.number < 1)
        return;
      conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopRight ? 0 : (gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft ? (gameState.doctrines[DoctrineType.TypeOfGovernment].number != 1 ? 1 : 0) : 1)) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[3]
      {
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.TopRight,
          number = 0
        },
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
