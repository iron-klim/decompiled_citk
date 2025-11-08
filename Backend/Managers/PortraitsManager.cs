using Backend.Gamedesign;
using Backend.Interfaces;
using Frontend.SceneLoadManagement;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

#nullable disable
namespace Backend.Managers;

public class PortraitsManager : MonoBehaviour, IInitializable
{
  public static PortraitsManager inst;
  private bool isLoaded;
  private string currentAltasName = "";
  private int offset;
  [SerializeField]
  private int count;
  private Sprite[] portraits = new Sprite[400];

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    PortraitsManager portraitsManager = this;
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
    PortraitsManager.inst = portraitsManager;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) portraitsManager.gameObject);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void LoadPortraits(GameScenario.PortraitsInfo portraitsInfo)
  {
    this.StartCoroutine(this.LoadPortraitsAsync(portraitsInfo));
  }

  public void UnLoadPortraits()
  {
    if (!this.isLoaded)
      return;
    this.isLoaded = false;
    for (int index = 0; index < this.portraits.Length; ++index)
    {
      if ((UnityEngine.Object) this.portraits[index] != (UnityEngine.Object) null)
      {
        Addressables.Release<Sprite>(this.portraits[index]);
        this.portraits[index] = (Sprite) null;
      }
    }
  }

  private IEnumerator LoadPortraitsAsync(GameScenario.PortraitsInfo portraitsInfo)
  {
    if (portraitsInfo.atlasName == this.currentAltasName && this.count == portraitsInfo.count && this.offset == portraitsInfo.firstIndex)
    {
      yield return (object) new WaitForEndOfFrame();
      yield return (object) null;
      ((ICallBackReceiver) SceneLoadManager.inst).CallBack(1);
    }
    else
    {
      this.UnLoadPortraits();
      for (int i = 0; i < portraitsInfo.count; ++i)
      {
        AsyncOperationHandle<Sprite> handler = Addressables.LoadAssetAsync<Sprite>((object) $"{portraitsInfo.atlasName}[pol{portraitsInfo.firstIndex + i:D3}]");
        yield return (object) handler;
        this.portraits[i] = handler.Result;
        handler = new AsyncOperationHandle<Sprite>();
      }
      this.isLoaded = true;
      this.offset = portraitsInfo.firstIndex;
      this.count = portraitsInfo.count;
      this.currentAltasName = portraitsInfo.atlasName;
      yield return (object) null;
      ((ICallBackReceiver) SceneLoadManager.inst).CallBack(1);
    }
  }

  public Sprite GetPortrait(GameState gameState, Characters character)
  {
    CharacterInfo character1 = gameState.characters[character];
    if (character1.customCharacterInfo != null)
      return PlayerCustomImagesManager.inst.GetSpriteByNumber(character1.customCharacterInfo.pictureNumber);
    int index = (int) (character - this.offset);
    return index >= 0 && index < this.count ? this.portraits[index] : throw new ArgumentOutOfRangeException($"Портрет {(int) character} не загружен, но был запрошен");
  }
}
