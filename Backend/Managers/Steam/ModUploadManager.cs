using Backend.Interfaces;
using Backend.Mod;
using Steamworks;
using System;
using System.Collections;
using System.IO;
using UnityEngine;

#nullable disable
namespace Backend.Managers.Steam;

public class ModUploadManager : MonoBehaviour, IInitializable
{
  public static ModUploadManager inst;
  private ModUploadManager.ModUploadHandler currentHandler;
  private CallResult<CreateItemResult_t> callResult;
  private CallResult<SubmitItemUpdateResult_t> callResult_update;
  private SteamAPICall_t handle;

  IEnumerator IInitializable.Initialize()
  {
    ModUploadManager modUploadManager = this;
    ModUploadManager.inst = modUploadManager;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) modUploadManager.gameObject);
    if (SteamManager.Initialized)
    {
      modUploadManager.callResult = CallResult<CreateItemResult_t>.Create(new CallResult<CreateItemResult_t>.APIDispatchDelegate(modUploadManager.CreateItemResult));
      modUploadManager.callResult_update = CallResult<SubmitItemUpdateResult_t>.Create(new CallResult<SubmitItemUpdateResult_t>.APIDispatchDelegate(modUploadManager.SubmitItemResult));
    }
    yield return (object) null;
  }

  public ModUploadManager.ModUploadHandler ProcessModUpload(
    ModInfo modInfo,
    string path,
    bool isUpdating = false,
    string steamId = "")
  {
    this.currentHandler = new ModUploadManager.ModUploadHandler()
    {
      modInfo = modInfo,
      path = path
    };
    this.StartModCreating(modInfo, isUpdating, steamId);
    return this.currentHandler;
  }

  private void CreateItemResult(CreateItemResult_t callres, bool failure)
  {
    if (!failure && callres.m_eResult == EResult.k_EResultOK)
    {
      this.LoadMod(callres.m_nPublishedFileId);
    }
    else
    {
      this.currentHandler.uploadStatus = ModUploadManager.ModUploadHandler.UploadStatus.Error;
      this.currentHandler.error = callres.m_eResult.ToString();
    }
  }

  private void SubmitItemResult(SubmitItemUpdateResult_t callres, bool failure)
  {
    if (!failure && callres.m_eResult == EResult.k_EResultOK)
    {
      this.currentHandler.uploadStatus = ModUploadManager.ModUploadHandler.UploadStatus.Uploaded;
      this.currentHandler.steamId = callres.m_nPublishedFileId.ToString();
      Debug.Log((object) $"steam://url/CommunityFilePage/{callres.m_nPublishedFileId}");
      SteamFriends.ActivateGameOverlayToWebPage($"steam://url/CommunityFilePage/{callres.m_nPublishedFileId}");
    }
    else
    {
      this.currentHandler.uploadStatus = ModUploadManager.ModUploadHandler.UploadStatus.Error;
      this.currentHandler.error = callres.m_eResult.ToString();
    }
  }

  private void StartModCreating(ModInfo modInfo, bool isUpdating, string steamId = "")
  {
    try
    {
      if (!isUpdating)
      {
        if (!SteamManager.Initialized)
          return;
        this.handle = SteamUGC.CreateItem(SteamUtils.GetAppID(), EWorkshopFileType.k_EWorkshopFileTypeFirst);
        this.callResult.Set(this.handle);
      }
      else
        this.LoadMod(new PublishedFileId_t(ulong.Parse(steamId)));
    }
    catch (Exception ex)
    {
      this.currentHandler.uploadStatus = ModUploadManager.ModUploadHandler.UploadStatus.Error;
      this.currentHandler.error = ex.ToString();
    }
  }

  private void LoadMod(PublishedFileId_t mod_id)
  {
    if (!SteamManager.Initialized)
      return;
    UGCUpdateHandle_t handle = SteamUGC.StartItemUpdate(SteamUtils.GetAppID(), mod_id);
    SteamUGC.SetItemUpdateLanguage(handle, "english");
    SteamUGC.SetItemTitle(handle, this.currentHandler.modInfo.displayedName);
    SteamUGC.SetItemDescription(handle, this.currentHandler.modInfo.description);
    SteamUGC.SetItemPreview(handle, Path.Combine(this.currentHandler.path, "icon.png"));
    SteamUGC.SetItemContent(handle, this.currentHandler.path);
    this.callResult_update.Set(SteamUGC.SubmitItemUpdate(handle, ""));
  }

  public class ModUploadHandler
  {
    public string error = string.Empty;
    public ModUploadManager.ModUploadHandler.UploadStatus uploadStatus;
    public ModInfo modInfo;
    public string path = string.Empty;
    public string steamId = string.Empty;

    public enum UploadStatus
    {
      Started,
      Uploaded,
      Error,
    }
  }
}
