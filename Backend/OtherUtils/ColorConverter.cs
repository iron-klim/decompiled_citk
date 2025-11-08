using UnityEngine;

#nullable disable
namespace Backend.OtherUtils;

public static class ColorConverter
{
  public static Color FromTupleToColor(this (byte, byte, byte) tuple)
  {
    return (Color) new Color32(tuple.Item1, tuple.Item2, tuple.Item3, byte.MaxValue);
  }

  public static (byte, byte, byte) FromColorToTuple(this Color32 color)
  {
    return (color.r, color.g, color.b);
  }
}
