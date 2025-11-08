using Backend.Gamedesign.ConspiracySystem.Conspiracies;
using Backend.Interfaces;
using Backend.OtherUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.ConspiracySystem.Utils;

public class ConspiraciesManager : MonoBehaviour, IInitializable
{
  public static ConspiraciesManager inst;
  [SerializeField]
  private Dictionary<ConspiracyType, AbstractConspiracy> conspiracies = new Dictionary<ConspiracyType, AbstractConspiracy>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    ConspiraciesManager conspiraciesManager = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    ConspiraciesManager.inst = conspiraciesManager;
    conspiraciesManager.OrganizeConspiracies();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void OrganizeConspiracies()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (ConspiracyAttribute)))
    {
      AbstractConspiracy instance = Activator.CreateInstance(typesByAttribute) as AbstractConspiracy;
      this.conspiracies.Add(instance.Type, instance);
    }
  }

  public IEnumerable<ConspiracyType> GetConspiracyTypesAvalibleForPlayer(
    GameState gameState,
    Characters target)
  {
    return this.conspiracies.Where<KeyValuePair<ConspiracyType, AbstractConspiracy>>((Func<KeyValuePair<ConspiracyType, AbstractConspiracy>, bool>) (conspiracy =>
    {
      if (!conspiracy.Value.AvalibleForPlayer)
        return false;
      if (!conspiracy.Value.AvalibleWhenSpecialReqs)
        return true;
      return conspiracy.Value.AvalibleWhenSpecialReqs && conspiracy.Value.GetConditionsToShow(gameState, target);
    })).Select<KeyValuePair<ConspiracyType, AbstractConspiracy>, ConspiracyType>((Func<KeyValuePair<ConspiracyType, AbstractConspiracy>, ConspiracyType>) (pair => pair.Key));
  }

  public AbstractConspiracy GetConspiracy(ConspiracyType type) => this.conspiracies[type];
}
