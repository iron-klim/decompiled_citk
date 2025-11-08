using Backend.Gamedesign.ModifsSystem.Modificators;
using Backend.Interfaces;
using Backend.OtherUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.ModifsSystem.Utils;

public class ModifsManager : MonoBehaviour, IInitializable
{
  public static ModifsManager inst;
  [SerializeField]
  private Dictionary<int, AbstractModificator> modifs = new Dictionary<int, AbstractModificator>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    ModifsManager modifsManager = this;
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
    ModifsManager.inst = modifsManager;
    modifsManager.OrganizeModifs();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void OrganizeModifs()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (ModificatorAttribute)))
    {
      AbstractModificator instance = Activator.CreateInstance(typesByAttribute) as AbstractModificator;
      this.modifs.Add(instance.Id, instance);
    }
  }

  public IEnumerable<AbstractModificator> GetUnActiveModificatorsClasses(GameState gameState)
  {
    return (IEnumerable<AbstractModificator>) this.modifs.Where<KeyValuePair<int, AbstractModificator>>((Func<KeyValuePair<int, AbstractModificator>, bool>) (modif => !modif.Value.IsActive(gameState))).Select<KeyValuePair<int, AbstractModificator>, AbstractModificator>((Func<KeyValuePair<int, AbstractModificator>, AbstractModificator>) (pair => pair.Value)).ToList<AbstractModificator>();
  }

  public IEnumerable<AbstractModificator> GetActiveModificatorsClasses(GameState gameState)
  {
    return (IEnumerable<AbstractModificator>) this.modifs.Where<KeyValuePair<int, AbstractModificator>>((Func<KeyValuePair<int, AbstractModificator>, bool>) (modif => modif.Value.IsActive(gameState))).Select<KeyValuePair<int, AbstractModificator>, AbstractModificator>((Func<KeyValuePair<int, AbstractModificator>, AbstractModificator>) (pair => pair.Value)).ToList<AbstractModificator>();
  }

  public void GetModificators(GameState gameState, List<ModifDrawInfo> modifsToDisplay)
  {
    modifsToDisplay.Clear();
    modifsToDisplay.AddRange(this.modifs.Where<KeyValuePair<int, AbstractModificator>>((Func<KeyValuePair<int, AbstractModificator>, bool>) (modif => modif.Value.IsActive(gameState))).Select<KeyValuePair<int, AbstractModificator>, ModifDrawInfo>((Func<KeyValuePair<int, AbstractModificator>, ModifDrawInfo>) (modif => modif.Value.GetModifDrawInfo(gameState, gameState.activeModificators[modif.Value.Id].level, gameState.activeModificators[modif.Value.Id].progressToNextLevel))));
  }

  public AbstractModificator GetModificator(int Id) => this.modifs[Id];
}
