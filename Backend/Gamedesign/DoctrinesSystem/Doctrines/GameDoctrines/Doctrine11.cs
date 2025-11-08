using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.TypeOfGovernment)]
public class Doctrine11 : AbstractDoctrine
{
  private Dictionary<DoctrineState, List<DoctrineState>> incidentList = new Dictionary<DoctrineState, List<DoctrineState>>()
  {
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0),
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
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.TopLeft] = new int[3]
    {
      77,
      76,
      75
    },
    [AbstractDoctrine.DoctrineBranchType.TopRight] = new int[1]
    {
      78
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      79
    },
    [AbstractDoctrine.DoctrineBranchType.BottomLeft] = new int[2]
    {
      80 /*0x50*/,
      81
    },
    [AbstractDoctrine.DoctrineBranchType.BottomRight] = new int[2]
    {
      82,
      83
    }
  };

  public override bool SupportsTransition => true;

  public override void DoTransitionInfluence(GameState gameState)
  {
    if (!this.IsInTransition(gameState))
      return;
    float num = (float) ((gameState.doctrineTransitions[this.DoctrineNumber].prolongedTransition ? 1.0 : 4.0) * (0.25 + 0.75 * (1.0 - (double) Mathf.Pow((float) (2.0 * (double) ((float) (gameState.doctrineTransitions[this.DoctrineNumber].transitionEndDate - gameState.date).TotalDays / (float) DoctrineUtils.GetDoctrineTransitionTime(gameState, gameState.doctrineTransitions[this.DoctrineNumber].prolongedTransition, this.DoctrineNumber)) - 1.0), 2f))));
    if (DoctrineUtils.IsTheFirstHigher(gameState.doctrineTransitions[this.DoctrineNumber].newState, gameState.doctrines[this.DoctrineNumber]))
    {
      gameState.PoliticalPower -= 25f * num;
      gameState.RadicalsPower += 1f * num;
      gameState.UnityLevel -= 1f * num;
      gameState.IntelligentsiaLoyalty -= 1f * num;
    }
    else
    {
      gameState.PoliticalPower -= 25f * num;
      gameState.LiberalizationLevel += 1f * num;
      gameState.UnityLevel -= 1f * num;
      gameState.OrderLevel -= 1f * num;
    }
  }

  protected override string GetTransitionEffectsDescription(
    GameState gameState,
    bool prolongedTransition,
    DoctrineState newVariant,
    int transitionDays)
  {
    int doctrineTransitionTime = DoctrineUtils.GetDoctrineTransitionTime(gameState, prolongedTransition, this.DoctrineNumber);
    float num1 = doctrineTransitionTime <= 0 ? 0.0f : (float) ((prolongedTransition ? 1.0 : 4.0) * (0.25 + 0.75 * (1.0 - (double) Mathf.Pow((float) (2.0 * (double) (transitionDays / doctrineTransitionTime) - 1.0), 2f))));
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    if (DoctrineUtils.IsTheFirstHigher(newVariant, gameState.doctrines[this.DoctrineNumber]))
      textFormatter.AddPoliticalPower(-25f * num1).AddRadicalsPower(1f * num1).AddUnityLevel(-1f * num1).AddIntelligentsiaLoyalty(-1f * num1);
    else
      textFormatter.AddPoliticalPower(-25f * num1).AddLiberalizationLevel(1f * num1).AddUnityLevel(-1f * num1).AddOrderLevel(-1f * num1);
    if (!this.IsInTransition(gameState))
    {
      float num2 = prolongedTransition ? 1f : 4f;
      textFormatter.AddLine(LanguageManager.inst["doctrines_window", "transition_max_message"]);
      if (DoctrineUtils.IsTheFirstHigher(newVariant, gameState.doctrines[this.DoctrineNumber]))
        textFormatter.AddPoliticalPower(-25f * num2).AddRadicalsPower(1f * num2).AddUnityLevel(-1f * num2).AddIntelligentsiaLoyalty(-1f * num2);
      else
        textFormatter.AddPoliticalPower(-25f * num2).AddLiberalizationLevel(1f * num2).AddUnityLevel(-1f * num2).AddOrderLevel(-1f * num2);
    }
    return textFormatter.Finalize();
  }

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
          textFormatter.AddIntelligentsiaLoyalty(1f).AddRadicalsPower(-1f).AddForgeryLevel(-1f).AddCorruptionLevel(1f).AddPoliticalPower(-8f).AddTwoFactionPowerNum(gameState, -1f, Factions.Conservative, Factions.Moderate, politic: true);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        switch (number)
        {
          case 0:
            textFormatter.AddPoliticalPower(8f).AddFreedomLevel(-1f).AddThreeFactionPowerNum(gameState, -1f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.NeoTrotskyist, politic: true);
            break;
          case 1:
            textFormatter.AddIntelligentsiaLoyalty(1f).AddMilitaryStaffLoyalty(1f).AddPoliticalPower(8f).AddRadicalsPower(-1f).AddCorruptionLevel(1f).AddFreedomLevel(-3f);
            if (gameState.countries[Countries.USA].activeInGame)
              textFormatter.AddCountryRelations(gameState, -1f, Countries.USA, change_name: true);
            if (gameState.countries[Countries.France].activeInGame)
              textFormatter.AddCountryRelations(gameState, -1f, Countries.France);
            if (gameState.countries[Countries.Italy].activeInGame)
              textFormatter.AddCountryRelations(gameState, -1f, Countries.Italy);
            textFormatter.AddTwoFactionPowerNum(gameState, -1f, Factions.Moderate, Factions.LiberalDemocracy, politic: true);
            break;
          case 2:
            textFormatter.AddUnityLevel(1f).AddIntelligentsiaLoyalty(1f).AddMilitaryStaffLoyalty(1f).AddSpecialServicesLoyalty(1f).AddArmyLoyalty(1f).AddSpecialServices(1f).AddPoliticalPower(25f).AddRadicalsPower(-1f).AddLiberalizationLevel(-1f).AddForgeryLevel(1f).AddCorruptionLevel(1f).AddFreedomLevel(-5f);
            if (gameState.countries[Countries.USA].activeInGame)
              textFormatter.AddCountryRelations(gameState, -2f, Countries.USA, change_name: true);
            if (gameState.countries[Countries.France].activeInGame)
              textFormatter.AddCountryRelations(gameState, -3f, Countries.France);
            if (gameState.countries[Countries.Italy].activeInGame)
              textFormatter.AddCountryRelations(gameState, -3f, Countries.Italy);
            textFormatter.AddThreeFactionPowerNum(gameState, -1f, Factions.Conservative, Factions.Moderate, Factions.Reformist, politic: true);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        if (number == 0)
        {
          textFormatter.AddArmyLoyalty(3f).AddFreedomLevel(5f).AddRadicalsPower(-3f).AddCorruptionLevel(-3f).AddForgeryLevel(-3f).AddLiberalizationLevel(3f).AddSpecialServicesLoyalty(-1f).AddMilitaryStaffLoyalty(-1f).AddSpecialServices(-1f).AddPoliticalPower(-25f).AddTwoFactionPowerNum(gameState, -1f, Factions.SocialPatriot, Factions.NationalLiberal, politic: true);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            textFormatter.AddSpecialServices(1f).AddSpecialServicesLoyalty(1f).AddMilitaryStaffLoyalty(1f).AddPoliticalPower(8f);
            if (gameState.countries[Countries.USA].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.USA, change_name: true);
            if (gameState.countries[Countries.France].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.France);
            if (gameState.countries[Countries.Italy].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.Italy);
            textFormatter.AddLiberalizationLevel(-1f).AddRadicalsPower(1f).AddCorruptionLevel(1f).AddForgeryLevel(1f);
            if (gameState.countries[Countries.USA].activeInGame)
              textFormatter.AddAmericanPopularHappiness(gameState, 1f);
            textFormatter.AddFreedomLevel(-3f).AddSixFactionPowerNum(gameState, -1f, Factions.NeoTrotskyist, Factions.NeoStalinist, Factions.Conservative, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, politic: true);
            break;
          case 1:
            textFormatter.AddFreedomLevel(1f).AddIntelligentsiaLoyalty(3f).AddUnityLevel(gameState.date.Year < 2000 ? (float) (1991 - gameState.date.Year) : -8f).AddPoliticalPower(8f).AddCorruptionLevel(-1f).AddRadicalsPower(gameState.date.Year < 2000 ? (float) -(1991 - gameState.date.Year) : -8f).AddLiberalizationLevel(gameState.date.Year < 2000 ? (float) -(1991 - gameState.date.Year) : -8f);
            if (gameState.countries[Countries.France].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.France);
            if (gameState.countries[Countries.Italy].activeInGame)
              textFormatter.AddCountryRelations(gameState, 1f, Countries.Italy);
            if (gameState.countries[Countries.USA].activeInGame)
              textFormatter.AddCountryRelations(gameState, 3f, Countries.USA, change_name: true);
            textFormatter.AddForgeryLevel(1f).AddAmericanArmyLevel(gameState, 2f).AddFiveFactionPowerNum(gameState, -1f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.NeoTrotskyist, Factions.Conservative, Factions.Moderate, politic: true);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            textFormatter.AddFreedomLevel(1f).AddIntelligentsiaLoyalty(1f).AddForgeryLevel(-1f).AddRadicalsPower(1f).AddLiberalizationLevel(1f).AddPoliticalPower(-8f).AddFourFactionPowerNum(gameState, -1f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.NeoTrotskyist, Factions.Conservative, politic: true);
            break;
          case 1:
            textFormatter.AddIntelligentsiaLoyalty(1f).AddFreedomLevel(5f).AddRadicalsPower(-1f).AddCorruptionLevel(-1f).AddForgeryLevel(-1f).AddLiberalizationLevel(1f).AddSpecialServices(-1f).AddMilitaryStaffLoyalty(-1f).AddArmyLoyalty(-1f).AddSpecialServices(-1f).AddPoliticalPower(-8f).AddThreeFactionPowerNum(gameState, -1f, Factions.SocialPatriot, Factions.Conservative, Factions.NationalLiberal, politic: true);
            break;
        }
        break;
    }
    string transitionDescription = this.GetTransitionDescription(gameState);
    return $"<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num}"]}\n{transitionDescription}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter.NewFinalizeInColor()}";
  }

  public override void ChangeVariant(
    GameState gameState,
    DoctrineState newVariant,
    bool prolongedTransition)
  {
    base.ChangeVariant(gameState, newVariant, prolongedTransition);
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
  }

  public override void DoInfluence(GameState gameState)
  {
    double ipi = (double) StatisticUtils.GetIPI(gameState);
    CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.TypeOfGovernment].branch;
    int number = gameState.doctrines[DoctrineType.TypeOfGovernment].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch =>
        {
          if (ch.Value.status != CharacterInfo.PoliticStatus.Alive || ch.Key == gameState.politicPositions[PoliticPosition.President].Value)
            return false;
          return PoliticUtils.GetFactionFromPolitician(gameState, ch.Key) == Factions.Conservative || PoliticUtils.GetFactionFromPolitician(gameState, ch.Key) == Factions.Moderate;
        })))
          --keyValuePair.Value.Power;
        ++gameState.IntelligentsiaLoyalty;
        --gameState.RadicalsPower;
        ++gameState.CorruptionLevel;
        gameState.PoliticalPower -= 8f;
        --gameState.ForgeryLevel;
        break;
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        switch (number)
        {
          case 0:
            foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch => ch.Value.status == CharacterInfo.PoliticStatus.Alive && ch.Key != gameState.politicPositions[PoliticPosition.President].Value && PoliticUtils.IsInFactionRange(ch.Value, Factions.SocialPatriot, Factions.NeoTrotskyist, true))))
              --keyValuePair.Value.Power;
            --gameState.FreedomLevel;
            gameState.PoliticalPower += 8f;
            return;
          case 1:
            foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch =>
            {
              if (ch.Value.status != CharacterInfo.PoliticStatus.Alive || ch.Key == gameState.politicPositions[PoliticPosition.President].Value)
                return false;
              return PoliticUtils.GetFactionFromPolitician(gameState, ch.Key) == Factions.Moderate || PoliticUtils.GetFactionFromPolitician(gameState, ch.Key) == Factions.LiberalDemocracy;
            })))
              --keyValuePair.Value.Power;
            gameState.FreedomLevel -= 3f;
            gameState.PoliticalPower += 8f;
            --gameState.countries[Countries.USA].RelationshipWithPlayer;
            --gameState.countries[Countries.France].RelationshipWithPlayer;
            --gameState.countries[Countries.Italy].RelationshipWithPlayer;
            --gameState.RadicalsPower;
            ++gameState.IntelligentsiaLoyalty;
            ++gameState.MilitaryStaffLoyalty;
            ++gameState.CorruptionLevel;
            return;
          case 2:
            foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch => ch.Value.status == CharacterInfo.PoliticStatus.Alive && ch.Key != gameState.politicPositions[PoliticPosition.President].Value && PoliticUtils.IsInFactionRange(ch.Value, Factions.NeoTrotskyist, Factions.LiberalDemocracy))))
              --keyValuePair.Value.Power;
            gameState.FreedomLevel -= 5f;
            gameState.countries[Countries.USA].RelationshipWithPlayer -= 2f;
            gameState.countries[Countries.France].RelationshipWithPlayer -= 3f;
            gameState.countries[Countries.Italy].RelationshipWithPlayer -= 3f;
            gameState.PoliticalPower += 25f;
            --gameState.RadicalsPower;
            ++gameState.IntelligentsiaLoyalty;
            ++gameState.ArmyLoyalty;
            ++gameState.MilitaryStaffLoyalty;
            ++gameState.UnityLevel;
            ++gameState.CorruptionLevel;
            --gameState.LiberalizationLevel;
            ++gameState.ForgeryLevel;
            ++gameState.SpecialServicesLoyalty;
            ++gameState.SpecialServices;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        if (number != 0)
          break;
        foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch =>
        {
          if (ch.Value.status != CharacterInfo.PoliticStatus.Alive || ch.Key == gameState.politicPositions[PoliticPosition.President].Value)
            return false;
          return PoliticUtils.GetFactionFromPolitician(gameState, ch.Key) == Factions.SocialPatriot || PoliticUtils.GetFactionFromPolitician(gameState, ch.Key) == Factions.NationalLiberal;
        })))
          --keyValuePair.Value.Power;
        gameState.FreedomLevel += 5f;
        gameState.PoliticalPower -= 25f;
        gameState.RadicalsPower -= 3f;
        gameState.CorruptionLevel -= 3f;
        --gameState.SpecialServices;
        gameState.LiberalizationLevel += 3f;
        gameState.ForgeryLevel -= 3f;
        --gameState.MilitaryStaffLoyalty;
        gameState.ArmyLoyalty += 3f;
        --gameState.SpecialServicesLoyalty;
        using (Dictionary<Factions, FactionState>.Enumerator enumerator = gameState.factionsStates.GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            KeyValuePair<Factions, FactionState> current = enumerator.Current;
            if (current.Key == Factions.SocialPatriot || current.Key == Factions.NationalLiberal || current.Key == Factions.LiberalDemocracy)
              HighCouncilUtils.ChangeFactionBanState(gameState, current.Key, FactionState.FactionBanState.Banned);
            else
              HighCouncilUtils.ChangeFactionBanState(gameState, current.Key, FactionState.FactionBanState.Legal);
          }
          break;
        }
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch => ch.Value.status == CharacterInfo.PoliticStatus.Alive && ch.Key != gameState.politicPositions[PoliticPosition.President].Value && PoliticUtils.GetFactionFromPolitician(gameState, ch.Key) != Factions.SocialPatriot && PoliticUtils.GetFactionFromPolitician(gameState, ch.Key) != Factions.NationalLiberal)))
              --keyValuePair.Value.Power;
            gameState.FreedomLevel -= 3f;
            gameState.PoliticalPower += 8f;
            --gameState.IntelligentsiaLoyalty;
            ++gameState.RadicalsPower;
            --gameState.LiberalizationLevel;
            ++gameState.MilitaryStaffLoyalty;
            ++gameState.SpecialServicesLoyalty;
            ++gameState.SpecialServices;
            ++gameState.AmericanPopularHappiness;
            ++gameState.CorruptionLevel;
            ++gameState.ForgeryLevel;
            ++gameState.countries[Countries.USA].RelationshipWithPlayer;
            ++gameState.countries[Countries.France].RelationshipWithPlayer;
            ++gameState.countries[Countries.Italy].RelationshipWithPlayer;
            return;
          case 1:
            foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch => ch.Value.status == CharacterInfo.PoliticStatus.Alive && ch.Key != gameState.politicPositions[PoliticPosition.President].Value && PoliticUtils.IsInFactionRange(ch.Value, Factions.SocialPatriot, Factions.Moderate, true))))
              --keyValuePair.Value.Power;
            ++gameState.FreedomLevel;
            gameState.AmericanPopularHappiness += 2f;
            --gameState.CorruptionLevel;
            ++gameState.ForgeryLevel;
            gameState.IntelligentsiaLoyalty += 3f;
            gameState.PoliticalPower += 8f;
            gameState.RadicalsPower -= gameState.date.Year < 2000 ? (float) (1991 - gameState.date.Year) : -8f;
            gameState.UnityLevel += gameState.date.Year < 2000 ? (float) (1991 - gameState.date.Year) : -8f;
            gameState.LiberalizationLevel -= gameState.date.Year < 2000 ? (float) (1991 - gameState.date.Year) : -8f;
            gameState.countries[Countries.USA].RelationshipWithPlayer += 3f;
            ++gameState.countries[Countries.France].RelationshipWithPlayer;
            ++gameState.countries[Countries.Italy].RelationshipWithPlayer;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch => ch.Value.status == CharacterInfo.PoliticStatus.Alive && ch.Key != gameState.politicPositions[PoliticPosition.President].Value && PoliticUtils.IsInFactionRange(ch.Value, Factions.SocialPatriot, Factions.Conservative, true))))
              --keyValuePair.Value.Power;
            ++gameState.FreedomLevel;
            ++gameState.IntelligentsiaLoyalty;
            ++gameState.RadicalsPower;
            ++gameState.LiberalizationLevel;
            gameState.PoliticalPower -= 8f;
            --gameState.ForgeryLevel;
            return;
          case 1:
            foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch =>
            {
              if (ch.Value.status != CharacterInfo.PoliticStatus.Alive || ch.Key == gameState.politicPositions[PoliticPosition.President].Value)
                return false;
              return PoliticUtils.GetFactionFromPolitician(gameState, ch.Key) == Factions.SocialPatriot || PoliticUtils.GetFactionFromPolitician(gameState, ch.Key) == Factions.NationalLiberal || PoliticUtils.GetFactionFromPolitician(gameState, ch.Key) == Factions.Conservative;
            })))
              --keyValuePair.Value.Power;
            gameState.FreedomLevel += 5f;
            gameState.PoliticalPower -= 8f;
            ++gameState.IntelligentsiaLoyalty;
            --gameState.RadicalsPower;
            --gameState.CorruptionLevel;
            --gameState.SpecialServices;
            ++gameState.LiberalizationLevel;
            --gameState.ForgeryLevel;
            --gameState.MilitaryStaffLoyalty;
            --gameState.ArmyLoyalty;
            --gameState.SpecialServices;
            using (IEnumerator<KeyValuePair<Factions, FactionState>> enumerator = gameState.factionsStates.Where<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (f => f.Value.factionBanState == FactionState.FactionBanState.Banned)).GetEnumerator())
            {
              while (enumerator.MoveNext())
              {
                KeyValuePair<Factions, FactionState> current = enumerator.Current;
                HighCouncilUtils.ChangeFactionBanState(gameState, current.Key, FactionState.FactionBanState.Legal);
              }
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
    DoctrineState doctrine = gameState.doctrines[this.DoctrineNumber];
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && newVariant.number == 1)
      conditions.Add((!gameState.activeModificators.ContainsKey(69), string.Format(LanguageManager.inst[nameof (conditions), "ActiveDisabled"], (object) LanguageManager.inst["modif_names", $"modif{69}"])));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.TopRight && newVariant.number == 0)
    {
      conditions.Add((PoliticUtils.GetNomenclaturaPrivilegesLevel(gameState) < 4, LanguageManager.inst["modif_desc", "modif86less"] + " 4"));
      conditions.Add((!gameState.acceptedDecisions.Contains(112 /*0x70*/), string.Format(LanguageManager.inst[nameof (conditions), "DecisionDisabled"], (object) LanguageManager.inst["decision_names", $"decision{112 /*0x70*/}"])));
    }
    if (DoctrineUtils.IsThisDoctrineOneParty(newVariant))
    {
      ModificatorState modificatorState;
      conditions.Add((!gameState.activeModificators.TryGetValue(53, out modificatorState) || modificatorState.level != 2, $"{LanguageManager.inst["notifications_names", "notification27"]}: {LanguageManager.inst["modif_desc", "modif53var2"]}"));
      conditions.Add((!gameState.activeModificators.TryGetValue(53, out ModificatorState _) || modificatorState.level != 7, $"{LanguageManager.inst["notifications_names", "notification27"]}: {LanguageManager.inst["modif_desc", "modif53var7"]}"));
    }
    if (gameState.activeModificators.ContainsKey(96 /*0x60*/) && newVariant.branch != AbstractDoctrine.DoctrineBranchType.TopRight)
    {
      string str = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND).AddModifiesActiveCondition(gameState, 96 /*0x60*/, false).Finalize().Item2;
      conditions.Add((!gameState.acceptedDecisions.Contains(96 /*0x60*/), str));
    }
    EventCompletionState eventCompletionState;
    if (!DoctrineUtils.IsThisDoctrineOneParty(newVariant) || gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.EU || gameState.eventsDone.TryGetValue(316, out eventCompletionState) && eventCompletionState.choice == 0)
      return;
    conditions.Add((gameState.countries[gameState.playerCountry].economyAlliance != 0, string.Format(LanguageManager.inst[nameof (conditions), "StateIsNoMilitaryAlliance"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.EU)) ?? ""));
  }
}
