using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.TraitsSystem.Traits.GameTraits;

[Backend.Gamedesign.TraitsSystem.Trait(Backend.Gamedesign.Traits.ProNationalDemocrat)]
public class Trait37 : AbstractTrait
{
  public override bool CanParticipateInConspiracy(ConspiracyType conspiracyType) => true;

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources,
    Characters character)
  {
  }

  public override void DoInfluence(GameState gameState, Characters character)
  {
    PoliticPosition? politicPosition = gameState.politicPositions[character];
    if (!politicPosition.HasValue)
      return;
    switch (politicPosition.GetValueOrDefault())
    {
      case PoliticPosition.SecondSecretary:
      case PoliticPosition.ChairmanOfTheCouncilOfMinisters:
      case PoliticPosition.ChairmanOfTheSupremeCouncil:
      case PoliticPosition.ChairmanOfTheKGB:
      case PoliticPosition.MinisterForYouthAffairs:
      case PoliticPosition.President:
        ++gameState.parliamentState[(int) PoliticUtils.GetFactionFromPolitician(gameState, character)];
        break;
      case PoliticPosition.ForeignSecretary:
      case PoliticPosition.MinisterOfFinance:
      case PoliticPosition.MinisterOfAgriculture:
      case PoliticPosition.MinisterOfIndustry:
      case PoliticPosition.MinisterOfEducation:
      case PoliticPosition.MinisterOfInternalAffairs:
      case PoliticPosition.MinisterOfDefense:
      case PoliticPosition.GRU:
        if ((double) gameState.characters[character].Power <= 50.0)
          break;
        using (IEnumerator<KeyValuePair<Characters, CharacterInfo>> enumerator = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol =>
        {
          if (pol.Value.status != CharacterInfo.PoliticStatus.Alive || pol.Key == gameState.gameCharacter || PoliticUtils.GetFactionFromPolitician(gameState, character) != PoliticUtils.GetFactionFromPolitician(gameState, pol.Key))
            return false;
          PoliticPosition? desiredPosition1 = gameState.characters[character].desiredPosition;
          PoliticPosition? desiredPosition2 = gameState.characters[pol.Key].desiredPosition;
          return !(desiredPosition1.GetValueOrDefault() == desiredPosition2.GetValueOrDefault() & desiredPosition1.HasValue == desiredPosition2.HasValue);
        })).GetEnumerator())
        {
          while (enumerator.MoveNext())
            ++enumerator.Current.Value.RelationsToPlayer;
          break;
        }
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
    double negativeTraitEffetcs = (double) MinisterUtils.GetMultiplyOfNegativeTraitEffetcs();
    if (position.HasValue)
    {
      double multiplierCharacteristics = (double) MinisterUtils.GetMultiplierCharacteristics(gameState, thift, intrigue, diplomacy, position.Value);
    }
    int num = gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.BottomRight ? 1 : (gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Top ? 1 : 0);
    if (position.HasValue)
    {
      switch (position.GetValueOrDefault())
      {
        case PoliticPosition.SecondSecretary:
        case PoliticPosition.ChairmanOfTheCouncilOfMinisters:
        case PoliticPosition.ChairmanOfTheSupremeCouncil:
        case PoliticPosition.ChairmanOfTheKGB:
        case PoliticPosition.MinisterForYouthAffairs:
        case PoliticPosition.President:
          textFormatter.AddFactionPowerNum(gameState, Factions.NationalLiberal, 1f);
          break;
        case PoliticPosition.ForeignSecretary:
        case PoliticPosition.MinisterOfFinance:
        case PoliticPosition.MinisterOfAgriculture:
        case PoliticPosition.MinisterOfIndustry:
        case PoliticPosition.MinisterOfEducation:
        case PoliticPosition.MinisterOfInternalAffairs:
        case PoliticPosition.MinisterOfDefense:
        case PoliticPosition.GRU:
          textFormatter.AddText(string.Format(LanguageManager.inst["conditions", "Adds29"], (object) HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NationalLiberal)));
          break;
      }
    }
    return textFormatter.Finalize();
  }
}
