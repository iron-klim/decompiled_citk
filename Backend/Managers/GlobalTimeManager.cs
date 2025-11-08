using Backend.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Managers;

public class GlobalTimeManager : MonoBehaviour, IInitializable
{
  public static GlobalTimeManager inst;
  private HashSet<GlobalTimeManager.TimeFlowProhibition> prohibitions = new HashSet<GlobalTimeManager.TimeFlowProhibition>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    GlobalTimeManager globalTimeManager = this;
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
    GlobalTimeManager.inst = globalTimeManager;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) globalTimeManager.gameObject);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public event Action ProhibitonsListChanged;

  public bool CanRunTime() => this.prohibitions.Count == 0;

  public void AddProhibition(GlobalTimeManager.TimeFlowProhibition prohibition)
  {
    this.prohibitions.Add(prohibition);
    Action prohibitonsListChanged = this.ProhibitonsListChanged;
    if (prohibitonsListChanged == null)
      return;
    prohibitonsListChanged();
  }

  public void RemoveProhibition(GlobalTimeManager.TimeFlowProhibition prohibition)
  {
    this.prohibitions.Remove(prohibition);
    Action prohibitonsListChanged = this.ProhibitonsListChanged;
    if (prohibitonsListChanged == null)
      return;
    prohibitonsListChanged();
  }

  public enum TimeFlowProhibition
  {
    WrongScene,
    SceneLoading,
    MessageManagerOpen,
    SmallMenuOpen,
    EncyclopediaOpen,
    LeftMenuOpenInMapWindow,
    Notification,
    Tutorial,
    MusicPlayerOpen,
  }
}
