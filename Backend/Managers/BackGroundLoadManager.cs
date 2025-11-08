using Backend.Interfaces;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Backend.Managers;

public class BackGroundLoadManager : MonoBehaviour, IInitializable
{
  public static BackGroundLoadManager inst;
  [SerializeField]
  private int numberOfBackgrounds = 3;

  public Sprite Backgorund { private set; get; }

  IEnumerator IInitializable.Initialize()
  {
    BackGroundLoadManager groundLoadManager = this;
    Object.DontDestroyOnLoad((Object) groundLoadManager.gameObject);
    BackGroundLoadManager.inst = groundLoadManager;
    ResourceRequest loading = Resources.LoadAsync<Sprite>(groundLoadManager.GetRandomBackgroundPath());
    yield return (object) loading;
    groundLoadManager.Backgorund = loading.asset as Sprite;
    yield return (object) null;
  }

  public void ChangeBackground()
  {
    Resources.UnloadAsset((Object) this.Backgorund);
    this.Backgorund = (Sprite) null;
    this.Backgorund = Resources.Load<Sprite>(this.GetRandomBackgroundPath());
  }

  private string GetRandomBackgroundPath()
  {
    return $"backgorunds/{Random.Range(1, this.numberOfBackgrounds + 1)}";
  }
}
