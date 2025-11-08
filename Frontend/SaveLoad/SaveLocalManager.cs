using System;
using UnityEngine;

#nullable disable
namespace Frontend.SaveLoad;

public class SaveLocalManager : MonoBehaviour
{
  [SerializeField]
  private SaveLoadWindowManager manager;
  public Guid guid = Guid.Empty;

  public void Select() => this.manager.SelectSave(this.guid);

  public void Delete() => this.manager.DeleteSave(this.guid);
}
