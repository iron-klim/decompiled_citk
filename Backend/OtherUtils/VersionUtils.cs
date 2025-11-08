using System;

#nullable disable
namespace Backend.OtherUtils;

public static class VersionUtils
{
  public static bool TryParseVersion(out int[] result, string version, int? targetLength = null)
  {
    string[] strArray = version.Split('.', StringSplitOptions.None);
    if (!targetLength.HasValue)
      targetLength = new int?(strArray.Length);
    result = new int[targetLength.Value];
    int index = 0;
    while (true)
    {
      int num = index;
      int? nullable = targetLength;
      int valueOrDefault = nullable.GetValueOrDefault();
      if (num < valueOrDefault & nullable.HasValue)
      {
        if (index < strArray.Length)
        {
          if (!int.TryParse(strArray[index], out result[index]))
            break;
        }
        else
          result[index] = 0;
        ++index;
      }
      else
        goto label_9;
    }
    return false;
label_9:
    return true;
  }

  public static int CompareVersionArrays(int[] v1, int[] v2)
  {
    int num1 = Math.Max(v1.Length, v2.Length);
    for (int index = 0; index < num1; ++index)
    {
      int num2 = index < v1.Length ? v1[index] : 0;
      int num3 = index < v2.Length ? v2[index] : 0;
      if (num2 < num3)
        return -1;
      if (num2 > num3)
        return 1;
    }
    return 0;
  }
}
