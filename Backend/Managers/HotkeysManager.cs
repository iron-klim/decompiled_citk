#nullable disable
namespace Backend.Managers;

public static class HotkeysManager
{
  private static bool ifHotKeysBlocked;

  public static bool IfHotKeysBlocked => HotkeysManager.ifHotKeysBlocked;

  public static void StartHotKeysBlocking() => HotkeysManager.ifHotKeysBlocked = true;

  public static void StopHotKeysBlocking() => HotkeysManager.ifHotKeysBlocked = false;
}
