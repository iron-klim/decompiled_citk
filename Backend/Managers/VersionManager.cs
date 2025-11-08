using Backend.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Managers;

public class VersionManager : MonoBehaviour, IInitializable
{
  public static VersionManager inst;
  [SerializeField]
  private int[] versionParts;

  public string Version => string.Join<int>(".", (IEnumerable<int>) this.versionParts);

  public int[] VersionParts => this.versionParts;

  public bool IsCompatibleVersion(string version)
  {
    string[] strArray = version.Split('.', StringSplitOptions.None);
    string[] array = ((IEnumerable<int>) this.versionParts).Select<int, string>((Func<int, string>) (v => v.ToString())).ToArray<string>();
    if (this.versionParts.Length < 3 || strArray.Length < 3)
    {
      Debug.LogWarning((object) $"VersionManager: Invalid version format. Current: {this.Version}, Other: {version}");
      return false;
    }
    return array[0] == strArray[0] && array[1] == strArray[1] && array[2] == strArray[2];
  }

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    VersionManager versionManager = this;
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
    VersionManager.inst = versionManager;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) versionManager.gameObject);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }
}
