using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.TutorialSystem.TutorialParts.GameTutorialParts;

[TutorialPart(109)]
public class TutorialPart109 : AbstractTutorialPart
{
  public override bool CanStartTutorialPartWithContext(
    int openedSceneIndex,
    GameState gameState,
    Dictionary<string, string> context)
  {
    return context.ContainsKey("detailedWindow");
  }

  protected override string GetTutorialText(int openedSceneIndex, GameState gameState)
  {
    return string.Format(LanguageManager.inst["tutorial", "part109"], (object) "\n", (object) "\t");
  }

  public override AbstractTutorialPart.TutorialPartPlace ThisTutorialPartPlace
  {
    get => AbstractTutorialPart.TutorialPartPlace.TopRight;
  }
}
