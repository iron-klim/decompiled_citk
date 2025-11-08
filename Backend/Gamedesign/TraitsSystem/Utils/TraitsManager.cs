using Backend.Gamedesign.TraitsSystem.Traits;
using Backend.Interfaces;
using Backend.OtherUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.TraitsSystem.Utils;

public class TraitsManager : MonoBehaviour, IInitializable
{
  public static TraitsManager inst;
  [SerializeField]
  private Dictionary<Backend.Gamedesign.Traits, AbstractTrait> traits = new Dictionary<Backend.Gamedesign.Traits, AbstractTrait>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    TraitsManager traitsManager = this;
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
    TraitsManager.inst = traitsManager;
    traitsManager.OrganizeTraits();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void OrganizeTraits()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (TraitAttribute)))
    {
      AbstractTrait instance = Activator.CreateInstance(typesByAttribute) as AbstractTrait;
      this.traits.Add(instance.Trait, instance);
    }
  }

  public AbstractTrait GetTrait(Backend.Gamedesign.Traits trait) => this.traits[trait];
}
