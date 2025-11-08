using System;
using System.Collections.Generic;
using System.Reflection;

#nullable disable
namespace Backend.Gamedesign.TutorialSystem.TutorialParts;

public abstract class AbstractTutorialPart
{
  public int TutorialPartNumber
  {
    get
    {
      return ((TutorialPartAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (TutorialPartAttribute))).tutorialPartNumber;
    }
  }

  public virtual bool CanStartTutorialPartWithContext(
    int openedSceneIndex,
    GameState gameState,
    Dictionary<string, string> context)
  {
    return this.CanStartTutorialPart(openedSceneIndex, gameState);
  }

  protected virtual bool CanStartTutorialPart(int openedSceneIndex, GameState gameState) => false;

  public virtual string GetTutorialTextWithContext(
    int openedSceneIndex,
    GameState gameState,
    Dictionary<string, string> context)
  {
    return this.GetTutorialText(openedSceneIndex, gameState);
  }

  protected virtual string GetTutorialText(int openedSceneIndex, GameState gameState)
  {
    return string.Empty;
  }

  public virtual bool BlocksTime => false;

  public virtual AbstractTutorialPart.TutorialPartPlace ThisTutorialPartPlace
  {
    get => AbstractTutorialPart.TutorialPartPlace.TopRight;
  }

  public enum TutorialPartPlace
  {
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight,
    Center,
  }
}
