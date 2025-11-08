using System;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.MapSystem.MapModes;

public abstract class AbstractMapMode
{
  public int Id
  {
    get
    {
      return ((MapModeAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (MapModeAttribute))).Id;
    }
  }

  public abstract Color GetCountryRegionsColor(
    Countries country,
    Regions region,
    GameState gameState,
    GameRules gameRules);

  public abstract MapBorderType GetBorderType(
    Regions region1,
    Regions region2,
    GameState gameState,
    GameRules gameRules);

  public virtual (string desc, string title)? GetCountryPopUp(
    Countries country,
    GameState gameState,
    GameRules gameRules)
  {
    return new (string, string)?();
  }
}
