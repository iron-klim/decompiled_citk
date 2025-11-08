using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.InternationalDepartment)]
public class Doctrine3 : AbstractDoctrine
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
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.Top] = new int[2]
    {
      20,
      19
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      21
    },
    [AbstractDoctrine.DoctrineBranchType.BottomLeft] = new int[2]
    {
      22,
      23
    },
    [AbstractDoctrine.DoctrineBranchType.BottomRight] = new int[2]
    {
      24,
      25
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
    Country country = gameState.countries[gameState.playerCountry];
    string str1 = "";
    float forDiplomacyVector = CountryUtils.GetInternationalDepartmentEffectForDiplomacyVector(gameState, variant.number, variant.branch);
    float economicalStability = CountryUtils.GetInternationalDepartmentEffectForEconomicalStability(gameState, variant.number, variant.branch);
    float forSocialStability = CountryUtils.GetInternationalDepartmentEffectForSocialStability(gameState, variant.number, variant.branch);
    if ((double) forDiplomacyVector != 0.0)
    {
      textFormatter.AddDiplomacyVectorOfThirdWorld(forDiplomacyVector);
      textFormatter.AddInfluencePointsOfThirdWorld(gameState, gameState.playerCountry, forDiplomacyVector);
    }
    if ((double) economicalStability != 0.0)
      textFormatter.AddEconomicalStabilityOfThirdWorldPuppets(gameState, gameState.playerCountry, economicalStability);
    if ((double) forSocialStability != 0.0)
      textFormatter.AddSocialStabilityOfThirdWorldPuppets(gameState, gameState.playerCountry, forSocialStability);
    int num2 = 0;
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
            textFormatter.AddFriendsRelations(gameState, 1f);
          if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
          {
            textFormatter.AddEnemiesDiplomacyVector(gameState, -1f);
            textFormatter.AddEnemiesRelations(gameState, -1f);
          }
          textFormatter.AddIncomeSource(gameState, -0.5f * (float) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
          {
            if (c.Value.economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance && gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
              return true;
            return c.Value.militaryAlliance == gameState.countries[gameState.playerCountry].militaryAlliance && gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.None;
          })));
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            textFormatter.AddText(LanguageManager.inst["conditions", "Adds33"] + ": +1", "#006400");
            if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
              textFormatter.AddFriendsRelations(gameState, 1f);
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
            {
              textFormatter.AddEnemiesDiplomacyVector(gameState, -1f);
              textFormatter.AddEnemiesRelations(gameState, -3f);
            }
            textFormatter.AddCountryLiberalization(gameState, -1f, Countries.USSR, true);
            textFormatter.AddRadicalsPower(1f);
            textFormatter.AddIntelligentsiaLoyalty(-1f);
            textFormatter.AddIncomeSource(gameState, (float) (-3 * gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
            {
              if (c.Value.economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance && gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
                return true;
              return c.Value.militaryAlliance == gameState.countries[gameState.playerCountry].militaryAlliance && gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.None;
            }))));
            break;
          case 1:
            num2 = -1;
            textFormatter.AddSubjectRels(gameState, gameState.playerCountry, 1f, change_name: true);
            textFormatter.AddText(LanguageManager.inst["conditions", "Adds33"] + ": +2", "#006400");
            if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
              textFormatter.AddFriendsRelations(gameState, 1f);
            textFormatter.AddCountryLiberalization(gameState, 3f, Countries.USSR, true);
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
            {
              textFormatter.AddEnemiesDiplomacyVector(gameState, -2f);
              textFormatter.AddEnemiesRelations(gameState, -5f);
            }
            textFormatter.AddRadicalsPower(1f);
            textFormatter.AddIntelligentsiaLoyalty(-2f);
            textFormatter.AddExport(-5f);
            textFormatter.AddIncomeSource(gameState, (float) (-3 * gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
            {
              if (c.Value.economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance && gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
                return true;
              return c.Value.militaryAlliance == gameState.countries[gameState.playerCountry].militaryAlliance && gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.None;
            }))));
            for (int faction = 2; faction < 7; ++faction)
              str1 = $"{str1} {HighCouncilUtils.GetCurrentFactionName(gameState, (Factions) faction)}{","}";
            string str2 = str1.Remove(str1.Length - 1);
            textFormatter.AddText($"- 1 {LanguageManager.inst["conditions", "PolLoyal0"]}: {str2}", "#FF0000");
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            num2 = -1;
            textFormatter.AddIncomeSource(gameState, 0.5f * (float) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
            {
              if (c.Value.economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance && gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
                return true;
              return c.Value.militaryAlliance == gameState.countries[gameState.playerCountry].militaryAlliance && gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.None;
            })));
            if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
              textFormatter.AddFriendsRelations(gameState, -1f);
            textFormatter.AddCountryRelationsByGovernmentType(gameState, -1f, CountryUtils.GetPlayerCountryGovernmentType(gameState));
            break;
          case 1:
            num2 = -1;
            textFormatter.AddText($"{LanguageManager.inst["conditions", "IncomeSource_Base"]}: {(ValueType) (float) (3.0 * (double) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
            {
              Countries? puppetOf = c.Value.puppetOf;
              Countries playerCountry = gameState.playerCountry;
              return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && !CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(c.Key);
            }))):+0.##;-0.##} (+ 3 {string.Format(LanguageManager.inst["conditions", "Adds70"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true))})", "#006400");
            textFormatter.AddCountryLiberalization(gameState, 1f, Countries.USSR, true);
            textFormatter.AddCountryRelationsByGovernmentType(gameState, -1f, CountryUtils.GetPlayerCountryGovernmentType(gameState));
            textFormatter.AddText(LanguageManager.inst["conditions", "Adds35"] + ": -1", "#FF0000");
            if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
              textFormatter.AddFriendsRelations(gameState, -1f);
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
              textFormatter.AddEnemiesDiplomacyVector(gameState, -1f);
            for (int faction = 1; faction < 7; ++faction)
              str1 = $"{str1} {HighCouncilUtils.GetCurrentFactionName(gameState, (Factions) faction)}{","}";
            string str3 = str1.Remove(str1.Length - 1);
            textFormatter.AddText($"- 1 {LanguageManager.inst["conditions", "PolLoyal0"]}: {str3}", "#FF0000");
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            textFormatter.AddIntelligentsiaLoyalty(1f);
            textFormatter.AddIncomeSource(gameState, (float) gameState.Defcon * 5f);
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
              textFormatter.AddEnemiesRelations(gameState, 1f);
            if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
              textFormatter.AddFriendsRelations(gameState, -1f);
            textFormatter.AddLibVectorOurIdeology(-1f, true);
            textFormatter.AddLibVectorOurIdeology(2f, false);
            break;
          case 1:
            textFormatter.AddIntelligentsiaLoyalty(1f);
            textFormatter.AddRadicalsPower(-1f);
            textFormatter.AddIncomeSource(gameState, (float) gameState.Defcon * 15f);
            textFormatter.AddEnemiesDiplomacyVector(gameState, 1f);
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
              textFormatter.AddEnemiesRelations(gameState, 3f);
            if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
              textFormatter.AddFriendsRelations(gameState, -2f);
            textFormatter.AddLiberalizationLevel(2f);
            textFormatter.AddLibVectorOurIdeology(-1f, true);
            textFormatter.AddLibVectorOurIdeology(5f, false);
            textFormatter.AddLibVectorIdeologyCentrism(-4f, true);
            for (int faction = 0; faction <= 4; ++faction)
              str1 = $"{str1} {HighCouncilUtils.GetCurrentFactionName(gameState, (Factions) faction)}{","}";
            string str4 = str1.Remove(str1.Length - 1);
            textFormatter.AddText($"- 1 {LanguageManager.inst["conditions", "PolLoyal0"]}: {str4}", "#FF0000");
            break;
        }
        break;
    }
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifDoctrineInfl"] + ":", "blue", align: true);
    textFormatter.AddText($"— «{LanguageManager.inst["modif_names", "modif88"]}»: {num2:+0.##;-0.##}", num2 < 0 ? "#006400" : "#FF0000");
    return $"<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num1}"]}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter.NewFinalizeInColor()}";
  }

  public override void ChangeVariant(
    GameState gameState,
    DoctrineState newVariant,
    bool prolongedTransition)
  {
    base.ChangeVariant(gameState, newVariant, prolongedTransition);
    if (gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.BottomRight || newVariant.branch != AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.playerCountry != Countries.USSR)
      return;
    gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (c.Value.hasBase != Country.BasesType.Soviet)
        return false;
      return c.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact || c.Value.economyAlliance == Country.EconomyAllianceType.COMECON || c.Value.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON;
    }));
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.InternationalDepartment].branch;
    int number = gameState.doctrines[DoctrineType.InternationalDepartment].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        incomeByIncomeSources[IncomeSource.Base] -= 0.5f * (float) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
        {
          if (c.Value.economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance && gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
            return true;
          return c.Value.militaryAlliance == gameState.countries[gameState.playerCountry].militaryAlliance && gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.None;
        }));
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        if (number != 0)
        {
          if (number != 1)
            break;
          incomeByIncomeSources[IncomeSource.Base] -= (float) (3 * gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
          {
            if (c.Value.economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance && gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
              return true;
            return c.Value.militaryAlliance == gameState.countries[gameState.playerCountry].militaryAlliance && gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.None;
          })));
          break;
        }
        incomeByIncomeSources[IncomeSource.Base] -= (float) (3 * gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
        {
          if (c.Value.economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance && gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
            return true;
          return c.Value.militaryAlliance == gameState.countries[gameState.playerCountry].militaryAlliance && gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.None;
        })));
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        if (number != 0)
        {
          if (number != 1)
            break;
          incomeByIncomeSources[IncomeSource.Base] += 3f * (float) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
          {
            Countries? puppetOf = c.Value.puppetOf;
            Countries playerCountry = gameState.playerCountry;
            return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && !CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(c.Key);
          }));
          break;
        }
        incomeByIncomeSources[IncomeSource.Base] += 0.5f * (float) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
        {
          if (c.Value.economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance && gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
            return true;
          return c.Value.militaryAlliance == gameState.countries[gameState.playerCountry].militaryAlliance && gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.None;
        }));
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        if (number != 0)
        {
          if (number != 1)
            break;
          incomeByIncomeSources[IncomeSource.Base] += (float) gameState.Defcon * 15f;
          break;
        }
        incomeByIncomeSources[IncomeSource.Base] += (float) gameState.Defcon * 5f;
        break;
    }
  }

  public override void DoInfluence(GameState gameState)
  {
    float forDiplomacyVector = CountryUtils.GetInternationalDepartmentEffectForDiplomacyVector(gameState);
    float economicalStability = CountryUtils.GetInternationalDepartmentEffectForEconomicalStability(gameState);
    float forSocialStability = CountryUtils.GetInternationalDepartmentEffectForSocialStability(gameState);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.isCoupAvailable)))
    {
      keyValuePair.Value.ForeignPolicyVector += forDiplomacyVector;
      keyValuePair.Value.pointOfInfluence[gameState.playerCountry] += forDiplomacyVector;
      Countries? puppetOf = keyValuePair.Value.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
      {
        keyValuePair.Value.SocPolStability += forSocialStability;
        keyValuePair.Value.EconomicStability += economicalStability;
      }
    }
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.InternationalDepartment].branch;
    int number = gameState.doctrines[DoctrineType.InternationalDepartment].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        using (Dictionary<Countries, Country>.Enumerator enumerator = gameState.countries.GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            KeyValuePair<Countries, Country> current = enumerator.Current;
            if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, current.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, current.Value))
            {
              --current.Value.RelationshipWithPlayer;
              --current.Value.ForeignPolicyVector;
            }
            else if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, current.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, current.Value))
              ++current.Value.RelationshipWithPlayer;
          }
          break;
        }
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (!CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value))
                ++country.Value.ForeignPolicyVector;
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
              {
                country.Value.RelationshipWithPlayer -= 3f;
                --country.Value.ForeignPolicyVector;
              }
              else if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
                ++country.Value.RelationshipWithPlayer;
            }
            CountryUtils.ChangeLiberalizationVector(gameState, -1f);
            ++gameState.RadicalsPower;
            --gameState.IntelligentsiaLoyalty;
            return;
          case 1:
            foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch => ch.Value.status == CharacterInfo.PoliticStatus.Alive && ch.Key != gameState.politicPositions[PoliticPosition.President].Value && PoliticUtils.IsInFactionRange(ch.Value, Factions.NeoTrotskyist, Factions.NationalLiberal))))
              --keyValuePair.Value.RelationsToPlayer;
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              Countries? puppetOf = country.Value.puppetOf;
              Countries playerCountry = gameState.playerCountry;
              if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && country.Value.puppetType < Country.PuppetType.PuppetOtherState)
                ++country.Value.RelationshipWithPlayer;
              else if (!CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value))
                country.Value.ForeignPolicyVector += 2f;
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
              {
                country.Value.RelationshipWithPlayer -= 5f;
                country.Value.ForeignPolicyVector -= 2f;
              }
              else if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value))
                ++country.Value.RelationshipWithPlayer;
              else if (CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
                --country.Value.RelationshipWithPlayer;
            }
            CountryUtils.ChangeLiberalizationVector(gameState, 3f);
            gameState.Export -= 5f;
            ++gameState.RadicalsPower;
            gameState.IntelligentsiaLoyalty -= 2f;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            using (Dictionary<Countries, Country>.Enumerator enumerator = gameState.countries.GetEnumerator())
            {
              while (enumerator.MoveNext())
              {
                KeyValuePair<Countries, Country> current = enumerator.Current;
                if (!CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, current.Value) && !CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, current.Value))
                {
                  Country.GovernmentType? governmentType1 = current.Value.governmentType;
                  Country.GovernmentType? governmentType2 = gameState.countries[gameState.playerCountry].governmentType;
                  if (!(governmentType1.GetValueOrDefault() == governmentType2.GetValueOrDefault() & governmentType1.HasValue == governmentType2.HasValue))
                    continue;
                }
                --current.Value.RelationshipWithPlayer;
              }
              return;
            }
          case 1:
            foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch => ch.Value.status == CharacterInfo.PoliticStatus.Alive && ch.Key != gameState.politicPositions[PoliticPosition.President].Value && PoliticUtils.IsInFactionRange(ch.Value, Factions.SocialPatriot, Factions.LiberalDemocracy))))
              --keyValuePair.Value.RelationsToPlayer;
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
              {
                --country.Value.ForeignPolicyVector;
              }
              else
              {
                if (!CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) && !CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
                {
                  Country.GovernmentType? governmentType3 = country.Value.governmentType;
                  Country.GovernmentType? governmentType4 = gameState.countries[gameState.playerCountry].governmentType;
                  if (!(governmentType3.GetValueOrDefault() == governmentType4.GetValueOrDefault() & governmentType3.HasValue == governmentType4.HasValue))
                  {
                    if (!CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value))
                    {
                      --country.Value.RelationshipWithPlayer;
                      continue;
                    }
                    continue;
                  }
                }
                --country.Value.RelationshipWithPlayer;
              }
            }
            CountryUtils.ChangeLiberalizationVector(gameState, 1f);
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
                ++country.Value.RelationshipWithPlayer;
              else if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
              {
                Country.GovernmentType? governmentType5 = country.Value.governmentType;
                Country.GovernmentType? governmentType6 = gameState.countries[Countries.USSR].governmentType;
                if (governmentType5.GetValueOrDefault() == governmentType6.GetValueOrDefault() & governmentType5.HasValue == governmentType6.HasValue)
                  --country.Value.LiberalizationVector;
                else
                  country.Value.LiberalizationVector += 2f;
                --country.Value.RelationshipWithPlayer;
              }
            }
            ++gameState.IntelligentsiaLoyalty;
            return;
          case 1:
            List<Country.GovernmentType> governmentTypeList = new List<Country.GovernmentType>()
            {
              Country.GovernmentType.SocialDemocracy,
              Country.GovernmentType.Centrism,
              Country.GovernmentType.LiberalProgressive,
              Country.GovernmentType.LiberalConservative,
              Country.GovernmentType.ClassicalLiberalism,
              Country.GovernmentType.LiberalCorporativism
            };
            foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch => ch.Value.status == CharacterInfo.PoliticStatus.Alive && ch.Key != gameState.politicPositions[PoliticPosition.President].Value && PoliticUtils.IsInFactionRange(ch.Value, Factions.SocialPatriot, Factions.Moderate, true))))
              --keyValuePair.Value.RelationsToPlayer;
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
              {
                country.Value.RelationshipWithPlayer += 3f;
                ++country.Value.ForeignPolicyVector;
              }
              else if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
              {
                Country.GovernmentType? governmentType7 = country.Value.governmentType;
                Country.GovernmentType? governmentType8 = gameState.countries[Countries.USSR].governmentType;
                if (governmentType7.GetValueOrDefault() == governmentType8.GetValueOrDefault() & governmentType7.HasValue == governmentType8.HasValue)
                  --country.Value.LiberalizationVector;
                else
                  country.Value.LiberalizationVector += 5f;
                if (governmentTypeList.Contains(country.Value.governmentType.Value))
                  country.Value.LiberalizationVector -= 4f;
                country.Value.RelationshipWithPlayer -= 2f;
              }
            }
            ++gameState.IntelligentsiaLoyalty;
            --gameState.RadicalsPower;
            gameState.LiberalizationLevel += 2f;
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
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top && newVariant.number > 0)
      conditions.Add((gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.DiplomacyLine].number >= 1, DoctrineUtils.GetNeedDoctrineString(DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 1, true)));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top && newVariant.number == 0)
      conditions.Add((gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.DiplomacyLine].number >= 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 0, true)));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Central)
      conditions.Add((gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Central, DoctrineUtils.GetNeedDoctrineString(DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, true)));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && newVariant.number == 0)
      conditions.Add((gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Bottom, DoctrineUtils.GetNeedDoctrineString(DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, false)));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && newVariant.number == 1)
      conditions.Add((gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Bottom, DoctrineUtils.GetNeedDoctrineString(DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false)));
    EventCompletionState eventCompletionState;
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && newVariant.number == 1 || gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.EU || gameState.eventsDone.TryGetValue(316, out eventCompletionState) && eventCompletionState.choice == 0)
      return;
    conditions.Add((gameState.countries[gameState.playerCountry].economyAlliance != 0, string.Format(LanguageManager.inst[nameof (conditions), "StateIsNoMilitaryAlliance"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.EU)) ?? ""));
  }
}
