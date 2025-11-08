using Backend.Interfaces;
using Steamworks;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Backend.Managers.Steam;

public class SteamDropItemCaller : MonoBehaviour, IInitializable
{
  private float timeToNextCheck;

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    SteamDropItemCaller steamDropItemCaller = this;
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
    Object.DontDestroyOnLoad((Object) steamDropItemCaller.gameObject);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private void Update()
  {
    this.timeToNextCheck += Time.deltaTime;
    if ((double) this.timeToNextCheck < 60.0)
      return;
    this.timeToNextCheck = 0.0f;
    this.Drop();
  }

  private void Drop()
  {
    if (!SteamManager.Initialized)
      return;
    SteamInventoryResult_t pResultHandle;
    int message = SteamInventory.TriggerItemDrop(out pResultHandle, new SteamItemDef_t(1)) ? 1 : 0;
    SteamInventory.DestroyResult(pResultHandle);
    Debug.Log((object) (bool) message);
  }
}
