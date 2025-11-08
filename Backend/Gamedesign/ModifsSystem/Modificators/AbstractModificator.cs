using Backend.Gamedesign.Utils.UnitsOfWork;
using System;
using System.Collections.Generic;
using System.Reflection;

#nullable disable
namespace Backend.Gamedesign.ModifsSystem.Modificators;

public abstract class AbstractModificator
{
  public List<AbstractModificator.ModifEffect> modifEffects = new List<AbstractModificator.ModifEffect>();
  public AbstractModificator.ModifEffect baseEffect;

  public int Id
  {
    get
    {
      return ((ModificatorAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (ModificatorAttribute))).Id;
    }
  }

  public ModificatorStateType Type
  {
    get
    {
      return ((ModificatorTypeAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (ModificatorTypeAttribute))).type;
    }
  }

  public bool IsActive(GameState gameState) => gameState.activeModificators.ContainsKey(this.Id);

  public virtual void HandleModifAutomaticActivation(GameState gameState)
  {
  }

  public virtual void HandleModifAutomaticDeActivation(GameState gameState)
  {
  }

  public abstract string GetCurrentName(GameState gameState);

  public abstract ModifDrawInfo GetModifDrawInfo(
    GameState gameState,
    int level,
    float progressToNextLevel);

  public abstract void DoInfluence(
    GameState gameState,
    ref int level,
    ref float progressToNextLevel);

  public abstract void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources,
    int level,
    float progressToNextLevel);

  public class ModifLevelInfluence
  {
    public AbstractModificator.ModifLevelInfluence.DelegateIsActive IsActive;
    public AbstractModificator.ModifLevelInfluence.DelegateGetInfluence GetInfluence;
    public AbstractModificator.ModifLevelInfluence.DelegateAddDescription AddDescription;

    public ModifLevelInfluence(
      AbstractModificator.ModifLevelInfluence.DelegateIsActive isActive,
      AbstractModificator.ModifLevelInfluence.DelegateGetInfluence getInfluence,
      AbstractModificator.ModifLevelInfluence.DelegateAddDescription addDescription)
    {
      this.IsActive = isActive;
      this.GetInfluence = getInfluence;
      this.AddDescription = addDescription;
    }

    public delegate bool DelegateIsActive(GameState gameState);

    public delegate float DelegateGetInfluence(GameState gameState);

    public delegate void DelegateAddDescription(
      GameState gameState,
      Backend.Gamedesign.Utils.TextFormatter.TextFormatter builder,
      float influence);
  }

  public class ModifEffect
  {
    public AbstractModificator.ModifEffect.DelegateIsActive IsActive;
    public AbstractModificator.ModifEffect.DelegateGetEffects GetEffects;

    public ModifEffect(
      AbstractModificator.ModifEffect.DelegateIsActive isActive,
      AbstractModificator.ModifEffect.DelegateGetEffects getEffects)
    {
      this.IsActive = isActive;
      this.GetEffects = getEffects;
    }

    public delegate bool DelegateIsActive(GameState gameState);

    public delegate void DelegateApplyEffect(GameState gameState);

    public delegate void DelegateAddDescription(GameState gameState, Backend.Gamedesign.Utils.TextFormatter.TextFormatter builder);

    public delegate UnitOfWork DelegateGetEffects(GameState gameState);
  }
}
