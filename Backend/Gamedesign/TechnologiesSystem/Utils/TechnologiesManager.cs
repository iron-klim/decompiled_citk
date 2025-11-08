using Backend.Gamedesign.TechnologiesSystem.Technologies;
using Backend.Interfaces;
using Backend.OtherUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.TechnologiesSystem.Utils;

public class TechnologiesManager : MonoBehaviour, IInitializable
{
  public static TechnologiesManager inst;
  [SerializeField]
  private Dictionary<ScienceTree, AbstractTechnology> technologies = new Dictionary<ScienceTree, AbstractTechnology>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    TechnologiesManager technologiesManager = this;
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
    TechnologiesManager.inst = technologiesManager;
    technologiesManager.OrganizeTechnologies();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void OrganizeTechnologies()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (TechnologyAttribute)))
    {
      AbstractTechnology instance = Activator.CreateInstance(typesByAttribute) as AbstractTechnology;
      this.technologies.Add(instance.ScienceTreeCurrent, instance);
    }
  }

  public AbstractTechnology GetTechnology(ScienceTree tree) => this.technologies[tree];

  public AbstractTechnology GetTechnology(int tree) => this.technologies[(ScienceTree) tree];

  public IEnumerable<AbstractTechnology> GetAllTechnologies()
  {
    return (IEnumerable<AbstractTechnology>) this.technologies.Values;
  }
}
