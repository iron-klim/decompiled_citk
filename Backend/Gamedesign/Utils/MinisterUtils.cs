using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.TraitsSystem.Utils;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Utils;

public static class MinisterUtils
{
  public static void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
    foreach (PoliticPosition position in (PoliticPosition[]) Enum.GetValues(typeof (PoliticPosition)))
    {
      Characters? politicPosition = gameState.politicPositions[position];
      if (politicPosition.HasValue)
      {
        foreach (Traits trait in gameState.characters[politicPosition.Value].traits)
          TraitsManager.inst.GetTrait(trait).DoIncomeInfluence(gameState, incomeByIncomeSources, politicPosition.Value);
      }
    }
  }

  public static float GetMultiplyOfNegativeTraitEffetcs() => 0.25f;

  public static float GetMultiplierCharacteristics(
    GameState gameState,
    int thift,
    int intrigue,
    int diplomacy,
    PoliticPosition position)
  {
    float num1 = 0.0f;
    bool flag1 = gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Top;
    bool flag2 = gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Top;
    switch (position)
    {
      case PoliticPosition.SecondSecretary:
        float num2 = ((IEnumerable<float>) new float[2]
        {
          (float) thift,
          (float) intrigue
        }).Average();
        num1 = (double) num2 == 0.0 ? 0.0f : (float) (1.0 + ((double) num2 - 1.0) / 2.0);
        break;
      case PoliticPosition.ChairmanOfTheCouncilOfMinisters:
        float num3 = ((IEnumerable<float>) new float[2]
        {
          (float) thift,
          (float) intrigue
        }).Average();
        num1 = (double) num3 == 0.0 ? 0.0f : (float) ((1.0 + ((double) num3 - 1.0) / 2.0) * (flag2 ? 0.33000001311302185 : 1.0));
        break;
      case PoliticPosition.ForeignSecretary:
      case PoliticPosition.ChairmanOfTheKGB:
      case PoliticPosition.GRU:
        float num4 = ((IEnumerable<float>) new float[2]
        {
          (float) diplomacy,
          (float) intrigue
        }).Average();
        num1 = (double) num4 == 0.0 ? 0.0f : (float) (1.0 + ((double) num4 - 1.0) / 2.0);
        break;
      case PoliticPosition.MinisterOfFinance:
        float num5 = (float) thift;
        num1 = (double) num5 == 0.0 ? 0.0f : (float) ((1.0 + ((double) num5 - 1.0) / 2.0) * 1.5);
        break;
      case PoliticPosition.ChairmanOfTheSupremeCouncil:
        float num6 = ((IEnumerable<float>) new float[2]
        {
          (float) diplomacy,
          (float) intrigue
        }).Average();
        num1 = (double) num6 == 0.0 ? 0.0f : (float) ((1.0 + ((double) num6 - 1.0) / 2.0) * (flag1 ? 0.5 : 1.0));
        break;
      case PoliticPosition.MinisterOfAgriculture:
      case PoliticPosition.MinisterOfIndustry:
      case PoliticPosition.MinisterOfEducation:
        float num7 = (float) thift;
        num1 = (double) num7 == 0.0 ? 0.0f : (float) (1.0 + ((double) num7 - 1.0) / 2.0);
        break;
      case PoliticPosition.MinisterForYouthAffairs:
      case PoliticPosition.MinisterOfInternalAffairs:
      case PoliticPosition.MinisterOfDefense:
        float num8 = ((IEnumerable<float>) new float[2]
        {
          (float) thift,
          (float) intrigue
        }).Average();
        num1 = (double) num8 == 0.0 ? 0.0f : (float) (1.0 + ((double) num8 - 1.0) / 2.0);
        break;
      case PoliticPosition.President:
        float num9 = ((IEnumerable<float>) new float[3]
        {
          (float) thift,
          (float) diplomacy,
          (float) intrigue
        }).Average();
        num1 = (float) (((double) num9 == 0.0 ? 0.0 : 1.0 + ((double) num9 - 1.0) / 2.0) * (!gameState.IfPositionPossible(PoliticPosition.SecondSecretary) ? 1.3300000429153442 : 1.0) * (!gameState.IfPositionPossible(PoliticPosition.ChairmanOfTheSupremeCouncil) ? 1.3300000429153442 : 1.0));
        break;
    }
    return num1 / 10f;
  }

  public static string GetLeaderCallName(GameState gameState, bool caps = false)
  {
    Country.GovernmentType? governmentType1 = gameState.countries[gameState.playerCountry].governmentType;
    Country.GovernmentType governmentType2 = Country.GovernmentType.SocialDemocracy;
    if (governmentType1.GetValueOrDefault() < governmentType2 & governmentType1.HasValue)
    {
      Country.GovernmentType? governmentType3 = gameState.countries[gameState.playerCountry].governmentType;
      Country.GovernmentType governmentType4 = Country.GovernmentType.LeftNationalism;
      if (!(governmentType3.GetValueOrDefault() == governmentType4 & governmentType3.HasValue))
        goto label_3;
    }
    if (gameState.countries[gameState.playerCountry].rulingPartyName != Country.PartyName.CommunistParty || gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.Central)
      return gameState.characters[gameState.gameCharacter].isWoman ? $"{LanguageManager.inst["politics_window", "anticomrade_fem" + (!caps ? "L" : (string) null)]} {PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President)}" : $"{LanguageManager.inst["politics_window", "anticomrade" + (!caps ? "L" : (string) null)]} {PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President)}";
label_3:
    return $"{LanguageManager.inst["politics_window", "comrade" + (!caps ? "L" : (string) null)]} {PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President)}";
  }

  public static void TickMinisters(GameState gameState)
  {
    foreach (PoliticPosition position in (PoliticPosition[]) Enum.GetValues(typeof (PoliticPosition)))
    {
      Characters? politicPosition = gameState.politicPositions[position];
      if (politicPosition.HasValue)
      {
        foreach (Traits trait in gameState.characters[politicPosition.Value].traits)
          TraitsManager.inst.GetTrait(trait).DoInfluence(gameState, politicPosition.Value);
      }
    }
  }
}
