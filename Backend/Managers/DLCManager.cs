using Backend.Gamedesign;
using Backend.Interfaces;
using System;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Backend.Managers;

public class DLCManager : MonoBehaviour, IInitializable
{
  public static DLCManager inst;
  private DLCManager.DLCs activeDLCs;

  public bool IsDLCActive(DLCManager.DLCs dlc) => (this.activeDLCs & dlc) == dlc;

  public string GetDLCReference(DLCManager.DLCs dlc) => "www.kremlingames.com";

  public DLCManager.DLCs GetDLCToOpenCountry(Countries country)
  {
    if (country == Countries.Poland)
      return DLCManager.DLCs.Poland;
    return country == Countries.Yugoslavia ? DLCManager.DLCs.Yugoslavia : DLCManager.DLCs.None;
  }

  public bool IfCountryPossibleToPick(Countries country)
  {
    return this.IsDLCActive(this.GetDLCToOpenCountry(country));
  }

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    DLCManager dlcManager = this;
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
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) dlcManager.gameObject);
    DLCManager.inst = dlcManager;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  [Flags]
  public enum DLCs
  {
    None = 0,
    Yugoslavia = 1,
    Poland = 2,
  }
}
