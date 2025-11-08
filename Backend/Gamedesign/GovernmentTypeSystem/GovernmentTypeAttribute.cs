using System;

#nullable disable
namespace Backend.Gamedesign.GovernmentTypeSystem;

[AttributeUsage(AttributeTargets.Class)]
public class GovernmentTypeAttribute : Attribute
{
  public Country.GovernmentType Id;

  public GovernmentTypeAttribute(Country.GovernmentType id) => this.Id = id;
}
