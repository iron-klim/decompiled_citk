using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.DoctrinesSystem.Utils;
using Backend.Gamedesign.EventSystem.Utils;
using Backend.Managers;
using Backend.Managers.Steam;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.Utils;

public static class DoctrineUtils
{
  public static List<DoctrineState> GetRouteBetweenDoctrineStates(
    DoctrineState from,
    DoctrineState to,
    AbstractDoctrine doctrineClass)
  {
    Dictionary<DoctrineState, DoctrineState> dictionary = new Dictionary<DoctrineState, DoctrineState>();
    Queue<DoctrineState> doctrineStateQueue = new Queue<DoctrineState>();
    dictionary.Add(from, from);
    doctrineStateQueue.Enqueue(from);
    while (doctrineStateQueue.Count > 0 && !dictionary.ContainsKey(to))
    {
      DoctrineState state = doctrineStateQueue.Dequeue();
      foreach (DoctrineState incidentState in doctrineClass.GetIncidentStates(state))
      {
        if (!dictionary.ContainsKey(incidentState))
        {
          dictionary.Add(incidentState, state);
          doctrineStateQueue.Enqueue(incidentState);
        }
      }
    }
    List<DoctrineState> betweenDoctrineStates = new List<DoctrineState>();
    for (DoctrineState key = to; dictionary[key] != from; key = dictionary[key])
      betweenDoctrineStates.Add(dictionary[key]);
    betweenDoctrineStates.Reverse();
    return betweenDoctrineStates;
  }

  public static DoctrineState GetNextStepTowardsDoctrineState(
    DoctrineState from,
    DoctrineState to,
    AbstractDoctrine doctrineClass)
  {
    if (from == to)
      return from;
    List<DoctrineState> betweenDoctrineStates = DoctrineUtils.GetRouteBetweenDoctrineStates(from, to, doctrineClass);
    return betweenDoctrineStates.Count > 0 ? betweenDoctrineStates.First<DoctrineState>() : to;
  }

  public static bool IsTheFirstHigher(DoctrineState from, DoctrineState to)
  {
    return (from.branch == AbstractDoctrine.DoctrineBranchType.Top || from.branch == AbstractDoctrine.DoctrineBranchType.TopLeft || from.branch == AbstractDoctrine.DoctrineBranchType.TopRight) && (to.branch == AbstractDoctrine.DoctrineBranchType.Top || to.branch == AbstractDoctrine.DoctrineBranchType.TopLeft || to.branch == AbstractDoctrine.DoctrineBranchType.TopRight) ? from.number > to.number : ((from.branch == AbstractDoctrine.DoctrineBranchType.Bottom || from.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft || from.branch == AbstractDoctrine.DoctrineBranchType.BottomRight) && (to.branch == AbstractDoctrine.DoctrineBranchType.Bottom || to.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft || to.branch == AbstractDoctrine.DoctrineBranchType.BottomRight) ? from.number < to.number : (from.branch == AbstractDoctrine.DoctrineBranchType.Central ? to.branch == AbstractDoctrine.DoctrineBranchType.Bottom || to.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft || to.branch == AbstractDoctrine.DoctrineBranchType.BottomRight : from.branch == AbstractDoctrine.DoctrineBranchType.Top || from.branch == AbstractDoctrine.DoctrineBranchType.TopLeft || from.branch == AbstractDoctrine.DoctrineBranchType.TopRight));
  }

  public static bool GetSubDoctrineState(
    GameState gameState,
    DoctrineType doctrine,
    AbstractDoctrine.DoctrineBranchType branch,
    int number,
    bool higher)
  {
    DoctrineState doctrineState = new DoctrineState()
    {
      branch = gameState.doctrines[doctrine].branch,
      number = gameState.doctrines[doctrine].number
    };
    int num = branch == AbstractDoctrine.DoctrineBranchType.Top || branch == AbstractDoctrine.DoctrineBranchType.TopLeft ? 1 : (branch == AbstractDoctrine.DoctrineBranchType.TopRight ? 1 : 0);
    bool flag = branch == AbstractDoctrine.DoctrineBranchType.Bottom || branch == AbstractDoctrine.DoctrineBranchType.BottomLeft || branch == AbstractDoctrine.DoctrineBranchType.BottomRight;
    if (num != 0)
      return higher ? (doctrineState.branch == branch || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Top || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.TopLeft || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.TopRight) && doctrineState.number >= number : doctrineState.branch != branch && doctrineState.branch != AbstractDoctrine.DoctrineBranchType.Top && doctrineState.branch != AbstractDoctrine.DoctrineBranchType.TopLeft && doctrineState.branch != AbstractDoctrine.DoctrineBranchType.TopRight || doctrineState.number <= number;
    if (branch == AbstractDoctrine.DoctrineBranchType.Central)
      return higher ? doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Top || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.TopLeft || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.TopRight || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Central : doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Bottom || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.BottomRight || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Central;
    if (!flag)
      return false;
    return higher ? doctrineState.branch != branch && (doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Top || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.TopLeft || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.TopRight || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Central) || doctrineState.number <= number : (doctrineState.branch == branch || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Bottom || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.BottomRight) && doctrineState.number >= number;
  }

  public static DoctrineState SetSpecialSubDoctrineState(
    GameState gameState,
    DoctrineType doctrine,
    bool higher,
    AbstractDoctrine.DoctrineBranchType branch = AbstractDoctrine.DoctrineBranchType.Central)
  {
    DoctrineState doctrineState = new DoctrineState()
    {
      branch = gameState.doctrines[doctrine].branch,
      number = gameState.doctrines[doctrine].number
    };
    if (branch == AbstractDoctrine.DoctrineBranchType.Central || !DoctrinesManager.inst.GetDoctrine(doctrine).Variants.ContainsKey(branch))
    {
      DoctrineState[] doctrineStateArray = new DoctrineState[3]
      {
        new DoctrineState(),
        new DoctrineState(),
        new DoctrineState()
      };
      doctrineStateArray[0].number = 0;
      doctrineStateArray[1].number = 0;
      doctrineStateArray[2].number = 0;
      if (doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Central)
      {
        if (higher)
        {
          doctrineStateArray[0].branch = AbstractDoctrine.DoctrineBranchType.Top;
          doctrineStateArray[1].branch = AbstractDoctrine.DoctrineBranchType.TopLeft;
          doctrineStateArray[2].branch = AbstractDoctrine.DoctrineBranchType.TopRight;
          if (DoctrinesManager.inst.GetDoctrine(doctrine).Variants.ContainsKey(AbstractDoctrine.DoctrineBranchType.Top) && DoctrineUtils.GetLawAcceptanceByVotingResults(GameStateManager.inst.GameRules, gameState, doctrine, doctrineStateArray[0]))
          {
            doctrineState.number = 0;
            doctrineState.branch = AbstractDoctrine.DoctrineBranchType.Top;
          }
          else if (DoctrinesManager.inst.GetDoctrine(doctrine).Variants.ContainsKey(AbstractDoctrine.DoctrineBranchType.TopLeft) && DoctrineUtils.GetLawAcceptanceByVotingResults(GameStateManager.inst.GameRules, gameState, doctrine, doctrineStateArray[1]))
          {
            doctrineState.number = 0;
            doctrineState.branch = AbstractDoctrine.DoctrineBranchType.TopLeft;
          }
          else if (DoctrinesManager.inst.GetDoctrine(doctrine).Variants.ContainsKey(AbstractDoctrine.DoctrineBranchType.TopRight) && DoctrineUtils.GetLawAcceptanceByVotingResults(GameStateManager.inst.GameRules, gameState, doctrine, doctrineStateArray[2]))
          {
            doctrineState.number = 0;
            doctrineState.branch = AbstractDoctrine.DoctrineBranchType.TopRight;
          }
          else if (DoctrinesManager.inst.GetDoctrine(doctrine).Variants.ContainsKey(AbstractDoctrine.DoctrineBranchType.Top))
          {
            doctrineState.number = 0;
            doctrineState.branch = AbstractDoctrine.DoctrineBranchType.Top;
          }
          else if (DoctrinesManager.inst.GetDoctrine(doctrine).Variants.ContainsKey(AbstractDoctrine.DoctrineBranchType.TopLeft))
          {
            doctrineState.number = 0;
            doctrineState.branch = AbstractDoctrine.DoctrineBranchType.TopLeft;
          }
          else if (DoctrinesManager.inst.GetDoctrine(doctrine).Variants.ContainsKey(AbstractDoctrine.DoctrineBranchType.TopRight))
          {
            doctrineState.number = 0;
            doctrineState.branch = AbstractDoctrine.DoctrineBranchType.TopRight;
          }
          else
          {
            doctrineState.number = 0;
            doctrineState.branch = AbstractDoctrine.DoctrineBranchType.Central;
          }
        }
        else
        {
          doctrineStateArray[0].branch = AbstractDoctrine.DoctrineBranchType.Bottom;
          doctrineStateArray[1].branch = AbstractDoctrine.DoctrineBranchType.BottomLeft;
          doctrineStateArray[2].branch = AbstractDoctrine.DoctrineBranchType.BottomRight;
          if (DoctrinesManager.inst.GetDoctrine(doctrine).Variants.ContainsKey(AbstractDoctrine.DoctrineBranchType.Bottom) && DoctrineUtils.GetLawAcceptanceByVotingResults(GameStateManager.inst.GameRules, gameState, doctrine, doctrineStateArray[0]))
          {
            doctrineState.number = 0;
            doctrineState.branch = AbstractDoctrine.DoctrineBranchType.Bottom;
          }
          else if (DoctrinesManager.inst.GetDoctrine(doctrine).Variants.ContainsKey(AbstractDoctrine.DoctrineBranchType.BottomLeft) && DoctrineUtils.GetLawAcceptanceByVotingResults(GameStateManager.inst.GameRules, gameState, doctrine, doctrineStateArray[1]))
          {
            doctrineState.number = 0;
            doctrineState.branch = AbstractDoctrine.DoctrineBranchType.BottomLeft;
          }
          else if (DoctrinesManager.inst.GetDoctrine(doctrine).Variants.ContainsKey(AbstractDoctrine.DoctrineBranchType.BottomRight) && DoctrineUtils.GetLawAcceptanceByVotingResults(GameStateManager.inst.GameRules, gameState, doctrine, doctrineStateArray[2]))
          {
            doctrineState.number = 0;
            doctrineState.branch = AbstractDoctrine.DoctrineBranchType.BottomRight;
          }
          else if (DoctrinesManager.inst.GetDoctrine(doctrine).Variants.ContainsKey(AbstractDoctrine.DoctrineBranchType.Bottom))
          {
            doctrineState.number = 0;
            doctrineState.branch = AbstractDoctrine.DoctrineBranchType.Bottom;
          }
          else if (DoctrinesManager.inst.GetDoctrine(doctrine).Variants.ContainsKey(AbstractDoctrine.DoctrineBranchType.BottomLeft))
          {
            doctrineState.number = 0;
            doctrineState.branch = AbstractDoctrine.DoctrineBranchType.BottomLeft;
          }
          else if (DoctrinesManager.inst.GetDoctrine(doctrine).Variants.ContainsKey(AbstractDoctrine.DoctrineBranchType.BottomRight))
          {
            doctrineState.number = 0;
            doctrineState.branch = AbstractDoctrine.DoctrineBranchType.BottomRight;
          }
          else
          {
            doctrineState.number = 0;
            doctrineState.branch = AbstractDoctrine.DoctrineBranchType.Central;
          }
        }
      }
      else if (higher)
      {
        if (doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Top || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.TopRight || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.TopLeft)
        {
          if (doctrineState.number < 2)
            ++doctrineState.number;
        }
        else if (doctrineState.number > 0)
        {
          --doctrineState.number;
        }
        else
        {
          doctrineState.number = 0;
          doctrineState.branch = AbstractDoctrine.DoctrineBranchType.Central;
        }
      }
      else if (doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Bottom || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.BottomRight || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft)
      {
        if (doctrineState.number < 2)
          ++doctrineState.number;
      }
      else if (doctrineState.number > 0)
      {
        --doctrineState.number;
      }
      else
      {
        doctrineState.number = 0;
        doctrineState.branch = AbstractDoctrine.DoctrineBranchType.Central;
      }
    }
    else
    {
      switch (branch)
      {
        case AbstractDoctrine.DoctrineBranchType.TopLeft:
        case AbstractDoctrine.DoctrineBranchType.Top:
        case AbstractDoctrine.DoctrineBranchType.TopRight:
          if (higher)
          {
            if (doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Top || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.TopRight || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.TopLeft)
            {
              if (doctrineState.number < 2)
              {
                ++doctrineState.number;
                break;
              }
              break;
            }
            if (doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Central)
            {
              doctrineState.number = 0;
              doctrineState.branch = branch;
              break;
            }
            if (doctrineState.number > 0)
            {
              --doctrineState.number;
              break;
            }
            doctrineState.number = 0;
            doctrineState.branch = AbstractDoctrine.DoctrineBranchType.Central;
            break;
          }
          if (doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Top || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.TopRight || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.TopLeft)
          {
            if (doctrineState.number > 0)
            {
              --doctrineState.number;
              break;
            }
            doctrineState.number = 0;
            doctrineState.branch = AbstractDoctrine.DoctrineBranchType.Central;
            break;
          }
          break;
        case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        case AbstractDoctrine.DoctrineBranchType.Bottom:
        case AbstractDoctrine.DoctrineBranchType.BottomRight:
          if (higher)
          {
            if (doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Bottom || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.BottomRight || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft)
            {
              if (doctrineState.number > 0)
              {
                --doctrineState.number;
                break;
              }
              doctrineState.number = 0;
              doctrineState.branch = AbstractDoctrine.DoctrineBranchType.Central;
              break;
            }
            break;
          }
          if (doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Bottom || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.BottomRight || doctrineState.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft)
          {
            if (doctrineState.number < 2)
            {
              ++doctrineState.number;
              break;
            }
            break;
          }
          if (doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Central)
          {
            doctrineState.number = 0;
            doctrineState.branch = branch;
            break;
          }
          if (doctrineState.number > 0)
          {
            --doctrineState.number;
            break;
          }
          doctrineState.number = 0;
          doctrineState.branch = AbstractDoctrine.DoctrineBranchType.Central;
          break;
        default:
          doctrineState.number = 0;
          doctrineState.branch = branch;
          break;
      }
    }
    return doctrineState;
  }

  public static string GetDoctrineVariantName(DoctrineType doctrine, DoctrineState variant)
  {
    int num = DoctrinesManager.inst.GetDoctrine(doctrine).Variants[variant.branch][variant.number];
    return LanguageManager.inst["doctrine_variant_names", $"var{num}"];
  }

  public static string GetDoctrineVariantDescription(DoctrineType doctrine, DoctrineState variant)
  {
    int num = DoctrinesManager.inst.GetDoctrine(doctrine).Variants[variant.branch][variant.number];
    return LanguageManager.inst["doctrine_variant_descs", $"var{num}"];
  }

  public static string GetDoctrineVariantName(
    DoctrineType doctrine,
    AbstractDoctrine.DoctrineBranchType branch,
    int number)
  {
    int num = DoctrinesManager.inst.GetDoctrine(doctrine).Variants[branch][number];
    return LanguageManager.inst["doctrine_variant_names", $"var{num}"];
  }

  public static string GetNeedDoctrineString(
    DoctrineType doctrine,
    AbstractDoctrine.DoctrineBranchType branch,
    int number,
    bool higher,
    bool includingItself = true)
  {
    AbstractDoctrine doctrine1 = DoctrinesManager.inst.GetDoctrine(doctrine);
    int num = doctrine1.Variants[branch][number];
    int doctrineNumber = (int) doctrine1.DoctrineNumber;
    return includingItself ? $"‣ {LanguageManager.inst["doctrines_window", "doctrine_required"]} «{LanguageManager.inst["doctrine_type_names", $"doctrine{doctrineNumber}"]}»:\n— {LanguageManager.inst["doctrine_variant_names", $"var{num}"]} {LanguageManager.inst["doctrines_window", "doctrine_required_" + (higher ? "harsher" : "lenient")]}" : $"‣ {LanguageManager.inst["doctrines_window", "doctrine_required"]} «{LanguageManager.inst["doctrine_type_names", $"doctrine{doctrineNumber}"]}» {LanguageManager.inst["doctrines_window", "doctrine_required_only_" + (higher ? "harsher" : "lenient")]}\n— {LanguageManager.inst["doctrine_variant_names", $"var{num}"]}";
  }

  public static string GetNeedDoctrineString(DoctrineType doctrine, DoctrineState[] number)
  {
    AbstractDoctrine doctrine1 = DoctrinesManager.inst.GetDoctrine(doctrine);
    int doctrineNumber = (int) doctrine1.DoctrineNumber;
    string needDoctrineString = $"‣ {LanguageManager.inst["doctrines_window", "doctrine_required_OR"]} «{LanguageManager.inst["doctrine_type_names", $"doctrine{doctrineNumber}"]}»:";
    foreach (DoctrineState doctrineState in number)
    {
      int num = doctrine1.Variants[doctrineState.branch][doctrineState.number];
      needDoctrineString = $"{needDoctrineString}\n— {LanguageManager.inst["doctrine_variant_names", $"var{num}"] ?? ""}";
    }
    return needDoctrineString;
  }

  public static string GetNotNeededDoctrineString(DoctrineType doctrine, DoctrineState[] number)
  {
    AbstractDoctrine doctrine1 = DoctrinesManager.inst.GetDoctrine(doctrine);
    int doctrineNumber = (int) doctrine1.DoctrineNumber;
    string neededDoctrineString = $"‣ {LanguageManager.inst["doctrines_window", "doctrine_required"]} «{LanguageManager.inst["doctrine_type_names", $"doctrine{doctrineNumber}"]}» {LanguageManager.inst["doctrines_window", "not_equal"]}:";
    foreach (DoctrineState doctrineState in number)
    {
      int num = doctrine1.Variants[doctrineState.branch][doctrineState.number];
      neededDoctrineString = $"{neededDoctrineString}\n— {LanguageManager.inst["doctrine_variant_names", $"var{num}"] ?? ""}";
    }
    return neededDoctrineString;
  }

  public static string GetDoctrineVariantDescription(
    DoctrineType doctrine,
    AbstractDoctrine.DoctrineBranchType branch,
    int number)
  {
    int num = DoctrinesManager.inst.GetDoctrine(doctrine).Variants[branch][number];
    return LanguageManager.inst["doctrine_variant_descs", $"var{num}"];
  }

  public static (bool econ, bool foreign, bool interal) IsPlayerReformed(GameState gameState)
  {
    bool flag1 = false;
    HashSet<DoctrineType> interalDoctrines = new HashSet<DoctrineType>()
    {
      DoctrineType.TypeOfGovernment,
      DoctrineType.SeparationOfGovernmentBranches,
      DoctrineType.RelationToReligion,
      DoctrineType.CultOfPersonality,
      DoctrineType.AppointmentOfHeadOfState,
      DoctrineType.JudicialPower,
      DoctrineType.ControlOfMedia,
      DoctrineType.FreedomInArt,
      DoctrineType.LawEnforcement
    };
    if (!DoctrineUtils.IsPlannedEconomy(gameState) && !DoctrineUtils.IsTransisitionalEconomy(gameState))
      flag1 = true;
    bool flag2 = (double) gameState.doctrines.Where<KeyValuePair<DoctrineType, DoctrineState>>((Func<KeyValuePair<DoctrineType, DoctrineState>, bool>) (d => d.Key < DoctrineType.TypeOfEconomy)).Count<KeyValuePair<DoctrineType, DoctrineState>>((Func<KeyValuePair<DoctrineType, DoctrineState>, bool>) (d => d.Value.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft || d.Value.branch == AbstractDoctrine.DoctrineBranchType.Bottom || d.Value.branch == AbstractDoctrine.DoctrineBranchType.BottomRight)) > (double) gameState.doctrines.Where<KeyValuePair<DoctrineType, DoctrineState>>((Func<KeyValuePair<DoctrineType, DoctrineState>, bool>) (d => d.Key < DoctrineType.TypeOfEconomy)).Count<KeyValuePair<DoctrineType, DoctrineState>>() / 2.0;
    bool flag3 = (double) gameState.doctrines.Where<KeyValuePair<DoctrineType, DoctrineState>>((Func<KeyValuePair<DoctrineType, DoctrineState>, bool>) (d => interalDoctrines.Contains(d.Key))).Count<KeyValuePair<DoctrineType, DoctrineState>>((Func<KeyValuePair<DoctrineType, DoctrineState>, bool>) (d => d.Value.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft || d.Value.branch == AbstractDoctrine.DoctrineBranchType.Bottom || d.Value.branch == AbstractDoctrine.DoctrineBranchType.BottomRight)) > (double) gameState.doctrines.Where<KeyValuePair<DoctrineType, DoctrineState>>((Func<KeyValuePair<DoctrineType, DoctrineState>, bool>) (d => interalDoctrines.Contains(d.Key))).Count<KeyValuePair<DoctrineType, DoctrineState>>() / 2.0;
    return (flag1, flag2, flag3);
  }

  public static bool IsPlayerAnEnemyForTheUS(GameState gameState, int addPoint = 0)
  {
    float num1 = 0.0f;
    if (gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.DiplomacyLine].number > 0)
      num1 += (float) (gameState.doctrines[DoctrineType.DiplomacyLine].number * 5);
    else if (gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Top)
      num1 += 2.5f;
    else if (gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      num1 -= (float) (gameState.doctrines[DoctrineType.DiplomacyLine].number + 1) * 2.5f;
    float num2 = gameState.doctrines[DoctrineType.InternationalDepartment].branch != AbstractDoctrine.DoctrineBranchType.Top ? (gameState.doctrines[DoctrineType.InternationalDepartment].branch != AbstractDoctrine.DoctrineBranchType.Central ? num1 - (float) (gameState.doctrines[DoctrineType.InternationalDepartment].number + 1) * 2.5f : num1 + 2.5f) : num1 + (float) ((gameState.doctrines[DoctrineType.InternationalDepartment].number + 1) * 5);
    if (gameState.doctrines[DoctrineType.InternationalTreaties].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.InternationalTreaties].number > 0)
      num2 += (float) (gameState.doctrines[DoctrineType.InternationalTreaties].number * 5);
    else if (gameState.doctrines[DoctrineType.InternationalTreaties].branch == AbstractDoctrine.DoctrineBranchType.Top)
      num2 += 2.5f;
    else if (gameState.doctrines[DoctrineType.InternationalTreaties].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      num2 -= (float) (gameState.doctrines[DoctrineType.InternationalTreaties].number + 1) * 2.5f;
    if (DoctrineUtils.IsPlannedEconomy(gameState))
      num2 += 5f;
    else if (!DoctrineUtils.IsTransisitionalEconomy(gameState))
      num2 -= 5f;
    if (DoctrineUtils.IsPlayerReformed(gameState).interal)
      num2 -= 5f;
    return (double) num2 + (double) addPoint > 5.0;
  }

  public static int NatoCollapsePoints(GameState gameState)
  {
    int num1 = 0;
    Countries? puppetOf;
    if (gameState.countries[Countries.France].rulingPartyName != Country.PartyName.LiberalConservativeParty && gameState.countries[Countries.France].rulingPartyName != Country.PartyName.SocialistParty && gameState.countries[Countries.France].rulingPartyName != Country.PartyName.PopulistConservativeParty)
    {
      puppetOf = gameState.countries[Countries.France].puppetOf;
      Countries countries = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
        goto label_3;
    }
    num1 += 2;
label_3:
    if (gameState.countries[Countries.Britain].rulingPartyName != Country.PartyName.LeftPragmatismParty && gameState.countries[Countries.Britain].rulingPartyName != Country.PartyName.SocialistParty && gameState.countries[Countries.Britain].rulingPartyName != Country.PartyName.PopulistConservativeParty)
    {
      puppetOf = gameState.countries[Countries.Britain].puppetOf;
      Countries countries = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
        goto label_6;
    }
    ++num1;
label_6:
    if (gameState.countries[Countries.Greece].militaryAlliance != Country.MilitaryAllianceType.OfficialNeutrality && gameState.countries[Countries.Greece].militaryAlliance != Country.MilitaryAllianceType.None)
    {
      puppetOf = gameState.countries[Countries.Greece].puppetOf;
      Countries countries = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
        goto label_9;
    }
    ++num1;
label_9:
    Countries key = !gameState.countries.ContainsKey(Countries.UnitedGermanyAustria) || !gameState.countries[Countries.UnitedGermanyAustria].activeInGame ? Countries.UnitedGermany : Countries.UnitedGermanyAustria;
    Country country1;
    if (gameState.countries.TryGetValue(key, out country1) && country1.activeInGame && (country1.militaryAlliance == Country.MilitaryAllianceType.OfficialNeutrality || country1.militaryAlliance == Country.MilitaryAllianceType.None))
      ++num1;
    puppetOf = gameState.countries[Countries.France].puppetOf;
    Countries countries1 = Countries.France;
    if (!(puppetOf.GetValueOrDefault() == countries1 & puppetOf.HasValue))
      ++num1;
    if (gameState.eventsDone.ContainsKey(242))
      ++num1;
    if (gameState.eventsDone.ContainsKey(243))
      ++num1;
    if (gameState.activeModificators.ContainsKey(27))
      ++num1;
    if ((double) gameState.AmericanEconomyLevel < 20.0)
      num1 += 2;
    else if ((double) gameState.AmericanEconomyLevel < 40.0)
      ++num1;
    if ((double) gameState.AmericanArmyLevel < 20.0)
      num1 += 2;
    else if ((double) gameState.AmericanArmyLevel < 40.0)
      ++num1;
    if ((double) gameState.AmericanPopularHappiness < 20.0)
      num1 += 2;
    else if ((double) gameState.AmericanPopularHappiness < 40.0)
      ++num1;
    if (gameState.doctrines[DoctrineType.InternationalDepartment].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.InternationalDepartment].number == 1)
      num1 += 2;
    if (!gameState.eventsDone.ContainsKey(317) || gameState.countries[Countries.Italy].rulingPartyName != Country.PartyName.CommunistParty && gameState.countries[Countries.Italy].rulingPartyName != Country.PartyName.PopulistConservativeParty)
    {
      puppetOf = gameState.countries[Countries.Italy].puppetOf;
      Countries countries2 = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries2 & puppetOf.HasValue))
      {
        if (gameState.countries[Countries.Italy].rulingPartyName == Country.PartyName.SocialistParty || gameState.countries[Countries.Italy].rulingPartyName == Country.PartyName.PopulistConservativeParty)
        {
          ++num1;
          goto label_38;
        }
        goto label_38;
      }
    }
    ++num1;
label_38:
    int num2 = num1 - gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Key >= Countries.Poland && c.Key <= Countries.Luzhica)).Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance != Country.EconomyAllianceType.COMECON)) * 2;
    if (gameState.doctrines[DoctrineType.COMECON].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.InternationalTreaties].number == 2)
      --num2;
    if (gameState.doctrines[DoctrineType.InternationalTreaties].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.InternationalTreaties].number == 2)
      --num2;
    if (gameState.currentWars.ContainsKey(Wars.AfganWar))
      --num2;
    if (gameState.currentWars.ContainsKey(Wars.ChineseWar))
      ++num2;
    if (gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Central)
      --num2;
    else if (gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      num2 -= 2;
    if (gameState.countries[Countries.China].economyAlliance == Country.EconomyAllianceType.COMECON || gameState.countries[Countries.China].economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON)
      --num2;
    if (gameState.countries[Countries.France].rulingPartyName == Country.PartyName.CentristParty)
      --num2;
    if (gameState.countries[Countries.Britain].rulingPartyName == Country.PartyName.LiberalConservativeParty)
      num2 -= 2;
    Country country2;
    if (gameState.countries.TryGetValue(Countries.FRG, out country2) && country2.activeInGame && (country2.rulingPartyName == Country.PartyName.LiberalCorporativismParty || country2.rulingPartyName == Country.PartyName.LiberalConservativeParty || country2.rulingPartyName == Country.PartyName.LiberalProgressiveParty))
      --num2;
    if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
      num2 -= 4 - gameState.Defcon;
    return num2;
  }

  public static bool CheckContradictoryDoctrines(
    this GameState gameState,
    DoctrineType doctrine,
    DoctrineState doctrineState)
  {
    List<(bool, string)> valueTupleList = new List<(bool, string)>();
    DoctrinesManager.inst.GetDoctrine(doctrine).GetConditions(gameState, GameStateManager.inst.GameRules, doctrineState.branch, doctrineState.number, valueTupleList, true);
    return valueTupleList.Any<(bool, string)>((Func<(bool, string), bool>) (c => !c.Item1));
  }

  public static void AddDoctrineBlocking(
    this GameState gameState,
    DoctrineType doctrine,
    TimeSpan time)
  {
    DateTime dateTime = gameState.date + time;
    if (gameState.doctrineChangeBlocks.ContainsKey(doctrine))
    {
      if (!(gameState.doctrineChangeBlocks[doctrine] < dateTime))
        return;
      gameState.doctrineChangeBlocks[doctrine] = dateTime;
    }
    else
      gameState.doctrineChangeBlocks.Add(doctrine, dateTime);
  }

  public static void HandleDoctrineTransition(
    GameState gameState,
    DoctrineType doctrineNumber,
    DoctrineState oldState,
    bool prolongedTransition)
  {
    if (!DoctrinesManager.inst.GetDoctrine(doctrineNumber).SupportsTransition)
      return;
    DoctrineState doctrineState = new DoctrineState(gameState.doctrines[doctrineNumber]);
    gameState.doctrines[doctrineNumber] = oldState;
    Debug.Log((object) $"Начинаем переход доктрины {doctrineNumber} с {oldState} на {doctrineState}, который закончится {gameState.date.AddDays((double) DoctrineUtils.GetDoctrineTransitionTime(gameState, prolongedTransition, doctrineNumber)).ToShortDateString()}");
    gameState.doctrineTransitions[doctrineNumber] = new DoctrineTransitionState()
    {
      newState = doctrineState,
      transitionEndDate = gameState.date.AddDays((double) DoctrineUtils.GetDoctrineTransitionTime(gameState, prolongedTransition, doctrineNumber)),
      prolongedTransition = prolongedTransition,
      isDone = false
    };
  }

  public static void ChangeDoctrine(
    GameState gameState,
    DoctrineType doctrineNumber,
    int newVariant,
    AbstractDoctrine.DoctrineBranchType branch)
  {
    DoctrineState oldState = new DoctrineState(gameState.doctrines[doctrineNumber]);
    gameState.doctrines[doctrineNumber].branch = branch;
    gameState.doctrines[doctrineNumber].number = newVariant;
    DoctrineUtils.SetDoctrineBlockingTime(gameState, doctrineNumber);
    AchievmentsManager.inst.TickGameAchievements(gameState, GameStateManager.inst.GameScenario, GameStateManager.inst.GameRules);
    DoctrineUtils.HandleDoctrineTransition(gameState, doctrineNumber, oldState, true);
  }

  public static void SetDoctrineBlockingTime(GameState gameState, DoctrineType DoctrineNumber)
  {
    gameState.AddDoctrineBlocking(DoctrineNumber, TimeSpan.FromDays((double) DoctrineUtils.GetDoctrineBlockingTime(gameState, DoctrineNumber)));
  }

  public static int GetDoctrineTransitionTime(
    GameState gameState,
    bool prolongedTransition,
    DoctrineType DoctrineNumber)
  {
    return DoctrineUtils.GetDoctrineBlockingTime(gameState, DoctrineNumber) * (prolongedTransition ? 2 : 1);
  }

  public static int GetDoctrineBlockingTime(GameState gameState, DoctrineType DoctrineNumber)
  {
    float num1;
    switch (gameState.difficulty)
    {
      case Difficulty.Arcade:
        num1 = 0.5f;
        break;
      case Difficulty.AntiSovietDream:
      case Difficulty.AntiRevisionism:
        num1 = 2f;
        break;
      case Difficulty.FreeMode:
        num1 = 0.0f;
        break;
      default:
        num1 = 1f;
        break;
    }
    float num2 = num1;
    int num3;
    switch (DoctrineNumber)
    {
      case DoctrineType.COMECON:
        num3 = 180;
        break;
      case DoctrineType.TypeOfEconomy:
        num3 = 240 /*0xF0*/;
        break;
      case DoctrineType.TypeOfGovernment:
        num3 = 180;
        break;
      case DoctrineType.StateStructure:
        num3 = 240 /*0xF0*/;
        break;
      default:
        num3 = 120;
        break;
    }
    int num4 = num3;
    switch (DoctrineUtils.GetCurrentLawEnactmentType(gameState))
    {
      case LawEnactmentType.Ruler:
      case LawEnactmentType.Referendum:
        return Mathf.RoundToInt((float) (num4 + 30) * num2);
      default:
        return Mathf.RoundToInt((float) num4 * num2);
    }
  }

  public static void RemoveDoctrineBlocking(this GameState gameState, DoctrineType doctrine)
  {
    if (!gameState.doctrineChangeBlocks.ContainsKey(doctrine))
      return;
    gameState.doctrineChangeBlocks.Remove(doctrine);
  }

  public static void CheeckNeedParties(
    this GameState gameState,
    DoctrineState doctrineOld,
    DoctrineState doctrineNew)
  {
    if (doctrineNew.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrineNew.number == 1)
    {
      foreach (KeyValuePair<Factions, FactionState> keyValuePair in gameState.factionsStates.Where<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (f => f.Value.factionBanState == FactionState.FactionBanState.Banned)))
        HighCouncilUtils.ChangeFactionBanState(gameState, keyValuePair.Key, FactionState.FactionBanState.Legal);
    }
    else if (doctrineNew.branch == AbstractDoctrine.DoctrineBranchType.TopRight && doctrineNew.number == 0)
    {
      foreach (KeyValuePair<Factions, FactionState> factionsState in gameState.factionsStates)
      {
        if (factionsState.Key == Factions.SocialPatriot || factionsState.Key == Factions.NationalLiberal || factionsState.Key == Factions.LiberalDemocracy)
          HighCouncilUtils.ChangeFactionBanState(gameState, factionsState.Key, FactionState.FactionBanState.Banned);
        else
          HighCouncilUtils.ChangeFactionBanState(gameState, factionsState.Key, FactionState.FactionBanState.Legal);
      }
    }
    if (DoctrineUtils.IsThisDoctrineOneParty(doctrineOld) && !DoctrineUtils.IsThisDoctrineOneParty(doctrineNew) || !DoctrineUtils.IsThisDoctrineOneParty(doctrineOld) && DoctrineUtils.IsThisDoctrineOneParty(doctrineNew))
    {
      gameState.doctrines[DoctrineType.TypeOfGovernment].branch = doctrineNew.branch;
      gameState.doctrines[DoctrineType.TypeOfGovernment].number = doctrineNew.number;
      if (gameState.activeModificators.ContainsKey(69))
        gameState.activeModificators.Remove(69);
      if (gameState.currentEventsIds.Contains((30, false)) || gameState.currentEventsIds.Contains((30, true)))
        return;
      EventManager.inst.ProccessEventImmediately(gameState, 30, true);
    }
    else
    {
      gameState.doctrines[DoctrineType.TypeOfGovernment].branch = doctrineNew.branch;
      gameState.doctrines[DoctrineType.TypeOfGovernment].number = doctrineNew.number;
      if (!gameState.activeModificators.ContainsKey(69))
        return;
      gameState.activeModificators.Remove(69);
      if (gameState.currentEventsIds.Contains((30, false)) || gameState.currentEventsIds.Contains((30, true)))
        return;
      EventManager.inst.ProccessEventImmediately(gameState, 30, true);
    }
  }

  public static bool IsOneParty(GameState gameState)
  {
    if (gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopRight || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopLeft || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.Central)
      return true;
    return gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0;
  }

  public static bool IsThisDoctrineOneParty(DoctrineState doc)
  {
    if (doc.branch == AbstractDoctrine.DoctrineBranchType.TopRight || doc.branch == AbstractDoctrine.DoctrineBranchType.TopLeft || doc.branch == AbstractDoctrine.DoctrineBranchType.Central)
      return true;
    return doc.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doc.number == 0;
  }

  public static bool IsPlannedEconomy(GameState gameState)
  {
    return DoctrineUtils.IsThisDoctrinePlannedEconomy(gameState.doctrines[DoctrineType.TypeOfEconomy]);
  }

  public static bool IsMarketEconomy(GameState gameState)
  {
    return !DoctrineUtils.IsThisDoctrinePlannedEconomy(gameState.doctrines[DoctrineType.TypeOfEconomy]) && !DoctrineUtils.IsThisDoctrineTransisitionalEconomy(gameState.doctrines[DoctrineType.TypeOfEconomy]);
  }

  public static bool IsTransisitionalEconomy(GameState gameState)
  {
    return DoctrineUtils.IsThisDoctrineTransisitionalEconomy(gameState.doctrines[DoctrineType.TypeOfEconomy]);
  }

  public static bool IsThisDoctrinePlannedEconomy(DoctrineState doc)
  {
    if (doc.branch == AbstractDoctrine.DoctrineBranchType.Top || doc.branch == AbstractDoctrine.DoctrineBranchType.TopLeft || doc.branch == AbstractDoctrine.DoctrineBranchType.TopRight || doc.branch == AbstractDoctrine.DoctrineBranchType.Central)
      return true;
    return doc.branch == AbstractDoctrine.DoctrineBranchType.Bottom && doc.number == 0;
  }

  public static bool IsThisDoctrineTransisitionalEconomy(DoctrineState doc)
  {
    if (doc.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doc.number < 2 || doc.branch == AbstractDoctrine.DoctrineBranchType.Bottom && doc.number == 1)
      return true;
    return doc.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doc.number <= 1;
  }

  public static int GetDoctrineDistance(
    DoctrineState from,
    DoctrineState to,
    AbstractDoctrine doctrineClass)
  {
    return from == to ? 0 : DoctrineUtils.GetRouteBetweenDoctrineStates(from, to, doctrineClass).Count + 1;
  }

  public static Dictionary<Factions, bool> GetVotingResults(
    GameRules gameRules,
    GameState gameState,
    DoctrineType doctrine,
    DoctrineState newState)
  {
    Dictionary<Factions, bool> votingResults = new Dictionary<Factions, bool>();
    DoctrineState doctrine1 = gameState.doctrines[doctrine];
    AbstractDoctrine doctrine2 = DoctrinesManager.inst.GetDoctrine(doctrine);
    foreach (Factions key in (Factions[]) Enum.GetValues(typeof (Factions)))
    {
      int num = DoctrineUtils.GetDoctrineDistance(doctrine1, gameRules.targetDoctrines[doctrine][key], doctrine2) - DoctrineUtils.GetDoctrineDistance(newState, gameRules.targetDoctrines[doctrine][key], doctrine2);
      if (num > 0)
        votingResults.Add(key, true);
      else if (num < 0)
        votingResults.Add(key, false);
      else if (gameRules.targetDoctrines[doctrine][key] == doctrine1)
        votingResults.Add(key, false);
      else if (HighCouncilUtils.GetLeadingFaction(gameState) == key)
        votingResults.Add(key, false);
      else
        votingResults.Add(key, true);
    }
    return votingResults;
  }

  public static LawEnactmentType GetCurrentLawEnactmentType(GameState gameState)
  {
    if (gameState.doctrines[DoctrineType.LegislationLaw].branch != AbstractDoctrine.DoctrineBranchType.Top)
      return LawEnactmentType.Referendum;
    if (gameState.doctrines[DoctrineType.LegislationLaw].number == 2)
      return LawEnactmentType.Ruler;
    return gameState.doctrines[DoctrineType.LegislationLaw].number == 1 ? LawEnactmentType.Party : LawEnactmentType.Parliament;
  }

  public static bool GetLawAcceptanceByVotingResults(
    GameRules gameRules,
    GameState gameState,
    DoctrineType doctrine,
    DoctrineState newState)
  {
    Dictionary<Factions, int> dictionary = new Dictionary<Factions, int>();
    gameState.GetDisplayableParliamentState(dictionary);
    return DoctrineUtils.GetVotingResults(gameRules, gameState, doctrine, newState).Join<KeyValuePair<Factions, bool>, KeyValuePair<Factions, int>, Factions, int>((IEnumerable<KeyValuePair<Factions, int>>) dictionary, (Func<KeyValuePair<Factions, bool>, Factions>) (pair => pair.Key), (Func<KeyValuePair<Factions, int>, Factions>) (pair => pair.Key), (Func<KeyValuePair<Factions, bool>, KeyValuePair<Factions, int>, int>) ((outer, inner) => inner.Value * (outer.Value ? 1 : -1))).Sum() > 0;
  }

  public static (bool result, float powerYes, float powerNo, int countYes, int countNo, List<Characters> yesVotes, List<Characters> noVotes) GetLawAcceptanceByParty(
    GameRules gameRules,
    GameState gameState,
    DoctrineType doctrine,
    DoctrineState newState)
  {
    int coefficient = doctrine == DoctrineType.DiplomacyLine || doctrine == DoctrineType.TypeOfEconomy || doctrine == DoctrineType.TypeOfGovernment ? 51 : 35;
    IEnumerable<(Characters, CharacterInfo, float)> source1 = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter)).Select<KeyValuePair<Characters, CharacterInfo>, (Characters, CharacterInfo, float)>((Func<KeyValuePair<Characters, CharacterInfo>, (Characters, CharacterInfo, float)>) (pair => (pair.Key, pair.Value, pair.Key.GetRelationsTo(gameState.gameCharacter, gameState, gameRules) + (DoctrineUtils.LikeDoctrineByPolitican(gameRules, gameState, doctrine, newState, pair.Key) ? (float) coefficient : (float) -coefficient))));
    IEnumerable<(Characters, CharacterInfo, float)> source2 = source1.Where<(Characters, CharacterInfo, float)>((Func<(Characters, CharacterInfo, float), bool>) (pol => (double) pol.Rel > 50.0));
    IEnumerable<(Characters, CharacterInfo, float)> source3 = source1.Where<(Characters, CharacterInfo, float)>((Func<(Characters, CharacterInfo, float), bool>) (pol => (double) pol.Rel <= 50.0));
    float num1 = source2.Sum<(Characters, CharacterInfo, float)>((Func<(Characters, CharacterInfo, float), float>) (pol => (float) ((double) pol.Rel * (double) pol.Value.Power * 0.009999999776482582)));
    float num2 = source3.Sum<(Characters, CharacterInfo, float)>((Func<(Characters, CharacterInfo, float), float>) (pol => pol.Value.Power));
    return ((double) num1 > (double) num2, num1, num2, source2.Count<(Characters, CharacterInfo, float)>(), source3.Count<(Characters, CharacterInfo, float)>(), source2.Select<(Characters, CharacterInfo, float), Characters>((Func<(Characters, CharacterInfo, float), Characters>) (p => p.Key)).ToList<Characters>(), source3.Select<(Characters, CharacterInfo, float), Characters>((Func<(Characters, CharacterInfo, float), Characters>) (p => p.Key)).ToList<Characters>());
  }

  public static bool GetLawAcceptanceByReferendum(GameState gameState)
  {
    return (double) DoctrineUtils.GetForPercentFromReferendum(gameState) > 50.0;
  }

  public static float GetForPercentFromReferendum(GameState gameState)
  {
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    float num = (float) (1.0 - (1.0 - (double) gameState.IntelligentsiaLoyalty / 100.0) / 3.0) * (float) (1.0 - (1.0 - (double) gameState.UnityLevel / 100.0) / 2.0) * (float) (1.0 - (double) gameState.RadicalsPower / 100.0 / 1.0);
    Func<Countries, float> selector = (Func<Countries, float>) (country => gameState.countries[country].RelationshipWithPlayer);
    return republicsOfPlayerKeys.Average<Countries>(selector) * num;
  }

  public static bool LikeDoctrineByPolitican(
    GameRules gameRules,
    GameState gameState,
    DoctrineType doctrine,
    DoctrineState newState,
    Characters character)
  {
    Factions factionFromPolitician = PoliticUtils.GetFactionFromPolitician(gameState, character);
    DoctrineState doctrine1 = gameState.doctrines[doctrine];
    AbstractDoctrine doctrine2 = DoctrinesManager.inst.GetDoctrine(doctrine);
    int num = DoctrineUtils.GetDoctrineDistance(doctrine1, gameRules.targetDoctrines[doctrine][factionFromPolitician], doctrine2) - DoctrineUtils.GetDoctrineDistance(newState, gameRules.targetDoctrines[doctrine][factionFromPolitician], doctrine2);
    return num > 0 || num >= 0 && !(gameRules.targetDoctrines[doctrine][factionFromPolitician] == doctrine1) && PoliticUtils.GetRankOfPoliticianByPower(gameState, character) > 20;
  }

  public static (int, int) GetLawAcceptancePrice(
    GameState gameState,
    DoctrineType doctrine,
    DoctrineState newState)
  {
    (int, int) lawAcceptancePrice = (0, 0);
    switch (DoctrineUtils.GetCurrentLawEnactmentType(gameState))
    {
      case LawEnactmentType.Ruler:
        lawAcceptancePrice = (50, 50);
        if (doctrine == DoctrineType.DiplomacyLine || doctrine == DoctrineType.TypeOfEconomy || doctrine == DoctrineType.TypeOfGovernment)
        {
          lawAcceptancePrice.Item1 *= 10;
          lawAcceptancePrice.Item2 *= 10;
          break;
        }
        break;
      case LawEnactmentType.Party:
        lawAcceptancePrice = (25, 25);
        if (doctrine == DoctrineType.DiplomacyLine || doctrine == DoctrineType.TypeOfEconomy || doctrine == DoctrineType.TypeOfGovernment)
        {
          lawAcceptancePrice.Item1 *= 10;
          lawAcceptancePrice.Item2 *= 10;
          break;
        }
        break;
      case LawEnactmentType.Parliament:
        lawAcceptancePrice = (5, 5);
        if (doctrine == DoctrineType.DiplomacyLine || doctrine == DoctrineType.TypeOfEconomy || doctrine == DoctrineType.TypeOfGovernment)
        {
          lawAcceptancePrice.Item1 *= 10;
          lawAcceptancePrice.Item2 *= 10;
          break;
        }
        break;
      case LawEnactmentType.Referendum:
        lawAcceptancePrice = (50, 50);
        if (doctrine == DoctrineType.DiplomacyLine || doctrine == DoctrineType.TypeOfEconomy || doctrine == DoctrineType.TypeOfGovernment)
        {
          lawAcceptancePrice.Item1 *= 10;
          lawAcceptancePrice.Item2 *= 10;
          break;
        }
        break;
    }
    return lawAcceptancePrice;
  }

  public static void TickDoctrines(GameState gameState, GameRules gameRules)
  {
    IEnumerable<AbstractDoctrine> allDoctrines = DoctrinesManager.inst.GetAllDoctrines();
    IEnumerable<AbstractDoctrine> abstractDoctrines1 = allDoctrines.Where<AbstractDoctrine>((Func<AbstractDoctrine, bool>) (d => d.DoctrineNumber <= DoctrineType.COMECON));
    IEnumerable<AbstractDoctrine> abstractDoctrines2 = allDoctrines.Where<AbstractDoctrine>((Func<AbstractDoctrine, bool>) (d => d.DoctrineNumber > DoctrineType.COMECON && d.DoctrineNumber <= DoctrineType.TradeUnions));
    IEnumerable<AbstractDoctrine> abstractDoctrines3 = allDoctrines.Where<AbstractDoctrine>((Func<AbstractDoctrine, bool>) (d => d.DoctrineNumber > DoctrineType.TradeUnions));
    StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.EconomyDoctrines);
    foreach (AbstractDoctrine abstractDoctrine in abstractDoctrines2)
    {
      abstractDoctrine.DoInfluence(gameState);
      abstractDoctrine.DoTransitionInfluence(gameState);
    }
    StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.EconomyDoctrines);
    StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.InternalDoctrines);
    foreach (AbstractDoctrine abstractDoctrine in abstractDoctrines3)
    {
      abstractDoctrine.DoInfluence(gameState);
      abstractDoctrine.DoTransitionInfluence(gameState);
    }
    StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.InternalDoctrines);
    StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.DiplomacyDoctrines);
    foreach (AbstractDoctrine abstractDoctrine in abstractDoctrines1)
    {
      abstractDoctrine.DoInfluence(gameState);
      abstractDoctrine.DoTransitionInfluence(gameState);
    }
    StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.DiplomacyDoctrines);
  }

  public static void TickDoctrineTransitions(GameState gameState, GameRules gameRules)
  {
    foreach (KeyValuePair<DoctrineType, DoctrineTransitionState> keyValuePair in gameState.doctrineTransitions.ToList<KeyValuePair<DoctrineType, DoctrineTransitionState>>())
    {
      if (!keyValuePair.Value.isDone && keyValuePair.Value.transitionEndDate <= gameState.date)
      {
        if (keyValuePair.Key == DoctrineType.TypeOfGovernment)
          gameState.CheeckNeedParties(gameState.doctrines[keyValuePair.Key], keyValuePair.Value.newState);
        gameState.doctrines[keyValuePair.Key] = new DoctrineState(keyValuePair.Value.newState);
        gameState.doctrineTransitions[keyValuePair.Key].isDone = true;
        gameState.doctrineTransitions[keyValuePair.Key].transitionEndDate = gameState.date;
      }
    }
  }

  internal static object GetDoctrineVariantName(
    DoctrineType item1,
    IEnumerable<(DoctrineType Key, DoctrineState Value, DoctrineState Res)> conspiracyDoctrines)
  {
    throw new NotImplementedException();
  }
}
