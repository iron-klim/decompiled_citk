using Backend.Gamedesign.DiplomacyButtonsSystem.Utils;
using Backend.Gamedesign.DiplomacyIconsSystem.Utils;
using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.DoctrinesSystem.Utils;
using Backend.Gamedesign.ModifsSystem.Modificators;
using Backend.Gamedesign.ModifsSystem.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.WarButtonsSystem;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.Utils;

public static class EconomyUtils
{
  public static (string title, string description) GetInflationText(GameState gameState)
  {
    ModificatorState modificatorState;
    float num = !DoctrineUtils.IsPlannedEconomy(gameState) ? gameState.PriceIndex * (1f + EconomyUtils.GetMarketInflation(gameState, gameState.activeModificators.TryGetValue(4, out modificatorState) && modificatorState.level == 2)) : gameState.PriceIndex;
    return (LanguageManager.inst["economic_window", "inflation"], $"{LanguageManager.inst["economic_window", "prediction_of_iflation"]}: {Mathf.RoundToInt((float) (((double) num - 1.0) * 100.0))}");
  }

  public static void RecalculateFixedExpenses(GameState gameState)
  {
    EconomyUtils.RecalculateDebtServiceExpense(gameState);
    EconomyUtils.RecalculateDiplomaticActionsExpense(gameState);
  }

  public static bool IsPlayersEconomyWeak(GameState gameState)
  {
    return (double) StatisticUtils.GetIPI(gameState) <= 3.0;
  }

  private static void RecalculateDiplomaticActionsExpense(GameState gameState)
  {
    int a = 0;
    foreach (KeyValuePair<int, Dictionary<Countries, DiplomacyButtonState>> activeDiplomacyButton in gameState.activeDiplomacyButtons)
    {
      foreach (KeyValuePair<Countries, DiplomacyButtonState> keyValuePair in activeDiplomacyButton.Value)
        a += DiplomacyButtonsManager.inst.GetButtonExpenses(gameState, keyValuePair.Key, activeDiplomacyButton.Key);
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (pair => pair.Value.activeInGame)))
    {
      foreach (int id in DiplomacyIconsManager.inst.GetActiveIconsForCountry(gameState, keyValuePair.Key))
        a += DiplomacyIconsManager.inst.GetIconExpenses(gameState, keyValuePair.Key, id);
    }
    gameState.expenses[ExpenseType.DiplomaticActions] = Mathf.Max(a, 0);
  }

  private static void RecalculateDebtServiceExpense(GameState gameState)
  {
    float num1 = (float) gameState.FraLoan * 0.007f;
    float num2 = (float) gameState.IMFLoan * 0.02f;
    float num3 = (float) gameState.USLoan * 0.009f;
    float num4 = (float) ((gameState.FraLoan > 0 ? ((double) num1 >= 1.0 ? (double) num1 : 1.0) : 0.0) + (gameState.IMFLoan > 0 ? ((double) num2 >= 1.0 ? (double) num2 : 1.0) : 0.0) + (gameState.USLoan > 0 ? ((double) num3 >= 1.0 ? (double) num3 : 1.0) : 0.0)) * gameState.PriceIndex;
    float num5 = num4;
    Characters? politicPosition;
    if (gameState.politicPositions[PoliticPosition.ForeignSecretary].HasValue && gameState.characters[gameState.politicPositions[PoliticPosition.ForeignSecretary].Value].traits.Any<Traits>((Func<Traits, bool>) (t => t == Traits.ProMarket)))
    {
      GameState gameState1 = gameState;
      int thift = gameState.characters[gameState.politicPositions[PoliticPosition.ForeignSecretary].Value].charLevel[CharacterInfo.PoliticCharacteristic.Thrift];
      Dictionary<Characters, CharacterInfo> characters1 = gameState.characters;
      politicPosition = gameState.politicPositions[PoliticPosition.ForeignSecretary];
      int key1 = (int) politicPosition.Value;
      int intrigue = characters1[(Characters) key1].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue];
      Dictionary<Characters, CharacterInfo> characters2 = gameState.characters;
      politicPosition = gameState.politicPositions[PoliticPosition.ForeignSecretary];
      int key2 = (int) politicPosition.Value;
      int diplomacy = characters2[(Characters) key2].charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy];
      float multiplierCharacteristics = MinisterUtils.GetMultiplierCharacteristics(gameState1, thift, intrigue, diplomacy, PoliticPosition.ForeignSecretary);
      num4 -= (float) (int) ((double) num5 * 0.05000000074505806 * (double) multiplierCharacteristics);
    }
    politicPosition = gameState.politicPositions[PoliticPosition.GRU];
    if (politicPosition.HasValue)
    {
      Dictionary<Characters, CharacterInfo> characters3 = gameState.characters;
      politicPosition = gameState.politicPositions[PoliticPosition.GRU];
      int key3 = (int) politicPosition.Value;
      if (characters3[(Characters) key3].traits.Any<Traits>((Func<Traits, bool>) (t => t == Traits.ProMarket)))
      {
        GameState gameState2 = gameState;
        Dictionary<Characters, CharacterInfo> characters4 = gameState.characters;
        politicPosition = gameState.politicPositions[PoliticPosition.GRU];
        int key4 = (int) politicPosition.Value;
        int thift = characters4[(Characters) key4].charLevel[CharacterInfo.PoliticCharacteristic.Thrift];
        Dictionary<Characters, CharacterInfo> characters5 = gameState.characters;
        politicPosition = gameState.politicPositions[PoliticPosition.GRU];
        int key5 = (int) politicPosition.Value;
        int intrigue = characters5[(Characters) key5].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue];
        Dictionary<Characters, CharacterInfo> characters6 = gameState.characters;
        politicPosition = gameState.politicPositions[PoliticPosition.GRU];
        int key6 = (int) politicPosition.Value;
        int diplomacy = characters6[(Characters) key6].charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy];
        float multiplierCharacteristics = MinisterUtils.GetMultiplierCharacteristics(gameState2, thift, intrigue, diplomacy, PoliticPosition.GRU);
        num4 -= (float) (int) ((double) num5 * 0.05000000074505806 * (double) multiplierCharacteristics);
      }
    }
    if (!DoctrineUtils.IsPlannedEconomy(gameState) && gameState.refinancingRate < 15)
      num4 *= (float) (100 - (15 - gameState.refinancingRate)) / 100f;
    gameState.expenses[ExpenseType.DebtService] = (int) num4;
  }

  private static float GetMaxDebt(GameState gameState, LoanType loanFrom)
  {
    switch (loanFrom)
    {
      case LoanType.USA:
        return gameState.countries.ContainsKey(Countries.USA) ? (float) (1 + gameState.Defcon * (DoctrineUtils.IsPlannedEconomy(gameState) ? 60 : 75)) : 0.0f;
      case LoanType.France:
        return (float) (1.0 + (double) gameState.countries[Countries.France].RelationshipWithPlayer * 1.5);
      case LoanType.IMF:
        return (float) (1.0 + ((double) gameState.FreedomLevel + (double) gameState.LiberalizationLevel + (double) gameState.RadicalsPower));
      default:
        throw new NotImplementedException();
    }
  }

  public static (string description, string title) GetLoanText(
    GameState gameState,
    LoanType loanFrom)
  {
    if (loanFrom == LoanType.USA)
      return ($"{LanguageManager.inst["economic_window", "loan_stavka"]}: 0.9%\n({LanguageManager.inst["economic_window", "but_less"]} -1)", loanFrom.ToString());
    return loanFrom == LoanType.France ? ($"{LanguageManager.inst["economic_window", "loan_stavka"]}: 0.7%\n({LanguageManager.inst["economic_window", "but_less"]} -1)", loanFrom.ToString()) : ($"{LanguageManager.inst["economic_window", "loan_stavka"]}: 2%\n({LanguageManager.inst["economic_window", "but_less"]} -1)", loanFrom.ToString());
  }

  public static (bool isActive, string description) GetLoanButtonStatus(
    GameState gameState,
    LoanType loanFrom,
    bool isTaking,
    int amount)
  {
    if (isTaking)
    {
      switch (loanFrom)
      {
        case LoanType.USA:
          float maxDebt1 = EconomyUtils.GetMaxDebt(gameState, LoanType.USA);
          bool flag1 = (double) gameState.USLoan < (double) maxDebt1 - (double) amount;
          return ((flag1 ? 1 : 0) != 0, $"<color={(flag1 ? (object) "#006400" : (object) "#EA6144")}>{LanguageManager.inst["economic_window", "max_debt"]} {(ValueType) (float) ((double) maxDebt1 - 1.0)}</color>\n({LanguageManager.inst["economic_window", "need_for_USA"]} {(DoctrineUtils.IsPlannedEconomy(gameState) ? 60 : 75)})\n<color=#691899>{LanguageManager.inst["economic_window", "everyMonth"]}:</color>\n<color=#006400>{LanguageManager.inst["economic_window", "relNATO"]}: +{(ValueType) (float) ((double) gameState.USLoan / 200.0)}</color>\n<color=#EA6144>{LanguageManager.inst["statistic_values_names", "AmericanEconomyLevel"]}: +{(ValueType) (float) ((double) gameState.USLoan / 400.0)}</color>");
        case LoanType.France:
          float maxDebt2 = EconomyUtils.GetMaxDebt(gameState, LoanType.France);
          bool flag2 = (double) gameState.FraLoan < (double) maxDebt2 - (double) amount;
          return ((flag2 ? 1 : 0) != 0, $"<color={(flag2 ? (object) "#006400" : (object) "#EA6144")}>{LanguageManager.inst["economic_window", "max_debt"]} {(ValueType) (float) ((double) maxDebt2 - 1.0)}</color>\n({LanguageManager.inst["economic_window", "need_for_FRA"]} 1.5)\n<color=#691899>{LanguageManager.inst["economic_window", "everyMonth"]}:</color>\n<color=#EA6144>{LanguageManager.inst["thirdWorld_texts", "FrancePoints"]}: +{(ValueType) (float) ((double) gameState.FraLoan / 100.0)}</color>");
        default:
          if (!gameState.acceptedDecisions.Contains(67))
            return (false, $"<color=#EA6144>{LanguageManager.inst["economic_window", "have_no_imf"]}</color>");
          float maxDebt3 = EconomyUtils.GetMaxDebt(gameState, LoanType.IMF);
          bool flag3 = (double) gameState.IMFLoan < (double) maxDebt3 - (double) amount;
          return ((flag3 ? 1 : 0) != 0, $"<color={(flag3 ? (object) "#006400" : (object) "#EA6144")}>{LanguageManager.inst["economic_window", "max_debt"]} {(ValueType) (float) ((double) maxDebt3 - 1.0)}</color>\n({LanguageManager.inst["economic_window", "need_for_IMF"]})\n<color=#691899>{LanguageManager.inst["economic_window", "everyMonth"]}:</color>\n<color=#006400>{LanguageManager.inst["economic_window", "relNATO"]} {LanguageManager.inst["government_type", "SocialDemocracy"]} {LanguageManager.inst["government_type", "Centrism"]} {LanguageManager.inst["government_type", "LiberalProgressive"]} {LanguageManager.inst["government_type", "LiberalConservative"]} {LanguageManager.inst["government_type", "MarketAuthoritarian"]}: +{(ValueType) (float) ((double) gameState.IMFLoan / 200.0)}</color>");
      }
    }
    else
    {
      if ((loanFrom != LoanType.USA || gameState.USLoan <= 0) && (loanFrom != LoanType.France || gameState.FraLoan <= 0) && (loanFrom != LoanType.IMF || gameState.IMFLoan <= 0))
        return (false, $"<color=#EA6144>{LanguageManager.inst["economic_window", "have_no_debt"]}</color>");
      bool flag4 = gameState.Reserve >= amount;
      return (flag4, $"<color={(flag4 ? (object) "#006400" : (object) "#EA6144")}>{LanguageManager.inst["economic_window", "need_reserve"]} {amount}</color>");
    }
  }

  public static void ChangeLoan(GameState gameState, LoanType loanFrom, bool isTaking, int amount)
  {
    if (isTaking)
      EconomyUtils.TakeLoan(gameState, loanFrom, amount);
    else
      EconomyUtils.ReturnLoan(gameState, loanFrom, amount);
  }

  private static void TakeLoan(GameState gameState, LoanType loanFrom, int amount)
  {
    int num = 0;
    switch (loanFrom)
    {
      case LoanType.USA:
        num = gameState.USLoan;
        break;
      case LoanType.France:
        num = gameState.FraLoan;
        break;
      case LoanType.IMF:
        num = gameState.IMFLoan;
        break;
    }
    int b = (int) EconomyUtils.GetMaxDebt(gameState, loanFrom) - num;
    amount = Mathf.Min(amount, b);
    gameState.Reserve += amount;
    switch (loanFrom)
    {
      case LoanType.USA:
        gameState.USLoan += amount;
        break;
      case LoanType.France:
        gameState.FraLoan += amount;
        break;
      case LoanType.IMF:
        gameState.IMFLoan += amount;
        break;
    }
  }

  private static void ReturnLoan(GameState gameState, LoanType loanFrom, int amount)
  {
    int b = 0;
    switch (loanFrom)
    {
      case LoanType.USA:
        b = gameState.USLoan;
        break;
      case LoanType.France:
        b = gameState.FraLoan;
        break;
      case LoanType.IMF:
        b = gameState.IMFLoan;
        break;
    }
    amount = Mathf.Min(amount, b);
    gameState.Reserve -= amount;
    switch (loanFrom)
    {
      case LoanType.USA:
        gameState.USLoan -= amount;
        break;
      case LoanType.France:
        gameState.FraLoan -= amount;
        break;
      case LoanType.IMF:
        gameState.IMFLoan -= amount;
        break;
    }
  }

  public static int GetMaxInvestment(GameState gameState, GameRules gameRules, ExpenseType expense)
  {
    int a1 = Mathf.Max(0, gameState.Reserve + gameState.gameStateHistory.lastIncome.Sum<KeyValuePair<IncomeSource, int>>((Func<KeyValuePair<IncomeSource, int>, int>) (pair => pair.Value)));
    if (gameRules.expenseGroups[ExpenseGroup.StimulationOfEconomy].Contains(expense) && expense != ExpenseType.Infrastructure || gameRules.expenseGroups[ExpenseGroup.ArmedForces].Contains(expense))
      a1 = Mathf.Min(a1, gameState.expenses[ExpenseType.Infrastructure]);
    else if (gameRules.expenseGroups[ExpenseGroup.Import].Contains(expense) && EconomyUtils.IsImportRestrictionSystemEnabled(gameState))
      a1 = Mathf.Min(a1, EconomyUtils.GetRevenueFromExport(gameState));
    else if (gameRules.expenseGroups[ExpenseGroup.Science].Contains(expense))
    {
      int a2 = Mathf.Min(a1, gameState.expenses[ExpenseType.Infrastructure]);
      switch (expense)
      {
        case ExpenseType.MilitaryTechnology:
          a1 = Mathf.Min(a2, gameState.expenses[ExpenseType.MilitaryIndustrialComplex] * 2);
          break;
        case ExpenseType.NuclearTechnology:
          a1 = Mathf.Min(a2, gameState.expenses[ExpenseType.HeavyIndustry] * 2);
          break;
        case ExpenseType.ElectronicTechnology:
          a1 = Mathf.Min(a2, gameState.expenses[ExpenseType.HeavyIndustry] * 2);
          break;
        case ExpenseType.CivilTechnology:
          a1 = Mathf.Min(a2, gameState.expenses[ExpenseType.LightIndustry] * 2);
          break;
        case ExpenseType.MedicalSystem:
          a1 = Mathf.Min(a2, gameState.expenses[ExpenseType.ServicesSector] * 2);
          break;
      }
    }
    return a1;
  }

  public static int GetMinInvestment(GameState gameState, GameRules gameRules, ExpenseType expense)
  {
    return expense == ExpenseType.SalariesOfCivilServants ? gameState.expenses[ExpenseType.SocialSpending] / 4 : 0;
  }

  public static bool CanChangeVATRate(GameState gameState)
  {
    return gameState.doctrines[DoctrineType.Taxation].branch != 0;
  }

  private static void TickVAT(GameState gameState, GameScenario gameScenario, GameRules gameRules)
  {
    VATType vatType = gameState.vatType;
    int vatRate = gameState.vatRate;
    int num1;
    if ((vatRate < 30 || gameState.vatType != VATType.All) && gameState.achievementsConditions.TryGetValue(70, out num1) && num1 == 1)
      AchievmentUtils.AddAchievementCondition(gameState, 70, 0, true);
    if (gameState.doctrines[DoctrineType.Taxation].branch == AbstractDoctrine.DoctrineBranchType.Central)
      gameState.vatRate = 0;
    else if (vatType == VATType.All)
    {
      float num2 = (float) (100.0 - (double) vatRate * 1.0);
      gameState.HealthCareAccess -= 0.1f * (float) vatRate;
      if ((double) gameState.HealthCareAccess > (double) num2)
        gameState.HealthCareAccess = num2;
      gameState.EducationAccess -= 0.1f * (float) vatRate;
      if ((double) gameState.EducationAccess > (double) num2)
        gameState.EducationAccess = num2;
      gameState.SelfFulfillment -= 0.1f * (float) vatRate;
      if ((double) gameState.SelfFulfillment > (double) num2)
        gameState.SelfFulfillment = num2;
      gameState.LuxuryGoodsLevel -= 0.1f * (float) vatRate;
      if ((double) gameState.LuxuryGoodsLevel > (double) num2)
        gameState.LuxuryGoodsLevel = num2;
      gameState.FirstNeedsGoods -= 0.1f * (float) vatRate;
      if ((double) gameState.FirstNeedsGoods > (double) num2)
        gameState.FirstNeedsGoods = num2;
      gameState.RadicalsPower += 0.1f * (float) vatRate;
      if ((double) gameState.RadicalsPower < (double) vatRate * 1.5)
        gameState.RadicalsPower = (float) vatRate * 1.5f;
      gameState.LiberalizationLevel += 0.1f * (float) vatRate;
      if ((double) gameState.LiberalizationLevel < (double) vatRate * 1.5)
        gameState.LiberalizationLevel = (float) vatRate * 1.5f;
      gameState.PoliticalPower -= (float) vatRate * 5f;
    }
    else
    {
      float num3 = (float) (100.0 - (double) vatRate * 1.0);
      gameState.UnityLevel -= 0.1f * (float) vatRate;
      if ((double) gameState.UnityLevel > (double) num3)
        gameState.UnityLevel = num3;
      gameState.LuxuryGoodsLevel -= 0.1f * (float) vatRate;
      if ((double) gameState.LuxuryGoodsLevel > (double) num3)
        gameState.LuxuryGoodsLevel = num3;
      gameState.IntelligentsiaLoyalty -= 0.1f * (float) vatRate;
      if ((double) gameState.IntelligentsiaLoyalty > (double) num3)
        gameState.IntelligentsiaLoyalty = num3;
      gameState.SpiritualContentment -= 0.1f * (float) vatRate;
      if ((double) gameState.SpiritualContentment > (double) num3)
        gameState.SpiritualContentment = num3;
      gameState.HealthCare += 0.1f * (float) vatRate;
      if ((double) gameState.HealthCare < (double) vatRate * 1.5)
        gameState.HealthCare = (float) vatRate * 1.5f;
      gameState.PoliticalPower -= (float) vatRate * 4f;
    }
  }

  public static string GetVatDesc(GameState gameState)
  {
    int vatType = (int) gameState.vatType;
    int vatRate = gameState.vatRate;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    if (vatType == 0)
      textFormatter.AddIncomeSource(gameState, (float) vatRate * 5f, true, IncomeSource.Population).AddPoliticalPower((float) -vatRate * 5f).AddMaxState((float) (100.0 - (double) vatRate * 1.0), "HealthCareAccess").AddHealthCareAccess(-0.1f * (float) vatRate).AddMaxState((float) (100.0 - (double) vatRate * 1.0), "EducationAccess").AddEducation(-0.1f * (float) vatRate).AddMaxState((float) (100.0 - (double) vatRate * 1.0), "SelfFulfillment").AddSelfFulfillment(-0.1f * (float) vatRate).AddMaxState((float) (100.0 - (double) vatRate * 1.0), "LuxuryGoodsLevel").AddLuxuryGoodsLevel(-0.1f * (float) vatRate).AddMaxState((float) (100.0 - (double) vatRate * 1.0), "FirstNeedsGoods").AddFirstNeedsGoods(-0.1f * (float) vatRate).AddMinState((float) vatRate * 1f, "RadicalsPower").AddRadicalsPower(0.1f * (float) vatRate).AddMinState((float) vatRate * 1f, "LiberalizationLevel").AddLiberalizationLevel(0.1f * (float) vatRate);
    else
      textFormatter.AddIncomeSource(gameState, (float) vatRate * 1.5f, true, IncomeSource.Population).AddPoliticalPower((float) -vatRate * 4f).AddMaxState((float) (100.0 - (double) vatRate * 1.0), "UnityLevel").AddUnityLevel(-0.1f * (float) vatRate).AddMaxState((float) (100.0 - (double) vatRate * 1.0), "LuxuryGoodsLevel").AddLuxuryGoodsLevel(-0.1f * (float) vatRate).AddMaxState((float) (100.0 - (double) vatRate * 1.0), "IntelligentsiaLoyalty").AddIntelligentsiaLoyalty(-0.1f * (float) vatRate).AddMaxState((float) (100.0 - (double) vatRate * 1.0), "SpiritualContentment").AddSpiritualContentment(-0.1f * (float) vatRate).AddMinState((float) vatRate * 1.5f, "HealthCare", change_color: true).AddHealthCare(0.1f * (float) vatRate);
    return textFormatter.Finalize();
  }

  public static string GetVatTypeDesc(GameState gameState)
  {
    return gameState.vatType == VATType.All ? LanguageManager.inst["economic_window", "vat_all_desc"] : LanguageManager.inst["economic_window", "vat_special_desc"];
  }

  public static bool CanChangeRefinancingRate(GameState gameState)
  {
    return !DoctrineUtils.IsPlannedEconomy(gameState);
  }

  public static bool IsImportRestrictionSystemEnabled(GameState gameState)
  {
    return DoctrineUtils.IsPlannedEconomy(gameState);
  }

  public static int GetRevenueFromExport(GameState gameState)
  {
    float revenueFromExport = (float) Mathf.RoundToInt(gameState.Export * 0.01f * (float) gameState.gameStateHistory.lastIncome.Sum<KeyValuePair<IncomeSource, int>>((Func<KeyValuePair<IncomeSource, int>, int>) (pair => pair.Value)));
    if (gameState.activeDecisions[3].enabled)
      revenueFromExport *= 1.5f;
    return (int) revenueFromExport;
  }

  public static void GetExpensesByGroups(
    GameState gameState,
    GameRules gameRules,
    Dictionary<ExpenseGroup, int> groups)
  {
    groups.Clear();
    foreach (ExpenseGroup key in (ExpenseGroup[]) Enum.GetValues(typeof (ExpenseGroup)))
      groups.Add(key, gameRules.expenseGroups[key].Select<ExpenseType, int>((Func<ExpenseType, int>) (expenseType => gameState.expenses[expenseType])).Sum());
  }

  public static void BalanceImportExpenses(
    GameState gameState,
    GameRules gameRules,
    ExpenseType? lastChangedType = null)
  {
    if (!EconomyUtils.IsImportRestrictionSystemEnabled(gameState))
      return;
    int revenueFromExport = EconomyUtils.GetRevenueFromExport(gameState);
    int num1 = gameRules.expenseGroups[ExpenseGroup.Import].Select<ExpenseType, int>((Func<ExpenseType, int>) (expenseType => gameState.expenses[expenseType])).Sum();
    if (lastChangedType.HasValue && gameRules.expenseGroups[ExpenseGroup.Import].Contains(lastChangedType.Value) && gameState.expenses[lastChangedType.Value] > revenueFromExport)
      gameState.expenses[lastChangedType.Value] = revenueFromExport;
    int num2 = revenueFromExport;
    int num3 = num1 - num2;
    while (num3 > 0)
    {
      foreach (ExpenseType key in gameRules.expenseGroups[ExpenseGroup.Import])
      {
        if (gameState.expenses[key] > 0 && num3 > 0)
        {
          int num4 = (int) key;
          ExpenseType? nullable = lastChangedType;
          int valueOrDefault = (int) nullable.GetValueOrDefault();
          if (!(num4 == valueOrDefault & nullable.HasValue))
          {
            gameState.expenses[key]--;
            --num3;
          }
        }
      }
    }
  }

  private static float GetIncomeFromTrade(GameState gameState)
  {
    return (float) ((double) Mathf.Min(CountryUtils.GetSumOfTradeValues(gameState), CountryUtils.GetTradeLimit(gameState)) * ((double) gameState.Export / 100.0) / 1.25 * ((double) StatisticUtils.GetIPI(gameState) / 5.0));
  }

  public static Dictionary<IncomeSource, int> CalculateCurrentIncome(
    GameState gameState,
    GameScenario gameScenario)
  {
    Dictionary<IncomeSource, float> dictionary1 = new Dictionary<IncomeSource, float>();
    dictionary1[IncomeSource.Trade] = EconomyUtils.GetIncomeFromTrade(gameState);
    dictionary1[IncomeSource.Base] = (float) gameScenario.baseIncomeValue;
    if (DoctrineUtils.IsPlannedEconomy(gameState))
    {
      dictionary1[IncomeSource.Services] = gameState.ServicesEffectiveness * 2f;
      dictionary1[IncomeSource.HeavyIndustry] = gameState.HeavyIndustryEffectiveness * 1.75f;
      dictionary1[IncomeSource.Agriculture] = gameState.AgroEffectiveness * 1.7f;
      dictionary1[IncomeSource.MilitaryIndustrialComplex] = gameState.ArmyIndustryEffectiveness * 1.75f;
      dictionary1[IncomeSource.LightIndustry] = gameState.LightIndustryEffectiveness * 2f;
    }
    else
    {
      dictionary1[IncomeSource.Services] = gameState.ServicesEffectiveness * 2.5f;
      dictionary1[IncomeSource.HeavyIndustry] = gameState.HeavyIndustryEffectiveness * 1f;
      dictionary1[IncomeSource.Agriculture] = gameState.AgroEffectiveness * 1.7f;
      dictionary1[IncomeSource.MilitaryIndustrialComplex] = gameState.ArmyIndustryEffectiveness * 1.75f;
      dictionary1[IncomeSource.LightIndustry] = gameState.LightIndustryEffectiveness * 2.25f;
    }
    dictionary1[IncomeSource.Population] = 0.0f;
    dictionary1[IncomeSource.Oil] = 0.0f;
    dictionary1[IncomeSource.LuxuryGoods] = 0.0f;
    dictionary1[IncomeSource.Housing] = 0.0f;
    MinisterUtils.DoIncomeInfluence(gameState, dictionary1);
    foreach (AbstractDoctrine allDoctrine in DoctrinesManager.inst.GetAllDoctrines())
      allDoctrine.DoIncomeInfluence(gameState, dictionary1);
    foreach (AbstractModificator modificatorsClass in ModifsManager.inst.GetActiveModificatorsClasses(gameState))
      modificatorsClass.DoIncomeInfluence(gameState, dictionary1, gameState.activeModificators[modificatorsClass.Id].level, gameState.activeModificators[modificatorsClass.Id].progressToNextLevel);
    dictionary1[IncomeSource.Base] -= (float) (gameState.conspiracies.Where<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c => c.type >= ConspiracyType.ChangeFactionSocPat && c.type <= ConspiracyType.ChangeFactionDem)).Count<ConspiracyInfo>() * 5);
    foreach (WarInfo warInfo in gameState.currentWars.Values)
    {
      int? nullable;
      if (warInfo.activateButtons.Contains(WarButtonsTypes.Sell))
      {
        Dictionary<IncomeSource, float> dictionary2 = dictionary1;
        Dictionary<IncomeSource, float> dictionary3 = dictionary2;
        double num1 = (double) dictionary2[IncomeSource.Base];
        GameState gameState1 = gameState;
        nullable = warInfo.PlayersSide(gameState);
        int num2 = 1;
        int country = nullable.GetValueOrDefault() == num2 & nullable.HasValue ? (int) warInfo.firstSideMapCountry : (int) warInfo.secondSideMapCountry;
        double num3 = (double) CountryUtils.GetTradeValue(gameState1, (Countries) country) * 2.0;
        double num4 = num1 + num3;
        dictionary3[IncomeSource.Base] = (float) num4;
      }
      if (warInfo.activateButtons.Contains(WarButtonsTypes.Concessions))
      {
        Dictionary<IncomeSource, float> dictionary4 = dictionary1;
        Dictionary<IncomeSource, float> dictionary5 = dictionary4;
        double num5 = (double) dictionary4[IncomeSource.Base];
        GameState gameState2 = gameState;
        nullable = warInfo.PlayersSide(gameState);
        int num6 = 1;
        int country = nullable.GetValueOrDefault() == num6 & nullable.HasValue ? (int) warInfo.firstSideMapCountry : (int) warInfo.secondSideMapCountry;
        double num7 = (double) CountryUtils.GetTradeValue(gameState2, (Countries) country) * 4.0;
        double num8 = num5 + num7;
        dictionary5[IncomeSource.Base] = (float) num8;
      }
    }
    if (gameState.vatType == VATType.All)
    {
      float num = (float) ((double) gameState.vatRate * 5.0 / 100.0 + 1.0);
      dictionary1[IncomeSource.Population] *= num;
    }
    else
    {
      float num = (float) ((double) gameState.vatRate * 1.5 / 100.0 + 1.0);
      dictionary1[IncomeSource.Population] *= num;
    }
    if (gameState.activeModificators.ContainsKey(8))
      dictionary1[IncomeSource.Oil] = EconomyUtils.GetOilRevenue(gameState);
    dictionary1[IncomeSource.Base] -= (float) ((double) gameState.CorruptionLevel / 10.0 * ((double) gameState.CorruptionLevel / 10.0) / 2.0);
    float num9 = (float) (1.0 - (double) gameState.CorruptionLevel / 200.0);
    foreach (IncomeSource key in (IncomeSource[]) Enum.GetValues(typeof (IncomeSource)))
    {
      switch (key)
      {
        case IncomeSource.Oil:
        case IncomeSource.Base:
          dictionary1[key] = Mathf.Max(0.0f, dictionary1[key]);
          continue;
        default:
          if (DoctrineUtils.IsPlannedEconomy(gameState))
          {
            float num10 = dictionary1[key] / 2f;
            dictionary1[key] = num10 + num10 * num9;
          }
          else
            dictionary1[key] *= num9;
          if (gameState.activatedCheats.Contains(Cheats.DoubleIncome))
          {
            dictionary1[key] *= 2f;
            goto case IncomeSource.Oil;
          }
          goto case IncomeSource.Oil;
      }
    }
    return dictionary1.ToDictionary<KeyValuePair<IncomeSource, float>, IncomeSource, int>((Func<KeyValuePair<IncomeSource, float>, IncomeSource>) (pair => pair.Key), (Func<KeyValuePair<IncomeSource, float>, int>) (pair => Mathf.FloorToInt(pair.Value)));
  }

  public static float GetOilRevenue(GameState gameState, bool HeavyIndustryConsidered = true)
  {
    float oilRevenue = gameState.date.Year != 1985 || gameState.date.Month >= 12 ? (gameState.date.Year != 1985 || gameState.date.Month != 12 ? (gameState.date.Year != 1986 || gameState.date.Month != 1 ? (gameState.date.Year != 1986 || gameState.date.Month >= 5 ? (gameState.date.Year != 1986 || gameState.date.Month >= 8 ? (gameState.date.Year != 1986 || gameState.date.Month <= 7 ? (gameState.date.Year != 1987 || gameState.date.Month >= 8 ? (gameState.date.Year != 1987 || gameState.date.Month <= 7 ? (gameState.date.Year != 1988 || gameState.date.Month >= 5 ? (gameState.date.Year != 1988 || gameState.date.Month >= 10 ? (gameState.date.Year != 1988 || gameState.date.Month <= 9 ? (gameState.date.Year != 1989 ? 34f : 40f) : 52f) : 34f) : 48f) : 48f) : 52f) : 48f) : 42f) : 38f) : 56f) : 70f) : 76f;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.zoneType == Country.ZoneType.MiddleEast && cou.Key != Countries.NorthYemen && cou.Key != Countries.SouthYemen && cou.Key != Countries.UnitedYemen)))
      oilRevenue += 2f;
    if (gameState.countries[Countries.Iran].underOurSanctions && gameState.currentWars.ContainsKey(Wars.IranIraqWar))
    {
      if (gameState.eventsDone.ContainsKey(63 /*0x3F*/) && gameState.eventsDone[63 /*0x3F*/].choice == 3)
        oilRevenue += 3f;
      else if (gameState.eventsDone.ContainsKey(63 /*0x3F*/) && gameState.eventsDone[63 /*0x3F*/].choice == 4)
        oilRevenue += 5f;
    }
    if (gameState.eventsDone.ContainsKey(80 /*0x50*/))
    {
      Countries? puppetOf1 = gameState.countries[Countries.Libia].puppetOf;
      Countries countries1 = Countries.USA;
      if (puppetOf1.GetValueOrDefault() == countries1 & puppetOf1.HasValue)
        oilRevenue -= 5f;
      else if (gameState.eventsDone[80 /*0x50*/].choice == 2)
        oilRevenue += 5f;
      else if (gameState.eventsDone[80 /*0x50*/].choice == 3)
      {
        Countries? puppetOf2 = gameState.countries[Countries.Libia].puppetOf;
        Countries countries2 = Countries.USA;
        if (!(puppetOf2.GetValueOrDefault() == countries2 & puppetOf2.HasValue))
          oilRevenue += 10f;
      }
    }
    if (gameState.eventsDone.ContainsKey(103))
    {
      if (gameState.eventsDone[103].choice == 0)
        oilRevenue += 5f;
      else if (gameState.eventsDone[103].choice == 2)
        oilRevenue -= 5f;
    }
    Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary;
    if (gameState.acceptedDiplomacyButtons.TryGetValue(66, out dictionary) && dictionary.ContainsKey(Countries.China))
      oilRevenue += 20f;
    if (gameState.acceptedDiplomacyButtons.ContainsKey(72))
      oilRevenue += 15f;
    WarEndingInfo warEndingInfo;
    if (gameState.endedWars.TryGetValue(Wars.IsraelWar, out warEndingInfo) && warEndingInfo.endingNum == 2)
      oilRevenue += 15f;
    float heavyInvestForOil = EconomyUtils.GetMinHeavyInvestForOil(gameState);
    if ((double) gameState.expenses[ExpenseType.HeavyIndustry] < (double) heavyInvestForOil & HeavyIndustryConsidered)
      oilRevenue *= (float) gameState.expenses[ExpenseType.HeavyIndustry] / heavyInvestForOil;
    if (gameState.acceptedDiplomacyButtons.ContainsKey(71))
      oilRevenue = 0.0f;
    return oilRevenue;
  }

  public static float GetMinHeavyInvestForOil(GameState gameState)
  {
    float year = (float) gameState.date.Year;
    return (float) ((double) year / 10.0 + ((double) year - 1982.0) * 20.0 + ((double) year - 1983.0) * 2.0 - (((double) year - 1976.0) / 8.0 + 1.0) * (double) gameState.HeavyIndustryEffectiveness);
  }

  private static void ClampExpense(
    ExpenseType investmentType,
    GameState gameState,
    GameRules gameRules)
  {
    int minInvestment = EconomyUtils.GetMinInvestment(gameState, gameRules, investmentType);
    int maxInvestment = EconomyUtils.GetMaxInvestment(gameState, gameRules, investmentType);
    gameState.expenses[investmentType] = Mathf.Clamp(gameState.expenses[investmentType], minInvestment, maxInvestment);
  }

  public static void ClampExpenses(GameState gameState, GameRules gameRules)
  {
    EconomyUtils.ClampExpense(ExpenseType.Infrastructure, gameState, gameRules);
    foreach (ExpenseType investmentType in (ExpenseType[]) Enum.GetValues(typeof (ExpenseType)))
      EconomyUtils.ClampExpense(investmentType, gameState, gameRules);
  }

  private static float GetMarketInflation(GameState gameState, bool modif4)
  {
    double num1 = (double) gameState.expenses.Sum<KeyValuePair<ExpenseType, int>>((Func<KeyValuePair<ExpenseType, int>, int>) (expenseType => expenseType.Value));
    float num2 = (float) ((double) gameState.FirstNeedsGoods / 100.0 * 2.0);
    float num3 = gameState.LuxuryGoodsLevel / 100f;
    float num4 = (float) gameState.refinancingRate / 10f;
    float num5 = gameState.ServicesEffectiveness / 100f;
    double num6 = (double) gameState.Population / 100.0;
    float marketInflation = (float) ((double) Mathf.Max((float) (num1 / num6 / ((double) gameState.Population / 20.0) - 0.5), 0.0f) * 2.0 - (double) num4 * ((double) num2 + (double) num3 + (double) num5) / 3.0) / 1.25f;
    if (DoctrineUtils.IsTransisitionalEconomy(gameState))
      marketInflation /= 1.6f;
    if (modif4 && (double) marketInflation > 0.0)
      marketInflation /= 4f;
    return marketInflation;
  }

  private static void SetInflation(GameState gameState, GameRules gameRules)
  {
    ModificatorState modificatorState;
    bool modif4 = gameState.activeModificators.TryGetValue(4, out modificatorState) && modificatorState.level == 2;
    if (DoctrineUtils.IsPlannedEconomy(gameState))
    {
      float num1 = (float) gameState.expenses.Sum<KeyValuePair<ExpenseType, int>>((Func<KeyValuePair<ExpenseType, int>, int>) (expenseType => expenseType.Value)) - (float) gameRules.expenseGroups[ExpenseGroup.Import].Sum<ExpenseType>((Func<ExpenseType, int>) (expenseType => gameState.expenses[expenseType]));
      float num2 = (float) ((double) gameState.Population * (10.0 - (double) StatisticUtils.GetIPI(gameState)) / 10.0);
      float num3 = num1 * (num2 / (float) gameState.Population);
      float num4 = 2f;
      float num5 = 2f;
      if ((double) num3 / (double) num2 > (double) num4)
      {
        float num6 = (num3 - num2 * num4) / num4 / num2 * (float) (0.20000000298023224 + (100.0 - (double) gameState.Export) / 125.0);
        if (modif4 && (double) num6 > 0.0)
          num6 /= 4f;
        gameState.FirstNeedsGoods -= num6 * 10f;
        gameState.LuxuryGoodsLevel -= num6 * 10f;
        gameState.ForgeryLevel += num6 * 10f;
      }
      if ((double) num1 / (double) gameState.Population > (double) num5)
      {
        float num7 = (num1 - (float) gameState.Population * num5) / num5 / (float) gameState.Population;
        if (modif4 && (double) num7 > 0.0)
          num7 /= 4f;
        gameState.FirstNeedsGoods -= num7 * 10f;
        gameState.LuxuryGoodsLevel -= num7 * 10f;
        gameState.ForgeryLevel += num7 * 10f;
      }
      gameState.PriceIndex = 1f;
    }
    else
      gameState.PriceIndex *= 1f + EconomyUtils.GetMarketInflation(gameState, modif4);
  }

  public static void SetInfluenceFromInvestments(GameState gameState)
  {
    Countries key = gameState.regionsStorage[Regions.California];
    gameState.FreedomLevelNotClamped -= (float) (((double) gameState.FreedomLevel - 40.0) / 25.0 * ((double) gameState.FreedomLevel / 10.0));
    Dictionary<ExpenseType, int> dictionary = gameState.expenses.ToDictionary<KeyValuePair<ExpenseType, int>, ExpenseType, int>((Func<KeyValuePair<ExpenseType, int>, ExpenseType>) (e => e.Key), (Func<KeyValuePair<ExpenseType, int>, int>) (e => (int) ((double) e.Value * (1.0 / (double) gameState.PriceIndex * 100.0) / 100.0)));
    gameState.UnityLevelNotClamped -= (float) (1.100000023841858 * (dictionary[ExpenseType.SoldiersSupply] < 100 ? (double) (100 - dictionary[ExpenseType.SoldiersSupply]) / 10.0 : 0.0));
    gameState.ArmyLoyaltyNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.SoldiersSupply] - 80 /*0x50*/) / 10.0);
    gameState.CombatabilityNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.SoldiersSupply] - 50) / 40.0);
    gameState.SelfFulfillmentNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.SoldiersSupply] - 50) / 20.0);
    gameState.WarheadsQuantityNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.ArmamentAndEquipment] < 100 ? (double) (dictionary[ExpenseType.ArmamentAndEquipment] - 100) / 10.0 : (dictionary[ExpenseType.ArmamentAndEquipment] > 140 ? (double) (dictionary[ExpenseType.ArmamentAndEquipment] - 140) / 10.0 : 0.0)));
    gameState.MilitaryStaffLoyaltyNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ArmamentAndEquipment] - 40) / 10.0);
    gameState.CombatabilityNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ArmamentAndEquipment] - 50) / 30.0);
    gameState.countries[key].RelationshipWithPlayer -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ArmamentAndEquipment] + 120) / 40.0);
    gameState.countries[Countries.France].RelationshipWithPlayer -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ArmamentAndEquipment] + 120) / 40.0);
    gameState.countries[Countries.China].RelationshipWithPlayer -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ArmamentAndEquipment] + 120) / 40.0);
    gameState.SelfFulfillmentNotClamped -= (float) (1.100000023841858 * (dictionary[ExpenseType.CulturalEducation] < 100 ? (double) (100 - dictionary[ExpenseType.CulturalEducation]) / 10.0 : 0.0));
    gameState.IntelligentsiaLoyaltyNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.CulturalEducation] - 40) / 30.0);
    gameState.UnityLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.CulturalEducation] - 70) / 20.0);
    gameState.SpiritualContentmentNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.CulturalEducation] - 70) / 30.0);
    gameState.EducationAccessNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.CulturalEducation] - 70) / 20.0);
    gameState.LiberalizationLevel += (float) (1.100000023841858 * (dictionary[ExpenseType.CulturalEducation] > 200 ? (double) (dictionary[ExpenseType.CulturalEducation] - 200) / 40.0 : 0.0));
    gameState.AgroEffectivenessNotClamped -= (float) (1.100000023841858 * (dictionary[ExpenseType.Ecology] < 100 ? (double) (100 - dictionary[ExpenseType.Ecology]) / 10.0 : 0.0));
    gameState.EcologyNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.Ecology] - 60) / 10.0);
    gameState.IntelligentsiaLoyaltyNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.Ecology] > 140 ? (double) (dictionary[ExpenseType.Ecology] - 140) / 40.0 : 0.0));
    gameState.HealthCareAccessNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.Ecology] > 140 ? (double) (dictionary[ExpenseType.Ecology] - 140) / 40.0 : 0.0));
    gameState.IntelligentsiaLoyaltyNotClamped -= 1.100000023841858 * (double) dictionary[ExpenseType.Ecology] < 100.0 ? (float) (100 - dictionary[ExpenseType.Ecology]) / 10f : 0.0f;
    gameState.countries[key].RelationshipWithPlayer += (float) (1.100000023841858 * ((double) dictionary[ExpenseType.DiplomaticMissions] - 10.0 * (double) (gameState.date.Year - 1985)) / 30.0);
    gameState.countries[Countries.France].RelationshipWithPlayer += (float) (1.100000023841858 * ((double) dictionary[ExpenseType.DiplomaticMissions] - 10.0 * (double) (gameState.date.Year - 1985)) / 30.0);
    gameState.countries[Countries.China].RelationshipWithPlayer += (float) (1.100000023841858 * ((double) dictionary[ExpenseType.DiplomaticMissions] - 10.0 * (double) (gameState.date.Year - 1985)) / 30.0);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && !CountryUtils.IsItPlayeresCountry(gameState, c.Value))))
    {
      keyValuePair.Value.RelationshipWithPlayer += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.DiplomaticMissions] - 190) / 40.0);
      if (keyValuePair.Value.economyAlliance == Country.EconomyAllianceType.COMECON)
      {
        if (dictionary[ExpenseType.DiplomaticMissions] < 100)
          keyValuePair.Value.LiberalizationVector += (float) (1.100000023841858 * (double) (100 - dictionary[ExpenseType.DiplomaticMissions]) / 10.0);
        else if (dictionary[ExpenseType.DiplomaticMissions] > 250)
          keyValuePair.Value.LiberalizationVector -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.DiplomaticMissions] - 250) / 40.0);
      }
    }
    gameState.MilitaryStaffLoyaltyNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.BribesToGenerals] - 150) / 10.0);
    gameState.CorruptionLevelNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.BribesToGenerals] > 50 ? (double) (dictionary[ExpenseType.BribesToGenerals] - 50) / 30.0 : 0.0));
    gameState.ArmyLoyaltyNotClamped -= (float) (1.100000023841858 * (dictionary[ExpenseType.BribesToGenerals] > 30 ? (double) (dictionary[ExpenseType.BribesToGenerals] - 30) / 30.0 : 0.0));
    gameState.PoliticalPower += 1f * (float) (int) ((double) (dictionary[ExpenseType.BribesToGenerals] - 60) / 20.0 * 15.0);
    gameState.SpecialServicesLoyaltyNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.BribesToSecretServices] - 150) / 10.0);
    gameState.CorruptionLevelNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.BribesToSecretServices] > 30 ? (double) (dictionary[ExpenseType.BribesToSecretServices] - 30) / 30.0 : 0.0));
    gameState.PoliticalPower += 1f * (float) (int) ((double) (dictionary[ExpenseType.BribesToSecretServices] - 60) / 20.0 * 15.0);
    gameState.IntelligentsiaLoyaltyNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.BribesToIntellectuals] - 150) / 10.0);
    gameState.CorruptionLevelNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.BribesToIntellectuals] > 50 ? (double) (dictionary[ExpenseType.BribesToIntellectuals] - 50) / 30.0 : 0.0));
    gameState.OrderLevelNotClamped -= (float) (1.100000023841858 * (dictionary[ExpenseType.BribesToIntellectuals] > 30 ? (double) (dictionary[ExpenseType.BribesToIntellectuals] - 30) / 30.0 : 0.0));
    gameState.PoliticalPower += 1f * (float) (int) ((double) (dictionary[ExpenseType.BribesToIntellectuals] - 60) / 20.0 * 15.0);
    gameState.RadicalsPowerNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.BribesToOfficials] - 110) / 30.0);
    gameState.CorruptionLevelNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.BribesToOfficials] > 50 ? (double) (dictionary[ExpenseType.BribesToOfficials] - 50) / 10.0 : 0.0));
    gameState.CorruptionLevelNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.BribesToOfficials] > 50 ? (double) (dictionary[ExpenseType.BribesToOfficials] - 50) / 40.0 : 0.0));
    gameState.PoliticalPower += 1f * (float) (int) ((double) (dictionary[ExpenseType.BribesToOfficials] - 60) / 20.0 * 15.0);
    foreach (Country republicsOfPlayerValue in CountryUtils.GetRepublicsOfPlayerValues(gameState))
      republicsOfPlayerValue.RelationshipWithPlayer += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.BribesToOfficials] - 200) / 20.0);
    gameState.LiberalizationLevelNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.Propaganda] - 70) / 30.0);
    gameState.UnityLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.Propaganda] - 70) / 30.0);
    gameState.ArmyLoyaltyNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.Propaganda] - 70) / 30.0);
    gameState.MilitaryStaffLoyaltyNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.Propaganda] - 70) / 30.0);
    gameState.SpecialServicesLoyaltyNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.Propaganda] - 70) / 30.0);
    gameState.IntelligentsiaLoyaltyNotClamped += (float) (1.100000023841858 * (double) dictionary[ExpenseType.Propaganda] / 30.0);
    gameState.CorruptionLevelNotClamped -= (float) (1.100000023841858 * (double) dictionary[ExpenseType.Propaganda] / 40.0);
    gameState.RadicalsPowerNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.Propaganda] - 100) / 30.0);
    if (dictionary[ExpenseType.Propaganda] > 250)
    {
      gameState.SelfFulfillment -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.Propaganda] - 250) / 30.0);
      gameState.SpiritualContentment -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.Propaganda] - 250) / 20.0);
      gameState.FreedomLevel -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.Propaganda] - 250) / 40.0);
      gameState.PoliticalPower += (float) (1.0 * (double) (dictionary[ExpenseType.Propaganda] - 250) / 20.0 * 15.0);
    }
    gameState.CombatabilityNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.MilitaryTechnology] - 40) / 40.0);
    gameState.IntelligentsiaLoyalty -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.MilitaryTechnology] - 100) / 30.0);
    gameState.RadicalsPower += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.MilitaryTechnology] - 100) / 30.0);
    gameState.MilitaryStaffLoyaltyNotClamped -= (float) (1.100000023841858 * (dictionary[ExpenseType.MilitaryTechnology] < 100 ? (double) (100 - dictionary[ExpenseType.MilitaryTechnology]) / 10.0 : 0.0));
    gameState.HeavyIndustryEffectivenessNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.NuclearTechnology] > 50 ? (double) (dictionary[ExpenseType.NuclearTechnology] - 50) / 30.0 : 0.0));
    gameState.RadicalsPower += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.NuclearTechnology] - 100) / 40.0);
    gameState.EcologyNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.NuclearTechnology] > 80 /*0x50*/ ? (double) (dictionary[ExpenseType.NuclearTechnology] - 80 /*0x50*/) / 40.0 : 0.0));
    gameState.LiberalizationLevelNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.ElectronicTechnology] > 80 /*0x50*/ ? (double) (dictionary[ExpenseType.ElectronicTechnology] - 80 /*0x50*/) / 20.0 : 0.0));
    gameState.LightIndustryEffectivenessNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.ElectronicTechnology] > 70 ? (double) (dictionary[ExpenseType.ElectronicTechnology] - 70) / 40.0 : 0.0));
    gameState.SpecialServicesNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.ElectronicTechnology] > 70 ? (double) (dictionary[ExpenseType.ElectronicTechnology] - 70) / 40.0 : 0.0));
    gameState.ForgeryLevel -= (float) (1.100000023841858 * (dictionary[ExpenseType.ElectronicTechnology] > 70 ? (double) (dictionary[ExpenseType.ElectronicTechnology] - 70) / 40.0 : 0.0));
    gameState.SpecialServicesLoyaltyNotClamped -= (float) (1.100000023841858 * (dictionary[ExpenseType.ElectronicTechnology] > 70 ? (double) (dictionary[ExpenseType.ElectronicTechnology] - 70) / 40.0 : 0.0));
    gameState.LuxuryGoodsLevel += (float) (1.100000023841858 * (double) dictionary[ExpenseType.CivilTechnology] / 30.0);
    gameState.ServicesEffectivenessNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.CivilTechnology] > 70 ? (double) (dictionary[ExpenseType.CivilTechnology] - 70) / 30.0 : 0.0));
    gameState.CompetitivenessLevelNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.CivilTechnology] > 140 ? (double) (dictionary[ExpenseType.CivilTechnology] - 140) / 20.0 : 0.0));
    gameState.CorruptionLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.CivilTechnology] - 60) / 30.0);
    gameState.LiberalizationLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.CivilTechnology] - 60) / 40.0);
    gameState.HealthCareNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.MedicalSystem] - 90) / 30.0);
    gameState.HealthCareAccessNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.MedicalSystem] - 90) / 30.0);
    gameState.EducationNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.EducationSystem] - 90) / 20.0);
    gameState.EducationAccessNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.EducationSystem] - 90) / 30.0);
    gameState.EmploymentLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.StateMechanism] - 150) / 40.0);
    gameState.CorruptionLevelNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.StateMechanism] - 60) / 30.0);
    gameState.ForgeryLevelNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.StateMechanism] < 200 ? (double) (200 - dictionary[ExpenseType.StateMechanism]) / 10.0 : 0.0));
    gameState.OrderLevelNotClamped -= (float) (1.100000023841858 * (dictionary[ExpenseType.StateMechanism] < 200 ? (double) (200 - dictionary[ExpenseType.StateMechanism]) / 10.0 : 0.0));
    gameState.PoliticalPower += 1f * (float) (int) ((double) (dictionary[ExpenseType.StateMechanism] - 60) * 0.30000001192092896);
    float num1 = (float) dictionary.Sum<KeyValuePair<ExpenseType, int>>((Func<KeyValuePair<ExpenseType, int>, int>) (pair => pair.Value)) / 12.5f;
    if ((double) num1 > (double) dictionary[ExpenseType.StateMechanism])
    {
      int num2 = (int) num1 - dictionary[ExpenseType.StateMechanism];
      gameState.CorruptionLevelNotClamped += (float) (1.100000023841858 * (double) num2 / 10.0);
      gameState.ForgeryLevelNotClamped += (float) (1.100000023841858 * (double) num2 / 10.0);
    }
    gameState.RadicalsPowerNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.SalariesOfCivilServants] - 40) / 40.0);
    gameState.CorruptionLevelNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.SalariesOfCivilServants] - 60) / 40.0);
    gameState.SelfFulfillmentNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.SalariesOfCivilServants] - 60) / 40.0);
    gameState.OrderLevelNotClamped -= (float) (1.100000023841858 * (dictionary[ExpenseType.SalariesOfCivilServants] < 70 ? (double) (70 - dictionary[ExpenseType.SalariesOfCivilServants]) / 10.0 : 0.0));
    gameState.PoliticalPower -= (float) (1.100000023841858 * (dictionary[ExpenseType.SalariesOfCivilServants] < 100 ? (double) (100 - dictionary[ExpenseType.SalariesOfCivilServants]) * 0.6000000238418579 : 0.0));
    gameState.HealthCareAccessNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.SocialSpending] > 90 ? (double) (dictionary[ExpenseType.SocialSpending] - 90) / 20.0 : 0.0));
    gameState.EducationAccessNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.SocialSpending] > 90 ? (double) (dictionary[ExpenseType.SocialSpending] - 90) / 20.0 : 0.0));
    gameState.ArmyLoyaltyNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.SocialSpending] - 90) / 20.0);
    gameState.RadicalsPowerNotClamped -= (float) (1.100000023841858 * (dictionary[ExpenseType.SocialSpending] > 110 ? (double) (dictionary[ExpenseType.SocialSpending] - 110) / 40.0 : 0.0));
    gameState.SelfFulfillmentNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.SocialSpending] > 110 ? (double) (dictionary[ExpenseType.SocialSpending] - 110) / 40.0 : 0.0));
    gameState.RadicalsPowerNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.SocialSpending] < 100 ? (double) (100 - dictionary[ExpenseType.SocialSpending]) / 10.0 : 0.0));
    gameState.SelfFulfillmentNotClamped -= (float) (1.100000023841858 * (dictionary[ExpenseType.SocialSpending] < 100 ? (double) (100 - dictionary[ExpenseType.SocialSpending]) / 10.0 : 0.0));
    if (dictionary[ExpenseType.SocialSpending] >= 120)
    {
      foreach (Country republicsOfPlayerValue in CountryUtils.GetRepublicsOfPlayerValues(gameState))
        republicsOfPlayerValue.RelationshipWithPlayer += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.SocialSpending] - 110) / 40.0);
    }
    gameState.OrderLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.LawAndOrder] - 60) / 10.0);
    gameState.FreedomLevelNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.LawAndOrder] < 50 ? (double) (50 - dictionary[ExpenseType.LawAndOrder]) / 10.0 : 0.0));
    gameState.SpecialServicesNotClamped -= (float) (1.100000023841858 * (dictionary[ExpenseType.LawAndOrder] < 100 ? (double) (100 - dictionary[ExpenseType.LawAndOrder]) / 10.0 : 0.0));
    gameState.CorruptionLevelNotClamped -= (float) (1.100000023841858 * (dictionary[ExpenseType.LawAndOrder] > 70 ? (double) (dictionary[ExpenseType.LawAndOrder] - 70) / 40.0 : 0.0));
    gameState.ForgeryLevelNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.LawAndOrder] - 90) / 40.0);
    gameState.SpecialServicesLoyaltyNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.SpecialServices] > 90 ? (double) (dictionary[ExpenseType.SpecialServices] - 90) / 30.0 : 0.0));
    gameState.SpecialServicesNotClamped += (float) (1.100000023841858 * (dictionary[ExpenseType.SpecialServices] > 90 ? (double) (dictionary[ExpenseType.SpecialServices] - 90) / 30.0 : 0.0));
    gameState.RadicalsPowerNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.SpecialServices] - 90) / 40.0);
    gameState.ForgeryLevelNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.SpecialServices] - 90) / 30.0);
    gameState.LiberalizationLevelNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.SpecialServices] - 90) / 30.0);
    gameState.CorruptionLevelNotClamped += (float) (1.100000023841858 * (double) dictionary[ExpenseType.Infrastructure] / 20.0);
    gameState.HousingLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.Infrastructure] - 100) / 30.0);
    gameState.EcologyNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.Agriculture] - 70) / 30.0);
    gameState.EmploymentLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.Agriculture] - 100) / 40.0);
    gameState.FirstNeedsGoodsNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.Agriculture] - 100) / 40.0);
    gameState.SelfFulfillmentNotClamped -= (float) (1.100000023841858 * (dictionary[ExpenseType.Agriculture] < 100 ? (double) (100 - dictionary[ExpenseType.Agriculture]) / 10.0 : 0.0));
    gameState.AgroEffectivenessNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.Agriculture] - 70) / 30.0);
    gameState.CorruptionLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.Agriculture] - 70) / 30.0);
    gameState.EcologyNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.LightIndustry] - 100) / 30.0);
    gameState.LuxuryGoodsLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.LightIndustry] - 100) / 30.0);
    gameState.FirstNeedsGoodsNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.LightIndustry] - 100) / 30.0);
    gameState.ServicesEffectivenessNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.LightIndustry] - 100) / 30.0);
    gameState.EmploymentLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.LightIndustry] - 100) / 40.0);
    gameState.LightIndustryEffectivenessNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.LightIndustry] - 50) / 30.0);
    gameState.CorruptionLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.LightIndustry] - 50) / 30.0);
    gameState.EcologyNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.HeavyIndustry] - 100) / 30.0);
    gameState.LightIndustryEffectivenessNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.HeavyIndustry] - 100) / 20.0);
    gameState.ArmyIndustryEffectivenessNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.HeavyIndustry] - 100) / 30.0);
    gameState.EmploymentLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.HeavyIndustry] - 100) / 40.0);
    gameState.HeavyIndustryEffectivenessNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.HeavyIndustry] - 50) / 20.0);
    gameState.CorruptionLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.HeavyIndustry] - 50) / 30.0);
    gameState.EcologyNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.MilitaryIndustrialComplex] - 100) / 30.0);
    gameState.MilitaryStaffLoyaltyNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.MilitaryIndustrialComplex] - 100) / 10.0);
    gameState.HeavyIndustryEffectivenessNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.MilitaryIndustrialComplex] - 100) / 30.0);
    gameState.EmploymentLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.MilitaryIndustrialComplex] - 100) / 40.0);
    gameState.ArmyIndustryEffectivenessNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.MilitaryIndustrialComplex] - 50) / 20.0);
    gameState.CorruptionLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.MilitaryIndustrialComplex] - 50) / 30.0);
    gameState.LuxuryGoodsLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ServicesSector] - 100) / 20.0);
    gameState.IntelligentsiaLoyaltyNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ServicesSector] - 100) / 30.0);
    gameState.EmploymentLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ServicesSector] - 100) / 40.0);
    gameState.ServicesEffectivenessNotClamped += (float) (1.100000023841858 * ((double) (dictionary[ExpenseType.ServicesSector] - 50) / 30.0 + (double) dictionary[ExpenseType.ServicesSector] > 150.0 ? (double) (dictionary[ExpenseType.ServicesSector] - 150) / 20.0 : 0.0));
    gameState.CorruptionLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ServicesSector] - 60) / 30.0);
    gameState.AgroEffectivenessNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfAgriculture] - 50) / 30.0);
    gameState.countries[key].RelationshipWithPlayer += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfAgriculture] - 100) / 40.0);
    gameState.ForgeryLevelNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfAgriculture] - 50) / 30.0);
    gameState.FirstNeedsGoodsNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfAgriculture] - 50) / 10.0);
    gameState.AmericanEconomyLevel += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfAgriculture] - 90) / 30.0);
    gameState.LuxuryGoodsLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfLuxuryGoods] - 30) / 10.0);
    gameState.LiberalizationLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfLuxuryGoods] - 10) / 20.0);
    gameState.LightIndustryEffectiveness -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfLuxuryGoods] - 10) / 40.0);
    gameState.RadicalsPowerNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfLuxuryGoods] - 20) / 30.0);
    gameState.ForgeryLevelNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfLuxuryGoods] - 20) / 40.0);
    foreach (Country country in CountryUtils.GetCountriesOfEconomyAllianceKeys(gameState, Country.EconomyAllianceType.EU).Select<Countries, Country>((Func<Countries, Country>) (c => gameState.countries[c])))
      country.RelationshipWithPlayer += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfLuxuryGoods] - 20) / 40.0);
    gameState.HealthCareAccessNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfMedicines] - 10) / 10.0);
    gameState.LiberalizationLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfMedicines] - 40) / 30.0);
    gameState.IntelligentsiaLoyaltyNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfMedicines] - 20) / 30.0);
    gameState.RadicalsPowerNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfMedicines] - 20) / 30.0);
    foreach (Country country in CountryUtils.GetCountriesOfEconomyAllianceKeys(gameState, Country.EconomyAllianceType.EU).Select<Countries, Country>((Func<Countries, Country>) (c => gameState.countries[c])))
      country.RelationshipWithPlayer += (float) (1.100000023841858 * (double) dictionary[ExpenseType.ImportOfMedicines] / 40.0);
    gameState.IntelligentsiaLoyaltyNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfArts] - 40) / 10.0);
    gameState.SpiritualContentmentNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfArts] - 40) / 10.0);
    gameState.LiberalizationLevelNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfArts] - 40) / 20.0);
    gameState.RadicalsPowerNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfArts] - 20) / 30.0);
    CountryUtils.ChangeZoneRelations(gameState, (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfArts] - 30) / 40.0));
    gameState.ArmyIndustryEffectivenessNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfIndustrialEquipment] - 40) / 10.0);
    gameState.LightIndustryEffectivenessNotClamped += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfIndustrialEquipment] - 40) / 10.0);
    gameState.SpecialServicesNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfIndustrialEquipment] - 40) / 30.0);
    gameState.HeavyIndustryEffectivenessNotClamped -= (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfIndustrialEquipment] - 40) / 20.0);
    gameState.AgroEffectivenessNotClamped += (float) (1.100000023841858 * (double) dictionary[ExpenseType.ImportOfIndustrialEquipment] / 30.0);
    gameState.ServicesEffectivenessNotClamped += (float) (1.100000023841858 * (double) dictionary[ExpenseType.ImportOfIndustrialEquipment] / 40.0);
    gameState.ForgeryLevelNotClamped -= (float) (1.100000023841858 * (double) dictionary[ExpenseType.ImportOfIndustrialEquipment] / 40.0);
    gameState.countries[Countries.France].RelationshipWithPlayer += (float) (1.100000023841858 * (double) (dictionary[ExpenseType.ImportOfIndustrialEquipment] - 50) / 40.0);
    gameState.countries[Countries.France].ForeignPolicyVector += (float) (1.100000023841858 * (double) dictionary[ExpenseType.ImportOfIndustrialEquipment] / 40.0);
  }

  public static void TickEconomy(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    EconomyUtils.ClampExpenses(gameState, gameRules);
    EconomyUtils.BalanceImportExpenses(gameState, gameRules);
    EconomyUtils.RecalculateFixedExpenses(gameState);
    EconomyUtils.SetInfluenceFromInvestments(gameState);
    EconomyUtils.SetInflation(gameState, gameRules);
    Dictionary<IncomeSource, int> newIncome = EconomyUtils.CalculateCurrentIncome(gameState, gameScenario);
    gameState.gameStateHistory.lastIncomeChange = newIncome.Keys.ToDictionary<IncomeSource, IncomeSource, int>((Func<IncomeSource, IncomeSource>) (key => key), (Func<IncomeSource, int>) (key => newIncome[key] - gameState.gameStateHistory.lastIncome[key]));
    gameState.gameStateHistory.lastIncome = newIncome;
    gameState.Reserve += gameState.gameStateHistory.lastIncome.Sum<KeyValuePair<IncomeSource, int>>((Func<KeyValuePair<IncomeSource, int>, int>) (pair => pair.Value)) - gameState.expenses.Sum<KeyValuePair<ExpenseType, int>>((Func<KeyValuePair<ExpenseType, int>, int>) (pair => pair.Value));
    EconomyUtils.TickVAT(gameState, gameScenario, gameRules);
  }
}
