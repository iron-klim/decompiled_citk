using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

#nullable disable
namespace Backend.Gamedesign.NotificationsSystem.Notifications.GameNotifications;

[Notification(35)]
public class Notification35 : AbstractNotification
{
  private const int displayCooldownInDays = 30;

  private IEnumerable<DoctrineType> GetDoctrinesToDisplay(GameState gameState)
  {
    return gameState.doctrineTransitions.Where<KeyValuePair<DoctrineType, DoctrineTransitionState>>((Func<KeyValuePair<DoctrineType, DoctrineTransitionState>, bool>) (dt => dt.Value.transitionEndDate <= gameState.date && (gameState.date - dt.Value.transitionEndDate).TotalDays <= 30.0)).Select<KeyValuePair<DoctrineType, DoctrineTransitionState>, DoctrineType>((Func<KeyValuePair<DoctrineType, DoctrineTransitionState>, DoctrineType>) (dt => dt.Key));
  }

  public override NotificationDrawInfo GetTitleDescriptionTargetScene(
    GameState gameState,
    GameRules gameRules)
  {
    StringBuilder stringBuilder = new StringBuilder();
    foreach (int num in this.GetDoctrinesToDisplay(gameState).Select<DoctrineType, int>((Func<DoctrineType, int>) (x => (int) x)))
      stringBuilder.AppendLine("• " + LanguageManager.inst["doctrine_type_names", $"doctrine{num}"]);
    return new NotificationDrawInfo()
    {
      title = LanguageManager.inst["notifications_names", $"notification{this.Id}"],
      description = stringBuilder.ToString()
    };
  }

  public override bool IsBlocking(GameState gameState, GameRules gameRules) => false;

  public override bool ShouldBeDisplayed(GameState gameState, GameRules gameRules)
  {
    return this.GetDoctrinesToDisplay(gameState).Any<DoctrineType>();
  }
}
