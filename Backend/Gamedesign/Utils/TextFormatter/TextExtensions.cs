using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.DoctrinesSystem.Utils;
using Backend.Gamedesign.TechnologiesSystem.Technologies;
using Backend.Gamedesign.TechnologiesSystem.Utils;
using Backend.Gamedesign.WarButtonsSystem;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

#nullable disable
namespace Backend.Gamedesign.Utils.TextFormatter;

public static class TextExtensions
{
  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddEconomicalMutualExclusiveText(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    int type)
  {
    string str1 = $"<align=center><color=blue>{LanguageManager.inst["doctrines_window", "m_e"]}</color></align>";
    string text;
    switch (type)
    {
      case 0:
        string str2 = gameState.doctrines[DoctrineType.PricingPolicy].branch != AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.PricingPolicy].number == 0 ? "#FF0000" : "#006400";
        string str3 = string.Format("{0}\n<color={2}>{1}</color>", (object) str1, (object) DoctrineUtils.GetNeedDoctrineString(DoctrineType.PricingPolicy, AbstractDoctrine.DoctrineBranchType.Top, 1, true), (object) str2);
        string str4 = gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Top ? "#006400" : "#FF0000";
        text = string.Format("{0}\n<color={2}>{1}</color>", (object) str3, (object) DoctrineUtils.GetNeedDoctrineString(DoctrineType.TradePolicy, AbstractDoctrine.DoctrineBranchType.Top, 0, true), (object) str4);
        break;
      case 1:
        string str5 = gameState.doctrines[DoctrineType.PricingPolicy].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.PricingPolicy].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.PricingPolicy].number == 0 ? "#006400" : "#FF0000";
        string str6 = string.Format("{0}\n<color={2}>{1}</color>", (object) str1, (object) DoctrineUtils.GetNeedDoctrineString(DoctrineType.PricingPolicy, new DoctrineState[2]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Top,
            number = 0
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Central,
            number = 0
          }
        }), (object) str5);
        string str7 = gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.TradePolicy].number == 0 ? "#006400" : "#FF0000";
        text = string.Format("{0}\n<color={2}>{1}</color>", (object) str6, (object) DoctrineUtils.GetNeedDoctrineString(DoctrineType.TradePolicy, new DoctrineState[2]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Top,
            number = 0
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Central,
            number = 0
          }
        }), (object) str7);
        break;
      case 2:
        string str8 = gameState.doctrines[DoctrineType.PricingPolicy].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.PricingPolicy].branch == AbstractDoctrine.DoctrineBranchType.Bottom ? "#006400" : "#FF0000";
        string str9 = string.Format("{0}\n<color={2}>{1}</color>", (object) str1, (object) DoctrineUtils.GetNeedDoctrineString(DoctrineType.PricingPolicy, AbstractDoctrine.DoctrineBranchType.Central, 0, false), (object) str8);
        string str10 = gameState.doctrines[DoctrineType.TradePolicy].branch != AbstractDoctrine.DoctrineBranchType.Top ? "#006400" : "#FF0000";
        text = string.Format("{0}\n<color={2}>{1}</color>", (object) str9, (object) DoctrineUtils.GetNeedDoctrineString(DoctrineType.TradePolicy, AbstractDoctrine.DoctrineBranchType.Central, 0, false), (object) str10);
        break;
      default:
        string str11 = gameState.doctrines[DoctrineType.PricingPolicy].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.PricingPolicy].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.PricingPolicy].number == 0 ? "#006400" : "#FF0000";
        string str12 = string.Format("{0}\n<color={2}>{1}</color>", (object) str1, (object) DoctrineUtils.GetNeedDoctrineString(DoctrineType.PricingPolicy, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false), (object) str11);
        string str13 = gameState.doctrines[DoctrineType.TradePolicy].branch != AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.TradePolicy].number != 0 ? "#FF0000" : "#006400";
        text = string.Format("{0}\n<color={2}>{1}</color>", (object) str12, (object) DoctrineUtils.GetNeedDoctrineString(DoctrineType.TradePolicy, new DoctrineState[1]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Top,
            number = 0
          }
        }), (object) str13);
        break;
    }
    return textFormatter.AddLine(text);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddTradeMutualExclusiveText(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState)
  {
    string str1 = $"<align=center><color=blue>{LanguageManager.inst["doctrines_window", "m_e"]}</color></align>";
    string str2 = gameState.doctrines[DoctrineType.COMECON].branch != AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.COMECON].number <= 0 ? "#006400" : "#FF0000";
    string text = string.Format("{0}\n<color={2}>{1}</color>", (object) str1, (object) DoctrineUtils.GetNeedDoctrineString(DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Top, 0, false), (object) str2);
    return textFormatter.AddLine(text);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddReserveAction(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false,
    bool equal = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text;
    if (equal)
    {
      color = change_color ? "#00e600" : "#006400";
      text = string.Format(LanguageManager.inst["events", "events24Adds0"], (object) value);
    }
    else
      text = $"{LanguageManager.inst["statistic_values_names", "Reserve"]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddPoliticLevel(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Characters character,
    CharacterInfo.PoliticCharacteristic charecteristic,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{string.Format(LanguageManager.inst["conditions", "CharLevel"], (object) LanguageManager.inst["character_characteristics", charecteristic.ToString().ToLower() ?? ""])} {PoliticUtils.GetPoliticFullName(gameState, character)}: {value:+0.##;-0.##})";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddPoliticalPower(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "PoliticalPower"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddFactionPower(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Factions faction,
    bool UpOrDown,
    bool needParagraph = false)
  {
    string color = "#C71585";
    string text = string.Format(LanguageManager.inst["conditions", UpOrDown ? (DoctrineUtils.IsOneParty(gameState) ? "FactionPlus0" : "FactionPlus1") : (DoctrineUtils.IsOneParty(gameState) ? "FactionMinus0" : "FactionMinus1")], (object) HighCouncilUtils.GetCurrentFactionName(gameState, faction));
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddFactionPowerNum(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Factions faction,
    float value,
    bool needParagraph = false,
    bool politic = false)
  {
    string color = "#C71585";
    string text = $"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? "FactionsUpOneParty" : "FactionsUpManyParty"]} {HighCouncilUtils.GetCurrentFactionName(gameState, faction)}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddTwoFactionPowerNum(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Factions fac0,
    Factions fac1,
    bool needParagraph = false,
    bool politic = false)
  {
    string color = "#C71585";
    string text = $"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? (!politic ? "FactionsUpOneParty0" : "FactionPowerPlus2") : (!politic ? "FactionsUpOneParty0" : "FactionPowerPlus3")]} {HighCouncilUtils.GetCurrentFactionName(gameState, fac0)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac1)}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddThreeFactionPowerNum(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    bool needParagraph = false,
    bool politic = false)
  {
    string color = "#C71585";
    string text = $"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? (!politic ? "FactionsUpOneParty0" : "FactionPowerPlus2") : (!politic ? "FactionsUpOneParty0" : "FactionPowerPlus3")]} {HighCouncilUtils.GetCurrentFactionName(gameState, fac0)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac1)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac2)}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddFourFactionPowerNum(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    Factions fac3,
    bool needParagraph = false,
    bool politic = false)
  {
    string color = "#C71585";
    string text = $"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? (!politic ? "FactionsUpOneParty0" : "FactionPowerPlus2") : (!politic ? "FactionsUpOneParty0" : "FactionPowerPlus3")]} {HighCouncilUtils.GetCurrentFactionName(gameState, fac0)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac1)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac2)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac3)}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddFiveFactionPowerNum(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    Factions fac3,
    Factions fac4,
    bool needParagraph = false,
    bool politic = false)
  {
    string color = "#C71585";
    string text = $"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? (!politic ? "FactionsUpOneParty0" : "FactionPowerPlus2") : (!politic ? "FactionsUpOneParty0" : "FactionPowerPlus3")]} {HighCouncilUtils.GetCurrentFactionName(gameState, fac0)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac1)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac2)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac3)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac4)}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddSixFactionPowerNum(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    Factions fac3,
    Factions fac4,
    Factions fac5,
    bool needParagraph = false,
    bool politic = false)
  {
    string color = "#C71585";
    string text = $"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? (!politic ? "FactionsUpOneParty0" : "FactionPowerPlus2") : (!politic ? "FactionsUpOneParty0" : "FactionPowerPlus3")]} {HighCouncilUtils.GetCurrentFactionName(gameState, fac0)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac1)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac2)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac3)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac4)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac5)}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddFactionPoliticalPower(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Factions faction,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = "#C71585";
    string text = $"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? "FactionPoliticalPower0" : "FactionPoliticalPower1"]} {HighCouncilUtils.GetCurrentFactionName(gameState, faction)}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddTwoFactionPoliticalPower(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Factions fac1,
    Factions fac2,
    bool needParagraph = false)
  {
    string color = "#C71585";
    string text = $"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? "FactionPoliticalPower2" : "FactionPoliticalPower3"]} {HighCouncilUtils.GetCurrentFactionName(gameState, fac1)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac2)}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddFactionLoyal(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Factions faction,
    bool UpOrDown,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = UpOrDown ? "#006400" : "#FF0000";
    string text = string.Format(LanguageManager.inst["conditions", UpOrDown ? (DoctrineUtils.IsOneParty(gameState) ? "FactionLoyalPlus0" : "FactionLoyalPlus1") : (DoctrineUtils.IsOneParty(gameState) ? "FactionLoyalMinus0" : "FactionLoyalMinus1")], (object) HighCouncilUtils.GetCurrentFactionName(gameState, faction));
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddFactionLoyalNum(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Factions faction,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? "FactionLoyalPlusNum" : "FactionLoyalPlusNum1"]} {HighCouncilUtils.GetCurrentFactionName(gameState, faction)}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddTwoFactionLoyalNum(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Factions fac0,
    Factions fac1,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? "FactionLoyalPlus2" : "FactionLoyalPlus3"]} {HighCouncilUtils.GetCurrentFactionName(gameState, fac0)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac1)}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddThreeFactionLoyalNum(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? "FactionLoyalPlus2" : "FactionLoyalPlus3"]} {HighCouncilUtils.GetCurrentFactionName(gameState, fac0)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac1)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac2)}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddFourFactionLoyalNum(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    Factions fac3,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? "FactionLoyalPlus2" : "FactionLoyalPlus3"]} {HighCouncilUtils.GetCurrentFactionName(gameState, fac0)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac1)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac2)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac3)}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddFiveFactionLoyalNum(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    Factions fac3,
    Factions fac4,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? "FactionLoyalPlus2" : "FactionLoyalPlus3"]} {HighCouncilUtils.GetCurrentFactionName(gameState, fac0)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac1)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac2)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac3)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac4)}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddSixFactionLoyalNum(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    Factions fac3,
    Factions fac4,
    Factions fac5,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? "FactionLoyalPlus2" : "FactionLoyalPlus3"]} {HighCouncilUtils.GetCurrentFactionName(gameState, fac0)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac1)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac2)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac3)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac4)}, {HighCouncilUtils.GetCurrentFactionName(gameState, fac5)}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddMinisterLoyalty(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "MinistersLoyalty"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddMinisterPower(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false)
  {
    string color = "#C71585";
    string text = $"{LanguageManager.inst["conditions", "MinistersPower"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountriesTradeRels(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value > 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "RelationsCountryTrade"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddFactionLegal(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Factions faction,
    bool yes)
  {
    string color = yes ? "#006400" : "#FF0000";
    string text = string.Format(LanguageManager.inst["conditions", yes ? (DoctrineUtils.IsOneParty(gameState) ? "LegalFaction0" : "LegalFaction1") : (DoctrineUtils.IsOneParty(gameState) ? "BanFaction0" : "BanFaction1")], (object) HighCouncilUtils.GetCurrentFactionName(gameState, faction));
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddRadicalsPower(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value > 0.0 ? "#FF0000" : (change_color ? "#00e600" : "#006400");
    string text = $"{LanguageManager.inst["statistic_values_names", "RadicalsPower"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddFreedomLevel(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "FreedomLevel"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddMoonColonyMembers(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    int value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = value >= 0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["modif_desc", "modif66var0"]} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountrySocPolStability(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    float value,
    bool writeCountryName = true,
    bool needParagraph = false)
  {
    string category = writeCountryName ? "map_left_panel_ui" : "thirdWorld_texts";
    string str1 = LanguageManager.inst[category, "soc_stability"];
    string str2 = value.ToString("+0.##;-0.##");
    string str3;
    if (writeCountryName)
      str3 = $"{str1} {CountryUtils.GetCountryName(gameState, country)}: {str2}";
    else
      str3 = $"{str1}: {str2}";
    string text = str3;
    return textFormatter.AddLine(text, "#C71585", needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryEconomyStability(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    float value,
    bool writeCountryName = true,
    bool needParagraph = false)
  {
    string category = writeCountryName ? "map_left_panel_ui" : "thirdWorld_texts";
    string str1 = LanguageManager.inst[category, "econ_stability"];
    string str2 = value.ToString("+0.##;-0.##");
    string str3;
    if (writeCountryName)
      str3 = $"{str1} {CountryUtils.GetCountryName(gameState, country)}: {str2}";
    else
      str3 = $"{str1}: {str2}";
    string text = str3;
    return textFormatter.AddLine(text, "#C71585", needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddThirdWorldCountryGreatPowerInfluence(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    Countries greatPower,
    float value,
    bool needParagraph = false)
  {
    string str = greatPower == gameState.playerCountry ? "playerPointsInfluence" : $"{greatPower}PointsInfluence";
    string countryName1 = CountryUtils.GetCountryName(gameState, greatPower, true);
    string countryName2 = CountryUtils.GetCountryName(gameState, country);
    string text = $"{string.Format(LanguageManager.inst["thirdWorld_texts", str], (object) countryName1, (object) countryName2)}: {value.ToString("+0.##;-0.##")}";
    return textFormatter.AddLine(text, "#C71585", needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddDiplomacyVectorOfThirdWorld(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value)
  {
    string color = (double) value > 0.0 ? "#006400" : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "diplomacyVectorThirdWorld"]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddDiplomacyVectorOfThirdWorldNoPuppets(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    float value)
  {
    string color = (double) value > 0.0 ? "#006400" : "#FF0000";
    string text = $"{string.Format(LanguageManager.inst["conditions", "diplomacyVectorThirdWorldNoPuppets"], (object) CountryUtils.GetCountryName(gameState, country, true))}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddInfluencePointsOfThirdWorld(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    float value)
  {
    string color = (double) value > 0.0 ? "#006400" : "#FF0000";
    string text = $"{string.Format(LanguageManager.inst["conditions", "influencePointsOfThirdWorld"], (object) CountryUtils.GetCountryName(gameState, country, true))}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddSocialStabilityOfThirdWorldPuppets(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    float value)
  {
    string color = (double) value > 0.0 ? "#006400" : "#FF0000";
    string text = $"{string.Format(LanguageManager.inst["conditions", "socialStabilityOfThirdWorldPuppets"], (object) CountryUtils.GetCountryName(gameState, country, true))}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddEconomicalStabilityOfThirdWorldPuppets(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    float value)
  {
    string color = (double) value > 0.0 ? "#006400" : "#FF0000";
    string text = $"{string.Format(LanguageManager.inst["conditions", "economicalStabilityOfThirdWorldPuppets"], (object) CountryUtils.GetCountryName(gameState, country, true))}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddUnityLevel(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "UnityLevel"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddTechnology(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    ScienceTree tree,
    int num,
    bool needParagraph = false,
    bool change_color = false)
  {
    AbstractTechnology technology = TechnologiesManager.inst.GetTechnology(tree);
    string color = change_color ? "#00e600" : "#006400";
    string text = $"{LanguageManager.inst["conditions", "AddTech"]} «{LanguageManager.inst["science_names", $"tech{technology.SubTechnologiesIds[num]}"]}»";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddPhysicsPoints(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["science_window", "physics_points"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCivilianPoints(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["science_window", "civilian_points"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCyberneticPoints(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["science_window", "cybernetic_points"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddMilitaryPoints(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["science_window", "military_points"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddPhysicsPointsPerCent(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "Growth"]} «{LanguageManager.inst["science_window", "physics_points"]}» {LanguageManager.inst["conditions", (double) value >= 0.0 ? "IncreasePoints" : "DecreasePoints"]} {value:0.##;0.##}%";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddAllSciencePointsPerCent(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "Growth_All"]} {LanguageManager.inst["conditions", (double) value >= 0.0 ? "IncreasePoints" : "DecreasePoints"]} {value:0.##;0.##}%";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCivilianPointsPerCent(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "Growth"]} «{LanguageManager.inst["science_window", "civilian_points"]}» {LanguageManager.inst["conditions", (double) value >= 0.0 ? "IncreasePoints" : "DecreasePoints"]} {value:0.##;0.##}%";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCyberneticPointsPerCent(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "Growth"]} «{LanguageManager.inst["science_window", "cybernetic_points"]}» {LanguageManager.inst["conditions", (double) value >= 0.0 ? "IncreasePoints" : "DecreasePoints"]} {value:0.##;0.##}%";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddMilitaryPointsPerCent(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "Growth"]} «{LanguageManager.inst["science_window", "military_points"]}» {LanguageManager.inst["conditions", (double) value >= 0.0 ? "IncreasePoints" : "DecreasePoints"]} {value:0.##;0.##}%";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryZoneRelations(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    Country.ZoneType zone = Country.ZoneType.WestEurope,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["country_names", $"ZoneRelations{(int) zone}"]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryZoneDiplomacyVector(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    Country.ZoneType zone = Country.ZoneType.WestEurope,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["country_names", $"ZoneRelations{(int) zone}DV"]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryZoneDiplomacyVectorNoBlock(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    Country.ZoneType zone = Country.ZoneType.WestEurope,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["country_names", $"ZoneRelations{(int) zone}DV"]} {LanguageManager.inst["country_names", "NoBlock"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryZoneRelationsNoOurBlock(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    Country.ZoneType zone = Country.ZoneType.WestEurope,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["country_names", $"ZoneRelations{(int) zone}NoEnemyBlock"]}{LanguageManager.inst["country_names", "NoOurBlock"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryZoneRelationsNoEnemyBlock(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    Country.ZoneType zone = Country.ZoneType.WestEurope,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["country_names", $"ZoneRelations{(int) zone}NoEnemyBlock"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryZoneRelationsNoBlock(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    Country.ZoneType zone = Country.ZoneType.WestEurope,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["country_names", $"ZoneRelations{(int) zone}NoEnemyBlock2"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddRelationsWithAllPolitics(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "RelationsWithAllPolitics"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddRegionsCountryToCountry(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Regions reg,
    Countries cou,
    bool change = true,
    bool change_color = false,
    bool change_name = false,
    bool change_name2 = false,
    bool add_text = false)
  {
    string color = change ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{CountryUtils.GetCountryName(gameState, cou, change_name)} {LanguageManager.inst["conditions", $"ChangeRegion{(change ? 0 : 1)}"]} {LanguageManager.inst["regions", $"{reg}"]}";
    if (add_text)
      text = $"{text}\n({LanguageManager.inst["conditions", "NowRegion"]}: {CountryUtils.GetCountryName(gameState, gameState.regionsStorage[reg], change_name2)})";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddLiberalizationLevel(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? "#FF0000" : (change_color ? "#00e600" : "#006400");
    string text = $"{LanguageManager.inst["statistic_values_names", "LiberalizationLevel"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddIntelligentsiaLoyalty(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "IntelligentsiaLoyalty"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddArmyQuantityLevel(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "ArmyQuantityLevel"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddWarheadsQuantity(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "WarheadsQuantity"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddSelfFulfillment(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "SelfFulfillment"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCompetitivenessLevel(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "CompetitivenessLevel"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddSpiritualContentment(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "SpiritualContentment"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCombatability(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "Combatability"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddWarControlToAllRegions(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Wars war,
    int side,
    bool needParagraph = false)
  {
    WarInfo currentWar = gameState.currentWars[war];
    string str = LanguageManager.inst["war_sides_names", $"war_{war}_side{side}"];
    string color = (double) value >= 0.0 ? "#006400" : "#FF0000";
    string text = string.Format(LanguageManager.inst["conditions", "WarAllRegionsControl"], (object) LanguageManager.inst["wars", $"war{war}"], (object) str, (object) $"{value:+0.##;-0.##}");
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter StartWar(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    Wars war,
    bool yes)
  {
    string color = yes ? "#006400" : "#FF0000";
    string text = $" {LanguageManager.inst["conditions", $"StartWar{(yes ? 0 : 1)}"]}  {LanguageManager.inst["wars", $"war{war}"]}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddWarSide(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    Wars war,
    int side,
    bool yes = false,
    bool change_name = false)
  {
    string str = LanguageManager.inst["war_sides_names", $"war_{war}_side{side}"];
    string color = yes ? "#006400" : "#FF0000";
    string text;
    if (yes)
      text = $"{CountryUtils.GetCountryName(gameState, country, change_name)} {LanguageManager.inst["wars_window", "add_side0"]} {str} ({LanguageManager.inst["wars", $"war{war}"]})";
    else
      text = $"{CountryUtils.GetCountryName(gameState, country, change_name)} {LanguageManager.inst["wars_window", "add_side1"]} {LanguageManager.inst["wars", $"war{war}"]}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddWarMorale(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Wars war,
    int side)
  {
    WarInfo currentWar = gameState.currentWars[war];
    string str = LanguageManager.inst["war_sides_names", $"war_{war}_side{side}"];
    string color = (double) value >= 0.0 ? "#006400" : "#FF0000";
    string text = $"{LanguageManager.inst["wars_window", "morale"]} {LanguageManager.inst["wars_window", "bySide"]} {str}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddWarMoraleToOurSide(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Wars war,
    bool needParagraph = false)
  {
    WarInfo currentWar = gameState.currentWars[war];
    string str = LanguageManager.inst["war_sides_names", $"war_{war}_side{currentWar.PlayersSide(gameState).Value}"];
    string color = (double) value >= 0.0 ? "#006400" : "#FF0000";
    string text = $"{LanguageManager.inst["wars_window", "morale"]} {LanguageManager.inst["wars_window", "bySide"]} {str}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddWarMoraleToEnemySide(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Wars war,
    bool needParagraph = false)
  {
    string str = gameState.currentWars[war].PlayersSide(gameState).Value != 1 ? LanguageManager.inst["war_sides_names", $"war_{war}_side1"] : LanguageManager.inst["war_sides_names", $"war_{war}_side2"];
    string color = (double) value >= 0.0 ? "#FF0000" : "#006400";
    string text = $"{LanguageManager.inst["wars_window", "morale"]} {LanguageManager.inst["wars_window", "bySide"]} {str}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddWarControlToTheEnemyRegion(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Wars war,
    bool needParagraph = false)
  {
    string str = gameState.currentWars[war].PlayersSide(gameState).Value != 1 ? LanguageManager.inst["war_sides_names", $"war_{war}_side1"] : LanguageManager.inst["war_sides_names", $"war_{war}_side2"];
    string color = (double) value >= 0.0 ? "#FF0000" : "#006400";
    string text = $"{LanguageManager.inst["wars_window", "control"]} {LanguageManager.inst["wars_window", "bySide"]} {str}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddWarMoraleToEnemySideWithBuildings(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Wars war,
    WarPhysicalRegionInfo.RegionType? regionType = null)
  {
    string str = gameState.currentWars[war].PlayersSide(gameState).Value != 1 ? LanguageManager.inst["war_sides_names", $"war_{war}_side1"] : LanguageManager.inst["war_sides_names", $"war_{war}_side2"];
    string color = (double) value >= 0.0 ? "#FF0000" : "#006400";
    string text = $"{LanguageManager.inst["wars_window", "morale"]} {LanguageManager.inst["wars_window", "bySide"]} {str} {LanguageManager.inst["wars_window", (!regionType.HasValue ? "inBuildingRegions" : "inIndustrialRegions") ?? ""]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddWarMoraleToOurSideWithBuildings(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Wars war,
    WarPhysicalRegionInfo.RegionType? regionType = null)
  {
    WarInfo currentWar = gameState.currentWars[war];
    string str = LanguageManager.inst["war_sides_names", $"war_{war}_side{currentWar.PlayersSide(gameState).Value}"];
    string color = (double) value >= 0.0 ? "#006400" : "#FF0000";
    string text = $"{LanguageManager.inst["wars_window", "morale"]} {LanguageManager.inst["wars_window", "bySide"]} {str} {LanguageManager.inst["wars_window", (!regionType.HasValue ? "inBuildingRegions" : "inIndustrialRegions") ?? ""]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter DisruptForeignSupplyForSector(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Wars war,
    int sector)
  {
    string str = gameState.currentWars[war].PlayersSide(gameState).Value != 1 ? LanguageManager.inst["war_sides_names", $"war_{war}_side1"] : LanguageManager.inst["war_sides_names", $"war_{war}_side2"];
    string color = "#006400";
    string text = string.Format(LanguageManager.inst["wars_window", "foreignSupplyForSector"], (object) str, (object) LanguageManager.inst["warSectorNames", $"War{war}Sector{sector}"]);
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter DisruptForeignSupply(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Wars war)
  {
    string str = gameState.currentWars[war].PlayersSide(gameState).Value != 1 ? LanguageManager.inst["war_sides_names", $"war_{war}_side1"] : LanguageManager.inst["war_sides_names", $"war_{war}_side2"];
    string color = "#006400";
    string text = string.Format(LanguageManager.inst["wars_window", "foreignSupplyDisrupt"], (object) str);
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddOrderLevel(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "OrderLevel"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddDiplomacyVector(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Countries country,
    bool yes = false,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false,
    bool equal = false)
  {
    if (!gameState.countries[country].activeInGame)
      return textFormatter;
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text;
    if (!yes)
    {
      if (equal)
        text = $"{LanguageManager.inst["conditions", "DiplomacyVector"]} {CountryUtils.GetCountryName(gameState, country, change_name)} {LanguageManager.inst["conditions", "equal1"]} {value:+0.##;-0.##}";
      else
        text = $"{LanguageManager.inst["conditions", "DiplomacyVector"]} {CountryUtils.GetCountryName(gameState, country, change_name)}: {value:+0.##;-0.##}";
    }
    else
      text = $"{LanguageManager.inst["conditions", "DiplomacyVectorAllWorld"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddDiplomacyVector(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    float value,
    bool yes = false,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false,
    bool equal = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text;
    if (!yes)
    {
      if (equal)
        text = $"{LanguageManager.inst["conditions", "DiplomacyVector"]} {CountryUtils.GetCountryName(gameState, country, change_name)} {LanguageManager.inst["conditions", "equal1"]} {value:+0.##;-0.##}";
      else
        text = $"{LanguageManager.inst["conditions", "DiplomacyVector"]} {CountryUtils.GetCountryName(gameState, country, change_name)}: {value:+0.##;-0.##}";
    }
    else
      text = $"{LanguageManager.inst["conditions", "DiplomacyVectorAllWorld"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddDiplomacyVectorOfMilitaryAlliance(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Country.MilitaryAllianceType militaryAlliance,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "DiplomacyVectorOfAlliance"]} {CountryUtils.GetMilitaryAllianceName(gameState, militaryAlliance)}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddDiplomacyVectorOfEconomyAlliance(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Country.EconomyAllianceType economyAlliance,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "DiplomacyVectorOfAlliance"]} {CountryUtils.GetEconomicAllianceName(gameState, economyAlliance)}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCorruptionLevel(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value > 0.0 ? "#FF0000" : (change_color ? "#00e600" : "#006400");
    string text = $"{LanguageManager.inst["statistic_values_names", "CorruptionLevel"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddForgeryLevel(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value > 0.0 ? "#FF0000" : (change_color ? "#00e600" : "#006400");
    string text = $"{LanguageManager.inst["statistic_values_names", "ForgeryLevel"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddInflation(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? "#FF0000" : (change_color ? "#00e600" : "#006400");
    string text = string.Format(LanguageManager.inst["conditions", (double) value >= 0.0 ? "infliationPlus" : "infliationMinus"], (object) (float) ((double) value >= 0.0 ? (double) value : -(double) value));
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryModifies(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    Countries country,
    int modifiesNumber,
    bool enabled)
  {
    string color = "#C71585";
    string str1 = enabled ? "Active" : "UnActive";
    string str2 = $"{country}{modifiesNumber}";
    string text = string.Format(LanguageManager.inst["conditions", "addCountryModifies" + str1], (object) LanguageManager.inst["country_bar", str2]);
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddActivateDiplomacyButton(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    int buttonNumber,
    bool enabled,
    DiplomacyButtonType diplomacyButton = DiplomacyButtonType.OneTimeButton)
  {
    string color = enabled ? "#006400" : "#FF0000";
    string str1 = enabled ? "Active" : "UnActive";
    string str2 = diplomacyButton == DiplomacyButtonType.OneTimeButton ? $"button{buttonNumber}" : $"button{buttonNumber}var0";
    string text = string.Format(LanguageManager.inst["conditions", "addDiplomacyButton" + str1], (object) LanguageManager.inst["buttons_names", str2], (object) CountryUtils.GetCountryName(gameState, country));
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddAccepteDiplomacyButton(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    int buttonNumber,
    bool enabled,
    DiplomacyButtonType diplomacyButton = DiplomacyButtonType.OneTimeButton)
  {
    string color = enabled ? "#006400" : "#FF0000";
    string str1 = enabled ? "Accepted0" : "Accepted1";
    string str2 = diplomacyButton == DiplomacyButtonType.OneTimeButton ? $"button{buttonNumber}" : $"button{buttonNumber}var0";
    string text = string.Format(LanguageManager.inst["conditions", "addDiplomacyButton" + str1], (object) LanguageManager.inst["buttons_names", str2], (object) CountryUtils.GetCountryName(gameState, country));
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddModifiesPointsInfluence(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    int modificatonrId,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? "#FF0000" : "#006400";
    string text = $"{LanguageManager.inst["modif_desc", "modifModifInfl3NEW"]} «{LanguageManager.inst["modif_names", $"modif{modificatonrId}"]}»: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCharacterTakesPost(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Characters characters,
    PoliticPosition position,
    bool yes)
  {
    string color = yes ? "#006400" : "#FF0000";
    string text = string.Format(LanguageManager.inst["conditions", yes ? "CharacterTakesPost" : "CharacterLostPost"], (object) PoliticUtils.GetPoliticFullName(GameStateManager.inst.GameState, characters), (object) PoliticUtils.GetPositionStringName(gameState, position, true));
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddButtonDisableStandartText(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter)
  {
    return textFormatter.AddLine(LanguageManager.inst["buttons_desc", "noConditions"]);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddText(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    string first_text,
    string color = null,
    bool needParagraph = false,
    bool notNeedLine = false,
    bool align = false)
  {
    string text = align ? $"<align=center>{first_text}</align>" : first_text;
    return textFormatter.AddLine(text, color, needParagraph, notNeedLine);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddModificatorDecisionEffect(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    int modif_number = 0,
    bool yes = false,
    bool change_color = false)
  {
    string color = yes ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = string.Format(LanguageManager.inst["modif_desc", (yes ? "modifNewEffects" : "modifNewEffectsDelete") ?? ""], (object) LanguageManager.inst["modif_names", $"modif{modif_number}"]) + ":";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddDecisionTransDays(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    int days = 90)
  {
    return textFormatter.AddLine(string.Format(LanguageManager.inst["decision_desc", "decisionDays"], (object) days), "blue");
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddPolitburoCharacter(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Characters characters,
    bool yes)
  {
    string color = yes ? "#006400" : "#FF0000";
    string text = $"{PoliticUtils.GetPoliticFullName(gameState, characters)} {LanguageManager.inst["conditions", (yes ? "Enter" : "Leave") + "Politburo"]}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddParagraph(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    bool yes)
  {
    return textFormatter.AddEmptyLine();
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddDecisionAvailable(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    int decision,
    bool color = false)
  {
    string text = $"{LanguageManager.inst["science_window", "science_decision"]} «{LanguageManager.inst["decision_names", $"decision{decision}"]}»";
    return color ? textFormatter.AddLine(text, "#006400") : textFormatter.AddLine(text);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddDecisionComplete(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    int decision,
    bool yes = true,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = yes ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = string.Format(LanguageManager.inst["decision_names", $"decision_complete{(yes ? 0 : 1)}"], (object) LanguageManager.inst["decision_names", $"decision{decision}"]);
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddAmericanArmyLevel(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    if (!gameState.countries[Countries.USA].activeInGame)
      return textFormatter;
    string color = (double) value > 0.0 ? "#FF0000" : (change_color ? "#00e600" : "#006400");
    string text = $"{LanguageManager.inst["statistic_values_names", "AmericanArmyLevel"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddAmericanPopularHappiness(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    if (!gameState.countries[Countries.USA].activeInGame)
      return textFormatter;
    string color = (double) value > 0.0 ? "#FF0000" : (change_color ? "#00e600" : "#006400");
    string text = $"{LanguageManager.inst["statistic_values_names", "AmericanPopularHappiness"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddAmericanEconomyLevel(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    if (!gameState.countries[Countries.USA].activeInGame)
      return textFormatter;
    string color = (double) value > 0.0 ? "#FF0000" : (change_color ? "#00e600" : "#006400");
    string text = $"{LanguageManager.inst["statistic_values_names", "AmericanEconomyLevel"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryRelations(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Countries country,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false,
    bool equal = false)
  {
    if (!gameState.countries[country].activeInGame)
      return textFormatter;
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string empty = string.Empty;
    string text;
    if (equal)
      text = $"{LanguageManager.inst["conditions", "RelationsCountry"]} {CountryUtils.GetCountryName(gameState, country, change_name)} {LanguageManager.inst["conditions", "equal0"]} {value:+0.##;-0.##}";
    else
      text = $"{LanguageManager.inst["conditions", "RelationsCountry"]} {CountryUtils.GetCountryName(gameState, country, change_name)}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCapturedMarketZoneInfluence(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    MarketEuropeZone marketEuropeZone)
  {
    string color = (double) value >= 0.0 ? "#006400" : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", $"capturedMarketOf{marketEuropeZone}"]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddArabsCountriesRelations(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value)
  {
    string color = (double) value >= 0.0 ? "#006400" : "#FF0000";
    string text = $"{LanguageManager.inst["modif_desc", "modif85var15"]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddLibVectorIdeologyCentrism(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float first_value,
    bool isCentrist)
  {
    string color = (double) first_value >= 0.0 ? "#FF0000" : "#006400";
    string str = $"{first_value:+0.##;-0.##}";
    string text = string.Format(LanguageManager.inst["conditions", $"LibVectorIdeologyCentrism{(isCentrist ? 0 : 1)}"], (object) str);
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddLibVectorOurIdeology(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float first_value,
    bool isOur)
  {
    string color = (double) first_value >= 0.0 ? "#FF0000" : "#006400";
    string str = $"{first_value:+0.##;-0.##}";
    string text = string.Format(LanguageManager.inst["conditions", $"LibVectorOurIdeology{(isOur ? 0 : 1)}"], (object) str);
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddIncomeFromTrade(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["icon_desc", "icon21"]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddFriendsRelations(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "RelationsWithFriendlyAlliances"]} ({CountryUtils.GetStringFriendlyAlliances(gameState)}): {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddEnemiesRelations(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "RelationsWithEnemiesAlliances"]} ({CountryUtils.GetStringEnemiesAlliances(gameState)}): {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddFriendsDiplomacyVector(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "DiplomacyVectorFriendlyAlliances"]} ({CountryUtils.GetStringFriendlyAlliances(gameState)}): {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddEnemiesDiplomacyVector(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "DiplomacyVectorWithEnemiesAlliances"]} ({CountryUtils.GetStringEnemiesAlliances(gameState)}): {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryRelationsByGovernmentType(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Country.GovernmentType gov,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "Adds34"]} {LanguageManager.inst["government_type", $"{gov}"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryIdeology(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    Country.GovernmentType ideology = Country.GovernmentType.ConstructingCommunism,
    bool change_name = false)
  {
    string color = "#C71585";
    string text = string.Format(LanguageManager.inst["conditions", "StateNewIdeology"], (object) CountryUtils.GetCountryName(gameState, country, change_name), (object) LanguageManager.inst["government_type", ideology.ToString()]);
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryParty(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    Country.PartyName partyName)
  {
    string color = "#C71585";
    string text = string.Format(LanguageManager.inst["conditions", "StateNewParty"], (object) CountryUtils.GetCountryName(gameState, country), (object) CountryUtils.GetPartyName(gameState, country, partyName).Item2);
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryLiberalization(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Countries country,
    bool all = false,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false,
    Countries cou2 = Countries.USSR)
  {
    string color = (double) value > 0.0 ? "#FF0000" : (change_color ? "#00e600" : "#006400");
    string text;
    if (!all)
    {
      string str1 = LanguageManager.inst["conditions", "LiberalizationCountry"];
      Countries? puppetOf = gameState.countries[country].puppetOf;
      Countries countries = Countries.USSR;
      string str2 = !(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) || gameState.countries[country].puppetType > Country.PuppetType.EqualState ? CountryUtils.GetCountryName(gameState, country, change_name) : (change_name ? CountryUtils.GetCountryPlayerName(gameState, country).Item2 : CountryUtils.GetCountryPlayerName(gameState, country).Item1);
      // ISSUE: variable of a boxed type
      __Boxed<float> local = (ValueType) value;
      text = $"{str1} {str2}: {local:+0.##;-0.##}";
    }
    else
      text = $"{LanguageManager.inst["conditions", "LiberalizationCountryAll"]}: {value:+0.##;-0.##}";
    if (cou2 != Countries.USSR)
      text = $"{text}\n({LanguageManager.inst["conditions", "Adds67"]} {CountryUtils.GetCountryName(gameState, cou2, change_name)})";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryLiberalizationAlliance(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Country.MilitaryAllianceType miltipe = Country.MilitaryAllianceType.None,
    Country.EconomyAllianceType econtype = Country.EconomyAllianceType.None,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? "#FF0000" : (change_color ? "#00e600" : "#006400");
    string text = $"{LanguageManager.inst["conditions", "liberalizationAlliance"]} {(miltipe != Country.MilitaryAllianceType.None ? (object) CountryUtils.GetMilitaryAllianceName(gameState, miltipe) : (object) CountryUtils.GetEconomicAllianceName(gameState, econtype))}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryTrade(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    bool yes,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false)
  {
    string text = string.Format(LanguageManager.inst["conditions", yes ? "WillHaveTrade" : "WillHaveNotTrade"], (object) CountryUtils.GetCountryName(gameState, country, change_name));
    string color = yes ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryMilitaryAlliance(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    bool yes,
    GameState gameState,
    Countries country,
    Country.MilitaryAllianceType milTyupe = Country.MilitaryAllianceType.None)
  {
    string color = yes ? "#006400" : "#FF0000";
    string militaryAllianceName = CountryUtils.GetMilitaryAllianceName(gameState, milTyupe);
    int num = milTyupe == Country.MilitaryAllianceType.OfficialNeutrality ? 1 : 0;
    string text = string.Format(LanguageManager.inst["conditions", yes ? $"StateJoinAlliance{num}" : $"StateLeaveAlliance{num}"], (object) CountryUtils.GetCountryName(gameState, country), (object) militaryAllianceName);
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryMilitaryAllianceRels(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Country.MilitaryAllianceType milTyupe = Country.MilitaryAllianceType.None,
    bool change_color = false,
    bool needParagraph = false)
  {
    if (!gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == milTyupe)))
      return textFormatter;
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string militaryAllianceName = CountryUtils.GetMilitaryAllianceName(gameState, milTyupe);
    string text = milTyupe == Country.MilitaryAllianceType.OfficialNeutrality ? $"{LanguageManager.inst["conditions", "AllianceRels1"]}: {value:+0.##;-0.##}" : $"{LanguageManager.inst["conditions", "EconomyAllianceRels"]} {militaryAllianceName}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryMilitaryAllianceDiplomacyVector(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Country.MilitaryAllianceType milTyupe = Country.MilitaryAllianceType.None,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string militaryAllianceName = CountryUtils.GetMilitaryAllianceName(gameState, milTyupe);
    string text = milTyupe == Country.MilitaryAllianceType.OfficialNeutrality ? $"{LanguageManager.inst["conditions", "AllianceRels1"]}: {value:+0.##;-0.##}" : $"{LanguageManager.inst["conditions", "DiplomacyVectorOfAlliance"]} {militaryAllianceName}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryEconomyAllianceDiplomacyVector(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Country.EconomyAllianceType econType = Country.EconomyAllianceType.None,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string economicAllianceName = CountryUtils.GetEconomicAllianceName(gameState, econType);
    string text = $"{LanguageManager.inst["conditions", "DiplomacyVectorOfAlliance"]} {economicAllianceName}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddPuppetRels(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Countries country,
    bool change_name = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "PuppetsRels"]} {CountryUtils.GetCountryName(gameState, country, change_name)}: {value}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddPuppetDiplomacyVector(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Countries country,
    bool change_name = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "PuppetsDipVec"]} {CountryUtils.GetCountryName(gameState, country, change_name)}: {value}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryEconomyAlliance(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    bool yes,
    GameState gameState,
    Countries country,
    Country.EconomyAllianceType ecType = Country.EconomyAllianceType.None,
    bool change_name = false)
  {
    string color = yes ? "#006400" : "#FF0000";
    string economicAllianceName = CountryUtils.GetEconomicAllianceName(gameState, ecType);
    string text = string.Format(LanguageManager.inst["conditions", yes ? "StateJoinUnion" : "StateLeaveUnion"], (object) CountryUtils.GetCountryName(gameState, country, change_name), (object) economicAllianceName);
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryEconomyAllianceRels(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Country.EconomyAllianceType ecType = Country.EconomyAllianceType.None,
    bool needParagraph = false,
    bool change_color = false)
  {
    if (!gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == ecType)))
      return textFormatter;
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string economicAllianceName = CountryUtils.GetEconomicAllianceName(gameState, ecType);
    string text = $"{LanguageManager.inst["conditions", "EconomyAllianceRels"]} {economicAllianceName}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddScienceByLevel(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    string variant,
    float value,
    float level,
    string color = null,
    string teg = null,
    bool addOpisanie = false)
  {
    string empty = string.Empty;
    string text;
    if (!addOpisanie)
      text = $"{LanguageManager.inst[teg != null ? teg ?? "" : "science_points_types", variant ?? ""]}: {value:+0.##;-0.##} ({LanguageManager.inst["modif_desc", "everyLevel"]}: {level:+0.##;-0.##})";
    else
      text = $"{variant} ({LanguageManager.inst["modif_desc", "everyLevel"]}: {level:+0.##;-0.##})";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddSomethingByLevel(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    string variant,
    float value,
    float level,
    string color = null,
    string teg = null,
    bool addOpisanie = false)
  {
    string empty = string.Empty;
    string text;
    if (!addOpisanie)
      text = $"{LanguageManager.inst[teg != null ? teg ?? "" : "statistic_values_names", variant ?? ""]}: {value:+0.##;-0.##} ({LanguageManager.inst["modif_desc", "everyLevel"]}: {level:+0.##;-0.##})";
    else
      text = $"{Regex.Replace(Regex.Replace(variant, "<\\/?color(=[^>]*)?>|[\\r\\n]", " "), "\\s{2,}", " ").Trim()} ({LanguageManager.inst["modif_desc", "everyLevel"]}: {level:+0.##;-0.##})";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddSomethingByExpenseType(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float for_each,
    float num,
    string variant,
    ExpenseType expense_type,
    string color = null)
  {
    float num1 = (float) Math.Floor((double) gameState.expenses[expense_type] / (double) for_each) * num;
    string str1 = LanguageManager.inst[nameof (expense_type), $"expense_type{(int) expense_type}"];
    string str2 = string.Format(LanguageManager.inst["conditions", "expenseTypeCondition"], (object) $"{num:+0.##;-0.##}".ToString(), (object) for_each, (object) str1);
    string text = $"{LanguageManager.inst["statistic_values_names", variant]}: {num1:+0.##;-0.##} ({str2})";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddSomethingByGreaterOrLessStandart(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float what,
    string variant,
    int? greater,
    int? less,
    float greater_effect = 0.0f,
    float less_effect = 0.0f,
    bool reverse_color = false,
    string addedVariant = null)
  {
    string str1 = LanguageManager.inst["statistic_values_names", variant ?? ""];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    int? nullable1;
    if (greater.HasValue)
    {
      Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatter1;
      string str2 = string.Format(LanguageManager.inst["conditions", "ifSomethingsGreater"], (object) str1, (object) greater);
      double num = (double) what;
      nullable1 = greater;
      float? nullable2 = nullable1.HasValue ? new float?((float) nullable1.GetValueOrDefault()) : new float?();
      double valueOrDefault = (double) nullable2.GetValueOrDefault();
      string str3 = num > valueOrDefault & nullable2.HasValue ? "<sprite=0>" : "<sprite=1>";
      string first_text = $"{str2}: {str3}";
      textFormatter2.AddText(first_text);
      textFormatter1.AddSomething(greater_effect, variant, !reverse_color ? "#006400" : "#FF0000");
    }
    if (less.HasValue)
    {
      Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatter1;
      string str4 = string.Format(LanguageManager.inst["conditions", "ifSomethingsLess"], (object) str1, (object) greater);
      double num = (double) what;
      nullable1 = less;
      float? nullable3 = nullable1.HasValue ? new float?((float) nullable1.GetValueOrDefault()) : new float?();
      double valueOrDefault = (double) nullable3.GetValueOrDefault();
      string str5 = num < valueOrDefault & nullable3.HasValue ? "<sprite=0>" : "<sprite=1>";
      string first_text = $"{str4}: {str5}";
      textFormatter3.AddText(first_text);
      textFormatter1.AddSomething(less_effect, variant, reverse_color ? "#006400" : "#FF0000");
    }
    return textFormatter.AddLine(textFormatter1.Finalize(), notNeedLine: true);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddSomething(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    string variant,
    string color = null)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", variant ?? ""]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddPoliticLoyality(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    int value,
    Characters character,
    bool needParagraph = false)
  {
    string color = value >= 0 ? "#006400" : "#FF0000";
    string text = $"{LanguageManager.inst["conspiracy_desc", "add_loyalty"]} {PoliticUtils.GetPoliticFullName(GameStateManager.inst.GameState, character)}{":"} {value:+0;-#}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddTraitPoliticLoyality(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    Traits trait,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "Adds18"]} {LanguageManager.inst["trait_titles", $"trait{(int) trait}"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddSubjectPoliticLoyality(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Countries country,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "Adds58"]} {LanguageManager.inst["icon_desc", "icon53"]} {CountryUtils.GetCountryName(gameState, country, true)}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddSubjectPoliticPower(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Countries country,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = "#C71585";
    string text = $"{LanguageManager.inst["conditions", "Adds57"]} {LanguageManager.inst["icon_desc", "icon53"]} {CountryUtils.GetCountryName(gameState, country, true)}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddAllSubjectPoliticLoyality(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Countries country,
    bool needParagraph = false,
    bool change_color = false,
    Countries cou2 = Countries.USSR)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "Adds58"]} {LanguageManager.inst["icon_desc", "icon57"]} {CountryUtils.GetCountryName(gameState, country, true)}: {value:+0.##;-0.##}";
    if (cou2 != Countries.USSR)
      text = $"{text} ({LanguageManager.inst["conditions", "exceptFor"]} {CountryUtils.GetCountryName(gameState, cou2, true)})";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddAllSubjectPoliticPower(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Countries country,
    bool needParagraph = false,
    bool change_color = false,
    Countries cou2 = Countries.USSR)
  {
    string color = "#C71585";
    string text = $"{LanguageManager.inst["conditions", "Adds57"]} {LanguageManager.inst["icon_desc", "icon57"]} {CountryUtils.GetCountryName(gameState, country, true)}: {value:+0.##;-0.##}";
    if (cou2 != Countries.USSR)
      text = $"{text} ({LanguageManager.inst["conditions", "exceptFor"]} {CountryUtils.GetCountryName(gameState, cou2, true)})";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCharacterTrait(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    Characters character,
    Traits trait,
    bool yes,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = yes ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $" {PoliticUtils.GetPoliticFullName(GameStateManager.inst.GameState, character)} {LanguageManager.inst["conditions", $"Adds{(yes ? 53 : 54)}"]} «{LanguageManager.inst["trait_titles", $"trait{(int) trait}"]}»";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddTraitPoliticPower(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    Traits trait,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = "#C71585";
    string text = $"{LanguageManager.inst["conditions", "Adds9"]} {LanguageManager.inst["trait_titles", $"trait{(int) trait}"]}{":"} {value:+0;-#}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddPoliticPower(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    int value,
    Characters character,
    bool needParagraph = false)
  {
    string color = value >= 0 ? "#006400" : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", "PoliticPower"]} {PoliticUtils.GetPoliticFullName(GameStateManager.inst.GameState, character)}{":"} {value:+0;-#}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddSpecialServicesLoyalty(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "SpecialServicesLoyalty"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter DestroyWarBuildingsInRegion(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter)
  {
    string color = "#FF0000";
    string text = LanguageManager.inst["wars_window", "destroyBuildings"];
    return textFormatter.AddLine(text, color, true);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddWarSupportFaction(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Wars war,
    int subSide)
  {
    string color = "#006400";
    string text = $"{CountryUtils.GetCountryName(gameState, gameState.playerCountry, true)}  {LanguageManager.inst["wars_window", "addFactionSupport"]} {LanguageManager.inst["war_sides_names", $"war_{war}_side{gameState.currentWars[war].PlayersSide(gameState)}_subside{subSide}"]}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddWarFactionLoyalty(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Wars war,
    int subSide,
    bool needParagraph = false)
  {
    string color = (double) value >= 0.0 ? "#006400" : "#FF0000";
    string text = $"{LanguageManager.inst["war_sides_names", $"war_{war}_side{gameState.currentWars[war].PlayersSide(gameState)}_subside{subSide}"]}: {LanguageManager.inst["wars_window", "addWarFactionLoyalty"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddBlockWarButton(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Wars war,
    WarButtonsTypes buttonType,
    int years)
  {
    if (!gameState.currentWars.ContainsKey(war))
      return textFormatter;
    string color = "#FF0000";
    string text = string.Format(LanguageManager.inst["conditions", nameof (AddBlockWarButton)], (object) LanguageManager.inst["wars", $"war{war}"], (object) LanguageManager.inst["wars_buttons_name", $"var{(int) buttonType}Set"], (object) years);
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddSupplyForSide(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    Wars war,
    int side)
  {
    int? nullable = gameState.currentWars[war].PlayersSide(gameState);
    int num = side;
    string color = nullable.GetValueOrDefault() == num & nullable.HasValue ? ((double) value >= 0.0 ? "#006400" : "#FF0000") : ((double) value < 0.0 ? "#006400" : "#FF0000");
    string text = string.Format(LanguageManager.inst["wars_window", "reduceSideSupply"], (object) LanguageManager.inst["war_sides_names", $"war_{war}_side{side}"], (object) value);
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddWarParticipant(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country)
  {
    string color = "#006400";
    string text = $"{CountryUtils.GetCountryName(gameState, country)} {LanguageManager.inst["wars_window", "enterTheWar"]}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddLuxuryGoodsLevel(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "LuxuryGoodsLevel"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddEmploymentLevel(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "EmploymentLevel"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddFirstNeedsGoods(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "FirstNeedsGoods"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddSpecialServices(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "SpecialServices"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddMaxState(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    string name,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = change_color ? "#006400" : "#FF0000";
    string text = $"«{LanguageManager.inst["statistic_values_names", name ?? ""]}» {LanguageManager.inst["statistic_values_names", "MaxState"]}{":"} {value}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddMinState(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    string name,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = change_color ? "#006400" : "#FF0000";
    string text = $"«{LanguageManager.inst["statistic_values_names", name ?? ""]}» {LanguageManager.inst["statistic_values_names", "MinState"]}{":"} {value}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddDiplomacyExpences(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value > 0.0 ? "#FF0000" : (change_color ? "#00e600" : "#006400");
    string text = $"{LanguageManager.inst["conditions", "Adds56"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddTradeIncome(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["icon_desc", "icon21"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddIncomeSource(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    float value,
    bool yes = false,
    IncomeSource src = IncomeSource.Base,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = yes ? $"{LanguageManager.inst["conditions", $"IncomeSource_{src}"]} {LanguageManager.inst["conditions", "IncomeSource_" + ((double) value >= 0.0 ? "Up" : "Down")]} {Math.Abs(value)}%" : $"{LanguageManager.inst["conditions", $"IncomeSource_{src}"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddMilitaryStaffLoyalty(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "MilitaryStaffLoyalty"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddArmyLoyalty(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "ArmyLoyalty"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddHousingLevel(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "HousingLevel"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddEcology(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "Ecology"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddMoonColony(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    int value,
    bool change_color = false)
  {
    string color = value >= 0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = string.Format(LanguageManager.inst["conditions", "MoonColony1"], (object) value, (object) gameState.activeDecisions[79].level);
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddEducation(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "Education"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddEducationAccess(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "EducationAccess"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddHealthCare(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "HealthCare"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddHealthCareAccess(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "HealthCareAccess"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddLightIndustryEffectiveness(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "LightIndustryEffectiveness"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddHeavyIndustryEffectiveness(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "HeavyIndustryEffectiveness"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddArmyIndustryEffectiveness(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "ArmyIndustryEffectiveness"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddAgroEffectiveness(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "AgroEffectiveness"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddServicesEffectiveness(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "ServicesEffectiveness"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddExport(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["economic_window", "export"]}{":"} {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddSubjectRels(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    float value,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false,
    Countries cou2 = Countries.USSR)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    object[] objArray = new object[4]
    {
      (object) LanguageManager.inst["conditions", "SubjectCountryLoyalty"],
      null,
      null,
      null
    };
    Countries? puppetOf = gameState.countries[country].puppetOf;
    Countries countries = Countries.USSR;
    objArray[1] = (object) (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) || gameState.countries[country].puppetType > Country.PuppetType.EqualState ? CountryUtils.GetCountryName(gameState, country, change_name) : (change_name ? CountryUtils.GetCountryPlayerName(gameState, country).Item2 : CountryUtils.GetCountryPlayerName(gameState, country).Item1));
    objArray[2] = (object) ":";
    objArray[3] = (object) value;
    string text = string.Format("{0} {1}{2} {3:+0.##;-0.##}", objArray);
    if (cou2 != Countries.USSR)
      text = $"{text} ({LanguageManager.inst["conditions", "exceptFor"]} {CountryUtils.GetCountryName(gameState, cou2, change_name)})";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddSubjectDipVector(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    float value,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false,
    Countries cou2 = Countries.USSR)
  {
    string color = (double) value >= 0.0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    object[] objArray = new object[4]
    {
      (object) LanguageManager.inst["conditions", "SubjectCountryForVector"],
      null,
      null,
      null
    };
    Countries? puppetOf = gameState.countries[country].puppetOf;
    Countries countries = Countries.USSR;
    objArray[1] = (object) (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) || gameState.countries[country].puppetType > Country.PuppetType.EqualState ? CountryUtils.GetCountryName(gameState, country, change_name) : (change_name ? CountryUtils.GetCountryPlayerName(gameState, country).Item2 : CountryUtils.GetCountryPlayerName(gameState, country).Item1));
    objArray[2] = (object) ":";
    objArray[3] = (object) value;
    string text = string.Format("{0} {1}{2} {3:+0.##;-0.##}", objArray);
    if (cou2 != Countries.USSR)
      text = $"{text} ({LanguageManager.inst["conditions", "exceptFor"]} {CountryUtils.GetCountryName(gameState, cou2, change_name)})";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddDiplomacyButtonAvailable(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    int buttonIndex,
    DiplomacyButtonType diplomacyButton = DiplomacyButtonType.OneTimeButton,
    bool change_name = false)
  {
    string str = diplomacyButton == DiplomacyButtonType.OneTimeButton ? $"button{buttonIndex}" : $"button{buttonIndex}var0";
    string text = string.Format(LanguageManager.inst["conditions", "addDiplomacyButtonAvailable"], (object) CountryUtils.GetCountryName(gameState, country, change_name), (object) LanguageManager.inst["buttons_names", str]);
    return textFormatter.AddLine(text, "#006400");
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCharacter(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Characters character,
    bool yes = false)
  {
    string color = yes ? "#00e600" : "#006400";
    string text = string.Format(LanguageManager.inst["conditions", nameof (AddCharacter)], (object) PoliticUtils.GetPoliticFullName(GameStateManager.inst.GameState, character));
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddDeleteCharacter(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Characters character,
    bool yes)
  {
    string color = "#FF0000";
    string text = string.Format(LanguageManager.inst["conditions", yes ? "DeleteCharacterForever" : "DeleteCharacterTemporarily"], (object) PoliticUtils.GetPoliticFullName(GameStateManager.inst.GameState, character));
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddChangeLeaderType(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    Country.LeaderType leader)
  {
    string color = "#C71585";
    string text = $"{LanguageManager.inst["leader_type_name", "Icon_name"]} {LanguageManager.inst["leader_type_name", "state"]} {CountryUtils.GetCountryName(gameState, country)} {LanguageManager.inst["leader_type_name", "change"]} «{LanguageManager.inst["leader_type_name", $"{leader}"]}»";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryOnMap(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries cou1,
    bool yes,
    bool needParagraph = false)
  {
    string color = yes ? "#006400" : "#FF0000";
    string text = string.Format(LanguageManager.inst["conditions", yes ? "CountryAddCountry" : "CountryRemoveCountry"], (object) CountryUtils.GetCountryName(gameState, cou1));
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryInCountry(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries cou1,
    Countries cou2,
    bool yes,
    bool change_name = false)
  {
    string color = yes ? "#006400" : "#FF0000";
    string text = string.Format(LanguageManager.inst["conditions", yes ? "CountryEnterCountry" : "CountryLeaveCountry"], (object) CountryUtils.GetCountryName(gameState, cou1), (object) CountryUtils.GetCountryName(gameState, cou2, change_name));
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddChangePuppetType(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries cou1,
    Countries cou2,
    Country.PuppetType puppet = Country.PuppetType.None,
    bool yes = true,
    bool change_name1 = false,
    bool change_name2 = false)
  {
    string color = "#C71585";
    string text = $"{CountryUtils.GetCountryName(gameState, cou1, change_name1)} {LanguageManager.inst["conditions", !yes ? "ChangePuppetType1" : "ChangePuppetType0"]} «{string.Format(LanguageManager.inst["puppet_type_name", $"{puppet}"], (object) CountryUtils.GetCountryName(gameState, cou2, change_name2))}»";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountryBase(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries cou1,
    Countries cou2,
    bool yes,
    bool change_name = false)
  {
    string color = yes ? "#006400" : "#FF0000";
    string text = string.Format(LanguageManager.inst["conditions", yes ? "StateGetBase" : "StateTakeBase"], (object) CountryUtils.GetCountryName(gameState, cou1, change_name), (object) CountryUtils.GetCountryName(gameState, cou2, true));
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddPlayerParty(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Factions faction,
    int wing,
    bool yes = true)
  {
    string color = "#006400";
    string text = string.Format(LanguageManager.inst["conditions", yes ? "PlayerParty0" : "PlayerParty1"], (object) LanguageManager.inst["foreign_party_desc", $"{gameState.playerCountry.ToString()}_party{(int) faction}_{wing}"]);
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCountrySanctions(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    bool yes,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false)
  {
    string color = yes ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", yes ? "sanctionsOn" : "sanctionsOff"]} {CountryUtils.GetCountryName(gameState, country, change_name)}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddDefcon(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    int value,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false)
  {
    string color = value >= 0 ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["statistic_values_names", "DEFCON"]}{":"} {value:+0;-#}";
    return textFormatter.AddLine(text, color, needParagraph);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddNuclearWeapon(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    bool yes)
  {
    string text = string.Format(LanguageManager.inst["conditions", $"NuclearWeaponRepublic{(yes ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, country, true));
    string color = yes ? "#006400" : "#FF0000";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddNuclearPower(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    Countries country,
    bool yes)
  {
    string text = string.Format(LanguageManager.inst["conditions", $"AddNuclearPower{(yes ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, country, true));
    string color = yes ? "#006400" : "#FF0000";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddActiveEvent(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    string name,
    bool yes = false,
    string color = null)
  {
    string text = yes ? $"{LanguageManager.inst["conditions", "ActiveEvent"]} «{name}»" : $"{LanguageManager.inst["conditions", "ActiveEvent"]} «{LanguageManager.inst["events", name ?? ""]}»";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCoutnryName(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    Countries country,
    Country.GovernmentType governmentType)
  {
    string color = "#006400";
    string str = $"{country}_{governmentType}";
    string text = $"{LanguageManager.inst["country_names", $"{country}_default"]} {LanguageManager.inst["conditions", "countryGetName"]} {LanguageManager.inst["country_names", str]} ";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddCoutnrySpecialName(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    Countries country)
  {
    string color = "#006400";
    string str = $"{country}_special";
    string text = $"{LanguageManager.inst["country_names", $"{country}_default"]} {LanguageManager.inst["conditions", "countryGetName"]} {LanguageManager.inst["country_names", str]} ";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddActiveModifies(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    int num,
    bool yes,
    bool time = false,
    int month = 0,
    bool change_color = false,
    string addEffects = null)
  {
    string color = yes ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", yes ? "ActiveModifiesTrue" : "ActiveModifiesFalse"]} «{LanguageManager.inst["modif_names", $"modif{num}"]}» ";
    if (time)
      text = $"{text}{(ValueType) '\n'}({StatisticUtils.GetStringDate(gameState.date.AddMonths(month), color)})";
    if (addEffects != null)
      text = $"{text}\n<color=blue>{LanguageManager.inst["modif_desc", "modifInfluence"]}</color>\n{addEffects}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddActiveModifiesDecision(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    int num,
    bool yes,
    bool time = false,
    int month = 0,
    bool change_color = true,
    string addEffects = null)
  {
    string color = yes ? (change_color ? "#00e600" : "#006400") : "#FF0000";
    string text = $"<color=#00e600>{LanguageManager.inst["conditions", yes ? "ActiveModifiesTrue" : "ActiveModifiesFalse"]} «{LanguageManager.inst["modif_names", $"modif{num}"]}»</color>";
    if (time)
      text = $"{text}{(ValueType) '\n'}({StatisticUtils.GetStringDate(gameState.date.AddMonths(month), color)})";
    if (addEffects != null)
      text = $"{text}\n{LanguageManager.inst["modif_desc", "modifInfluence"]}\n{addEffects}";
    return textFormatter.AddLine(text);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddEveryMonthInfluenceText(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter)
  {
    return textFormatter.AddLine(LanguageManager.inst["conditions", "EveryMonth"], "#C71585");
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddOnPressInfluenceText(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter)
  {
    return textFormatter.AddLine(LanguageManager.inst["events", "OnceEffect"], "#C71585");
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddDecisionTimer(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    int month = 0,
    bool change_color = false,
    int num = -1)
  {
    string color = change_color ? "#00e600" : "#006400";
    string stringDate = StatisticUtils.GetStringDate(gameState.date.AddMonths(month), color, true, num: num);
    return textFormatter.AddLine(stringDate);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddButtonTimer(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    int month = 0,
    bool change_color = false)
  {
    string color = change_color ? "#00e600" : "#006400";
    DateTime dateTime = gameState.date.AddMonths(month);
    string stringDate = StatisticUtils.GetStringDate(dateTime.AddDays((double) (1 - dateTime.Day)), color, button: true);
    return textFormatter.AddLine(stringDate);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddNewModifiesEffects(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    int num,
    string addEffects = null)
  {
    string text = string.Format(LanguageManager.inst["decision_desc", "decision36var0"], (object) LanguageManager.inst["modif_names", $"modif{num}"]);
    if (addEffects != null)
      text = $"{text}\n{LanguageManager.inst["modif_desc", "modifInfluence"]}\n{addEffects}";
    return textFormatter.AddLine(text);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddChangeModifies(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    int num,
    int znach,
    bool time = false,
    int month = 0,
    bool change_color = false)
  {
    string color = change_color ? "#00e600" : "#006400";
    string text = string.Format(LanguageManager.inst["conditions", "ChangeModifies"], (object) LanguageManager.inst["modif_names", $"modif{num}"], (object) LanguageManager.inst["modif_desc", $"modif{num}var{znach}"]);
    if (time)
      text = $"{text}{(ValueType) '\n'}({StatisticUtils.GetStringDate(gameState.date.AddMonths(month))})";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddLevelModifies(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    int num,
    int value,
    bool change_color = false,
    string addedColor = null,
    string addEffects = null)
  {
    string str = !change_color ? "#00e600" : "#006400";
    if (addedColor != null)
      str = addedColor;
    string text = $"<color={str}>{string.Format(LanguageManager.inst["conditions", value >= 0 ? "ActiveModifiesLvlUp" : "ActiveModifiesLvlDown"], (object) LanguageManager.inst["modif_names", $"modif{num}"], (object) Math.Abs(value))}</color>";
    if (addEffects != null)
      text = $"{text}\n{LanguageManager.inst["modif_desc", "modifInfluence"]}\n{addEffects}";
    return textFormatter.AddLine(text);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddConspiracy(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    bool yes,
    Characters character)
  {
    string color = yes ? "#006400" : "#FF0000";
    string text = $"{LanguageManager.inst["conditions", yes ? "DoConspiracy" : "CancelConspiracy"]} {PoliticUtils.GetPoliticFullName(GameStateManager.inst.GameState, character)}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddRelationsWithDemocraticCountries(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value)
  {
    string text = $"{LanguageManager.inst["conditions", nameof (AddRelationsWithDemocraticCountries)]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, (double) value >= 0.0 ? "#006400" : "#FF0000");
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddRelationsWithAutoritarianCountries(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value)
  {
    string text = $"{LanguageManager.inst["conditions", nameof (AddRelationsWithAutoritarianCountries)]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, (double) value >= 0.0 ? "#006400" : "#FF0000");
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddRelationsWithLeftCountries(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value)
  {
    string text = $"{LanguageManager.inst["conditions", nameof (AddRelationsWithLeftCountries)]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, (double) value >= 0.0 ? "#006400" : "#FF0000");
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddRelationsWithRightCountries(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value)
  {
    string text = $"{LanguageManager.inst["conditions", "AddRelationsWithLeftCountries"]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, (double) value >= 0.0 ? "#006400" : "#FF0000");
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddRelationsWithAutoritarianLeftCountries(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value)
  {
    string text = $"{LanguageManager.inst["conditions", nameof (AddRelationsWithAutoritarianLeftCountries)]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, (double) value >= 0.0 ? "#006400" : "#FF0000");
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddRelationsWithAutoritarianRightCountries(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value)
  {
    string text = $"{LanguageManager.inst["conditions", nameof (AddRelationsWithAutoritarianRightCountries)]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, (double) value >= 0.0 ? "#006400" : "#FF0000");
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddRelationsWithLiberalLeftCountries(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value)
  {
    string text = $"{LanguageManager.inst["conditions", nameof (AddRelationsWithLiberalLeftCountries)]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, (double) value >= 0.0 ? "#006400" : "#FF0000");
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddRelationsWithLiberalRightCountries(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    float value)
  {
    string text = $"{LanguageManager.inst["conditions", nameof (AddRelationsWithLiberalRightCountries)]}: {value:+0.##;-0.##}";
    return textFormatter.AddLine(text, (double) value >= 0.0 ? "#006400" : "#FF0000");
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddChangeDoctrine(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    DoctrineType doctrine,
    AbstractDoctrine.DoctrineBranchType branch,
    int number)
  {
    string color = "#C71585";
    int num = DoctrinesManager.inst.GetDoctrine(doctrine).Variants[branch][number];
    string text = string.Format(LanguageManager.inst["conditions", "ChangeDoctrine"], (object) LanguageManager.inst["doctrine_type_names", $"doctrine{(int) doctrine}"], (object) LanguageManager.inst["doctrine_variant_names", $"var{num}"], (object) DoctrineUtils.GetDoctrineVariantName(doctrine, gameState.doctrines[doctrine].branch, gameState.doctrines[doctrine].number));
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter AddLoan(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    int value,
    int has)
  {
    string color = value < 0 ? "#006400" : "#FF0000";
    string str;
    switch (has)
    {
      case 1:
        str = "loan_us";
        break;
      case 2:
        str = "loan_fr";
        break;
      default:
        str = "loan_imf";
        break;
    }
    string text = $"{LanguageManager.inst["economic_window", str]}{":"} {value:+0;-#}";
    return textFormatter.AddLine(text, color);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter ChangeDoctrineToOnePoint(
    this Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter,
    GameState gameState,
    DoctrineType doctrine,
    bool higher,
    AbstractDoctrine.DoctrineBranchType branch = AbstractDoctrine.DoctrineBranchType.Central)
  {
    string color = "#C71585";
    DoctrineState doctrineState = DoctrineUtils.SetSpecialSubDoctrineState(gameState, doctrine, higher, branch);
    string text = string.Format(LanguageManager.inst["conditions", "ChangeDoctrine"], (object) LanguageManager.inst["doctrine_type_names", $"doctrine{(int) doctrine}"], (object) DoctrineUtils.GetDoctrineVariantName(doctrine, doctrineState.branch, doctrineState.number), (object) DoctrineUtils.GetDoctrineVariantName(doctrine, gameState.doctrines[doctrine].branch, gameState.doctrines[doctrine].number));
    return textFormatter.AddLine(text, color);
  }
}
