using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.NotificationsSystem.Notifications;

public class NotificationDrawInfo
{
  public string title = string.Empty;
  public string description = string.Empty;
  public int? targetScene;
  public HashSet<Countries> highlightedCountries = new HashSet<Countries>();
  public int? soundOnDisplay;
}
