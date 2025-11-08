using Backend.Gamedesign.NotificationsSystem.Notifications;
using Backend.Interfaces;
using Backend.OtherUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.NotificationsSystem.Utils;

public class NotificationsManager : MonoBehaviour, IInitializable
{
  public static NotificationsManager inst;
  [SerializeField]
  private Dictionary<int, AbstractNotification> notifications = new Dictionary<int, AbstractNotification>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    NotificationsManager notificationsManager = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    NotificationsManager.inst = notificationsManager;
    notificationsManager.OrganizeNotifications();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void OrganizeNotifications()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (NotificationAttribute)))
    {
      AbstractNotification instance = Activator.CreateInstance(typesByAttribute) as AbstractNotification;
      this.notifications.Add(instance.Id, instance);
    }
  }

  public IEnumerable<AbstractNotification> GetActiveNotifications(
    GameState gameState,
    GameRules gameRules)
  {
    return (IEnumerable<AbstractNotification>) this.notifications.Where<KeyValuePair<int, AbstractNotification>>((Func<KeyValuePair<int, AbstractNotification>, bool>) (not => !gameState.notificationsDisabledDate.ContainsKey(not.Key) || gameState.date >= gameState.notificationsDisabledDate[not.Key].AddMonths(1))).Where<KeyValuePair<int, AbstractNotification>>((Func<KeyValuePair<int, AbstractNotification>, bool>) (not => not.Value.ShouldBeDisplayed(gameState, gameRules))).Select<KeyValuePair<int, AbstractNotification>, AbstractNotification>((Func<KeyValuePair<int, AbstractNotification>, AbstractNotification>) (not => not.Value)).ToList<AbstractNotification>();
  }
}
