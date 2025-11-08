using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

#nullable disable
namespace Backend.Gamedesign.Utils.ConditionsFormatter;

public class ConditionsFormatter
{
  private readonly Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator mainCondition;
  private List<(bool, string)> conditions = new List<(bool, string)>();
  private readonly string noColorCode;
  private readonly string yesColorCode;

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter StartCreation(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator mainCondition,
    string noColorCode = "#EA6144",
    string yesColorCode = "#006400")
  {
    return new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter(mainCondition, noColorCode, yesColorCode);
  }

  private ConditionsFormatter(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator mainCondition,
    string noColorCode,
    string yesColorCode)
  {
    this.mainCondition = mainCondition;
    this.yesColorCode = yesColorCode;
    this.noColorCode = noColorCode;
  }

  public bool HasConditions => this.conditions.Count > 0;

  public Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCondition(
    string text,
    bool status)
  {
    this.conditions.Add((status, text));
    return this;
  }

  public (bool, string) Finalize(bool addEmptyLine = false)
  {
    bool flag = this.mainCondition == Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR ? this.conditions.Any<(bool, string)>((Func<(bool, string), bool>) (cond => cond.Item1)) : this.conditions.All<(bool, string)>((Func<(bool, string), bool>) (cond => cond.Item1));
    StringBuilder stringBuilder = new StringBuilder();
    if (this.mainCondition != Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AndNoText)
      stringBuilder.AppendLine($"<color=blue>{LanguageManager.inst["text_formatting", this.mainCondition.ToString()]}</color>");
    foreach ((bool, string) condition in this.conditions)
    {
      stringBuilder.Append($"- <color={(condition.Item1 ? this.yesColorCode : this.noColorCode)}>");
      stringBuilder.Append(condition.Item2);
      stringBuilder.AppendLine("</color>");
    }
    if (addEmptyLine)
      stringBuilder.AppendLine();
    return (flag, stringBuilder.ToString());
  }

  public enum MainConditionOperator
  {
    OR,
    AND,
    AndNoText,
  }

  public enum СomparisonOperator
  {
    Equal,
    NotEqual,
    Less,
    Greater,
    LessOE,
    GreaterOE,
  }
}
