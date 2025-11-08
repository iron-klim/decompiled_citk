using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.MigrationPolicy)]
public class Doctrine2 : AbstractDoctrine
{
  private Dictionary<DoctrineState, List<DoctrineState>> incidentList = new Dictionary<DoctrineState, List<DoctrineState>>()
  {
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.TopLeft] = new int[2]
    {
      13,
      12
    },
    [AbstractDoctrine.DoctrineBranchType.TopRight] = new int[2]
    {
      15,
      14
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      16 /*0x10*/
    },
    [AbstractDoctrine.DoctrineBranchType.Bottom] = new int[2]
    {
      17,
      18
    }
  };

  protected override Dictionary<DoctrineState, List<DoctrineState>> IncidentList
  {
    get => this.incidentList;
  }

  public override bool NeedTopHorizontalLines => true;

  public override Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> Variants => this.variants;

  public override string GetDescription(GameState gameState, DoctrineState variant)
  {
    int num1 = this.Variants[variant.branch][variant.number];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    float ipi = StatisticUtils.GetIPI(gameState);
    int num2 = 0;
    int num3 = 0;
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          textFormatter.AddIntelligentsiaLoyalty(1f);
          textFormatter.AddHousingLevel(2f);
          textFormatter.AddLiberalizationLevel(1f);
          textFormatter.AddText(LanguageManager.inst["conditions", "Adds31"], "#FF0000");
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        switch (number)
        {
          case 0:
            num2 = -3;
            textFormatter.AddLiberalizationLevel(-2f);
            textFormatter.AddSpecialServices(2f);
            textFormatter.AddSpecialServicesLoyalty(2f);
            textFormatter.AddPoliticalPower(15f);
            textFormatter.AddIntelligentsiaLoyalty(-1f);
            textFormatter.AddSubjectRels(gameState, gameState.playerCountry, -1f, change_name: true);
            textFormatter.AddRadicalsPower(1f);
            break;
          case 1:
            num2 = -4;
            textFormatter.AddLiberalizationLevel(-4f);
            textFormatter.AddRadicalsPower(-4f);
            textFormatter.AddSpecialServicesLoyalty(4f);
            textFormatter.AddIntelligentsiaLoyalty(4f);
            textFormatter.AddPoliticalPower(15f);
            textFormatter.AddEnemiesRelations(gameState, -2f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        switch (number)
        {
          case 0:
            num3 = 4;
            textFormatter.AddIntelligentsiaLoyalty(1f);
            textFormatter.AddRadicalsPower(-1f);
            textFormatter.AddHousingLevel(2f);
            textFormatter.AddIncomeSource(gameState, (float) gameState.Population / 400f);
            textFormatter.AddPhysicsPoints((float) ((10.0 - (double) ipi) / 4.0));
            textFormatter.AddCivilianPoints((float) ((10.0 - (double) ipi) / 4.0));
            textFormatter.AddMilitaryPoints((float) ((10.0 - (double) ipi) / 4.0));
            textFormatter.AddCyberneticPoints((float) ((10.0 - (double) ipi) / 4.0));
            textFormatter.AddLiberalizationLevel(2f);
            textFormatter.AddPoliticalPower(-5f);
            textFormatter.AddText(LanguageManager.inst["conditions", "Adds31"], "#FF0000");
            break;
          case 1:
            textFormatter.AddSelfFulfillment(1f);
            textFormatter.AddCompetitivenessLevel(1f);
            textFormatter.AddCorruptionLevel(-1f);
            textFormatter.AddSubjectRels(gameState, gameState.playerCountry, 1f, change_name: true);
            textFormatter.AddIncomeSource(gameState, (float) gameState.Population / 1000f);
            textFormatter.AddLiberalizationLevel(1f);
            textFormatter.AddRadicalsPower(1f);
            textFormatter.AddSpecialServices(-1f);
            textFormatter.AddSpecialServicesLoyalty(-1f);
            textFormatter.AddIntelligentsiaLoyalty(-1f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            num3 = this.GetFullOpenedMigrationEffect(gameState);
            num2 = 3;
            textFormatter.AddEmploymentLevel(2f);
            textFormatter.AddHousingLevel(2f);
            textFormatter.AddIntelligentsiaLoyalty(2f);
            textFormatter.AddRadicalsPower(-3f);
            textFormatter.AddServicesEffectiveness(-1f);
            textFormatter.AddPhysicsPoints((float) ((10.0 - (double) ipi) / 2.0));
            textFormatter.AddCivilianPoints((float) ((10.0 - (double) ipi) / 2.0));
            textFormatter.AddMilitaryPoints((float) ((10.0 - (double) ipi) / 2.0));
            textFormatter.AddCyberneticPoints((float) ((10.0 - (double) ipi) / 2.0));
            textFormatter.AddLiberalizationLevel(-2f);
            textFormatter.AddCountryLiberalization(gameState, 1f, Countries.USSR, true);
            textFormatter.AddText($"{LanguageManager.inst["conditions", "Adds68"]} {(num3 > 0 ? "<sprite=0>" : "<sprite=1>")}");
            textFormatter.AddText(LanguageManager.inst["conditions", "Adds32"], "#006400");
            textFormatter.AddText($"{LanguageManager.inst["conditions", "Adds69"]} {(num3 <= 0 ? "<sprite=0>" : "<sprite=1>")}");
            textFormatter.AddText(LanguageManager.inst["conditions", "Adds31"], "#FF0000");
            break;
          case 1:
            num3 = -5;
            num2 = 2;
            textFormatter.AddText(LanguageManager.inst["conditions", "Adds32"], "#006400");
            textFormatter.AddPhysicsPoints(ipi / 3f);
            textFormatter.AddCivilianPoints(ipi / 3f);
            textFormatter.AddMilitaryPoints(ipi / 3f);
            textFormatter.AddCyberneticPoints(ipi / 3f);
            textFormatter.AddAmericanEconomyLevel(gameState, -1f);
            textFormatter.AddCountryZoneDiplomacyVector(1f);
            textFormatter.AddCountryZoneDiplomacyVector(1f, Country.ZoneType.EastEurope);
            textFormatter.AddIntelligentsiaLoyalty(2f);
            textFormatter.AddRadicalsPower(-3f);
            textFormatter.AddEmploymentLevel(-1f);
            textFormatter.AddHousingLevel(-1f);
            textFormatter.AddUnityLevel(-2f);
            textFormatter.AddLiberalizationLevel(2f);
            textFormatter.AddCountryZoneRelations(-2f);
            textFormatter.AddCountryZoneRelations(-2f, Country.ZoneType.EastEurope);
            textFormatter.AddIncomeSource(gameState, -5f, true, IncomeSource.LightIndustry);
            textFormatter.AddIncomeSource(gameState, -5f, true, IncomeSource.Services);
            break;
        }
        break;
    }
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifDoctrineInfl"] + ":", "blue", align: true);
    textFormatter.AddText($"— «{LanguageManager.inst["modif_names", "modif88"]}»: {num3:+0.##;-0.##}", num3 < 0 ? "#006400" : "#FF0000");
    textFormatter.AddText($"— «{LanguageManager.inst["modif_names", "modif57"]}»: {num2:+0.##;-0.##}", num2 < 0 ? "#006400" : "#FF0000");
    return $"<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num1}"]}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter.NewFinalizeInColor()}";
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.MigrationPolicy].branch;
    int number = gameState.doctrines[DoctrineType.MigrationPolicy].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        if (number != 0)
        {
          if (number != 1)
            break;
          incomeByIncomeSources[IncomeSource.Base] += (float) gameState.Population / 1000f;
          break;
        }
        incomeByIncomeSources[IncomeSource.Base] += (float) gameState.Population / 400f;
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number != 1)
          break;
        incomeByIncomeSources[IncomeSource.LightIndustry] *= 0.95f;
        incomeByIncomeSources[IncomeSource.Services] *= 0.95f;
        break;
    }
  }

  public override void DoInfluence(GameState gameState)
  {
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.MigrationPolicy].branch;
    int number = gameState.doctrines[DoctrineType.MigrationPolicy].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        ++gameState.LiberalizationLevel;
        gameState.HousingLevel += 2f;
        ++gameState.IntelligentsiaLoyalty;
        break;
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        switch (number)
        {
          case 0:
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              Countries? puppetOf = country.Value.puppetOf;
              Countries playerCountry = gameState.playerCountry;
              if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && country.Value.puppetType < Country.PuppetType.PuppetOtherState)
                --country.Value.RelationshipWithPlayer;
            }
            gameState.LiberalizationLevel -= 2f;
            ++gameState.RadicalsPower;
            gameState.SpecialServicesLoyalty += 2f;
            gameState.SpecialServices += 2f;
            --gameState.IntelligentsiaLoyalty;
            gameState.PoliticalPower += 15f;
            return;
          case 1:
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if ((country.Value.zoneType == Country.ZoneType.WestEurope || country.Value.zoneType == Country.ZoneType.EastEurope || country.Value.zoneType == Country.ZoneType.SouthEastAsia) && !CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) && !CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
                country.Value.RelationshipWithPlayer -= 2f;
            }
            gameState.LiberalizationLevel -= 4f;
            gameState.RadicalsPower -= 4f;
            gameState.SpecialServicesLoyalty += 4f;
            gameState.IntelligentsiaLoyalty += 4f;
            gameState.PoliticalPower += 15f;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        switch (number)
        {
          case 0:
            gameState.LiberalizationLevel += 2f;
            --gameState.RadicalsPower;
            gameState.HousingLevel += 2f;
            ++gameState.IntelligentsiaLoyalty;
            gameState.PoliticalPower -= 5f;
            return;
          case 1:
            foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
            {
              Countries? puppetOf = c.Value.puppetOf;
              Countries playerCountry = gameState.playerCountry;
              return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && c.Value.puppetType < Country.PuppetType.PuppetOtherState;
            })))
              ++keyValuePair.Value.RelationshipWithPlayer;
            ++gameState.LiberalizationLevel;
            ++gameState.RadicalsPower;
            --gameState.SpecialServicesLoyalty;
            --gameState.SpecialServices;
            --gameState.IntelligentsiaLoyalty;
            ++gameState.SelfFulfillment;
            ++gameState.CompetitivenessLevel;
            --gameState.CorruptionLevel;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, c.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, c.Value))))
              ++keyValuePair.Value.LiberalizationVector;
            gameState.LiberalizationLevel -= 2f;
            gameState.EmploymentLevel += 2f;
            gameState.HousingLevel += 2f;
            gameState.IntelligentsiaLoyalty += 2f;
            gameState.RadicalsPower -= 3f;
            --gameState.ServicesEffectiveness;
            return;
          case 1:
            foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.zoneType == Country.ZoneType.WestEurope || c.Value.zoneType == Country.ZoneType.EastEurope)))
            {
              keyValuePair.Value.RelationshipWithPlayer -= 2f;
              ++keyValuePair.Value.ForeignPolicyVector;
            }
            gameState.LiberalizationLevel += 2f;
            --gameState.EmploymentLevel;
            --gameState.HousingLevel;
            --gameState.AmericanEconomyLevel;
            gameState.IntelligentsiaLoyalty += 2f;
            gameState.RadicalsPower -= 3f;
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
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.TopLeft && newVariant.number > 0)
    {
      conditions.Add((gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.DiplomacyLine].number >= 1, DoctrineUtils.GetNeedDoctrineString(DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 1, true)));
      conditions.Add((gameState.doctrines[DoctrineType.ControlOfMedia].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.ControlOfMedia].number >= 2, DoctrineUtils.GetNeedDoctrineString(DoctrineType.ControlOfMedia, AbstractDoctrine.DoctrineBranchType.Top, 2, true)));
    }
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.TopLeft && newVariant.number == 0)
      conditions.Add((gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Central, DoctrineUtils.GetNeedDoctrineString(DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, true)));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.TopRight && newVariant.number > 0)
    {
      conditions.Add((gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Top, DoctrineUtils.GetNeedDoctrineString(DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 0, true)));
      conditions.Add((gameState.doctrines[DoctrineType.COMECON].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.COMECON].number >= 1, DoctrineUtils.GetNeedDoctrineString(DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Top, 1, true)));
    }
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.TopRight && newVariant.number == 0 || newVariant.branch == AbstractDoctrine.DoctrineBranchType.Central || newVariant.branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      conditions.Add((gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.DiplomacyLine].number <= 1 || gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top, DoctrineUtils.GetNeedDoctrineString(DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 1, false)));
    EventCompletionState eventCompletionState;
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Bottom || gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.EU || gameState.eventsDone.TryGetValue(316, out eventCompletionState) && eventCompletionState.choice == 0)
      return;
    conditions.Add((gameState.countries[gameState.playerCountry].economyAlliance != 0, string.Format(LanguageManager.inst[nameof (conditions), "StateIsNoMilitaryAlliance"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.EU)) ?? ""));
  }

  private int GetFullOpenedMigrationEffect(GameState gameState)
  {
    int num1 = 0;
    int num2 = (double) StatisticUtils.GetIPI(gameState) * 10.0 <= (double) gameState.AmericanEconomyLevel ? num1 - 2 : num1 + 2;
    int num3 = (double) StatisticUtils.GetHDI(gameState) <= (double) StatisticUtils.GetUsHDI(gameState) ? num2 - 2 : num2 + 2;
    return (double) ((IEnumerable<float>) new float[5]
    {
      50f,
      100f - gameState.RadicalsPower,
      CountryUtils.GetAverageLoyalty(gameState),
      gameState.SpiritualContentment,
      gameState.UnityLevel
    }).Average() <= (double) gameState.AmericanPopularHappiness ? num3 - 2 : num3 + 2;
  }
}
