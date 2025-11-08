using Backend.Gamedesign.GovernmentTypeSystem.GovernmentTypes;
using Backend.Interfaces;
using Backend.OtherUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.GovernmentTypeSystem.Utils;

public class GovernmentTypesManager : MonoBehaviour, IInitializable
{
  public static GovernmentTypesManager inst;
  [SerializeField]
  private Dictionary<Country.GovernmentType, AbstractGovernmentType> types = new Dictionary<Country.GovernmentType, AbstractGovernmentType>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    GovernmentTypesManager governmentTypesManager = this;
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
    GovernmentTypesManager.inst = governmentTypesManager;
    governmentTypesManager.OrganizeTypes();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void OrganizeTypes()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (GovernmentTypeAttribute)))
    {
      AbstractGovernmentType instance = Activator.CreateInstance(typesByAttribute) as AbstractGovernmentType;
      this.types.Add(instance.Id, instance);
    }
  }

  public string GetDescription(Countries country, GameState gameState)
  {
    return this.types[gameState.countries[country].governmentType.Value].GetDescription(country, gameState);
  }

  public void TickGovernmentType(Countries country, GameState gameState)
  {
    this.types[gameState.countries[country].governmentType.Value].TickGovernmentType(country, gameState);
  }
}
