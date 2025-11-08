using System;
using System.Collections.Generic;
using System.Reflection;

#nullable disable
namespace Backend.Gamedesign.TraitsSystem.Traits;

public abstract class AbstractTrait
{
  public Backend.Gamedesign.Traits Trait
  {
    get
    {
      return ((TraitAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (TraitAttribute))).trait;
    }
  }

  public abstract string GetDescription(
    GameState gameState,
    int thift,
    int intrigue,
    int diplomacy,
    PoliticPosition? position,
    Countries homeland,
    Factions factionTrait = Factions.Conservative);

  public abstract void DoInfluence(GameState gameState, Characters character);

  public abstract void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources,
    Characters character);

  public abstract bool CanParticipateInConspiracy(ConspiracyType conspiracyType);
}
