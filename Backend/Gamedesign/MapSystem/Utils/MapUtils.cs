using Backend.Gamedesign.MapSystem.MapModes;
using Backend.Interfaces;
using Backend.OtherUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.MapSystem.Utils;

public class MapUtils : MonoBehaviour, IInitializable
{
  public static MapUtils inst;
  private Dictionary<int, AbstractMapMode> mapModes = new Dictionary<int, AbstractMapMode>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    MapUtils mapUtils = this;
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
    MapUtils.inst = mapUtils;
    mapUtils.OrganizeMapModes();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private void OrganizeMapModes()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (MapModeAttribute)))
    {
      AbstractMapMode instance = Activator.CreateInstance(typesByAttribute) as AbstractMapMode;
      this.mapModes.Add(instance.Id, instance);
    }
  }

  public Color GetCountryRegionsColor(
    int mapMode,
    Countries country,
    Regions region,
    GameState gameState,
    GameRules gameRules)
  {
    return this.mapModes[mapMode].GetCountryRegionsColor(country, region, gameState, gameRules);
  }

  public MapBorderType GetBorderType(
    int mapMode,
    Regions region1,
    Regions region2,
    GameState gameState,
    GameRules gameRules)
  {
    return this.mapModes[mapMode].GetBorderType(region1, region2, gameState, gameRules);
  }

  public (string desc, string title)? GetCountryPopUp(
    int mapMode,
    Countries country,
    GameState gameState,
    GameRules gameRules)
  {
    return this.mapModes[mapMode].GetCountryPopUp(country, gameState, gameRules);
  }
}
