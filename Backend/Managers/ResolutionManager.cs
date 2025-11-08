using Backend.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Managers;

public class ResolutionManager : MonoBehaviour, IInitializable
{
  public static ResolutionManager inst;
  private ResolutionManager.PoliticalMapSetting currentMapSetting;
  private ResolutionManager.PoliticalMapSetting tempMapSetting;
  private ResolutionManager.MapGrayscale currentGrayscaleSetting;
  private ResolutionManager.MapGrayscale tempGrayscaleSetting;
  private int currentEventFontSize = 30;
  private int tempEventFontSize = 30;
  private int currentRes;
  private int tempRes;
  private bool currentMode = true;
  private bool tempMode = true;
  public Resolution[] resolutions;

  IEnumerator IInitializable.Initialize()
  {
    ResolutionManager resolutionManager1 = this;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) resolutionManager1.gameObject);
    ResolutionManager.inst = resolutionManager1;
    if (PlayerPrefs.HasKey("EventFontSize"))
    {
      resolutionManager1.currentEventFontSize = resolutionManager1.tempEventFontSize = PlayerPrefs.GetInt("EventFontSize");
    }
    else
    {
      resolutionManager1.currentEventFontSize = resolutionManager1.tempEventFontSize = 30;
      PlayerPrefs.SetInt("EventFontSize", resolutionManager1.currentEventFontSize);
    }
    if (PlayerPrefs.HasKey("MapSetting"))
    {
      resolutionManager1.currentMapSetting = resolutionManager1.tempMapSetting = (ResolutionManager.PoliticalMapSetting) PlayerPrefs.GetInt("MapSetting");
    }
    else
    {
      resolutionManager1.currentMapSetting = resolutionManager1.tempMapSetting = ResolutionManager.PoliticalMapSetting.Op50;
      PlayerPrefs.SetInt("MapSetting", (int) resolutionManager1.currentMapSetting);
    }
    if (PlayerPrefs.HasKey("GrayscaleSetting"))
    {
      resolutionManager1.currentGrayscaleSetting = resolutionManager1.tempGrayscaleSetting = (ResolutionManager.MapGrayscale) PlayerPrefs.GetInt("GrayscaleSetting");
    }
    else
    {
      resolutionManager1.currentGrayscaleSetting = resolutionManager1.tempGrayscaleSetting = ResolutionManager.MapGrayscale.Yes;
      PlayerPrefs.SetInt("GrayscaleSetting", (int) resolutionManager1.currentGrayscaleSetting);
    }
    resolutionManager1.resolutions = ((IEnumerable<Resolution>) Screen.resolutions).ToArray<Resolution>();
    resolutionManager1.currentMode = resolutionManager1.tempMode = Screen.fullScreen;
    if (((IEnumerable<Resolution>) resolutionManager1.resolutions).Select<Resolution, (Resolution, int)>((Func<Resolution, int, (Resolution, int)>) ((res, ind) => (res, ind))).Any<(Resolution, int)>((Func<(Resolution, int), bool>) (pair => pair.res.width == Screen.width && pair.res.height == Screen.height)))
    {
      ResolutionManager resolutionManager2 = resolutionManager1;
      ResolutionManager resolutionManager3 = resolutionManager1;
      IEnumerable<(Resolution, int)> source = ((IEnumerable<Resolution>) resolutionManager1.resolutions).Select<Resolution, (Resolution, int)>((Func<Resolution, int, (Resolution, int)>) ((res, ind) => (res, ind)));
      int num1;
      int num2 = num1 = source.Last<(Resolution, int)>((Func<(Resolution, int), bool>) (pair => pair.res.width == Screen.width && pair.res.height == Screen.height)).Item2;
      resolutionManager3.tempRes = num1;
      int num3 = num2;
      resolutionManager2.currentRes = num3;
    }
    else
      resolutionManager1.currentRes = resolutionManager1.tempRes = Screen.resolutions.Length - 1;
    if (PlayerPrefs.HasKey("resolutionx") && PlayerPrefs.HasKey("resolutiony") && PlayerPrefs.HasKey("refreshrate") && PlayerPrefs.HasKey("screenmode"))
    {
      int resolutionX = PlayerPrefs.GetInt("resolutionx");
      int resolutionY = PlayerPrefs.GetInt("resolutiony");
      bool flag = PlayerPrefs.GetInt("screenmode") == 1;
      int refreshRate = PlayerPrefs.GetInt("refreshrate");
      if (((IEnumerable<Resolution>) resolutionManager1.resolutions).Any<Resolution>((Func<Resolution, bool>) (res => res.width == resolutionX && res.height == resolutionY && res.refreshRate == refreshRate)))
      {
        ResolutionManager resolutionManager4 = resolutionManager1;
        ResolutionManager resolutionManager5 = resolutionManager1;
        Resolution[] resolutions = resolutionManager1.resolutions;
        int num4;
        int num5 = num4 = ((IEnumerable<Resolution>) resolutions).Select<Resolution, (Resolution, int)>((Func<Resolution, int, (Resolution, int)>) ((res, ind) => (res, ind))).Last<(Resolution, int)>((Func<(Resolution, int), bool>) (pair => pair.res.width == resolutionX && pair.res.height == resolutionY && pair.res.refreshRate == refreshRate)).Item2;
        resolutionManager5.tempRes = num4;
        int num6 = num5;
        resolutionManager4.currentRes = num6;
        resolutionManager1.currentMode = resolutionManager1.tempMode = flag;
      }
      else
      {
        resolutionManager1.currentRes = resolutionManager1.tempRes = Screen.resolutions.Length - 1;
        resolutionManager1.currentMode = resolutionManager1.tempMode = Screen.fullScreen;
        Debug.LogWarning((object) "Resolution not found, using default");
      }
      Screen.SetResolution(resolutionManager1.resolutions[resolutionManager1.currentRes].width, resolutionManager1.resolutions[resolutionManager1.currentRes].height, resolutionManager1.currentMode, resolutionManager1.resolutions[resolutionManager1.currentRes].refreshRate);
    }
    else
    {
      PlayerPrefs.SetInt("resolutionx", resolutionManager1.resolutions[resolutionManager1.currentRes].width);
      PlayerPrefs.SetInt("resolutiony", resolutionManager1.resolutions[resolutionManager1.currentRes].height);
      PlayerPrefs.SetInt("refreshrate", resolutionManager1.resolutions[resolutionManager1.currentRes].refreshRate);
      PlayerPrefs.SetInt("screenmode", resolutionManager1.currentMode ? 1 : 0);
    }
    yield return (object) null;
  }

  public int CurrentEventFontSize => this.tempEventFontSize;

  public int CurrentResolution => this.tempRes;

  public ResolutionManager.PoliticalMapSetting CurrentMapSetting => this.tempMapSetting;

  public ResolutionManager.MapGrayscale CurrentGrayscaleSetting => this.tempGrayscaleSetting;

  public bool CurrentFullScreenMode => this.tempMode;

  public void ApplyEventFontSize()
  {
    this.currentEventFontSize = this.tempEventFontSize;
    PlayerPrefs.SetInt("EventFontSize", this.currentEventFontSize);
  }

  public void GoBackToPrevEventFontSize() => this.tempEventFontSize = this.currentEventFontSize;

  public void ChangeEventFontSize(int newSize) => this.tempEventFontSize = newSize;

  public void ChangeWindowMode(bool newMode) => this.tempMode = newMode;

  public void ChangeResolution(int newResolution) => this.tempRes = newResolution;

  public void GoBackToPrevMapSetting()
  {
    this.tempMapSetting = this.currentMapSetting;
    this.tempGrayscaleSetting = this.currentGrayscaleSetting;
  }

  public void ApplyMapSetting()
  {
    this.currentMapSetting = this.tempMapSetting;
    this.currentGrayscaleSetting = this.tempGrayscaleSetting;
    PlayerPrefs.SetInt("MapSetting", (int) this.currentMapSetting);
    PlayerPrefs.SetInt("GrayscaleSetting", (int) this.currentGrayscaleSetting);
  }

  public void ChangeMapSetting(ResolutionManager.PoliticalMapSetting mapSetting)
  {
    this.tempMapSetting = mapSetting;
  }

  public void ChangeGrayscaleSetting(ResolutionManager.MapGrayscale mapGrayscaleSetting)
  {
    this.tempGrayscaleSetting = mapGrayscaleSetting;
  }

  public void GoBackToPrevResolution()
  {
    if (this.currentMode != this.tempMode || this.currentRes != this.tempRes)
      Screen.SetResolution(ResolutionManager.inst.resolutions[this.currentRes].width, ResolutionManager.inst.resolutions[this.currentRes].height, this.currentMode, ResolutionManager.inst.resolutions[this.currentRes].refreshRate);
    this.tempRes = this.currentRes;
    this.tempMode = this.currentMode;
  }

  public void ApplyResolution()
  {
    if (this.tempRes == this.currentRes && this.tempMode == this.currentMode)
      return;
    Screen.SetResolution(ResolutionManager.inst.resolutions[this.tempRes].width, ResolutionManager.inst.resolutions[this.tempRes].height, this.tempMode, ResolutionManager.inst.resolutions[this.tempRes].refreshRate);
    MessageManager.inst.AddMessage(new MessageManager.Message()
    {
      messageText = LanguageManager.inst["system", "save_resolution_question"],
      buttonsNumber = 2,
      callBackReceiver = (Action<int>) (arg => this.CallBack(arg)),
      isTimer = true,
      timerSeconds = 20,
      firstButtonText = LanguageManager.inst["system", "cancel"],
      secondButtonText = LanguageManager.inst["system", "OK"]
    });
  }

  private void CallBack(int arg)
  {
    if (arg == 1)
      this.ApproveResolution();
    else
      this.GoBackToPrevResolution();
  }

  public void ApproveResolution()
  {
    this.currentMode = this.tempMode;
    this.currentRes = this.tempRes;
    PlayerPrefs.SetInt("resolutionx", this.resolutions[this.currentRes].width);
    PlayerPrefs.SetInt("resolutiony", this.resolutions[this.currentRes].height);
    PlayerPrefs.SetInt("refreshrate", this.resolutions[this.currentRes].refreshRate);
    PlayerPrefs.SetInt("screenmode", this.currentMode ? 1 : 0);
  }

  public enum PoliticalMapSetting
  {
    Op90,
    Op75,
    Op60,
    Op50,
    Op40,
  }

  public enum MapGrayscale
  {
    No,
    Yes,
  }
}
