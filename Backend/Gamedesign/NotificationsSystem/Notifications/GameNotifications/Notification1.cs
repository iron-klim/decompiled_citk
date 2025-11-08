using Backend.Managers;
using System;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.NotificationsSystem.Notifications.GameNotifications;

[Notification(1)]
public class Notification1 : AbstractNotification
{
  public override NotificationDrawInfo GetTitleDescriptionTargetScene(
    GameState gameState,
    GameRules gameRules)
  {
    return new NotificationDrawInfo()
    {
      title = LanguageManager.inst["notifications_names", $"notification{this.Id}"],
      description = LanguageManager.inst["notifications_descs", $"notification{this.Id}"],
      targetScene = new int?(14)
    };
  }

  public override bool IsBlocking(GameState gameState, GameRules gameRules) => false;

  public override bool ShouldBeDisplayed(GameState gameState, GameRules gameRules)
  {
    return this.HasKnownConspiracies(gameState);
  }

  private bool HasKnownConspiracies(GameState gameState)
  {
    return gameState.conspiracies.Any<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (conspiracy => conspiracy.members.Any<Characters>((Func<Characters, bool>) (member => gameState.characters[member].underSurveillance || member == gameState.gameCharacter))));
  }
}
