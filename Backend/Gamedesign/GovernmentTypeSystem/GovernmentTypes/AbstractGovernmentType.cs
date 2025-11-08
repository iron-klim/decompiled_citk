using System;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.GovernmentTypeSystem.GovernmentTypes;

public abstract class AbstractGovernmentType
{
  public Country.GovernmentType Id
  {
    get
    {
      return ((GovernmentTypeAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (GovernmentTypeAttribute))).Id;
    }
  }

  public virtual void TickGovernmentType(Countries country, GameState gameState)
  {
    Debug.Log((object) $"TickGovernmentType for {country.ToString()}: {this.Id.ToString()}");
  }

  public virtual string GetDescription(Countries country, GameState gameState)
  {
    return this.Id.ToString();
  }
}
