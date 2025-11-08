using AOT;
using Backend.Interfaces;
using Steamworks;
using System;
using System.Collections;
using System.Text;
using UnityEngine;

#nullable disable
namespace Backend.Managers.Steam;

[DisallowMultipleComponent]
public class SteamManager : MonoBehaviour, IInitializable
{
  private bool isSteamDeck;
  protected static bool s_EverInitialized;
  protected bool m_bInitialized;
  protected static SteamManager s_instance;
  protected SteamAPIWarningMessageHook_t m_SteamAPIWarningMessageHook;

  public bool IsSteamDeck => this.isSteamDeck;

  public static bool Initialized => SteamManager.Instance.m_bInitialized;

  public static SteamManager Instance => SteamManager.s_instance;

  [MonoPInvokeCallback(typeof (SteamAPIWarningMessageHook_t))]
  protected static void SteamAPIDebugTextHook(int nSeverity, StringBuilder pchDebugText)
  {
    Debug.LogWarning((object) pchDebugText);
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  private static void InitOnPlayMode()
  {
    SteamManager.s_EverInitialized = false;
    SteamManager.s_instance = (SteamManager) null;
  }

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    SteamManager context = this;
    if (num != 0)
      return false;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    if ((UnityEngine.Object) SteamManager.s_instance != (UnityEngine.Object) null)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) context.gameObject);
      return false;
    }
    SteamManager.s_instance = context;
    if (SteamManager.s_EverInitialized)
      throw new Exception("Tried to Initialize the SteamAPI twice in one session!");
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) context.gameObject);
    if (!Packsize.Test())
      Debug.LogError((object) "[Steamworks.NET] Packsize Test returned false, the wrong version of Steamworks.NET is being run in this platform.", (UnityEngine.Object) context);
    if (!DllCheck.Test())
      Debug.LogError((object) "[Steamworks.NET] DllCheck Test returned false, One or more of the Steamworks binaries seems to be the wrong version.", (UnityEngine.Object) context);
    context.m_bInitialized = SteamAPI.Init();
    if (!context.m_bInitialized)
    {
      MessageManager.inst.AddMessage(new MessageManager.Message()
      {
        headerText = LanguageManager.inst["system", "steam"],
        firstButtonText = LanguageManager.inst["system", "OK"],
        messageText = LanguageManager.inst["system", "steam_error"]
      });
      return false;
    }
    SteamManager.s_EverInitialized = true;
    context.isSteamDeck = SteamUtils.IsSteamRunningOnSteamDeck();
    if (context.m_SteamAPIWarningMessageHook == null)
    {
      context.m_SteamAPIWarningMessageHook = new SteamAPIWarningMessageHook_t(SteamManager.SteamAPIDebugTextHook);
      SteamClient.SetWarningMessageHook(context.m_SteamAPIWarningMessageHook);
    }
    return false;
  }

  protected virtual void OnDestroy()
  {
    if ((UnityEngine.Object) SteamManager.s_instance != (UnityEngine.Object) this)
      return;
    SteamManager.s_instance = (SteamManager) null;
    if (!this.m_bInitialized)
      return;
    SteamAPI.Shutdown();
  }

  protected virtual void Update()
  {
    if (!this.m_bInitialized)
      return;
    SteamAPI.RunCallbacks();
  }

  public void ShowDeckKeyBoard()
  {
    if (!this.isSteamDeck)
      return;
    SteamUtils.ShowFloatingGamepadTextInput(EFloatingGamepadTextInputMode.k_EFloatingGamepadTextInputModeModeSingleLine, 0, 0, 0, 0);
  }
}
