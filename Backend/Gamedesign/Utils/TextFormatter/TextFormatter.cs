using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

#nullable disable
namespace Backend.Gamedesign.Utils.TextFormatter;

public class TextFormatter
{
  private readonly StringBuilder stringBuilder = new StringBuilder();

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter StartCreation()
  {
    return new Backend.Gamedesign.Utils.TextFormatter.TextFormatter();
  }

  private TextFormatter()
  {
  }

  public Backend.Gamedesign.Utils.TextFormatter.TextFormatter Append(Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter)
  {
    this.stringBuilder.AppendLine(textFormatter.stringBuilder.ToString());
    return this;
  }

  public Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddLine(
    string text,
    string color = null,
    bool needParagraph = false,
    bool notNeedLine = false)
  {
    if (!string.IsNullOrEmpty(color))
      this.stringBuilder.Append($"<color={color}>");
    this.stringBuilder.Append(text);
    if (!string.IsNullOrEmpty(color))
      this.stringBuilder.Append("</color>");
    if (needParagraph)
      this.stringBuilder.Append(", ");
    else if (!notNeedLine)
      this.stringBuilder.AppendLine();
    return this;
  }

  public Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddEmptyLine()
  {
    this.stringBuilder.AppendLine();
    return this;
  }

  public bool HasFormattedTexts => this.stringBuilder.Length > 0;

  public string Finalize() => this.stringBuilder.ToString();

  public string NewFinalizeInColor()
  {
    string input = this.stringBuilder.ToString();
    List<string> stringList = new List<string>();
    List<Backend.Gamedesign.Utils.TextFormatter.TextFormatter.ColorBlock> currentGroup = new List<Backend.Gamedesign.Utils.TextFormatter.TextFormatter.ColorBlock>();
    foreach (Match match in new Regex("(<color=([^>]+)>([^<]+)</color>)|(.+?(?=<color=|$))", RegexOptions.Singleline).Matches(input))
    {
      if (match.Groups[1].Success)
      {
        string str1 = match.Groups[0].Value;
        string str2 = match.Groups[2].Value;
        bool flag1 = str2 == "#006400" || str2 == "#00e600";
        bool flag2 = str2 == "#FF0000";
        bool flag3 = str2 == "#C71585";
        if (flag1 | flag2 | flag3)
        {
          currentGroup.Add(new Backend.Gamedesign.Utils.TextFormatter.TextFormatter.ColorBlock()
          {
            Block = str1,
            ColorType = flag1 ? Backend.Gamedesign.Utils.TextFormatter.TextFormatter.ColorType.Green : (flag2 ? Backend.Gamedesign.Utils.TextFormatter.TextFormatter.ColorType.Red : Backend.Gamedesign.Utils.TextFormatter.TextFormatter.ColorType.Purple)
          });
        }
        else
        {
          this.ProcessCurrentGroup(currentGroup, stringList);
          stringList.Add(str1);
        }
      }
      else
      {
        string str = match.Groups[4].Value.Trim();
        if (!string.IsNullOrEmpty(str))
        {
          this.ProcessCurrentGroup(currentGroup, stringList);
          stringList.Add(str);
        }
      }
    }
    this.ProcessCurrentGroup(currentGroup, stringList);
    return string.Join(Environment.NewLine, (IEnumerable<string>) stringList);
  }

  private void ProcessCurrentGroup(
    List<Backend.Gamedesign.Utils.TextFormatter.TextFormatter.ColorBlock> currentGroup,
    List<string> resultParts)
  {
    if (currentGroup.Count == 0)
      return;
    IEnumerable<string> collection = currentGroup.OrderBy<Backend.Gamedesign.Utils.TextFormatter.TextFormatter.ColorBlock, Backend.Gamedesign.Utils.TextFormatter.TextFormatter.ColorType>((Func<Backend.Gamedesign.Utils.TextFormatter.TextFormatter.ColorBlock, Backend.Gamedesign.Utils.TextFormatter.TextFormatter.ColorType>) (cb => cb.ColorType)).Select<Backend.Gamedesign.Utils.TextFormatter.TextFormatter.ColorBlock, string>((Func<Backend.Gamedesign.Utils.TextFormatter.TextFormatter.ColorBlock, string>) (cb => cb.Block));
    resultParts.AddRange(collection);
    currentGroup.Clear();
  }

  public string FinalizeInColor()
  {
    string input = this.stringBuilder.ToString();
    List<string> collection1 = new List<string>();
    List<string> collection2 = new List<string>();
    List<string> collection3 = new List<string>();
    foreach (Match match in new Regex("<color=([^>]+)>([^<]+)</color>", RegexOptions.Singleline).Matches(input))
    {
      string str1 = match.Groups[1].Value;
      string str2 = match.Groups[2].Value;
      if (str1.Contains("#FF0000"))
        collection1.Add($"<color={str1}>{str2}</color>");
      else if (str1.Contains("#006400") || str1.Contains("#00e600"))
        collection2.Add($"<color={str1}>{str2}</color>");
      else if (str1.Contains("#C71585"))
        collection3.Add($"<color={str1}>{str2}</color>");
    }
    List<string> values = new List<string>();
    values.AddRange((IEnumerable<string>) collection2);
    values.AddRange((IEnumerable<string>) collection1);
    values.AddRange((IEnumerable<string>) collection3);
    return string.Join("\n", (IEnumerable<string>) values);
  }

  private class ColorBlock
  {
    public string Block { get; set; }

    public Backend.Gamedesign.Utils.TextFormatter.TextFormatter.ColorType ColorType { get; set; }
  }

  private enum ColorType
  {
    Green,
    Red,
    Purple,
  }
}
