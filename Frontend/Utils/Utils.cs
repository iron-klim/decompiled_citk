using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Frontend.Utils;

public static class Utils
{
  public static void PopulateList(List<GameObject> list, int count)
  {
    while (list.Count < count)
      list.Add(Object.Instantiate<GameObject>(list[0], list[0].transform.localPosition, Quaternion.identity, list[0].transform.parent));
  }
}
