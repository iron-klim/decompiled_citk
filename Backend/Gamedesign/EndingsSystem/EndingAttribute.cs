using System;

#nullable disable
namespace Backend.Gamedesign.EndingsSystem;

[AttributeUsage(AttributeTargets.Class)]
public class EndingAttribute : Attribute
{
  public int endingNumber;

  public EndingAttribute(int endingNumber) => this.endingNumber = endingNumber;
}
