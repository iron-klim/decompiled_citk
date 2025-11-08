using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Interfaces;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

#nullable disable
namespace Backend.Managers;

public class SaveLoadManager : MonoBehaviour, IInitializable
{
  private Dictionary<Guid, SaveLoadManager.SaveMeta> saves = new Dictionary<Guid, SaveLoadManager.SaveMeta>();
  public static SaveLoadManager inst;
  private string savesPath = string.Empty;
  private readonly JsonSerializerSettings jsonSettings = new JsonSerializerSettings()
  {
    TypeNameHandling = TypeNameHandling.Auto,
    Converters = (IList<JsonConverter>) new List<JsonConverter>()
    {
      (JsonConverter) new StringEnumConverter()
    }
  };

  public Dictionary<Guid, SaveLoadManager.SaveMeta>.ValueCollection Saves => this.saves.Values;

  public Dictionary<Guid, SaveLoadManager.SaveMeta>.KeyCollection SavesGuids => this.saves.Keys;

  private void DisplaySaveError(Exception e)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine(LanguageManager.inst["system", "save_error_long"]);
    stringBuilder.AppendLine();
    stringBuilder.Append(e.ToString());
    MessageManager.inst.AddMessage(new MessageManager.Message(stringBuilder.ToString(), LanguageManager.inst["system", "save_error"]));
    Debug.LogError((object) e);
  }

  private void CreateDirectoryIfNecessary()
  {
    if (Directory.Exists(this.savesPath))
      return;
    Directory.CreateDirectory(this.savesPath);
  }

  private void LoadSaves()
  {
    foreach (string enumerateFile in Directory.EnumerateFiles(this.savesPath, "*.citk2savemeta"))
    {
      try
      {
        using (FileStream fileStream = File.OpenRead(enumerateFile))
        {
          using (StreamReader streamReader = new StreamReader((Stream) fileStream))
          {
            SaveLoadManager.SaveMeta saveMeta = JsonConvert.DeserializeObject<SaveLoadManager.SaveMeta>(streamReader.ReadToEnd(), this.jsonSettings);
            if (saveMeta != null)
            {
              if (File.Exists(Path.Combine(this.savesPath, saveMeta.name + ".citk2save")))
                this.saves.Add(saveMeta.guid, saveMeta);
            }
          }
        }
      }
      catch (Exception ex)
      {
        this.DisplaySaveError(ex);
      }
    }
  }

  public void DeleteAll()
  {
    try
    {
      foreach (string enumerateFile in Directory.EnumerateFiles(this.savesPath, "*.citk2savemeta"))
        File.Delete(enumerateFile);
      foreach (string enumerateFile in Directory.EnumerateFiles(this.savesPath, "*.citk2save"))
        File.Delete(enumerateFile);
      this.saves.Clear();
    }
    catch (Exception ex)
    {
      this.DisplaySaveError(ex);
    }
  }

  public void Rename(Guid guid, string newName)
  {
    try
    {
      SaveLoadManager.SaveMeta save = this.saves[guid];
      File.Copy(Path.Combine(this.savesPath, save.name + ".citk2save"), Path.Combine(this.savesPath, newName + ".citk2save"));
      File.Delete(Path.Combine(this.savesPath, save.name + ".citk2savemeta"));
      File.Delete(Path.Combine(this.savesPath, save.name + ".citk2save"));
      save.name = newName;
      using (FileStream fileStream = File.Create(Path.Combine(this.savesPath, save.name + ".citk2savemeta")))
      {
        using (StreamWriter streamWriter = new StreamWriter((Stream) fileStream))
          streamWriter.Write(JsonConvert.SerializeObject((object) save, this.jsonSettings));
      }
    }
    catch (Exception ex)
    {
      this.DisplaySaveError(ex);
    }
  }

  public void Delete(Guid guid)
  {
    try
    {
      if (!this.saves.ContainsKey(guid))
        return;
      SaveLoadManager.SaveMeta save = this.saves[guid];
      File.Delete(Path.Combine(this.savesPath, save.name + ".citk2savemeta"));
      File.Delete(Path.Combine(this.savesPath, save.name + ".citk2save"));
      this.saves.Remove(guid);
    }
    catch (Exception ex)
    {
      this.DisplaySaveError(ex);
    }
  }

  public void QuickSave(GameState gameState)
  {
    KeyValuePair<Guid, SaveLoadManager.SaveMeta> keyValuePair;
    if (gameState.lastHeroMode && this.saves.ContainsKey(gameState.guid))
    {
      keyValuePair = this.saves.First<KeyValuePair<Guid, SaveLoadManager.SaveMeta>>((Func<KeyValuePair<Guid, SaveLoadManager.SaveMeta>, bool>) (save => save.Value.guid == gameState.guid));
      this.name = keyValuePair.Value.name;
      SaveLoadManager.inst.Delete(gameState.guid);
    }
    string saveName = $"Quicksave {PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter)} {gameState.date.ToString("dd.MM.yyyy")}";
    if (gameState.lastHeroMode)
      saveName = $"{saveName} {gameState.guid.ToString()}";
    if (this.saves.Any<KeyValuePair<Guid, SaveLoadManager.SaveMeta>>((Func<KeyValuePair<Guid, SaveLoadManager.SaveMeta>, bool>) (save => save.Value.name == saveName)))
    {
      keyValuePair = this.saves.First<KeyValuePair<Guid, SaveLoadManager.SaveMeta>>((Func<KeyValuePair<Guid, SaveLoadManager.SaveMeta>, bool>) (save => save.Value.name == saveName));
      this.Delete(keyValuePair.Key);
    }
    this.Save(gameState, saveName);
  }

  public GameState QuickLoad(GameState gameState)
  {
    return gameState.lastHeroMode ? (this.saves.ContainsKey(gameState.guid) ? this.LoadSave(gameState.guid) : (GameState) null) : (this.saves.Any<KeyValuePair<Guid, SaveLoadManager.SaveMeta>>() ? this.LoadSave(this.saves.OrderBy<KeyValuePair<Guid, SaveLoadManager.SaveMeta>, DateTime>((Func<KeyValuePair<Guid, SaveLoadManager.SaveMeta>, DateTime>) (save => save.Value.saveTime)).Last<KeyValuePair<Guid, SaveLoadManager.SaveMeta>>().Key) : (GameState) null);
  }

  public void Save(GameState gameState, string name)
  {
    try
    {
      SaveLoadManager.SaveMeta saveMeta = SaveLoadManager.SaveMeta.FromGameState(gameState, name);
      using (FileStream fileStream = File.Create(Path.Combine(this.savesPath, saveMeta.name + ".citk2savemeta")))
      {
        using (StreamWriter streamWriter = new StreamWriter((Stream) fileStream))
          streamWriter.Write(JsonConvert.SerializeObject((object) saveMeta, this.jsonSettings));
      }
      using (FileStream fileStream = File.Create(Path.Combine(this.savesPath, saveMeta.name + ".citk2save")))
      {
        using (StreamWriter streamWriter = new StreamWriter((Stream) fileStream))
          streamWriter.Write(JsonConvert.SerializeObject((object) gameState, this.jsonSettings));
      }
      this.saves.Add(saveMeta.guid, saveMeta);
    }
    catch (Exception ex)
    {
      this.DisplaySaveError(ex);
    }
  }

  public void Rewrite(Guid guid, GameState gameState)
  {
    string name = this.saves[guid].name;
    this.Delete(guid);
    this.Save(gameState, name);
  }

  public GameState LoadSave(Guid guid)
  {
    try
    {
      using (FileStream fileStream = File.OpenRead(Path.Combine(this.savesPath, this.saves[guid].name + ".citk2save")))
      {
        using (StreamReader streamReader = new StreamReader((Stream) fileStream))
          return JsonConvert.DeserializeObject<GameState>(streamReader.ReadToEnd(), this.jsonSettings);
      }
    }
    catch (Exception ex)
    {
      this.DisplaySaveError(ex);
      return (GameState) null;
    }
  }

  public SaveLoadManager.SaveMeta GetMetaData(Guid guid) => this.saves[guid];

  public bool CheckNameAvaliability(string name)
  {
    return !this.saves.Values.Any<SaveLoadManager.SaveMeta>((Func<SaveLoadManager.SaveMeta, bool>) (save => save.name == name));
  }

  public bool CheckNameCorrectness(string name) => Regex.IsMatch(name, "^[A-Za-z0-9]+$");

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    SaveLoadManager saveLoadManager = this;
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
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) saveLoadManager.gameObject);
    SaveLoadManager.inst = saveLoadManager;
    saveLoadManager.savesPath = Path.Combine(Application.persistentDataPath, "saved_games");
    saveLoadManager.CreateDirectoryIfNecessary();
    saveLoadManager.LoadSaves();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  [Serializable]
  public class SaveMeta
  {
    public int leftism;
    public int authoritarianism;
    public string name;
    public Guid guid;
    public bool lastHeroMode;
    public Characters character = Characters.CustomCharacter;
    public string customCharacterName;
    public Difficulty difficulty = Difficulty.Arcade;
    public DateTime saveTime = DateTime.MinValue;
    public DateTime gameTime = DateTime.MinValue;
    public string gameVersion = string.Empty;

    public static SaveLoadManager.SaveMeta FromGameState(GameState gameState, string name)
    {
      return new SaveLoadManager.SaveMeta()
      {
        name = name,
        gameVersion = VersionManager.inst.Version,
        lastHeroMode = gameState.lastHeroMode,
        difficulty = gameState.difficulty,
        character = gameState.gameCharacter,
        customCharacterName = gameState.gameCharacter == Characters.CustomCharacter ? gameState.characters[gameState.gameCharacter]?.customCharacterInfo?.politicName : (string) null,
        guid = gameState.lastHeroMode ? gameState.guid : Guid.NewGuid(),
        gameTime = gameState.date,
        saveTime = DateTime.Now,
        leftism = CountryUtils.GetPlayersLeftism(gameState, GameStateManager.inst.GameRules),
        authoritarianism = CountryUtils.GetPlayersAuthism(gameState, GameStateManager.inst.GameRules)
      };
    }
  }
}
