using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.NotificationsSystem.Notifications.GameNotifications;

[Notification(0)]
public class Notification0 : AbstractNotification
{
  private const int FinancialThreshold = 50;

  public override NotificationDrawInfo GetTitleDescriptionTargetScene(
    GameState gameState,
    GameRules gameRules)
  {
    return new NotificationDrawInfo()
    {
      title = LanguageManager.inst["notifications_names", $"notification{this.Id}"],
      description = LanguageManager.inst["notifications_descs", $"notification{this.Id}"],
      targetScene = new int?(13)
    };
  }

  public override bool IsBlocking(GameState gameState, GameRules gameRules) => false;

  public override bool ShouldBeDisplayed(GameState gameState, GameRules gameRules)
  {
    return this.CalculateFinancialState(gameState) < 50;
  }

  private int CalculateFinancialState(GameState gameState)
  {
    int num1 = gameState.gameStateHistory.lastIncome.Sum<KeyValuePair<IncomeSource, int>>((Func<KeyValuePair<IncomeSource, int>, int>) (pair => pair.Value));
    int num2 = gameState.expenses.Sum<KeyValuePair<ExpenseType, int>>((Func<KeyValuePair<ExpenseType, int>, int>) (pair => pair.Value));
    return gameState.Reserve + (num1 - num2);
  }
}
