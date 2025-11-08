using System;

#nullable disable
namespace Backend.Gamedesign.TutorialSystem;

[AttributeUsage(AttributeTargets.Class)]
public class TutorialPartAttribute : Attribute
{
  public int tutorialPartNumber;

  public TutorialPartAttribute(int tutorialPartNumber)
  {
    this.tutorialPartNumber = tutorialPartNumber;
  }
}
