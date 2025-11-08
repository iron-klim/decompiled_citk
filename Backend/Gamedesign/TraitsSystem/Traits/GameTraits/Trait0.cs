using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.TraitsSystem.Traits.GameTraits;

[Backend.Gamedesign.TraitsSystem.Trait(Backend.Gamedesign.Traits.Ascetic)]
public class Trait0 : AbstractTrait
{
  public override bool CanParticipateInConspiracy(ConspiracyType conspiracyType) => true;

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources,
    Characters character)
  {
    double negativeTraitEffetcs = (double) MinisterUtils.GetMultiplyOfNegativeTraitEffetcs();
    float num1 = 0.0f;
    int num2 = gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.BottomRight ? 1 : (gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Top ? 1 : 0);
    foreach (IncomeSource key in ((IEnumerable<IncomeSource>) Enum.GetValues(typeof (IncomeSource))).Where<IncomeSource>((Func<IncomeSource, bool>) (i => i != IncomeSource.Base)))
    {
      PoliticPosition? politicPosition = gameState.politicPositions[character];
      if (politicPosition.HasValue)
      {
        switch (politicPosition.GetValueOrDefault())
        {
          case PoliticPosition.SecondSecretary:
          case PoliticPosition.ChairmanOfTheCouncilOfMinisters:
          case PoliticPosition.ChairmanOfTheSupremeCouncil:
          case PoliticPosition.President:
            incomeByIncomeSources[key] *= (float) (1.0 + 0.10000000149011612 * (double) num1);
            continue;
          default:
            continue;
        }
      }
    }
  }

  public override void DoInfluence(GameState gameState, Characters character)
  {
    float negativeTraitEffetcs = MinisterUtils.GetMultiplyOfNegativeTraitEffetcs();
    float multiplierCharacteristics = MinisterUtils.GetMultiplierCharacteristics(gameState, gameState.characters[character].charLevel[CharacterInfo.PoliticCharacteristic.Thrift], gameState.characters[character].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue], gameState.characters[character].charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy], (PoliticPosition) ((int) gameState.politicPositions[character] ?? 10));
    bool flag = gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Top;
    PoliticPosition? politicPosition = gameState.politicPositions[character];
    if (!politicPosition.HasValue)
      return;
    switch (politicPosition.GetValueOrDefault())
    {
      case PoliticPosition.SecondSecretary:
      case PoliticPosition.ChairmanOfTheSupremeCouncil:
      case PoliticPosition.President:
        gameState.CorruptionLevel -= multiplierCharacteristics;
        using (IEnumerator<KeyValuePair<Characters, CharacterInfo>> enumerator = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter && !pol.Value.traits.Contains(Backend.Gamedesign.Traits.Ascetic))).GetEnumerator())
        {
          while (enumerator.MoveNext())
            enumerator.Current.Value.RelationsToPlayer -= 1f * negativeTraitEffetcs;
          break;
        }
      case PoliticPosition.ChairmanOfTheCouncilOfMinisters:
        gameState.CorruptionLevel -= multiplierCharacteristics;
        using (IEnumerator<KeyValuePair<Characters, CharacterInfo>> enumerator = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter && !pol.Value.traits.Contains(Backend.Gamedesign.Traits.Ascetic))).GetEnumerator())
        {
          while (enumerator.MoveNext())
            enumerator.Current.Value.RelationsToPlayer -= (float) (1.0 * (flag ? 0.33000001311302185 : 1.0));
          break;
        }
      case PoliticPosition.ForeignSecretary:
      case PoliticPosition.GRU:
        foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str =>
        {
          Countries? puppetOf = str.Value.puppetOf;
          Countries playerCountry = gameState.playerCountry;
          return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && str.Value.puppetType >= Country.PuppetType.PuppetOtherState && str.Value.governmentType.Value < Country.GovernmentType.DemocraticSocialism && str.Value.governmentType.Value > Country.GovernmentType.PopulistConservative && str.Value.zoneType > Country.ZoneType.Space && str.Value.zoneType < Country.ZoneType.Africa;
        })))
          keyValuePair.Value.RelationshipWithPlayer += multiplierCharacteristics;
        using (IEnumerator<KeyValuePair<Countries, Country>> enumerator = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str =>
        {
          Countries? puppetOf = str.Value.puppetOf;
          Countries playerCountry = gameState.playerCountry;
          return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && str.Value.puppetType >= Country.PuppetType.PuppetOtherState && str.Value.governmentType.Value > Country.GovernmentType.LeftPragmatism && str.Value.governmentType.Value < Country.GovernmentType.RightPopulism && str.Value.zoneType > Country.ZoneType.Space && str.Value.zoneType < Country.ZoneType.Africa;
        })).GetEnumerator())
        {
          while (enumerator.MoveNext())
            enumerator.Current.Value.RelationshipWithPlayer -= 1f * negativeTraitEffetcs;
          break;
        }
      case PoliticPosition.MinisterOfFinance:
      case PoliticPosition.MinisterOfAgriculture:
      case PoliticPosition.MinisterOfIndustry:
        gameState.CorruptionLevel -= multiplierCharacteristics;
        gameState.ForgeryLevel -= multiplierCharacteristics;
        using (IEnumerator<KeyValuePair<Countries, Country>> enumerator = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str =>
        {
          Countries? puppetOf = str.Value.puppetOf;
          Countries playerCountry = gameState.playerCountry;
          return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && str.Value.puppetType < Country.PuppetType.PuppetOtherState;
        })).GetEnumerator())
        {
          while (enumerator.MoveNext())
            enumerator.Current.Value.RelationshipWithPlayer -= 2f * negativeTraitEffetcs;
          break;
        }
      case PoliticPosition.ChairmanOfTheKGB:
        gameState.SpecialServices += multiplierCharacteristics * 2f;
        gameState.CorruptionLevel -= multiplierCharacteristics;
        gameState.SpecialServicesLoyalty -= 2f * negativeTraitEffetcs;
        gameState.MilitaryStaffLoyalty -= 2f * negativeTraitEffetcs;
        break;
      case PoliticPosition.MinisterOfEducation:
        gameState.SpiritualContentment += multiplierCharacteristics;
        gameState.UnityLevel += multiplierCharacteristics;
        gameState.RadicalsPower += 2f * negativeTraitEffetcs;
        break;
      case PoliticPosition.MinisterForYouthAffairs:
        foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str =>
        {
          Countries? puppetOf = str.Value.puppetOf;
          Countries playerCountry = gameState.playerCountry;
          return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && str.Value.puppetType < Country.PuppetType.PuppetOtherState;
        })))
          keyValuePair.Value.RelationshipWithPlayer += 2f * multiplierCharacteristics;
        gameState.SpiritualContentment += multiplierCharacteristics;
        gameState.UnityLevel += 1f * multiplierCharacteristics;
        break;
      case PoliticPosition.MinisterOfInternalAffairs:
        gameState.OrderLevel += multiplierCharacteristics;
        gameState.CorruptionLevel -= multiplierCharacteristics;
        gameState.MilitaryStaffLoyalty -= 2f * negativeTraitEffetcs;
        gameState.SpecialServicesLoyalty -= 2f * negativeTraitEffetcs;
        break;
      case PoliticPosition.MinisterOfDefense:
        gameState.CorruptionLevel -= multiplierCharacteristics;
        gameState.Combatability += multiplierCharacteristics;
        gameState.MilitaryStaffLoyalty -= 2f * negativeTraitEffetcs;
        gameState.SpecialServicesLoyalty -= 2f * negativeTraitEffetcs;
        break;
    }
  }

  public override string GetDescription(
    GameState gameState,
    int thift,
    int intrigue,
    int diplomacy,
    PoliticPosition? position,
    Countries homeland,
    Factions factionTrait = Factions.Conservative)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    float negativeTraitEffetcs = MinisterUtils.GetMultiplyOfNegativeTraitEffetcs();
    float num = !position.HasValue ? 0.0f : MinisterUtils.GetMultiplierCharacteristics(gameState, thift, intrigue, diplomacy, position.Value);
    bool flag = gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Top;
    if (position.HasValue)
    {
      switch (position.GetValueOrDefault())
      {
        case PoliticPosition.SecondSecretary:
        case PoliticPosition.ChairmanOfTheSupremeCouncil:
        case PoliticPosition.President:
          textFormatter.AddText($"+{(ValueType) (float) ((double) num * 10.0)}% {LanguageManager.inst["conditions", "Adds7"]}", "#006400");
          textFormatter.AddCorruptionLevel(-num);
          PoliticPosition? nullable = position;
          PoliticPosition politicPosition = PoliticPosition.President;
          if (nullable.GetValueOrDefault() == politicPosition & nullable.HasValue)
            textFormatter.AddModifiesPointsInfluence(0, num * -3f);
          textFormatter.AddText($"{LanguageManager.inst["conditions", "Adds14"]} {LanguageManager.inst["trait_titles", "trait0"]}: -{negativeTraitEffetcs}", "#FF0000");
          break;
        case PoliticPosition.ChairmanOfTheCouncilOfMinisters:
          textFormatter.AddText($"+{(ValueType) (float) ((double) num * 10.0)}% {LanguageManager.inst["conditions", "Adds7"]}", "#006400");
          textFormatter.AddCorruptionLevel(-num);
          textFormatter.AddText($"{LanguageManager.inst["conditions", "Adds14"]} «{LanguageManager.inst["trait_titles", "trait0"]}»: {(ValueType) (float) (-1.0 * (flag ? 0.33000001311302185 : 1.0) * (double) negativeTraitEffetcs)}", "#FF0000");
          break;
        case PoliticPosition.ForeignSecretary:
        case PoliticPosition.GRU:
          textFormatter.AddText($"{LanguageManager.inst["conditions", "Adds15"]}: +{num}", "#006400");
          textFormatter.AddText($"{LanguageManager.inst["conditions", "Adds16"]}: {(ValueType) (float) (-1.0 * (double) negativeTraitEffetcs)}", "#FF0000");
          break;
        case PoliticPosition.MinisterOfFinance:
        case PoliticPosition.MinisterOfAgriculture:
        case PoliticPosition.MinisterOfIndustry:
          textFormatter.AddCorruptionLevel(-num);
          textFormatter.AddForgeryLevel(-num);
          textFormatter.AddSubjectRels(gameState, gameState.playerCountry, -2f * negativeTraitEffetcs, change_name: true);
          break;
        case PoliticPosition.ChairmanOfTheKGB:
          textFormatter.AddSpecialServices(num * 2f);
          textFormatter.AddCorruptionLevel(-num);
          textFormatter.AddSpecialServicesLoyalty(-2f * negativeTraitEffetcs);
          textFormatter.AddMilitaryStaffLoyalty(-2f * negativeTraitEffetcs);
          break;
        case PoliticPosition.MinisterOfEducation:
          textFormatter.AddSpiritualContentment(num);
          textFormatter.AddUnityLevel(num);
          textFormatter.AddModifiesPointsInfluence(0, num * -2f);
          textFormatter.AddRadicalsPower(2f * negativeTraitEffetcs);
          break;
        case PoliticPosition.MinisterForYouthAffairs:
          textFormatter.AddSubjectRels(gameState, gameState.playerCountry, 2f * num, change_name: true);
          textFormatter.AddSpiritualContentment(num);
          textFormatter.AddUnityLevel(1f * num);
          textFormatter.AddModifiesPointsInfluence(0, num * -2f);
          break;
        case PoliticPosition.MinisterOfInternalAffairs:
          textFormatter.AddOrderLevel(num);
          textFormatter.AddCorruptionLevel(-num);
          textFormatter.AddMilitaryStaffLoyalty(-2f * negativeTraitEffetcs);
          textFormatter.AddSpecialServicesLoyalty(-2f * negativeTraitEffetcs);
          break;
        case PoliticPosition.MinisterOfDefense:
          textFormatter.AddCorruptionLevel(-num);
          textFormatter.AddCombatability(num);
          textFormatter.AddMilitaryStaffLoyalty(-2f * negativeTraitEffetcs);
          textFormatter.AddSpecialServicesLoyalty(-2f * negativeTraitEffetcs);
          break;
      }
    }
    return textFormatter.Finalize();
  }
}
