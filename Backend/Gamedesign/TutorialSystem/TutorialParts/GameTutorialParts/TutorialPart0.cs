using Backend.Gamedesign.Utils;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.TutorialSystem.TutorialParts.GameTutorialParts;

[TutorialPart(0)]
public class TutorialPart0 : AbstractTutorialPart
{
  protected override bool CanStartTutorialPart(int openedSceneIndex, GameState gameState)
  {
    if (openedSceneIndex == 6 && !gameState.eventsDone.ContainsKey(0) && gameState.currentEventsIds.Count <= 0 && !gameState.eventsDone.ContainsKey(45) && gameState.playerCountry == Countries.USSR && gameState.date.Year == 1985)
      return true;
    if (openedSceneIndex != 6 || gameState.currentEventsIds.Count > 0)
      return false;
    return gameState.playerCountry != Countries.USSR || gameState.date.Year != 1985;
  }

  protected override string GetTutorialText(int openedSceneIndex, GameState gameState)
  {
    return string.Format(LanguageManager.inst["tutorial", "part0"], (object) "\n", (object) "\t", (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }

  public override bool BlocksTime => true;

  public override AbstractTutorialPart.TutorialPartPlace ThisTutorialPartPlace
  {
    get => AbstractTutorialPart.TutorialPartPlace.TopRight;
  }
}
