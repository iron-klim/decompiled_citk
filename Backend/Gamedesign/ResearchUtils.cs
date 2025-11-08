using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.TechnologiesSystem.Technologies;
using Backend.Gamedesign.TechnologiesSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign;

public static class ResearchUtils
{
  public static string GetResearchImpactDesc(GameState gameState, int ID)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    int num1 = ID;
    if (num1 == 0)
    {
      textFormatter.AddDecisionAvailable(9);
      textFormatter.AddDecisionAvailable(10);
    }
    else if (num1 <= 0 || num1 > 5)
    {
      if (num1 == 6)
      {
        textFormatter.AddDecisionAvailable(16 /*0x10*/);
        textFormatter.AddDecisionAvailable(17);
      }
      else
      {
        int num2 = num1;
        if (num2 > 6 && num2 <= 9)
        {
          textFormatter.AddDecisionAvailable(11 + ID);
        }
        else
        {
          int num3 = num1;
          if (num3 <= 9 || num3 > 16 /*0x10*/)
          {
            switch (num1)
            {
              case 17:
                textFormatter.AddDecisionAvailable(31 /*0x1F*/);
                textFormatter.AddDecisionAvailable(32 /*0x20*/);
                break;
              case 18:
                for (int decision = 33; decision < 37; ++decision)
                  textFormatter.AddDecisionAvailable(decision);
                for (int decision = 75; decision < 80 /*0x50*/; ++decision)
                  textFormatter.AddDecisionAvailable(decision);
                break;
              case 19:
                textFormatter.AddDecisionAvailable(37);
                textFormatter.AddDecisionAvailable(38);
                break;
              case 20:
                textFormatter.AddDecisionAvailable(39);
                textFormatter.AddDecisionAvailable(138);
                break;
              case 21:
                textFormatter.AddDecisionAvailable(40);
                textFormatter.AddDecisionAvailable(41);
                break;
              default:
                int num4 = num1;
                if (num4 <= 21 || num4 > 49 || num4 > 45 && num4 < 49)
                {
                  switch (num1)
                  {
                    case 46:
                      textFormatter.AddDecisionAvailable(68);
                      break;
                    case 47:
                      textFormatter.AddDecisionAvailable(66);
                      break;
                    case 48 /*0x30*/:
                      textFormatter.AddDecisionAvailable(67);
                      break;
                    case 50:
                      textFormatter.AddActiveModifies(gameState, 87, true).AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "blue");
                      if (gameState.countries[Countries.USA].activeInGame)
                        textFormatter.AddAmericanEconomyLevel(gameState, -0.33333334f).AddAmericanArmyLevel(gameState, 0.33333334f).AddAmericanPopularHappiness(gameState, 0.33333334f);
                      textFormatter.AddSpecialServicesLoyalty(-0.33333334f).AddMilitaryStaffLoyalty(-0.5f);
                      break;
                    case 51:
                      textFormatter.AddLevelModifies(gameState, 87, 1, true);
                      break;
                    case 52:
                      textFormatter.AddText($"{LanguageManager.inst["modif_desc", "modif87var2"]} {CountryUtils.GetCountryName(gameState, Countries.USA, true)}", "#FF0000");
                      break;
                    case 53:
                      textFormatter.AddText($"{string.Format(LanguageManager.inst["conditions", "TechDeactive"], (object) LanguageManager.inst["science_names", "tech18"])}: {(gameState.technologies[ScienceTree.SpaceProgram][8].state != TechnologyStatus.TechnologyState.Completed ? "<sprite=0>" : "<sprite=1>")}", "blue").AddLevelModifies(gameState, 87, 3, true).AddText($"{string.Format(LanguageManager.inst["conditions", "TechActive"], (object) LanguageManager.inst["science_names", "tech18"])}: {(gameState.technologies[ScienceTree.SpaceProgram][8].state == TechnologyStatus.TechnologyState.Completed ? "<sprite=0>" : "<sprite=1>")}", "blue").AddLevelModifies(gameState, 87, 1, true);
                      break;
                    case 54:
                      textFormatter.AddText($"{string.Format(LanguageManager.inst["conditions", "TechDeactive"], (object) LanguageManager.inst["science_names", "tech19"])}: {(gameState.technologies[ScienceTree.SpaceProgram][9].state != TechnologyStatus.TechnologyState.Completed ? "<sprite=0>" : "<sprite=1>")}", "blue").AddLevelModifies(gameState, 87, 3, true).AddText($"{string.Format(LanguageManager.inst["conditions", "TechActive"], (object) LanguageManager.inst["science_names", "tech19"])}: {(gameState.technologies[ScienceTree.SpaceProgram][9].state == TechnologyStatus.TechnologyState.Completed ? "<sprite=0>" : "<sprite=1>")}", "blue").AddLevelModifies(gameState, 87, 1, true);
                      break;
                    case 55:
                      textFormatter.AddLevelModifies(gameState, 61, 1, true);
                      break;
                    case 56:
                      textFormatter.AddActiveModifies(gameState, 57, true).AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "blue").AddIntelligentsiaLoyalty(0.1f).AddRadicalsPower(-0.1f).AddHealthCare(-0.14285715f).AddSelfFulfillment(-0.125f).AddEducation(-0.1f);
                      textFormatter.AddText(LanguageManager.inst["events", "OnceEffect"], "blue");
                      textFormatter.AddActiveModifies(gameState, 12, false);
                      break;
                    case 57:
                      textFormatter.AddText($"{string.Format(LanguageManager.inst["conditions", "TechDeactive"], (object) LanguageManager.inst["science_names", "tech2"])}: {(gameState.technologies[ScienceTree.Computers][2].state != TechnologyStatus.TechnologyState.Completed ? "<sprite=0>" : "<sprite=1>")}", "blue").AddLevelModifies(gameState, 61, 3, true).AddText($"{string.Format(LanguageManager.inst["conditions", "TechActive"], (object) LanguageManager.inst["science_names", "tech2"])}: {(gameState.technologies[ScienceTree.Computers][2].state == TechnologyStatus.TechnologyState.Completed ? "<sprite=0>" : "<sprite=1>")}", "blue").AddLevelModifies(gameState, 61, 1, true);
                      break;
                    case 58:
                      textFormatter.AddText($"{string.Format(LanguageManager.inst["conditions", "TechDeactive"], (object) LanguageManager.inst["science_names", "tech28"])}: {(gameState.technologies[ScienceTree.Agriculture][8].state != TechnologyStatus.TechnologyState.Completed ? "<sprite=0>" : "<sprite=1>")}", "blue").AddLevelModifies(gameState, 61, 3, true).AddText($"{string.Format(LanguageManager.inst["conditions", "TechActive"], (object) LanguageManager.inst["science_names", "tech28"])}: {(gameState.technologies[ScienceTree.Agriculture][8].state == TechnologyStatus.TechnologyState.Completed ? "<sprite=0>" : "<sprite=1>")}", "blue").AddLevelModifies(gameState, 61, 1, true);
                      break;
                    case 59:
                      List<int> intList = new List<int>();
                      intList.Add(80 /*0x50*/);
                      intList.Add(81);
                      intList.Add(83);
                      textFormatter.AddText(LanguageManager.inst["buttons_desc", "tech59Conditions"], "blue");
                      using (List<int>.Enumerator enumerator = intList.GetEnumerator())
                      {
                        while (enumerator.MoveNext())
                        {
                          int current = enumerator.Current;
                          textFormatter.AddText("– " + LanguageManager.inst["buttons_names", $"button{current}var0"]);
                        }
                        break;
                      }
                  }
                }
                else
                {
                  textFormatter.AddDecisionAvailable(20 + ID);
                  if (ID == 35)
                    textFormatter.AddDecisionAvailable(129);
                  if (ID == 30)
                  {
                    textFormatter.AddDecisionAvailable(130);
                    break;
                  }
                  break;
                }
                break;
            }
          }
          else
            textFormatter.AddDecisionAvailable(14 + ID);
        }
      }
    }
    else
      textFormatter.AddDecisionAvailable(10 + ID);
    if (ID > 29 && ID < 40)
      textFormatter.AddText($"{LanguageManager.inst["statistic_impact_source_name", "Boundaries"]} {LanguageManager.inst["conditions", "ofParamets"]} {LanguageManager.inst["statistic_values_names", "Combatability"]} {LanguageManager.inst["conditions", "reducedBy"]} 10%");
    return textFormatter.NewFinalizeInColor();
  }

  public static ScienceCost GetSciencePointsGeneretedInThisTurn(GameState gameState)
  {
    float num1 = 0.0f;
    float num2 = 0.0f;
    float num3 = 0.0f;
    float num4 = 0.0f;
    if (gameState.activeModificators.ContainsKey(1))
    {
      num4 += (float) gameState.activeModificators[1].level;
      num2 += (float) gameState.activeModificators[1].level * 1.5f;
    }
    if (gameState.activeModificators.ContainsKey(5) && gameState.activeModificators[5].level == 1)
    {
      --num4;
      --num2;
      --num1;
    }
    if (gameState.activeModificators.ContainsKey(6))
      num3 -= (float) (6 - gameState.Defcon) * 4f;
    if (gameState.activeModificators.ContainsKey(21))
    {
      ++num4;
      ++num2;
    }
    if (gameState.activeModificators.ContainsKey(22))
    {
      switch (gameState.activeModificators[22].level)
      {
        case 1:
          ++num4;
          break;
        case 2:
          ++num1;
          break;
        case 3:
          ++num4;
          break;
        case 4:
          ++num1;
          break;
      }
    }
    if (gameState.activeModificators.ContainsKey(24))
      num3 += (float) (4 * gameState.activeModificators[24].level);
    if (gameState.activeModificators.ContainsKey(28))
    {
      ++num3;
      ++num2;
      ++num1;
    }
    if (gameState.activeModificators.ContainsKey(33))
    {
      num4 += (float) gameState.activeModificators[33].level;
      num3 += (float) gameState.activeModificators[33].level;
      num2 += (float) gameState.activeModificators[33].level;
      num1 += (float) gameState.activeModificators[33].level;
    }
    if (gameState.activeModificators.ContainsKey(62))
    {
      float num5 = (float) gameState.expenses[ExpenseType.ImportOfIndustrialEquipment] / 50f;
      if ((double) num5 >= 5.0)
        num5 = 5f;
      num3 += num5;
      num4 += num5;
    }
    if (gameState.activeModificators.ContainsKey(66))
    {
      num4 += (float) gameState.activeModificators[66].level / 100f;
      num3 += (float) gameState.activeModificators[66].level / 100f;
      num2 += (float) gameState.activeModificators[66].level / 100f;
      num1 += (float) gameState.activeModificators[66].level / 100f;
    }
    if (gameState.activeModificators.ContainsKey(90))
    {
      num4 -= (float) gameState.activeModificators[90].level;
      num3 -= (float) gameState.activeModificators[90].level;
      num2 -= (float) gameState.activeModificators[90].level;
    }
    if (gameState.eventsDone.ContainsKey(43) && gameState.eventsDone[43].choice == 1)
      ++num1;
    if (gameState.countries[Countries.Ukraine].economyAlliance == Country.EconomyAllianceType.TiesDisruption && gameState.regionsStorage[Countries.Ukraine].Contains<Regions>(Regions.KharkivDniproKirovograd))
    {
      num4 -= 3f;
      num3 -= 3f;
      num2 -= 3f;
      num1 -= 3f;
    }
    if (gameState.countries[Countries.Kazakhstan].economyAlliance == Country.EconomyAllianceType.TiesDisruption)
      num2 -= 5f;
    if (gameState.countries[Countries.Uzbekistan].economyAlliance == Country.EconomyAllianceType.TiesDisruption)
      num2 -= 3f;
    if ((double) gameState.SpecialServices > 70.0)
      num1 += (float) (((double) gameState.SpecialServices - 60.0) / 10.0);
    if ((double) gameState.Education >= 70.0)
      num2 += (float) (((double) gameState.Education - 70.0) / 10.0);
    if ((double) gameState.EducationAccess > 70.0)
    {
      num3 += (float) (((double) gameState.EducationAccess - 60.0) / 10.0);
      num4 += (float) (((double) gameState.EducationAccess - 60.0) / 10.0);
    }
    float num6 = num1 + (float) (((double) gameState.Education - 75.0) / 10.0 + ((double) gameState.EducationAccess - 75.0) / 10.0) + (float) (gameState.expenses[ExpenseType.MilitaryTechnology] - 40) / 10f + (float) (gameState.expenses[ExpenseType.EducationSystem] - 40 - 30) / 40f;
    float num7 = num2 + (float) (((double) gameState.Education - 75.0) / 10.0 + ((double) gameState.HealthCare - 75.0) / 10.0) + (float) (gameState.expenses[ExpenseType.EducationSystem] - 10 - 30) / 40f + (float) (gameState.expenses[ExpenseType.MedicalSystem] - 10 - 50) / 20f + (float) (gameState.expenses[ExpenseType.NuclearTechnology] - 40) / 10f;
    float num8 = num3 + (float) (((double) gameState.Education - 75.0) / 10.0 + ((double) gameState.EducationAccess - 75.0) / 10.0) + (float) (gameState.expenses[ExpenseType.EducationSystem] - 30 - 30) / 40f + (float) gameState.expenses[ExpenseType.ElectronicTechnology] / 20f;
    float num9 = num4 + (float) (((double) gameState.Education - 75.0) / 10.0 + ((double) gameState.HealthCare - 75.0) / 10.0) + (float) (gameState.expenses[ExpenseType.EducationSystem] - 20 - 30) / 40f + (float) (gameState.expenses[ExpenseType.MedicalSystem] - 20 - 50) / 20f + (float) (gameState.expenses[ExpenseType.CivilTechnology] - 80 /*0x50*/) / 20f;
    float ipi = StatisticUtils.GetIPI(gameState);
    if (gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.TopRight && gameState.doctrines[DoctrineType.MigrationPolicy].number == 0)
    {
      num6 -= (float) ((10.0 - (double) ipi) / 4.0);
      num7 -= (float) ((10.0 - (double) ipi) / 4.0);
      num8 -= (float) ((10.0 - (double) ipi) / 4.0);
      num9 -= (float) ((10.0 - (double) ipi) / 4.0);
    }
    else if (gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.MigrationPolicy].number == 0)
    {
      num6 -= (float) ((10.0 - (double) ipi) / 2.0);
      num7 -= (float) ((10.0 - (double) ipi) / 2.0);
      num8 -= (float) ((10.0 - (double) ipi) / 2.0);
      num9 -= (float) ((10.0 - (double) ipi) / 2.0);
    }
    else if (gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.MigrationPolicy].number == 1)
    {
      num6 += ipi / 3f;
      num7 += ipi / 3f;
      num8 += ipi / 3f;
      num9 += ipi / 3f;
    }
    if (gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.TopLeft)
    {
      num6 += ipi / 2f;
      num7 += ipi / 2f;
      num8 += ipi / 2f;
    }
    else if (gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.TypeOfEconomy].number == 2)
      num8 += ipi / 2f;
    if (gameState.activeDiplomacyButtons.ContainsKey(50))
    {
      Dictionary<Countries, DiplomacyButtonState> dictionary;
      float num10 = 0.5f * (float) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && gameState.activeDiplomacyButtons.TryGetValue(50, out dictionary) && dictionary.ContainsKey(c.Key)));
      num6 -= num10;
      num7 -= num10;
      num8 -= num10;
      num9 -= num10;
    }
    float num11 = num9;
    float num12 = num8;
    float num13 = num7;
    float num14 = num6;
    if (gameState.activeModificators.ContainsKey(25))
    {
      float num15 = (float) ((gameState.activeModificators[25].level + 1) * 5);
      num9 += (float) ((double) num11 * (double) num15 / 100.0);
      num8 += (float) ((double) num12 * (double) num15 / 100.0);
      num7 += (float) ((double) num13 * (double) num15 / 100.0);
      num6 += (float) ((double) num14 * (double) num15 / 100.0);
    }
    if (gameState.activeModificators.ContainsKey(53))
    {
      int level = gameState.activeModificators[53].level;
      float num16 = 0.0f;
      if (level != 4 && level != 5)
        num16 = level == 4 ? 10f : 1f;
      num9 += (float) ((double) num11 * (double) num16 / 100.0);
      num8 += (float) ((double) num12 * (double) num16 / 100.0);
      num7 += (float) ((double) num13 * (double) num16 / 100.0);
      num6 += (float) ((double) num14 * (double) num16 / 100.0);
    }
    if (gameState.activeModificators.ContainsKey(68))
    {
      int number = gameState.doctrines[DoctrineType.RelationToReligion].number;
      float num17 = number == 0 ? 1f : (float) number * 0.25f;
      if (gameState.activeModificators[68].level == 5)
        num7 -= num13 * (0.05f * num17);
    }
    if (gameState.activeDecisions.ContainsKey(135) && gameState.activeDecisions[135].enabled)
    {
      num9 -= (float) ((double) num11 * 5.0 / 100.0);
      num8 -= (float) ((double) num12 * 5.0 / 100.0);
      num7 -= (float) ((double) num13 * 5.0 / 100.0);
      num6 -= (float) ((double) num14 * 5.0 / 100.0);
    }
    if (gameState.activeModificators.ContainsKey(0) && gameState.activeModificators[0].level >= 6)
    {
      int num18 = -3 * (gameState.activeModificators[0].level - 5);
      num9 -= (float) ((double) num11 * (double) num18 / 100.0);
      num8 -= (float) ((double) num12 * (double) num18 / 100.0);
      num7 -= (float) ((double) num13 * (double) num18 / 100.0);
      num6 -= (float) ((double) num14 * (double) num18 / 100.0);
    }
    if (gameState.americanPresident == AmericanPresident.Raegan)
      num8 -= (float) ((double) num12 * 10.0 / 100.0);
    int num19 = gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.BottomRight ? 1 : (gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Top ? 1 : 0);
    foreach (PoliticPosition position1 in (PoliticPosition[]) Enum.GetValues(typeof (PoliticPosition)))
    {
      Characters? politicPosition = gameState.politicPositions[position1];
      if (politicPosition.HasValue)
      {
        GameState gameState1 = gameState;
        Dictionary<Characters, CharacterInfo> characters1 = gameState.characters;
        politicPosition = gameState.politicPositions[position1];
        int key1 = (int) politicPosition.Value;
        int thift = characters1[(Characters) key1].charLevel[CharacterInfo.PoliticCharacteristic.Thrift];
        Dictionary<Characters, CharacterInfo> characters2 = gameState.characters;
        politicPosition = gameState.politicPositions[position1];
        int key2 = (int) politicPosition.Value;
        int intrigue = characters2[(Characters) key2].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue];
        Dictionary<Characters, CharacterInfo> characters3 = gameState.characters;
        politicPosition = gameState.politicPositions[position1];
        int key3 = (int) politicPosition.Value;
        int diplomacy = characters3[(Characters) key3].charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy];
        int position2 = (int) position1;
        float multiplierCharacteristics = MinisterUtils.GetMultiplierCharacteristics(gameState1, thift, intrigue, diplomacy, (PoliticPosition) position2);
        Dictionary<Characters, CharacterInfo> characters4 = gameState.characters;
        politicPosition = gameState.politicPositions[position1];
        int key4 = (int) politicPosition.Value;
        if (characters4[(Characters) key4].traits.Any<Traits>((Func<Traits, bool>) (t => t == Traits.Technocrat)))
        {
          switch (position1)
          {
            case PoliticPosition.SecondSecretary:
            case PoliticPosition.ChairmanOfTheCouncilOfMinisters:
            case PoliticPosition.ChairmanOfTheSupremeCouncil:
            case PoliticPosition.President:
              num9 += num11 * multiplierCharacteristics;
              num8 += num8 * multiplierCharacteristics;
              continue;
            case PoliticPosition.ForeignSecretary:
            case PoliticPosition.GRU:
              if (gameState.Defcon == 5)
                num9 += num11 * multiplierCharacteristics;
              if ((double) gameState.countries[Countries.France].RelationshipWithPlayer >= 80.0)
                num9 += num11 * multiplierCharacteristics;
              num9 += (float) gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.economyAlliance == Country.EconomyAllianceType.COMECON)).Count<KeyValuePair<Countries, Country>>() * multiplierCharacteristics;
              continue;
            case PoliticPosition.MinisterOfFinance:
            case PoliticPosition.MinisterOfAgriculture:
            case PoliticPosition.MinisterOfIndustry:
              num9 += num11 * multiplierCharacteristics;
              num8 += num12 * multiplierCharacteristics;
              continue;
            case PoliticPosition.MinisterForYouthAffairs:
              num9 += num11 * multiplierCharacteristics;
              num6 += num14 * multiplierCharacteristics;
              num7 += num13 * multiplierCharacteristics;
              num8 += num12 * multiplierCharacteristics;
              continue;
            case PoliticPosition.MinisterOfDefense:
              num8 += num12 * multiplierCharacteristics;
              continue;
            default:
              continue;
          }
        }
        else
        {
          Dictionary<Characters, CharacterInfo> characters5 = gameState.characters;
          politicPosition = gameState.politicPositions[position1];
          int key5 = (int) politicPosition.Value;
          if (characters5[(Characters) key5].traits.Any<Traits>((Func<Traits, bool>) (t => t == Traits.RocketBuilder)))
          {
            switch (position1)
            {
              case PoliticPosition.SecondSecretary:
              case PoliticPosition.ChairmanOfTheCouncilOfMinisters:
              case PoliticPosition.MinisterOfFinance:
              case PoliticPosition.ChairmanOfTheSupremeCouncil:
              case PoliticPosition.MinisterOfAgriculture:
              case PoliticPosition.MinisterOfIndustry:
              case PoliticPosition.President:
                num7 += num13 * multiplierCharacteristics;
                num6 += num14 * multiplierCharacteristics;
                continue;
              case PoliticPosition.MinisterOfDefense:
                num7 += (float) ((double) num13 * (double) multiplierCharacteristics * 0.6000000238418579 / 100.0);
                num6 += (float) ((double) num14 * (double) multiplierCharacteristics * 0.6000000238418579 / 100.0);
                continue;
              default:
                continue;
            }
          }
          else
          {
            Dictionary<Characters, CharacterInfo> characters6 = gameState.characters;
            politicPosition = gameState.politicPositions[position1];
            int key6 = (int) politicPosition.Value;
            if (characters6[(Characters) key6].traits.Any<Traits>((Func<Traits, bool>) (t => t == Traits.NuclearScientist)))
            {
              switch (position1)
              {
                case PoliticPosition.SecondSecretary:
                case PoliticPosition.ChairmanOfTheCouncilOfMinisters:
                case PoliticPosition.ChairmanOfTheSupremeCouncil:
                case PoliticPosition.President:
                  num7 += num13 * multiplierCharacteristics;
                  continue;
                case PoliticPosition.MinisterOfFinance:
                case PoliticPosition.MinisterOfAgriculture:
                case PoliticPosition.MinisterOfIndustry:
                  num7 += num13 * multiplierCharacteristics;
                  num9 += num11 * multiplierCharacteristics;
                  continue;
                default:
                  continue;
              }
            }
          }
        }
      }
    }
    float b1 = (float) ((double) num9 / 2.0 + (double) num9 / 2.0 * (double) gameState.EducationAccess / 100.0);
    float b2 = (float) ((double) num8 / 2.0 + (double) num8 / 2.0 * (double) gameState.EducationAccess / 100.0);
    float b3 = (float) ((double) num7 / 2.0 + (double) num7 / 2.0 * (double) gameState.EducationAccess / 100.0);
    float b4 = (float) ((double) num6 / 2.0 + (double) num6 / 2.0 * (double) gameState.EducationAccess / 100.0);
    return new ScienceCost()
    {
      militaryPoints = Mathf.Max(0, (int) b4),
      physicPoints = Mathf.Max(0, (int) b3),
      cyberneticPoints = Mathf.Max(0, (int) b2),
      civilPoints = Mathf.Max(0, (int) b1)
    };
  }

  public static void TickResearch(GameState gameState)
  {
    ResearchUtils.ProcessResearchQueue(gameState);
    foreach (AbstractTechnology abstractTechnology in TechnologiesManager.inst.GetAllTechnologies().Where<AbstractTechnology>((Func<AbstractTechnology, bool>) (tech => tech.CanBeResearchedByPlayer)))
      abstractTechnology.DoInfluence(gameState);
    ScienceCost generetedInThisTurn = ResearchUtils.GetSciencePointsGeneretedInThisTurn(gameState);
    foreach ((ScienceTree tree, int idInTree) tuple in gameState.technologyQueue.ToList<(ScienceTree, int)>())
    {
      AbstractTechnology technology = TechnologiesManager.inst.GetTechnology(tuple.tree);
      if (technology.CheckIfSciencePointsCanBeInvested(tuple.idInTree, gameState))
      {
        ScienceCost technologyCostWithEffects = technology.GetTechnologyCostWithEffects(tuple.idInTree, gameState);
        TechnologyStatus technologyStatus = gameState.technologies[tuple.tree][tuple.idInTree];
        int num1 = Math.Min(generetedInThisTurn.militaryPoints, technologyCostWithEffects.militaryPoints - technologyStatus.investedCost.militaryPoints);
        technologyStatus.investedCost.militaryPoints += num1;
        generetedInThisTurn.militaryPoints -= num1;
        int num2 = Math.Min(generetedInThisTurn.physicPoints, technologyCostWithEffects.physicPoints - technologyStatus.investedCost.physicPoints);
        technologyStatus.investedCost.physicPoints += num2;
        generetedInThisTurn.physicPoints -= num2;
        int num3 = Math.Min(generetedInThisTurn.cyberneticPoints, technologyCostWithEffects.cyberneticPoints - technologyStatus.investedCost.cyberneticPoints);
        technologyStatus.investedCost.cyberneticPoints += num3;
        generetedInThisTurn.cyberneticPoints -= num3;
        int num4 = Math.Min(generetedInThisTurn.civilPoints, technologyCostWithEffects.civilPoints - technologyStatus.investedCost.civilPoints);
        technologyStatus.investedCost.civilPoints += num4;
        generetedInThisTurn.civilPoints -= num4;
        if (technologyStatus.investedCost == technologyCostWithEffects)
          technology.CompleteTechnology(tuple.idInTree, gameState);
      }
    }
  }

  public static bool IfAnythingIsBeingResearchedByPlayer(GameState gameState, ScienceTree tree)
  {
    return gameState.technologyQueue.Any<(ScienceTree, int)>((Func<(ScienceTree, int), bool>) (tech => tech.tree == tree));
  }

  public static List<(ScienceTree Key, int Value)> GetResearchingNow(GameState gameState)
  {
    return gameState.technologyQueue.ToList<(ScienceTree, int)>();
  }

  public static void ProcessResearchQueue(GameState gameState)
  {
    (ScienceTree, int)? nullable = new (ScienceTree, int)?();
    foreach ((ScienceTree tree, int idInTree) technology in gameState.technologyQueue)
    {
      if (!TechnologiesManager.inst.GetTechnology(technology.tree).CheckIfTechCanStayInQueue(technology.idInTree, gameState))
      {
        nullable = new (ScienceTree, int)?(technology);
        break;
      }
    }
    if (!nullable.HasValue)
      return;
    TechnologiesManager.inst.GetTechnology(nullable.Value.Item1).CancelResearch(nullable.Value.Item2, gameState);
  }

  public static bool CanTechBePlacedAt(
    GameState gameState,
    ScienceTree tree,
    int idInTree,
    int newIdInQueue)
  {
    int index1 = gameState.technologyQueue.FindIndex((Predicate<(ScienceTree, int)>) (x =>
    {
      (ScienceTree tree, int idInTree) tuple = x;
      ScienceTree scienceTree = tree;
      int num = idInTree;
      return tuple.tree == scienceTree && tuple.idInTree == num;
    }));
    if (index1 == -1)
      throw new InvalidOperationException($"Технология {tree} {idInTree} не найдена в очереди");
    if (newIdInQueue < 0 || newIdInQueue >= gameState.technologyQueue.Count)
      return false;
    List<(ScienceTree tree, int idInTree)> list = gameState.technologyQueue.ToList<(ScienceTree, int)>();
    list.RemoveAt(index1);
    list.Insert(newIdInQueue, (tree, idInTree));
    for (int index2 = 0; index2 < list.Count; ++index2)
    {
      (ScienceTree tree, int idInTree) tuple = list[index2];
      if (!TechnologiesManager.inst.GetTechnology(tuple.tree).CheckIfTechCanStayInQueueWithSpecifiedIndex(tuple.idInTree, list, gameState, index2))
        return false;
    }
    return true;
  }

  public static bool CanTechBeMovedUp(GameState gameState, ScienceTree tree, int idInTree)
  {
    int index = gameState.technologyQueue.FindIndex((Predicate<(ScienceTree, int)>) (x =>
    {
      (ScienceTree tree, int idInTree) tuple = x;
      ScienceTree scienceTree = tree;
      int num = idInTree;
      return tuple.tree == scienceTree && tuple.idInTree == num;
    }));
    if (index == -1)
      throw new InvalidOperationException($"Технология {tree} {idInTree} не найдена в очереди");
    return gameState.technologyQueue.Count > 1 && index != 0 && ResearchUtils.CanTechBePlacedAt(gameState, tree, idInTree, index - 1);
  }

  public static bool CanTechBeMovedDown(GameState gameState, ScienceTree tree, int idInTree)
  {
    int index = gameState.technologyQueue.FindIndex((Predicate<(ScienceTree, int)>) (x =>
    {
      (ScienceTree tree, int idInTree) tuple = x;
      ScienceTree scienceTree = tree;
      int num = idInTree;
      return tuple.tree == scienceTree && tuple.idInTree == num;
    }));
    if (index == -1)
      throw new InvalidOperationException($"Технология {tree} {idInTree} не найдена в очереди");
    return gameState.technologyQueue.Count > 1 && index != gameState.technologyQueue.Count - 1 && ResearchUtils.CanTechBePlacedAt(gameState, tree, idInTree, index + 1);
  }

  public static void MoveResearchDown(GameState gameState, ScienceTree tree, int idInTree)
  {
    int index = gameState.technologyQueue.FindIndex((Predicate<(ScienceTree, int)>) (x =>
    {
      (ScienceTree tree, int idInTree) tuple = x;
      ScienceTree scienceTree = tree;
      int num = idInTree;
      return tuple.tree == scienceTree && tuple.idInTree == num;
    }));
    if (index == -1)
      throw new InvalidOperationException($"Технология {tree} {idInTree} не найдена в очереди");
    (ScienceTree, int) technology = gameState.technologyQueue[index];
    gameState.technologyQueue[index] = gameState.technologyQueue[index + 1];
    gameState.technologyQueue[index + 1] = technology;
  }

  public static void MoveResearchUp(GameState gameState, ScienceTree tree, int idInTree)
  {
    int index = gameState.technologyQueue.FindIndex((Predicate<(ScienceTree, int)>) (x =>
    {
      (ScienceTree tree, int idInTree) tuple = x;
      ScienceTree scienceTree = tree;
      int num = idInTree;
      return tuple.tree == scienceTree && tuple.idInTree == num;
    }));
    if (index == -1)
      throw new InvalidOperationException($"Технология {tree} {idInTree} не найдена в очереди");
    (ScienceTree, int) technology = gameState.technologyQueue[index];
    gameState.technologyQueue[index] = gameState.technologyQueue[index - 1];
    gameState.technologyQueue[index - 1] = technology;
  }

  public static void MoveResearchTo(
    GameState gameState,
    ScienceTree tree,
    int idInTree,
    int newIndex)
  {
    int index = gameState.technologyQueue.FindIndex((Predicate<(ScienceTree, int)>) (x =>
    {
      (ScienceTree tree, int idInTree) tuple = x;
      ScienceTree scienceTree = tree;
      int num = idInTree;
      return tuple.tree == scienceTree && tuple.idInTree == num;
    }));
    if (index == -1)
      throw new InvalidOperationException($"Технология {tree} {idInTree} не найдена в очереди");
    if (newIndex < 0 || newIndex >= gameState.technologyQueue.Count)
      throw new ArgumentOutOfRangeException(nameof (newIndex), "Новый индекс вне диапазона");
    (ScienceTree, int) technology = gameState.technologyQueue[index];
    gameState.technologyQueue.RemoveAt(index);
    gameState.technologyQueue.Insert(newIndex, technology);
  }
}
