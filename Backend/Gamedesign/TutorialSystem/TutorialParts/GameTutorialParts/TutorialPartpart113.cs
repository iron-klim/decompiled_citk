using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.TutorialSystem.TutorialParts.GameTutorialParts;

[TutorialPart(113)]
public class TutorialPartpart113 : AbstractTutorialPart
{
  public override bool CanStartTutorialPartWithContext(
    int openedSceneIndex,
    GameState gameState,
    Dictionary<string, string> context)
  {
    return context.ContainsKey("conspiraciesWindow");
  }

  protected override string GetTutorialText(int openedSceneIndex, GameState gameState)
  {
    return string.Format(LanguageManager.inst["tutorial", "part113"], (object) "\n", (object) "\t");
  }

  public override AbstractTutorialPart.TutorialPartPlace ThisTutorialPartPlace
  {
    get => AbstractTutorialPart.TutorialPartPlace.TopRight;
  }
}
