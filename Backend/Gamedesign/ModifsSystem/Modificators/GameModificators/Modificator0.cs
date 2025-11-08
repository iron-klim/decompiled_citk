using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.ModifsSystem.Modificators.GameModificators;

[Modificator(0)]
[ModificatorType(ModificatorStateType.LeveledPlusProgress)]
public class Modificator0 : AbstractModificator
{
  private const float LUXURY_THRESHOLD = 60f;
  private const float LUXURY_FACTOR = 0.05f;
  private const float GOODS_THRESHOLD = 60f;
  private const float GOODS_FACTOR = -0.033333335f;
  private const float FULFILLMENT_THRESHOLD = 80f;
  private const float FULFILLMENT_FACTOR = 0.0f;
  private const float SPIRIT_THRESHOLD = 80f;
  private const float SPIRIT_FACTOR = 0.1f;
  private const float PROPAGANDA_LIMIT = -3f;
  private const float PROPAGANDA_EFFECT = -1f;
  private const int PROPAGANDA_COST = 120;
  private const int PROPAGANDA_PAR_LEVEL = 10;
  private List<AbstractModificator.ModifLevelInfluence> modifLevelInfluences = new List<AbstractModificator.ModifLevelInfluence>();

  private float GetVariableInfluation(float v, float th, float factor) => (th - v) * factor;

  public Modificator0()
  {
    ModificatorState modificatorState;
    DecisionState decisionState;
    this.modifLevelInfluences = new List<AbstractModificator.ModifLevelInfluence>()
    {
      new AbstractModificator.ModifLevelInfluence((AbstractModificator.ModifLevelInfluence.DelegateIsActive) (gs => true), (AbstractModificator.ModifLevelInfluence.DelegateGetInfluence) (gs => this.GetVariableInfluation(gs.LuxuryGoodsLevel, 60f, 0.05f)), (AbstractModificator.ModifLevelInfluence.DelegateAddDescription) ((gs, b, num) => this.BuilderAddDescriptionColor(b, this.GetStringStatisticName(gs, 1, num), num))),
      new AbstractModificator.ModifLevelInfluence((AbstractModificator.ModifLevelInfluence.DelegateIsActive) (gs => true), (AbstractModificator.ModifLevelInfluence.DelegateGetInfluence) (gs => this.GetVariableInfluation(gs.FirstNeedsGoods, 60f, -0.033333335f)), (AbstractModificator.ModifLevelInfluence.DelegateAddDescription) ((gs, b, num) => this.BuilderAddDescriptionColor(b, this.GetStringStatisticName(gs, 2, num), num))),
      new AbstractModificator.ModifLevelInfluence((AbstractModificator.ModifLevelInfluence.DelegateIsActive) (gs => true), (AbstractModificator.ModifLevelInfluence.DelegateGetInfluence) (gs => this.GetVariableInfluation(gs.SelfFulfillment, 80f, 0.0f)), (AbstractModificator.ModifLevelInfluence.DelegateAddDescription) ((gs, b, num) => this.BuilderAddDescriptionColor(b, this.GetStringStatisticName(gs, 3, num), num))),
      new AbstractModificator.ModifLevelInfluence((AbstractModificator.ModifLevelInfluence.DelegateIsActive) (gs => true), (AbstractModificator.ModifLevelInfluence.DelegateGetInfluence) (gs => this.GetVariableInfluation(gs.SpiritualContentment, 80f, 0.1f)), (AbstractModificator.ModifLevelInfluence.DelegateAddDescription) ((gs, b, num) => this.BuilderAddDescriptionColor(b, this.GetStringStatisticName(gs, 4, num), num))),
      new AbstractModificator.ModifLevelInfluence((AbstractModificator.ModifLevelInfluence.DelegateIsActive) (gs => gs.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 2), (AbstractModificator.ModifLevelInfluence.DelegateGetInfluence) (gs => -5f), (AbstractModificator.ModifLevelInfluence.DelegateAddDescription) ((gs, b, num) => this.BuilderAddDescriptionColor(b, this.GetStringStatisticName(gs, 5, num), num))),
      new AbstractModificator.ModifLevelInfluence((AbstractModificator.ModifLevelInfluence.DelegateIsActive) (gs => gs.activeDecisions.TryGetValue(124, out decisionState) && decisionState.level > 0), (AbstractModificator.ModifLevelInfluence.DelegateGetInfluence) (gs => (float) this.Get124DecisionToModifiesEffects(gs)), (AbstractModificator.ModifLevelInfluence.DelegateAddDescription) ((gs, b, num) => this.BuilderAddDescriptionColor(b, $"{string.Format(LanguageManager.inst["modif_desc", "decisionModifEffects"], (object) LanguageManager.inst["decision_names", "decision124"])}: {num:+0.##;-0.##}", num))),
      new AbstractModificator.ModifLevelInfluence((AbstractModificator.ModifLevelInfluence.DelegateIsActive) (gs => gs.politicPositions[PoliticPosition.President].HasValue && gs.characters[gs.politicPositions[PoliticPosition.President].Value].traits.Contains(Traits.Ascetic)), (AbstractModificator.ModifLevelInfluence.DelegateGetInfluence) (gs => -3f * MinisterUtils.GetMultiplierCharacteristics(gs, gs.characters[gs.politicPositions[PoliticPosition.President].Value].charLevel[CharacterInfo.PoliticCharacteristic.Thrift], gs.characters[gs.politicPositions[PoliticPosition.President].Value].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue], gs.characters[gs.politicPositions[PoliticPosition.President].Value].charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy], PoliticPosition.President)), (AbstractModificator.ModifLevelInfluence.DelegateAddDescription) ((gs, b, num) => this.BuilderAddDescriptionColor(b, $"{PoliticUtils.GetPositionStringName(gs, PoliticPosition.President, true)} {PoliticUtils.GetPoliticFullName(gs, gs.gameCharacter)}: {num:+0.##;-0.##}", num))),
      new AbstractModificator.ModifLevelInfluence((AbstractModificator.ModifLevelInfluence.DelegateIsActive) (gs => gs.politicPositions[PoliticPosition.MinisterOfEducation].HasValue && gs.characters[gs.politicPositions[PoliticPosition.MinisterOfEducation].Value].traits.Contains(Traits.Ascetic)), (AbstractModificator.ModifLevelInfluence.DelegateGetInfluence) (gs => -2f * MinisterUtils.GetMultiplierCharacteristics(gs, gs.characters[gs.politicPositions[PoliticPosition.MinisterOfEducation].Value].charLevel[CharacterInfo.PoliticCharacteristic.Thrift], gs.characters[gs.politicPositions[PoliticPosition.MinisterOfEducation].Value].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue], gs.characters[gs.politicPositions[PoliticPosition.MinisterOfEducation].Value].charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy], PoliticPosition.MinisterOfEducation)), (AbstractModificator.ModifLevelInfluence.DelegateAddDescription) ((gs, b, num) => this.BuilderAddDescriptionColor(b, $"{PoliticUtils.GetPositionStringName(gs, PoliticPosition.MinisterOfEducation, true)} {PoliticUtils.GetPoliticFullName(gs, gs.politicPositions[PoliticPosition.MinisterOfEducation].Value)}: {num:+0.##;-0.##}", num))),
      new AbstractModificator.ModifLevelInfluence((AbstractModificator.ModifLevelInfluence.DelegateIsActive) (gs => gs.politicPositions[PoliticPosition.MinisterForYouthAffairs].HasValue && gs.characters[gs.politicPositions[PoliticPosition.MinisterForYouthAffairs].Value].traits.Contains(Traits.Ascetic)), (AbstractModificator.ModifLevelInfluence.DelegateGetInfluence) (gs => -2f * MinisterUtils.GetMultiplierCharacteristics(gs, gs.characters[gs.politicPositions[PoliticPosition.MinisterForYouthAffairs].Value].charLevel[CharacterInfo.PoliticCharacteristic.Thrift], gs.characters[gs.politicPositions[PoliticPosition.MinisterForYouthAffairs].Value].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue], gs.characters[gs.politicPositions[PoliticPosition.MinisterForYouthAffairs].Value].charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy], PoliticPosition.MinisterForYouthAffairs)), (AbstractModificator.ModifLevelInfluence.DelegateAddDescription) ((gs, b, num) => this.BuilderAddDescriptionColor(b, $"{PoliticUtils.GetPositionStringName(gs, PoliticPosition.MinisterForYouthAffairs, true)} {PoliticUtils.GetPoliticFullName(gs, gs.politicPositions[PoliticPosition.MinisterForYouthAffairs].Value)}: {num:+0.##;-0.##}", num))),
      new AbstractModificator.ModifLevelInfluence((AbstractModificator.ModifLevelInfluence.DelegateIsActive) (gs => gs.politicPositions[PoliticPosition.President].HasValue && gs.characters[gs.politicPositions[PoliticPosition.President].Value].traits.Contains(Traits.Hedonist)), (AbstractModificator.ModifLevelInfluence.DelegateGetInfluence) (gs => 5f * MinisterUtils.GetMultiplyOfNegativeTraitEffetcs()), (AbstractModificator.ModifLevelInfluence.DelegateAddDescription) ((gs, b, num) => this.BuilderAddDescriptionColor(b, $"{PoliticUtils.GetPositionStringName(gs, PoliticPosition.President, true)} {PoliticUtils.GetPoliticFullName(gs, gs.gameCharacter)}: {num:+0.##;-0.##}", num))),
      new AbstractModificator.ModifLevelInfluence((AbstractModificator.ModifLevelInfluence.DelegateIsActive) (gs => gs.politicPositions[PoliticPosition.MinisterOfEducation].HasValue && gs.characters[gs.politicPositions[PoliticPosition.MinisterOfEducation].Value].traits.Contains(Traits.Hedonist)), (AbstractModificator.ModifLevelInfluence.DelegateGetInfluence) (gs => 3f * MinisterUtils.GetMultiplyOfNegativeTraitEffetcs()), (AbstractModificator.ModifLevelInfluence.DelegateAddDescription) ((gs, b, num) => this.BuilderAddDescriptionColor(b, $"{PoliticUtils.GetPositionStringName(gs, PoliticPosition.MinisterOfEducation, true)} {PoliticUtils.GetPoliticFullName(gs, gs.politicPositions[PoliticPosition.MinisterOfEducation].Value)}: {num:+0.##;-0.##}", num))),
      new AbstractModificator.ModifLevelInfluence((AbstractModificator.ModifLevelInfluence.DelegateIsActive) (gs => gs.politicPositions[PoliticPosition.MinisterForYouthAffairs].HasValue && gs.characters[gs.politicPositions[PoliticPosition.MinisterForYouthAffairs].Value].traits.Contains(Traits.Hedonist)), (AbstractModificator.ModifLevelInfluence.DelegateGetInfluence) (gs => 3f * MinisterUtils.GetMultiplyOfNegativeTraitEffetcs()), (AbstractModificator.ModifLevelInfluence.DelegateAddDescription) ((gs, b, num) => this.BuilderAddDescriptionColor(b, $"{PoliticUtils.GetPositionStringName(gs, PoliticPosition.MinisterForYouthAffairs, true)} {PoliticUtils.GetPoliticFullName(gs, gs.politicPositions[PoliticPosition.MinisterForYouthAffairs].Value)}: {num:+0.##;-0.##}", num))),
      new AbstractModificator.ModifLevelInfluence((AbstractModificator.ModifLevelInfluence.DelegateIsActive) (gs => true), (AbstractModificator.ModifLevelInfluence.DelegateGetInfluence) (gs =>
      {
        float expense = (float) gs.expenses[ExpenseType.Propaganda];
        return (double) expense <= 120.0 ? 0.0f : Mathf.Max(-6f, -1f * Mathf.Floor((float) (((double) expense - 120.0) / 10.0)));
      }), (AbstractModificator.ModifLevelInfluence.DelegateAddDescription) ((gs, b, num) => this.BuilderAddDescriptionColor(b, string.Format(LanguageManager.inst["modif_desc", $"modif{this.Id}var6"], (object) $"{num:+0.##;-0.##}", (object) -1f, (object) 10, (object) 120, (object) -3f), num)))
    };
    this.baseEffect = new AbstractModificator.ModifEffect((AbstractModificator.ModifEffect.DelegateIsActive) (gs => true), (AbstractModificator.ModifEffect.DelegateGetEffects) (gs => gs.activeModificators[this.Id].level != 0 ? this.ApplyLevelDependentEffects(gs, gs.activeModificators[this.Id].level) : UnitOfWork.StartCreation().AddAmericanPopularHappiness(gs, -1f)));
    this.modifEffects = new List<AbstractModificator.ModifEffect>()
    {
      new AbstractModificator.ModifEffect((AbstractModificator.ModifEffect.DelegateIsActive) (gs => true), (AbstractModificator.ModifEffect.DelegateGetEffects) (gs => this.ApplyModifiesDependentEffects(gs, gs.activeModificators[0].level)))
    };
  }

  private int Get124DecisionToModifiesEffects(GameState gameState)
  {
    if (!gameState.activeDecisions.ContainsKey(124))
      return 0;
    int modifiesEffects;
    switch (gameState.activeDecisions[124].level)
    {
      case 2:
        modifiesEffects = -5;
        break;
      case 3:
        modifiesEffects = -10;
        break;
      case 4:
        modifiesEffects = 5;
        break;
      default:
        modifiesEffects = 0;
        break;
    }
    return modifiesEffects;
  }

  private string GetDecisionNameEffects(GameState gameState, int decision)
  {
    return $"<color=blue>{string.Format(LanguageManager.inst["modif_desc", "decisionModifEffects"], (object) LanguageManager.inst["decision_names", $"decision{decision}"])} ({LanguageManager.inst["modif_desc", $"modif{this.Id}var{8 + gameState.activeDecisions[124].level}"]}):</color>\n";
  }

  private UnitOfWork ApplyModifiesDependentEffects(GameState gameState, int level)
  {
    if (!gameState.activeDecisions.ContainsKey(124))
      return UnitOfWork.StartCreation().AddText(this.GetDecisionNameEffects(gameState, 124)).AddText(LanguageManager.inst["conditions", "NoEffects"], "#FF0000");
    UnitOfWork unitOfWork;
    switch (gameState.activeDecisions[124].level)
    {
      case 1:
        unitOfWork = UnitOfWork.StartCreation().AddText(this.GetDecisionNameEffects(gameState, 124)).AddIncomeSource(gameState, (float) (5 * level), true, IncomeSource.Agriculture).AddUnityLevel(-0.5f * (float) level).AddLiberalizationLevel(0.5f * (float) level);
        break;
      case 2:
        unitOfWork = UnitOfWork.StartCreation().AddText(this.GetDecisionNameEffects(gameState, 124)).AddIncomeSource(gameState, (float) (-5 * level), true, IncomeSource.Agriculture).AddUnityLevel(-0.4f * (float) (level + 1)).AddSubjectRels(gameState, Countries.USSR, -0.25f * (float) (level + 1)).AddLiberalizationLevel(0.4f * (float) (level + 1));
        break;
      case 3:
        unitOfWork = UnitOfWork.StartCreation().AddText(this.GetDecisionNameEffects(gameState, 124)).AddIncomeSource(gameState, (float) (-10 * level), true, IncomeSource.Agriculture).AddUnityLevel(-0.8f * (float) (level + 1)).AddSubjectRels(gameState, Countries.USSR, -0.5f * (float) (level + 1)).AddLiberalizationLevel(0.8f * (float) (level + 1));
        break;
      case 4:
        unitOfWork = UnitOfWork.StartCreation().AddText(this.GetDecisionNameEffects(gameState, 124)).AddUnityLevel(0.4f * (float) level).AddSubjectRels(gameState, Countries.USSR, 0.25f).AddLiberalizationLevel(-0.4f * (float) level).AddRadicalsPower(-0.4f * (float) level);
        break;
      default:
        unitOfWork = UnitOfWork.StartCreation().AddText(this.GetDecisionNameEffects(gameState, 124)).AddText(LanguageManager.inst["conditions", "NoEffects"], "#FF0000");
        break;
    }
    return unitOfWork;
  }

  private UnitOfWork ApplyLevelDependentEffects(GameState gameState, int level)
  {
    UnitOfWork unitOfWork = UnitOfWork.StartCreation();
    if (level >= 1)
      unitOfWork.AddOrderLevel(-0.3f * (float) level).AddHealthCareAccess(-0.25f * (float) level);
    if (level >= 2)
      unitOfWork.AddHeavyIndustryEffectiveness(-0.3f * (float) (level - 1)).AddAgroEffectiveness(-0.25f * (float) (level - 1)).AddText(LanguageManager.inst["modif_desc", "modif65var7"], "#FF0000");
    if (level >= 3)
      unitOfWork.AddLightIndustryEffectiveness(-0.3f * (float) (level - 2));
    if (level >= 4)
      unitOfWork.AddArmyIndustryEffectiveness(-0.3f * (float) (level - 3)).AddCompetitivenessLevel(-0.5f * (float) (level - 3));
    if (level >= 5)
      unitOfWork.AddEducation(-0.5f * (float) (level - 4));
    if (level >= 6)
      unitOfWork.AddCombatability(-0.2f * (float) (level - 5)).AddAllSciencePointsPerCent((float) (-3 * (level - 5)));
    unitOfWork.AddText(LanguageManager.inst["modif_desc", "modif0var8"] ?? "", "#FF0000");
    return unitOfWork;
  }

  private void BuilderAddDescriptionColor(Backend.Gamedesign.Utils.TextFormatter.TextFormatter builder, string text, float num)
  {
    builder.AddText(text, (double) num < 0.0 ? "#006400" : "#FF0000");
  }

  private string GetStringStatisticName(GameState gameState, int number, float effect)
  {
    return $"{LanguageManager.inst["modif_desc", $"modif{this.Id}var{number}"]}: {effect:+0.##;-0.##}";
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources,
    int level,
    float progressToNextLevel)
  {
    if (!gameState.activeDecisions.ContainsKey(124) || level == 0)
      return;
    switch (gameState.activeDecisions[124].level)
    {
      case 1:
        incomeByIncomeSources[IncomeSource.Agriculture] *= (float) (1.0 + 0.05000000074505806 * (double) level);
        break;
      case 2:
        incomeByIncomeSources[IncomeSource.Agriculture] *= (float) (1.0 - 0.05000000074505806 * (double) level);
        break;
      case 3:
        incomeByIncomeSources[IncomeSource.Agriculture] *= (float) (1.0 - 0.10000000149011612 * (double) level);
        break;
    }
  }

  public override void DoInfluence(
    GameState gameState,
    ref int level,
    ref float progressToNextLevel)
  {
    gameState.activeModificators[this.Id].lastProgressToNextLevel = gameState.activeModificators[this.Id].progressToNextLevel;
    gameState.activeModificators[this.Id].progressToNextLevel += this.CalculateTotalChange(gameState);
    gameState.OrderLevel += 0.4f;
    gameState.HealthCare += 0.45f;
    gameState.HealthCareAccess -= 0.3f;
    gameState.HeavyIndustryEffectiveness += 0.6f;
    gameState.AgroEffectiveness += 0.5f;
    gameState.LightIndustryEffectiveness += 0.3f;
    gameState.CompetitivenessLevel -= 0.4f;
    gameState.SelfFulfillment -= 0.4f;
    AbstractModificator.ModifEffect baseEffect = this.baseEffect;
    if ((baseEffect != null ? (baseEffect.IsActive(gameState) ? 1 : 0) : 0) != 0)
      this.baseEffect.GetEffects(gameState).Execute(gameState);
    foreach (AbstractModificator.ModifEffect modifEffect in this.modifEffects)
    {
      if (modifEffect.IsActive(gameState))
        modifEffect.GetEffects(gameState).Execute(gameState);
    }
  }

  private float GetMutualInfluence(
    GameState gameState,
    float progressToNextLevel,
    float lastProgressToNextLevel)
  {
    if ((double) lastProgressToNextLevel == 0.0)
      return 0.0f;
    float totalChange = this.CalculateTotalChange(gameState);
    return progressToNextLevel - lastProgressToNextLevel - totalChange;
  }

  public override string GetCurrentName(GameState gameState)
  {
    int level = gameState.activeModificators[this.Id].level;
    int num = level > 1000 ? 10 : level / 100;
    return string.Format(LanguageManager.inst["modif_names", $"modif{this.Id}"], (object) num);
  }

  public override ModifDrawInfo GetModifDrawInfo(
    GameState gameState,
    int level,
    float progressToNextLevel)
  {
    ModifDrawInfo modifDrawInfo = new ModifDrawInfo();
    modifDrawInfo.modificatorType = ModificatorType.OtherMofifs;
    modifDrawInfo.Id = this.Id;
    modifDrawInfo.type = this.Type;
    modifDrawInfo.level = gameState.activeModificators[this.Id].level;
    modifDrawInfo.progressToNextLevel = gameState.activeModificators[this.Id].progressToNextLevel;
    modifDrawInfo.isActive = this.IsActive(gameState);
    modifDrawInfo.title = this.GetCurrentName(gameState);
    float mutualInfluence = this.GetMutualInfluence(gameState, progressToNextLevel, gameState.activeModificators[this.Id].lastProgressToNextLevel);
    float num = this.CalculateTotalChange(gameState) + mutualInfluence;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter builder1 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter builder2 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    this.BuildInfluencesDescription(gameState, builder1);
    this.BuildBaseEffectDescription(gameState, builder2);
    this.BuildEffectsDescription(gameState, builder2);
    if (Math.Round((double) mutualInfluence, 2) != 0.0)
      this.BuilderAddDescriptionColor(builder1, $"{LanguageManager.inst["conditions", "lasProgressToNextLevel"]}: {mutualInfluence:+0.##;-0.##}", mutualInfluence);
    modifDrawInfo.descriptionOfEffectsFromModif = builder2.NewFinalizeInColor().TrimEnd();
    modifDrawInfo.descriptionOfEffectsOnModif = $"{string.Format(LanguageManager.inst["modif_desc", $"modif{this.Id}"], (object) level, (object) $"{progressToNextLevel:0.##;0.##}")}{$"\n<color=blue>{LanguageManager.inst["modif_desc", "modifEveryHalfMonth"]}:</color> <color={((double) num > 0.0 ? (object) "#FF0000" : (object) "#006400")}>{num:+0.##;-0.##}</color>"}\n{builder1.NewFinalizeInColor()}";
    return modifDrawInfo;
  }

  private void BuildInfluencesDescription(GameState gameState, Backend.Gamedesign.Utils.TextFormatter.TextFormatter builder)
  {
    foreach (AbstractModificator.ModifLevelInfluence modifLevelInfluence in this.modifLevelInfluences)
    {
      if (modifLevelInfluence.IsActive(gameState) && (double) modifLevelInfluence.GetInfluence(gameState) != 0.0)
        modifLevelInfluence.AddDescription(gameState, builder, modifLevelInfluence.GetInfluence(gameState));
    }
  }

  private void BuildEffectsDescription(GameState gameState, Backend.Gamedesign.Utils.TextFormatter.TextFormatter builder)
  {
    foreach (AbstractModificator.ModifEffect modifEffect in this.modifEffects)
    {
      if (modifEffect.IsActive(gameState))
        builder.AddText(modifEffect.GetEffects(gameState).Finalize());
    }
  }

  private void BuildBaseEffectDescription(GameState gameState, Backend.Gamedesign.Utils.TextFormatter.TextFormatter builder)
  {
    builder.AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "blue");
    AbstractModificator.ModifEffect baseEffect = this.baseEffect;
    if ((baseEffect != null ? (baseEffect.IsActive(gameState) ? 1 : 0) : 0) != 0)
      builder.AddText(this.baseEffect.GetEffects(gameState).Finalize());
    else
      builder.AddText(LanguageManager.inst["conditions", "NoEffects"], "#006400");
  }

  private float CalculateTotalChange(GameState gameState)
  {
    float totalChange = 0.0f;
    foreach (AbstractModificator.ModifLevelInfluence modifLevelInfluence in this.modifLevelInfluences)
    {
      if (modifLevelInfluence.IsActive(gameState))
        totalChange += modifLevelInfluence.GetInfluence(gameState);
    }
    return totalChange;
  }
}
