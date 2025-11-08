using Backend.Interfaces;
using Backend.Managers.Steam;
using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

#nullable disable
namespace Backend.Managers;

public class PlayerCustomImagesManager : MonoBehaviour, IInitializable
{
  private Callback<SteamInventoryResultReady_t> m_SteamInventoryResultReady;
  private SteamInventoryResult_t m_SteamInventoryResult;
  private bool itemsAreLoaded;
  private bool webConnectionFailed;
  private Dictionary<int, Sprite> sprites = new Dictionary<int, Sprite>();
  public static PlayerCustomImagesManager inst;

  private void OnSteamInventoryResultReady(SteamInventoryResultReady_t pCallback)
  {
    this.m_SteamInventoryResult = pCallback.m_handle;
    this.itemsAreLoaded = true;
  }

  public static string CustomCharsPath
  {
    get => Path.Combine(Application.persistentDataPath, "custom_chars");
  }

  private static string CachedSteamCharsPath
  {
    get => Path.Combine(Application.persistentDataPath, "cached_chars");
  }

  public Sprite GetSpriteByNumber(int number)
  {
    return !this.sprites.ContainsKey(number) ? (Sprite) null : this.sprites[number];
  }

  public IEnumerable<int> GetAvailableIds => this.sprites.Keys.Append<int>(-1);

  IEnumerator IInitializable.Initialize()
  {
    PlayerCustomImagesManager customImagesManager = this;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) customImagesManager.gameObject);
    PlayerCustomImagesManager.inst = customImagesManager;
    customImagesManager.EnsureDirectoryExists(PlayerCustomImagesManager.CustomCharsPath);
    customImagesManager.EnsureDirectoryExists(PlayerCustomImagesManager.CachedSteamCharsPath);
    yield return (object) customImagesManager.StartCoroutine(customImagesManager.LoadPortraitsFromDisk());
    yield return (object) customImagesManager.StartCoroutine(customImagesManager.LoadPortraitsFromSteamInventory());
  }

  private void EnsureDirectoryExists(string path)
  {
    DirectoryInfo directoryInfo = new DirectoryInfo(path);
    if (directoryInfo.Exists)
      return;
    directoryInfo.Create();
  }

  private IEnumerator LoadPortraitsFromDisk()
  {
    PlayerCustomImagesManager customImagesManager = this;
    IEnumerable<FileInfo> fileInfos = new DirectoryInfo(PlayerCustomImagesManager.CustomCharsPath).EnumerateFiles("*.png").Where<FileInfo>((Func<FileInfo, bool>) (file => file.Length <= 524288L /*0x080000*/)).OrderBy<FileInfo, string>((Func<FileInfo, string>) (file => file.Name)).Take<FileInfo>(10);
    int currentId = -2;
    foreach (FileInfo fileInfo in fileInfos)
    {
      --currentId;
      yield return (object) customImagesManager.StartCoroutine(customImagesManager.AddTextureFromDisk(fileInfo.FullName, currentId));
    }
  }

  private IEnumerator LoadPortraitsFromSteamInventory()
  {
    PlayerCustomImagesManager customImagesManager = this;
    if (SteamManager.Initialized)
    {
      customImagesManager.m_SteamInventoryResultReady = Callback<SteamInventoryResultReady_t>.Create(new Callback<SteamInventoryResultReady_t>.DispatchDelegate(customImagesManager.OnSteamInventoryResultReady));
      if (SteamInventory.GetAllItems(out customImagesManager.m_SteamInventoryResult))
      {
        while (!customImagesManager.itemsAreLoaded)
          yield return (object) null;
        uint punOutItemsArraySize = 0;
        if (!SteamInventory.GetResultItems(customImagesManager.m_SteamInventoryResult, (SteamItemDetails_t[]) null, ref punOutItemsArraySize))
        {
          SteamInventory.DestroyResult(customImagesManager.m_SteamInventoryResult);
        }
        else
        {
          SteamItemDetails_t[] steamItemDetailsTArray = new SteamItemDetails_t[(int) punOutItemsArraySize];
          int num = SteamInventory.GetResultItems(customImagesManager.m_SteamInventoryResult, steamItemDetailsTArray, ref punOutItemsArraySize) ? 1 : 0;
          SteamInventory.DestroyResult(customImagesManager.m_SteamInventoryResult);
          if (num != 0)
          {
            foreach (int id in ((IEnumerable<SteamItemDetails_t>) steamItemDetailsTArray).Where<SteamItemDetails_t>((Func<SteamItemDetails_t, bool>) (item => item.m_unQuantity > (ushort) 0)).Select<SteamItemDetails_t, int>((Func<SteamItemDetails_t, int>) (item => item.m_iDefinition.m_SteamItemDef)).Distinct<int>())
            {
              uint punValueBufferSizeOut = 2048 /*0x0800*/;
              string pchValueBuffer;
              if (SteamInventory.GetItemDefinitionProperty(new SteamItemDef_t(id), "icon_url", out pchValueBuffer, ref punValueBufferSizeOut))
                yield return (object) customImagesManager.StartCoroutine(customImagesManager.AddTextureFromWeb(pchValueBuffer, id));
              if (customImagesManager.webConnectionFailed)
                break;
            }
          }
        }
      }
    }
  }

  private IEnumerator AddTextureFromDisk(string path, int id)
  {
    using (UnityWebRequest requ = UnityWebRequestTexture.GetTexture("file:///" + path, true))
    {
      requ.timeout = 5;
      yield return (object) requ.SendWebRequest();
      if (requ.result != UnityWebRequest.Result.Success)
      {
        Debug.Log((object) ("Custom image loading error: " + requ.error));
      }
      else
      {
        Texture2D content = DownloadHandlerTexture.GetContent(requ);
        this.sprites.Add(id, Sprite.Create(content, new Rect(Vector2.zero, new Vector2((float) content.width, (float) content.height)), Vector2.one * 0.5f));
      }
    }
  }

  private bool IfTextureCached(int id)
  {
    return File.Exists(Path.Combine(PlayerCustomImagesManager.CachedSteamCharsPath, $"{id}.png"));
  }

  private IEnumerator AddTextureFromCache(int id)
  {
    PlayerCustomImagesManager customImagesManager = this;
    if (!customImagesManager.IfTextureCached(id))
      Debug.LogError((object) "Trying to load texture from cache that doesn't exist");
    string path = Path.Combine(PlayerCustomImagesManager.CachedSteamCharsPath, $"{id}.png");
    yield return (object) customImagesManager.StartCoroutine(customImagesManager.AddTextureFromDisk(path, id));
    Debug.Log((object) $"Steam image loaded from cache: {path} with {id}");
  }

  private void CacheTexture(int id, Texture2D texture)
  {
    try
    {
      string path = Path.Combine(PlayerCustomImagesManager.CachedSteamCharsPath, $"{id}.png");
      if (File.Exists(path))
        File.Delete(path);
      File.WriteAllBytes(path, texture.EncodeToPNG());
      Debug.Log((object) $"Steam image cached: {path} with {id}");
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("Error caching texture: " + ex.Message));
    }
  }

  private IEnumerator AddTextureFromWeb(string path, int id)
  {
    PlayerCustomImagesManager customImagesManager = this;
    if (customImagesManager.IfTextureCached(id))
    {
      yield return (object) customImagesManager.StartCoroutine(customImagesManager.AddTextureFromCache(id));
    }
    else
    {
      using (UnityWebRequest requ = UnityWebRequestTexture.GetTexture(path, false))
      {
        requ.timeout = 5;
        yield return (object) requ.SendWebRequest();
        if (requ.result != UnityWebRequest.Result.Success)
        {
          Debug.Log((object) ("Steam image loading error: " + requ.error));
          customImagesManager.webConnectionFailed = true;
        }
        else
        {
          Texture2D content = DownloadHandlerTexture.GetContent(requ);
          customImagesManager.sprites.Add(id, Sprite.Create(content, new Rect(Vector2.zero, new Vector2((float) content.width, (float) content.height)), Vector2.one * 0.5f));
          customImagesManager.CacheTexture(id, content);
          Debug.Log((object) $"Steam image loaded and cached: {path} with id {id}");
        }
      }
    }
  }
}
