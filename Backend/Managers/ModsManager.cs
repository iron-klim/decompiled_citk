using Backend.Interfaces;
using Backend.Managers.Steam;
using Backend.Mod;
using Backend.OtherUtils;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Networking;

#nullable disable
namespace Backend.Managers;

public class ModsManager : MonoBehaviour, IInitializable
{
  private const string modsPreferencesKey = "modsPrefsList";
  private Dictionary<string, ModsManager.ModEntry> availableMods = new Dictionary<string, ModsManager.ModEntry>();
  private readonly JsonSerializerSettings jsonSettings = new JsonSerializerSettings()
  {
    TypeNameHandling = TypeNameHandling.Auto,
    Converters = (IList<JsonConverter>) new List<JsonConverter>()
    {
      (JsonConverter) new StringEnumConverter()
    }
  };
  public static ModsManager inst;
  private CallResult<SteamUGCQueryCompleted_t> OnSteamUGCQueryCompletedCallResult;
  private UGCQueryHandle_t queryHandle_T;
  private uint page = 1;
  private long totalPages = -1;
  private bool needToProccess;
  private bool isCodeModLoaded;
  private bool isTranslationModLoaded;
  private List<ModsManager.ListedMod> lastModsStatus = new List<ModsManager.ListedMod>();
  private List<ModsManager.ListedMod> tempModsStatus = new List<ModsManager.ListedMod>();

  private bool CompareVersions(string modVersion, string minModVersion, string maxModVersion)
  {
    if (!string.IsNullOrEmpty(modVersion))
      return VersionManager.inst.Version == modVersion;
    if (string.IsNullOrEmpty(minModVersion) && string.IsNullOrEmpty(maxModVersion))
      return true;
    int[] versionParts = VersionManager.inst.VersionParts;
    int[] result1;
    int[] result2;
    return (string.IsNullOrEmpty(minModVersion) || VersionUtils.TryParseVersion(out result1, minModVersion) && VersionUtils.CompareVersionArrays(versionParts, result1) >= 0) && (string.IsNullOrEmpty(maxModVersion) || VersionUtils.TryParseVersion(out result2, maxModVersion) && VersionUtils.CompareVersionArrays(versionParts, result2) <= 0);
  }

  private IEnumerator LoadImageFromDisc(string pathToImage, Action<Sprite> onSuccess)
  {
    using (UnityWebRequest requ = UnityWebRequestTexture.GetTexture("file:///" + pathToImage, true))
    {
      requ.timeout = 5;
      yield return (object) requ.SendWebRequest();
      if (requ.result != UnityWebRequest.Result.Success)
      {
        Debug.Log((object) ("Mod icon loading error: " + requ.error));
      }
      else
      {
        Texture2D content = DownloadHandlerTexture.GetContent(requ);
        onSuccess(Sprite.Create(content, new Rect(Vector2.zero, new Vector2((float) content.width, (float) content.height)), Vector2.one * 0.5f));
      }
    }
  }

  private void LoadModByPath(string potentialModFolder)
  {
    FileInfo fileInfo = new FileInfo(Path.Combine(potentialModFolder, "info.json"));
    if (!fileInfo.Exists)
      return;
    try
    {
      ModInfo modInfo = JsonConvert.DeserializeObject<ModInfo>(File.ReadAllText(fileInfo.FullName), this.jsonSettings);
      if (!this.CompareVersions(modInfo.version, modInfo.minVersion, modInfo.maxVersion))
        return;
      this.availableMods.Add(modInfo.id, new ModsManager.ModEntry()
      {
        modInfo = modInfo,
        pathToModFolder = potentialModFolder,
        icon = (Sprite) null,
        id = modInfo.id
      });
      this.StartCoroutine(this.LoadImageFromDisc(Path.Combine(potentialModFolder, "icon.png"), (Action<Sprite>) (loaded => this.availableMods[modInfo.id].icon = loaded)));
    }
    catch (Exception ex)
    {
      MessageManager.inst.AddMessage(new MessageManager.Message()
      {
        messageText = string.Format(LanguageManager.inst["system", "error_while_loading_mods_list"], (object) ex),
        firstButtonText = "OK",
        buttonsNumber = 1
      });
    }
  }

  private void LoadAllPhysicalModsInfo()
  {
    foreach (string enumerateDirectory in Directory.EnumerateDirectories(Path.Combine(Application.persistentDataPath, "mods")))
      this.LoadModByPath(enumerateDirectory);
  }

  private IEnumerator LoadAllSteamModsInfo()
  {
    if (SteamManager.Initialized)
    {
      this.needToProccess = true;
      this.ProcessModsFromSteam();
      while (this.needToProccess)
        yield return (object) 0;
    }
  }

  private void ProcessModsFromSteam()
  {
    try
    {
      this.OnSteamUGCQueryCompletedCallResult = CallResult<SteamUGCQueryCompleted_t>.Create(new CallResult<SteamUGCQueryCompleted_t>.APIDispatchDelegate(this.OnSteamUGCQueryCompleted));
      this.queryHandle_T = SteamUGC.CreateQueryUserUGCRequest(SteamUser.GetSteamID().GetAccountID(), EUserUGCList.k_EUserUGCList_Subscribed, EUGCMatchingUGCType.k_EUGCMatchingUGCType_Items, EUserUGCListSortOrder.k_EUserUGCListSortOrder_TitleAsc, SteamUtils.GetAppID(), SteamUtils.GetAppID(), this.page);
      this.OnSteamUGCQueryCompletedCallResult.Set(SteamUGC.SendQueryUGCRequest(this.queryHandle_T));
    }
    catch
    {
      Debug.LogError((object) "ModsInformationLoadingError");
    }
  }

  private void AddSteamModsFromOnePage(SteamUGCQueryCompleted_t pCallback)
  {
    for (uint index = 0; index < pCallback.m_unNumResultsReturned; ++index)
    {
      SteamUGCDetails_t pDetails;
      string pchFolder;
      if (SteamUGC.GetQueryUGCResult(pCallback.m_handle, index, out pDetails) && SteamUGC.GetItemInstallInfo(pDetails.m_nPublishedFileId, out ulong _, out pchFolder, (uint) byte.MaxValue, out uint _))
        this.LoadModByPath(pchFolder);
    }
  }

  private void OnSteamUGCQueryCompleted(SteamUGCQueryCompleted_t pCallback, bool bIOFailure)
  {
    this.AddSteamModsFromOnePage(pCallback);
    if (this.totalPages == -1L)
      this.totalPages = (long) (pCallback.m_unTotalMatchingResults / 50U) + (pCallback.m_unTotalMatchingResults % 50U > 0U ? 1L : 0L);
    if ((long) this.page < this.totalPages)
    {
      ++this.page;
      this.ProcessModsFromSteam();
    }
    else
      this.needToProccess = false;
  }

  public bool IsTranslationModLoaded => this.isTranslationModLoaded;

  public bool IsCodeModLoaded => this.isCodeModLoaded;

  public IEnumerable<ModsManager.ListedMod> ModsList
  {
    get => (IEnumerable<ModsManager.ListedMod>) this.tempModsStatus;
  }

  public ModsManager.ModEntry GetModInfo(string id)
  {
    ModsManager.ModEntry modInfo;
    if (this.availableMods.TryGetValue(id, out modInfo))
      return modInfo;
    Debug.LogError((object) $"Mod with id {id} not found in available mods list.");
    return (ModsManager.ModEntry) null;
  }

  public void ChangeModStatus(string modId, bool isLoaded)
  {
    ModsManager.ListedMod listedMod = this.tempModsStatus.FirstOrDefault<ModsManager.ListedMod>((Func<ModsManager.ListedMod, bool>) (x => x.id == modId));
    if (listedMod == null)
      return;
    listedMod.isLoaded = isLoaded;
  }

  public void ChangeModPosition(string modId, bool isUp)
  {
    ModsManager.ListedMod listedMod = this.tempModsStatus.FirstOrDefault<ModsManager.ListedMod>((Func<ModsManager.ListedMod, bool>) (x => x.id == modId));
    if (listedMod == null)
      return;
    int index = this.tempModsStatus.IndexOf(listedMod);
    if (isUp && index > 0)
    {
      this.tempModsStatus.RemoveAt(index);
      this.tempModsStatus.Insert(index - 1, listedMod);
    }
    else
    {
      if (isUp || index >= this.tempModsStatus.Count - 1)
        return;
      this.tempModsStatus.RemoveAt(index);
      this.tempModsStatus.Insert(index + 1, listedMod);
    }
  }

  private bool IsModListChanged()
  {
    return !this.lastModsStatus.Where<ModsManager.ListedMod>((Func<ModsManager.ListedMod, bool>) (x => x.isLoaded)).Select<ModsManager.ListedMod, string>((Func<ModsManager.ListedMod, string>) (x => x.id)).ToList<string>().SequenceEqual<string>((IEnumerable<string>) this.tempModsStatus.Where<ModsManager.ListedMod>((Func<ModsManager.ListedMod, bool>) (x => x.isLoaded)).Select<ModsManager.ListedMod, string>((Func<ModsManager.ListedMod, string>) (x => x.id)).ToList<string>());
  }

  public void ApplyNewModsList()
  {
    if (this.IsModListChanged())
      MessageManager.inst.AddMessage(new MessageManager.Message()
      {
        firstButtonText = LanguageManager.inst["system", "OK"],
        messageText = LanguageManager.inst["system", "changes_will_be_made_after_restart"],
        buttonsNumber = 1
      });
    this.lastModsStatus = this.tempModsStatus.Select<ModsManager.ListedMod, ModsManager.ListedMod>((Func<ModsManager.ListedMod, ModsManager.ListedMod>) (x => new ModsManager.ListedMod()
    {
      id = x.id,
      isLoaded = x.isLoaded
    })).ToList<ModsManager.ListedMod>();
    this.WriteCurrentModsList();
  }

  public void ResetModsList() => this.tempModsStatus = this.lastModsStatus;

  private void LoadTranslationMod(ModsManager.ModEntry modEntry)
  {
    LanguageManager.inst.ParseGameTextFromXMLString(File.ReadAllText(Path.Combine(modEntry.pathToModFolder, "text.xml")));
  }

  private void LoadCSharpMod(ModsManager.ModEntry modEntry)
  {
    TypeInfo typeInfo = Assembly.LoadFrom(Path.Combine(modEntry.pathToModFolder, "code.dll")).DefinedTypes.FirstOrDefault<TypeInfo>((Func<TypeInfo, bool>) (type => type.IsDefined(typeof (ModEntryPointAttribute))));
    if ((Type) typeInfo == (Type) null)
      throw new Exception("Can not load the mod, no entry class found. Please, decorate the entry class with ModEntryPointAttribute");
    MethodInfo methodInfo = typeInfo.DeclaredMethods.FirstOrDefault<MethodInfo>((Func<MethodInfo, bool>) (method => method.IsDefined(typeof (ModEntryPointAttribute))));
    if (methodInfo == (MethodInfo) null)
      throw new Exception($"Can not load the mod, no entry method in {typeInfo.Name} found. Please, decorate the entry method with ModEntryPointAttribute");
    if (!methodInfo.IsStatic)
      throw new Exception($"Entry method {methodInfo.Name} is not static. In order to load the mod this method should be static.");
    methodInfo.Invoke((object) null, (object[]) null);
  }

  private void LoadMod(string modId)
  {
    if (this.availableMods[modId].modInfo.modType == ModInfo.ModType.Translation)
    {
      this.LoadTranslationMod(this.availableMods[modId]);
      this.isTranslationModLoaded = true;
    }
    else
    {
      this.LoadCSharpMod(this.availableMods[modId]);
      this.isCodeModLoaded = true;
    }
  }

  private void LoadAllMods()
  {
    try
    {
      foreach (string str in this.lastModsStatus.Where<ModsManager.ListedMod>((Func<ModsManager.ListedMod, bool>) (x => x.isLoaded)).Select<ModsManager.ListedMod, string>((Func<ModsManager.ListedMod, string>) (x => x.id)))
      {
        if (!this.availableMods.ContainsKey(str))
          throw new Exception($"Mod with id {str} not found in available mods list.");
        this.LoadMod(str);
      }
    }
    catch (Exception ex)
    {
      this.DisableAllMods();
      Debug.LogError((object) $"Error while loading mods: {ex}");
    }
  }

  private void DisableAllMods()
  {
    foreach (ModsManager.ListedMod tempModsStatu in this.tempModsStatus)
      tempModsStatu.isLoaded = false;
    this.lastModsStatus = this.tempModsStatus.Select<ModsManager.ListedMod, ModsManager.ListedMod>((Func<ModsManager.ListedMod, ModsManager.ListedMod>) (x => new ModsManager.ListedMod()
    {
      id = x.id,
      isLoaded = x.isLoaded
    })).ToList<ModsManager.ListedMod>();
    this.WriteCurrentModsList();
  }

  private void WriteCurrentModsList()
  {
    PlayerPrefs.SetString("modsPrefsList", JsonConvert.SerializeObject((object) this.tempModsStatus, this.jsonSettings));
    PlayerPrefs.Save();
  }

  private void LoadModsList()
  {
    string str = PlayerPrefs.GetString("modsPrefsList", string.Empty);
    this.tempModsStatus = !string.IsNullOrEmpty(str) ? JsonConvert.DeserializeObject<List<ModsManager.ListedMod>>(str, this.jsonSettings) : new List<ModsManager.ListedMod>();
    IEnumerable<ModsManager.ListedMod> second = this.availableMods.Values.Where<ModsManager.ModEntry>((Func<ModsManager.ModEntry, bool>) (x => !this.tempModsStatus.Any<ModsManager.ListedMod>((Func<ModsManager.ListedMod, bool>) (y => y.id == x.id)))).Select<ModsManager.ModEntry, ModsManager.ListedMod>((Func<ModsManager.ModEntry, ModsManager.ListedMod>) (m => new ModsManager.ListedMod()
    {
      id = m.id,
      isLoaded = false
    }));
    this.tempModsStatus = this.tempModsStatus.Where<ModsManager.ListedMod>((Func<ModsManager.ListedMod, bool>) (x => this.availableMods.ContainsKey(x.id))).Concat<ModsManager.ListedMod>(second).ToList<ModsManager.ListedMod>();
    this.lastModsStatus = this.tempModsStatus.Select<ModsManager.ListedMod, ModsManager.ListedMod>((Func<ModsManager.ListedMod, ModsManager.ListedMod>) (x => new ModsManager.ListedMod()
    {
      id = x.id,
      isLoaded = x.isLoaded
    })).ToList<ModsManager.ListedMod>();
  }

  IEnumerator IInitializable.Initialize()
  {
    ModsManager modsManager = this;
    ModsManager.inst = modsManager;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) modsManager.gameObject);
    if (!Directory.Exists(Path.Combine(Application.persistentDataPath, "mods")))
      Directory.CreateDirectory(Path.Combine(Application.persistentDataPath, "mods"));
    modsManager.LoadAllPhysicalModsInfo();
    yield return (object) modsManager.StartCoroutine(modsManager.LoadAllSteamModsInfo());
    modsManager.LoadModsList();
    modsManager.WriteCurrentModsList();
    modsManager.LoadAllMods();
  }

  public class ModEntry
  {
    public string id;
    public ModInfo modInfo;
    public string pathToModFolder;
    public Sprite icon;
  }

  [Serializable]
  public class ListedMod
  {
    public string id;
    public bool isLoaded;
  }
}
