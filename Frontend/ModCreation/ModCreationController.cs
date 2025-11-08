using Backend.Managers;
using Backend.Managers.Steam;
using Backend.Mod;
using Backend.Mod.ModCreation;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.ModCreation;

public class ModCreationController : MonoBehaviour
{
  [SerializeField]
  private GameObject uploadButton;
  [SerializeField]
  private GameObject modInfoContent;
  [SerializeField]
  private GameObject modSteamIdLabel;
  [SerializeField]
  private TMP_InputField modPath;
  [SerializeField]
  private TMP_InputField modName;
  [SerializeField]
  private TMP_InputField modId;
  [SerializeField]
  private TMP_InputField modDesc;
  [SerializeField]
  private TMP_InputField modVer;
  [SerializeField]
  private TMP_InputField minModVer;
  [SerializeField]
  private TMP_InputField maxModVer;
  [SerializeField]
  private TMP_InputField modSteamId;
  [SerializeField]
  private Toggle modTypeTranslation;
  [SerializeField]
  private Toggle modTypeCSharp;
  [SerializeField]
  private Toggle modUploadingNew;
  [SerializeField]
  private Toggle modUploadingUpdate;
  private ModUploadManager.ModUploadHandler currentHandler;

  public void Repaint()
  {
    if (!SteamManager.Initialized || SteamManager.Instance.IsSteamDeck)
    {
      this.uploadButton.SetActive(false);
      this.modInfoContent.SetActive(false);
    }
    else
    {
      this.uploadButton.SetActive(true);
      this.modInfoContent.SetActive(true);
      this.modSteamIdLabel.gameObject.SetActive(this.modUploadingUpdate.isOn);
      this.modSteamId.gameObject.SetActive(this.modUploadingUpdate.isOn);
    }
  }

  private void Start()
  {
    if (!SteamManager.Initialized || SteamManager.Instance.IsSteamDeck)
      MessageManager.inst.AddMessage(new MessageManager.Message()
      {
        buttonsNumber = 1,
        firstButtonText = "OK",
        messageText = LanguageManager.inst["mod_creation", "mod_can_not_be_created_on_this_platform"]
      });
    this.Repaint();
  }

  private IEnumerator WaitForTheHandlerToFinish()
  {
    while (this.currentHandler.uploadStatus == ModUploadManager.ModUploadHandler.UploadStatus.Started)
      yield return (object) 0;
    if (this.currentHandler.uploadStatus == ModUploadManager.ModUploadHandler.UploadStatus.Error)
      MessageManager.inst.AddMessage(new MessageManager.Message()
      {
        firstButtonText = "OK",
        buttonsNumber = 1,
        messageText = string.Format(LanguageManager.inst["mod_creation", "mod_not_uploaded"], (object) this.currentHandler.error)
      });
    else
      MessageManager.inst.AddMessage(new MessageManager.Message()
      {
        firstButtonText = "OK",
        buttonsNumber = 1,
        messageText = string.Format(LanguageManager.inst["mod_creation", "mod_uploaded"], (object) this.currentHandler.steamId)
      });
  }

  public void UploadMod()
  {
    ModInfo modInfo = new ModInfo();
    modInfo.id = this.modId.text;
    modInfo.displayedName = this.modName.text;
    modInfo.description = this.modDesc.text;
    if (!string.IsNullOrWhiteSpace(this.modVer.text))
    {
      modInfo.version = this.modVer.text;
    }
    else
    {
      if (!string.IsNullOrWhiteSpace(this.minModVer.text))
        modInfo.minVersion = this.minModVer.text;
      if (!string.IsNullOrWhiteSpace(this.maxModVer.text))
        modInfo.maxVersion = this.maxModVer.text;
    }
    modInfo.modType = this.modTypeTranslation.isOn ? ModInfo.ModType.Translation : ModInfo.ModType.CSharp;
    Dictionary<string, string> dictionary = ModValidatorUtils.ValidateNewMod(modInfo, this.modPath.text);
    if (dictionary.Count > 0)
    {
      StringBuilder stringBuilder = new StringBuilder();
      stringBuilder.AppendLine(LanguageManager.inst["mod_creation", "errors_found"]);
      foreach (string str in dictionary.Values)
        stringBuilder.AppendLine(str);
      MessageManager.inst.AddMessage(new MessageManager.Message()
      {
        buttonsNumber = 1,
        firstButtonText = "OK",
        messageText = stringBuilder.ToString()
      });
    }
    else
    {
      ModCreationUtils.WriteModInfo(modInfo, this.modPath.text);
      this.currentHandler = !this.modUploadingUpdate.isOn ? ModUploadManager.inst.ProcessModUpload(modInfo, this.modPath.text) : ModUploadManager.inst.ProcessModUpload(modInfo, this.modPath.text, true, this.modSteamId.text);
      this.StartCoroutine(this.WaitForTheHandlerToFinish());
    }
  }
}
