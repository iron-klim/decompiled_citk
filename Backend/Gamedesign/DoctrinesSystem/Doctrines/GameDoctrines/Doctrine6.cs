using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.Taxation)]
public class Doctrine6 : AbstractDoctrine
{
  private Dictionary<DoctrineState, List<DoctrineState>> incidentList = new Dictionary<DoctrineState, List<DoctrineState>>()
  {
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)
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
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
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
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      44
    },
    [AbstractDoctrine.DoctrineBranchType.BottomLeft] = new int[3]
    {
      45,
      46,
      47
    },
    [AbstractDoctrine.DoctrineBranchType.BottomRight] = new int[3]
    {
      48 /*0x30*/,
      49,
      50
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
    int num1 = this.Variants[variant.branch][variant.number];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    float num2 = 0.0f;
    Country country = gameState.countries[gameState.playerCountry];
    AbstractDoctrine.DoctrineBranchType branch1 = variant.branch;
    int number1 = variant.number;
    switch (branch1)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number1 == 0)
        {
          if (!DoctrineUtils.IsPlannedEconomy(gameState))
          {
            num2 += (float) ((double) gameState.Population / 5.0 * ((double) gameState.SelfFulfillment / 100.0 / 20.0));
            break;
          }
          num2 += (float) ((double) gameState.Population / 5.0 * ((double) gameState.FirstNeedsGoods / 100.0 / 50.0) + (double) gameState.Population / 5.0 * ((double) gameState.LuxuryGoodsLevel / 100.0 / 20.0));
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number1)
        {
          case 0:
            float num3 = num2 + (float) (((double) gameState.Export + (double) gameState.Population / 10.0 * 3.0) / 25.0);
            num2 = DoctrineUtils.IsPlannedEconomy(gameState) ? num3 + (float) ((double) gameState.Population / 5.0 * ((double) gameState.FirstNeedsGoods / 100.0 / 50.0) + (double) gameState.Population / 5.0 * ((double) gameState.LuxuryGoodsLevel / 100.0 / 20.0)) : num3 + (float) ((double) gameState.Population / 5.0 * ((double) gameState.SelfFulfillment / 100.0 / 20.0));
            break;
          case 1:
            float num4 = num2 + (float) (((double) gameState.Export + (double) gameState.Population / 10.0 * 3.0) / 25.0);
            num2 = (DoctrineUtils.IsPlannedEconomy(gameState) ? num4 + (float) ((double) gameState.Population / 5.0 * ((double) gameState.FirstNeedsGoods / 100.0 / 50.0) + (double) gameState.Population / 5.0 * ((double) gameState.LuxuryGoodsLevel / 100.0 / 20.0)) : num4 + (float) ((double) gameState.Population / 5.0 * ((double) gameState.SelfFulfillment / 100.0 / 20.0))) * 1.3f;
            break;
          case 2:
            float num5 = num2 + (float) (((double) gameState.Export + (double) gameState.Population / 10.0 * 3.0) / 25.0);
            num2 = (DoctrineUtils.IsPlannedEconomy(gameState) ? num5 + (float) ((double) gameState.Population / 5.0 * ((double) gameState.FirstNeedsGoods / 100.0 / 50.0) + (double) gameState.Population / 5.0 * ((double) gameState.LuxuryGoodsLevel / 100.0 / 20.0)) : num5 + (float) ((double) gameState.Population / 5.0 * ((double) gameState.SelfFulfillment / 100.0 / 20.0) / 10.0)) * 1.3f;
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number1)
        {
          case 0:
            float num6 = num2 + (float) (((double) gameState.Export + (double) gameState.Population / 10.0 * 3.0) / 25.0) - (float) ((double) gameState.Population / 10.0 * (300.0 - (double) gameState.SelfFulfillment + (double) gameState.LuxuryGoodsLevel + (double) gameState.FirstNeedsGoods) / 300.0 / 5.0);
            num2 = DoctrineUtils.IsPlannedEconomy(gameState) ? num6 + (float) ((double) gameState.Population / 5.0 * ((double) gameState.FirstNeedsGoods / 100.0 / 50.0) + (double) gameState.Population / 5.0 * ((double) gameState.LuxuryGoodsLevel / 100.0 / 20.0)) : num6 + (float) ((double) gameState.Population / 5.0 * ((double) gameState.SelfFulfillment / 100.0 / 20.0));
            break;
          case 1:
            float num7 = num2 + (float) (((double) gameState.Export + (double) gameState.Population / 10.0 * 3.0) / 25.0);
            float num8 = !DoctrineUtils.IsPlannedEconomy(gameState) ? num7 * 1.05f : num7 * 1.01f;
            num2 = DoctrineUtils.IsPlannedEconomy(gameState) ? num8 + (float) ((double) gameState.Population / 5.0 * ((double) gameState.FirstNeedsGoods / 100.0 / 50.0) + (double) gameState.Population / 5.0 * ((double) gameState.LuxuryGoodsLevel / 100.0 / 20.0)) : num8 + (float) ((double) gameState.Population / 5.0 * ((double) gameState.SelfFulfillment / 100.0 / 20.0));
            break;
          case 2:
            float num9 = num2 + (float) (((double) gameState.Export + (double) gameState.Population / 10.0 * 3.0) / 25.0);
            float num10 = !DoctrineUtils.IsPlannedEconomy(gameState) ? num9 * 1.05f + (float) ((double) gameState.Population / 5.0 * ((double) gameState.SelfFulfillment / 100.0 / 50.0)) : num9 * 1.015f;
            num2 = DoctrineUtils.IsPlannedEconomy(gameState) ? num10 + (float) ((double) gameState.Population / 5.0 * ((double) gameState.FirstNeedsGoods / 100.0 / 50.0) + (double) gameState.Population / 5.0 * ((double) gameState.LuxuryGoodsLevel / 100.0 / 20.0)) : num10 + (float) ((double) gameState.Population / 5.0 * ((double) gameState.SelfFulfillment / 100.0 / 20.0));
            break;
        }
        break;
    }
    float num11 = num2 * (1f / gameState.PriceIndex);
    textFormatter.AddIncomeSource(gameState, num11, src: IncomeSource.Population);
    AbstractDoctrine.DoctrineBranchType branch2 = variant.branch;
    int number2 = variant.number;
    switch (branch2)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number2 == 0)
        {
          textFormatter.AddHealthCareAccess(1f);
          textFormatter.AddEducationAccess(1f);
          textFormatter.AddSubjectRels(gameState, gameState.playerCountry, 1f, change_name: true);
          textFormatter.AddRadicalsPower(-2f);
          textFormatter.AddSelfFulfillment(3f);
          textFormatter.AddServicesEffectiveness(3f);
          textFormatter.AddPoliticalPower(25f);
          textFormatter.AddFirstNeedsGoods(-3f);
          textFormatter.AddLiberalizationLevel(2f);
          textFormatter.AddLuxuryGoodsLevel(-3f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number2)
        {
          case 0:
            textFormatter.AddSelfFulfillment(1f);
            textFormatter.AddServicesEffectiveness(1f);
            textFormatter.AddSubjectRels(gameState, gameState.playerCountry, 1f, change_name: true);
            textFormatter.AddLiberalizationLevel(1f);
            break;
          case 1:
            textFormatter.AddLiberalizationLevel(-1f);
            textFormatter.AddLuxuryGoodsLevel(1f);
            textFormatter.AddRadicalsPower(1f);
            textFormatter.AddHealthCareAccess(-1f);
            textFormatter.AddEducationAccess(-1f);
            textFormatter.AddSelfFulfillment(-1f);
            textFormatter.AddServicesEffectiveness(-1f);
            textFormatter.AddSubjectRels(gameState, gameState.playerCountry, -1f, change_name: true);
            break;
          case 2:
            textFormatter.AddLuxuryGoodsLevel(3f);
            textFormatter.AddLiberalizationLevel(-2f);
            textFormatter.AddArmyIndustryEffectiveness(3f);
            textFormatter.AddHeavyIndustryEffectiveness(3f);
            textFormatter.AddLightIndustryEffectiveness(3f);
            textFormatter.AddAgroEffectiveness(3f);
            textFormatter.AddForgeryLevel(-1f);
            textFormatter.AddPoliticalPower(15f);
            textFormatter.AddSelfFulfillment(-2f);
            textFormatter.AddCompetitivenessLevel(-2f);
            textFormatter.AddCorruptionLevel(2f);
            textFormatter.AddServicesEffectiveness(-2f);
            textFormatter.AddHealthCareAccess(-2f);
            textFormatter.AddEducationAccess(-2f);
            textFormatter.AddSubjectRels(gameState, gameState.playerCountry, -1f, change_name: true);
            textFormatter.AddRadicalsPower(3f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number2)
        {
          case 0:
            textFormatter.AddSubjectRels(gameState, gameState.playerCountry, 1f, change_name: true);
            textFormatter.AddServicesEffectiveness(5f);
            textFormatter.AddLightIndustryEffectiveness(3f);
            textFormatter.AddHealthCareAccess(3f);
            textFormatter.AddEducationAccess(3f);
            textFormatter.AddSelfFulfillment(3f);
            textFormatter.AddUnityLevel(1f);
            textFormatter.AddForgeryLevel(1f);
            textFormatter.AddCorruptionLevel(1f);
            break;
          case 1:
            textFormatter.AddSelfFulfillment(1f);
            textFormatter.AddHealthCareAccess(1f);
            textFormatter.AddEducationAccess(1f);
            textFormatter.AddLiberalizationLevel(1f);
            break;
          case 2:
            textFormatter.AddSelfFulfillment(1f);
            textFormatter.AddHealthCareAccess(1f);
            textFormatter.AddEducationAccess(1f);
            textFormatter.AddLiberalizationLevel(1f);
            textFormatter.AddSubjectRels(gameState, gameState.playerCountry, -1f, change_name: true);
            textFormatter.AddServicesEffectiveness(-2f);
            textFormatter.AddAgroEffectiveness(-2f);
            break;
        }
        break;
    }
    return $"<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num1}"]}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter.NewFinalizeInColor()}";
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
    if (gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom)
      gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
      {
        if (cou.Value.activeInGame)
        {
          Countries? puppetOf = cou.Value.puppetOf;
          Countries countries = Countries.USSR;
          if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue)
            return cou.Value.puppetType == Country.PuppetType.EqualState;
        }
        return false;
      })).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (cou => cou.Key)).ToList<Countries>();
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.Taxation].branch;
    int number = gameState.doctrines[DoctrineType.Taxation].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          if (!DoctrineUtils.IsPlannedEconomy(gameState))
          {
            incomeByIncomeSources[IncomeSource.Population] += (float) ((double) gameState.Population / 5.0 * ((double) gameState.SelfFulfillment / 100.0 / 20.0));
            break;
          }
          incomeByIncomeSources[IncomeSource.Population] += (float) ((double) gameState.Population / 5.0 * ((double) gameState.FirstNeedsGoods / 100.0 / 50.0) + (double) gameState.Population / 5.0 * ((double) gameState.LuxuryGoodsLevel / 100.0 / 20.0));
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            incomeByIncomeSources[IncomeSource.Population] += (float) (((double) gameState.Export + (double) gameState.Population / 10.0 * 3.0) / 25.0);
            if (!DoctrineUtils.IsPlannedEconomy(gameState))
            {
              incomeByIncomeSources[IncomeSource.Population] += (float) ((double) gameState.Population / 5.0 * ((double) gameState.SelfFulfillment / 100.0 / 20.0));
              break;
            }
            incomeByIncomeSources[IncomeSource.Population] += (float) ((double) gameState.Population / 5.0 * ((double) gameState.FirstNeedsGoods / 100.0 / 50.0) + (double) gameState.Population / 5.0 * ((double) gameState.LuxuryGoodsLevel / 100.0 / 20.0));
            break;
          case 1:
            incomeByIncomeSources[IncomeSource.Population] += (float) (((double) gameState.Export + (double) gameState.Population / 10.0 * 3.0) / 25.0);
            if (!DoctrineUtils.IsPlannedEconomy(gameState))
              incomeByIncomeSources[IncomeSource.Population] += (float) ((double) gameState.Population / 5.0 * ((double) gameState.SelfFulfillment / 100.0 / 20.0));
            else
              incomeByIncomeSources[IncomeSource.Population] += (float) ((double) gameState.Population / 5.0 * ((double) gameState.FirstNeedsGoods / 100.0 / 50.0) + (double) gameState.Population / 5.0 * ((double) gameState.LuxuryGoodsLevel / 100.0 / 20.0));
            incomeByIncomeSources[IncomeSource.Population] *= 1.3f;
            break;
          case 2:
            incomeByIncomeSources[IncomeSource.Population] += (float) (((double) gameState.Export + (double) gameState.Population / 10.0 * 3.0) / 25.0);
            if (!DoctrineUtils.IsPlannedEconomy(gameState))
              incomeByIncomeSources[IncomeSource.Population] += (float) ((double) gameState.Population / 5.0 * ((double) gameState.SelfFulfillment / 100.0 / 20.0) / 10.0);
            else
              incomeByIncomeSources[IncomeSource.Population] += (float) ((double) gameState.Population / 5.0 * ((double) gameState.FirstNeedsGoods / 100.0 / 50.0) + (double) gameState.Population / 5.0 * ((double) gameState.LuxuryGoodsLevel / 100.0 / 20.0));
            incomeByIncomeSources[IncomeSource.Population] *= 1.3f;
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            incomeByIncomeSources[IncomeSource.Population] += (float) (((double) gameState.Export + (double) gameState.Population / 10.0 * 3.0) / 25.0);
            incomeByIncomeSources[IncomeSource.Population] -= (float) ((double) gameState.Population / 10.0 * (300.0 - (double) gameState.SelfFulfillment + (double) gameState.LuxuryGoodsLevel + (double) gameState.FirstNeedsGoods) / 300.0 / 5.0);
            if (!DoctrineUtils.IsPlannedEconomy(gameState))
            {
              incomeByIncomeSources[IncomeSource.Population] += (float) ((double) gameState.Population / 5.0 * ((double) gameState.SelfFulfillment / 100.0 / 20.0));
              break;
            }
            incomeByIncomeSources[IncomeSource.Population] += (float) ((double) gameState.Population / 5.0 * ((double) gameState.FirstNeedsGoods / 100.0 / 50.0) + (double) gameState.Population / 5.0 * ((double) gameState.LuxuryGoodsLevel / 100.0 / 20.0));
            break;
          case 1:
            incomeByIncomeSources[IncomeSource.Population] += (float) (((double) gameState.Export + (double) gameState.Population / 10.0 * 3.0) / 25.0);
            if (DoctrineUtils.IsPlannedEconomy(gameState))
              incomeByIncomeSources[IncomeSource.Population] *= 1.01f;
            else
              incomeByIncomeSources[IncomeSource.Population] *= 1.05f;
            if (!DoctrineUtils.IsPlannedEconomy(gameState))
            {
              incomeByIncomeSources[IncomeSource.Population] += (float) ((double) gameState.Population / 5.0 * ((double) gameState.SelfFulfillment / 100.0 / 20.0));
              break;
            }
            incomeByIncomeSources[IncomeSource.Population] += (float) ((double) gameState.Population / 5.0 * ((double) gameState.FirstNeedsGoods / 100.0 / 50.0) + (double) gameState.Population / 5.0 * ((double) gameState.LuxuryGoodsLevel / 100.0 / 20.0));
            break;
          case 2:
            incomeByIncomeSources[IncomeSource.Population] += (float) (((double) gameState.Export + (double) gameState.Population / 10.0 * 3.0) / 25.0);
            if (DoctrineUtils.IsPlannedEconomy(gameState))
            {
              incomeByIncomeSources[IncomeSource.Population] *= 1.015f;
            }
            else
            {
              incomeByIncomeSources[IncomeSource.Population] *= 1.05f;
              incomeByIncomeSources[IncomeSource.Population] += (float) ((double) gameState.Population / 5.0 * ((double) gameState.SelfFulfillment / 100.0 / 50.0));
            }
            if (!DoctrineUtils.IsPlannedEconomy(gameState))
            {
              incomeByIncomeSources[IncomeSource.Population] += (float) ((double) gameState.Population / 5.0 * ((double) gameState.SelfFulfillment / 100.0 / 20.0));
              break;
            }
            incomeByIncomeSources[IncomeSource.Population] += (float) ((double) gameState.Population / 5.0 * ((double) gameState.FirstNeedsGoods / 100.0 / 50.0) + (double) gameState.Population / 5.0 * ((double) gameState.LuxuryGoodsLevel / 100.0 / 20.0));
            break;
        }
        break;
    }
    incomeByIncomeSources[IncomeSource.Population] *= 1f / gameState.PriceIndex;
  }

  public override void DoInfluence(GameState gameState)
  {
    Dictionary<Countries, Country> dictionary = CountryUtils.GetRepublicsOfPlayerKeys(gameState).ToDictionary<Countries, Countries, Country>((Func<Countries, Countries>) (n => n), (Func<Countries, Country>) (n => gameState.countries[n]));
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.Taxation].branch;
    int number = gameState.doctrines[DoctrineType.Taxation].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        gameState.SelfFulfillment += 3f;
        gameState.ServicesEffectiveness += 3f;
        gameState.RadicalsPower -= 2f;
        gameState.LiberalizationLevel += 2f;
        ++gameState.HealthCareAccess;
        ++gameState.EducationAccess;
        gameState.LuxuryGoodsLevel -= 3f;
        gameState.FirstNeedsGoods -= 3f;
        gameState.PoliticalPower += 25f;
        using (Dictionary<Countries, Country>.Enumerator enumerator = dictionary.GetEnumerator())
        {
          while (enumerator.MoveNext())
            ++enumerator.Current.Value.RelationshipWithPlayer;
          break;
        }
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            ++gameState.SelfFulfillment;
            ++gameState.ServicesEffectiveness;
            ++gameState.LiberalizationLevel;
            using (Dictionary<Countries, Country>.Enumerator enumerator = dictionary.GetEnumerator())
            {
              while (enumerator.MoveNext())
                ++enumerator.Current.Value.RelationshipWithPlayer;
              return;
            }
          case 1:
            --gameState.SelfFulfillment;
            --gameState.ServicesEffectiveness;
            --gameState.LiberalizationLevel;
            ++gameState.RadicalsPower;
            --gameState.HealthCareAccess;
            --gameState.EducationAccess;
            ++gameState.LuxuryGoodsLevel;
            using (Dictionary<Countries, Country>.Enumerator enumerator = dictionary.GetEnumerator())
            {
              while (enumerator.MoveNext())
                --enumerator.Current.Value.RelationshipWithPlayer;
              return;
            }
          case 2:
            gameState.SelfFulfillment -= 2f;
            gameState.ServicesEffectiveness -= 2f;
            gameState.LiberalizationLevel -= 2f;
            gameState.RadicalsPower += 3f;
            gameState.HealthCareAccess -= 2f;
            gameState.EducationAccess -= 2f;
            gameState.LuxuryGoodsLevel += 3f;
            gameState.ArmyIndustryEffectiveness += 3f;
            gameState.HeavyIndustryEffectiveness += 3f;
            gameState.LightIndustryEffectiveness += 3f;
            gameState.AgroEffectiveness += 3f;
            gameState.PoliticalPower += 15f;
            gameState.CorruptionLevel += 2f;
            --gameState.ForgeryLevel;
            gameState.CompetitivenessLevel -= 2f;
            using (Dictionary<Countries, Country>.Enumerator enumerator = dictionary.GetEnumerator())
            {
              while (enumerator.MoveNext())
                --enumerator.Current.Value.RelationshipWithPlayer;
              return;
            }
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            gameState.SelfFulfillment += 3f;
            gameState.ServicesEffectiveness += 5f;
            gameState.HealthCareAccess += 3f;
            gameState.EducationAccess += 3f;
            gameState.EmploymentLevel -= 2f;
            ++gameState.ForgeryLevel;
            ++gameState.CorruptionLevel;
            gameState.LightIndustryEffectiveness += 3f;
            using (Dictionary<Countries, Country>.Enumerator enumerator = dictionary.GetEnumerator())
            {
              while (enumerator.MoveNext())
                ++enumerator.Current.Value.RelationshipWithPlayer;
              return;
            }
          case 1:
            ++gameState.SelfFulfillment;
            ++gameState.HealthCareAccess;
            ++gameState.EducationAccess;
            ++gameState.LiberalizationLevel;
            return;
          case 2:
            ++gameState.SelfFulfillment;
            ++gameState.HealthCareAccess;
            ++gameState.EducationAccess;
            ++gameState.LiberalizationLevel;
            gameState.ServicesEffectiveness -= 2f;
            gameState.AgroEffectiveness -= 2f;
            using (Dictionary<Countries, Country>.Enumerator enumerator = dictionary.GetEnumerator())
            {
              while (enumerator.MoveNext())
                --enumerator.Current.Value.RelationshipWithPlayer;
              return;
            }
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
    if (newVariant.branch != AbstractDoctrine.DoctrineBranchType.BottomRight && newVariant.branch != AbstractDoctrine.DoctrineBranchType.BottomLeft || newVariant.number <= 1)
      return;
    conditions.Add((gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.TopLeft && gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.TopRight && gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.Central && (gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.TypeOfEconomy].number > 0), DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.Central, 0, false, false)));
  }
}
