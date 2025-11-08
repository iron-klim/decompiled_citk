using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(0)]
public class DiplomacyButton0 : AbstractDiplomacyButton
{
  public override int Order => 1;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[Countries.USSR];
    Country country2 = gameState.countries[country];
    Country country3 = gameState.countries[gameState.playerCountry];
    HashSet<Countries> countriesSet = new HashSet<Countries>()
    {
      Countries.BurkinaFaso,
      Countries.Algeria,
      Countries.Libia,
      Countries.Angola,
      Countries.Ethiopia,
      Countries.Somali
    };
    return country2.economyAlliance != Country.EconomyAllianceType.COMECON && country1.economyAlliance == Country.EconomyAllianceType.COMECON && country != gameState.playerCountry && country2.puppetType > Country.PuppetType.EqualState && (country2.zoneType != Country.ZoneType.Africa || countriesSet.Contains(country)) && country2.zoneType != Country.ZoneType.SouthAmerica && country3.economyAlliance == Country.EconomyAllianceType.COMECON;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    country1.ForeignPolicyVector += 5f;
    country1.LiberalizationVector = 0.0f;
    Country.EconomyAllianceType economyAlliance = country1.economyAlliance;
    country1.economyAlliance = (economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON ? 0 : (economyAlliance != Country.EconomyAllianceType.COMECON ? 1 : 0)) == 0 ? Country.EconomyAllianceType.COMECON : Country.EconomyAllianceType.AssociativeCOMECON;
    gameState.Reserve -= 25;
    gameState.PoliticalPower -= 100f;
    country1.trade = false;
    Dictionary<Countries, DiplomacyButtonState> dictionary;
    if (gameState.activeDiplomacyButtons.TryGetValue(2, out dictionary) && dictionary.ContainsKey(country))
      gameState.activeDiplomacyButtons[2].Remove(country);
    base.DoButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    (Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3) = EventUtils.CreateButtonEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    Country.EconomyAllianceType ecType = gameState.countries[country].economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON ? Country.EconomyAllianceType.COMECON : Country.EconomyAllianceType.AssociativeCOMECON;
    this.CreateButtonCondition(gameState, country, first, second, third);
    this.CreateButtonDescription(gameState, country, textFormatter1, textFormatter2, textFormatter3);
    DiplomacyButtonDrawInfo buttonDrawInfo = new DiplomacyButtonDrawInfo();
    DiplomacyButtonDrawInfo diplomacyButtonDrawInfo = buttonDrawInfo;
    GameState gameState1 = gameState;
    int id = this.Id;
    int country1 = (int) country;
    int buttonType = (int) this.ButtonType;
    string str = string.Format(LanguageManager.inst["buttons_names", $"button{this.Id}"], (object) CountryUtils.GetEconomicAllianceName(gameState, ecType));
    bool? IsButtonActive = new bool?();
    string unusialText = str;
    string buttonName = EventUtils.GetButtonName(gameState1, id, (Countries) country1, (Backend.Gamedesign.DiplomacyButtonType) buttonType, IsButtonActive, unusialText: unusialText, unusualName: true);
    diplomacyButtonDrawInfo.buttonName = buttonName;
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Economic;
    buttonDrawInfo.conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0;
    buttonDrawInfo.isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0;
    buttonDrawInfo.conditionsText = EventUtils.GenerateConditions(first, second, third);
    buttonDrawInfo.buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3);
    return buttonDrawInfo;
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    this.AddBaseConditions(gameState, country, conditionFormatter1);
    this.AddCountrySpecificConditionsCOMECON(gameState, country, conditionFormatter2, conditionFormatter1);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Country.EconomyAllianceType ecType = gameState.countries[country].economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON ? Country.EconomyAllianceType.COMECON : Country.EconomyAllianceType.AssociativeCOMECON;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    textFormatter1.AddCountryEconomyAlliance(true, gameState, country, ecType, true);
    textFormatter1.AddReserveAction(-25f);
    textFormatter1.AddPoliticalPower(-100f);
    this.AddTradeIncomeDescription(gameState, country, textFormatter2, this.CalculateAverageIndustryEffectiveness(gameState));
  }

  private float GetAllianceTradeValue(
    GameState gameState,
    Countries cou,
    Country country,
    Country.EconomyAllianceType economyAllianceType)
  {
    Country country1 = gameState.countries[gameState.playerCountry];
    float allianceTradeValue = (float) CountryUtils.GetTradeValue(gameState, cou);
    if (country1.economyAlliance != Country.EconomyAllianceType.None && (economyAllianceType == country1.economyAlliance || economyAllianceType == Country.EconomyAllianceType.AssociativeCOMECON && country1.economyAlliance == Country.EconomyAllianceType.COMECON))
    {
      float num1 = allianceTradeValue;
      int branch = (int) gameState.doctrines[DoctrineType.COMECON].branch;
      int number = gameState.doctrines[DoctrineType.COMECON].number;
      float num2;
      if (branch == 2)
      {
        switch (number)
        {
          case 1:
            int num3;
            switch (economyAllianceType)
            {
              case Country.EconomyAllianceType.COMECON:
                num3 = 4;
                break;
              case Country.EconomyAllianceType.AssociativeCOMECON:
                num3 = 3;
                break;
              default:
                num3 = 1;
                break;
            }
            num2 = (float) num3;
            goto label_18;
          case 2:
            int num4;
            switch (economyAllianceType)
            {
              case Country.EconomyAllianceType.COMECON:
                num4 = 8;
                break;
              case Country.EconomyAllianceType.AssociativeCOMECON:
                num4 = 6;
                break;
              default:
                num4 = 1;
                break;
            }
            num2 = (float) num4;
            goto label_18;
        }
      }
      double num5;
      switch (economyAllianceType)
      {
        case Country.EconomyAllianceType.COMECON:
          num5 = 2.0;
          break;
        case Country.EconomyAllianceType.AssociativeCOMECON:
          num5 = 1.5;
          break;
        default:
          num5 = 1.0;
          break;
      }
      num2 = (float) num5;
label_18:
      allianceTradeValue = num1 * num2;
    }
    return (float) (int) allianceTradeValue;
  }

  private void AddTradeIncomeDescription(
    GameState gameState,
    Countries country,
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter opis,
    float tempIPI)
  {
    Country country1 = gameState.countries[country];
    Country.EconomyAllianceType economyAlliance = country1.economyAlliance;
    int num1 = (economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON ? 0 : (economyAlliance != Country.EconomyAllianceType.COMECON ? 1 : 0)) == 0 ? 1 : 0;
    Country.EconomyAllianceType economyAllianceType = Country.EconomyAllianceType.None;
    if (country1.economyAlliance != Country.EconomyAllianceType.COMECON && country1.economyAlliance != Country.EconomyAllianceType.AssociativeCOMECON && gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON)
      economyAllianceType = Country.EconomyAllianceType.AssociativeCOMECON;
    else if (country1.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON && gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON)
      economyAllianceType = Country.EconomyAllianceType.COMECON;
    float num2 = (float) ((double) this.GetAllianceTradeValue(gameState, country, country1, economyAllianceType) * ((double) gameState.Export / 100.0) / 1.25 * ((double) StatisticUtils.GetIPI(gameState) / 5.0));
    opis.AddIncomeFromTrade(num2);
    if (num1 == 0)
    {
      if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
        opis.AddCountryLiberalization(gameState, -0.5f, country, change_name: true);
      else
        opis.AddDiplomacyVector(gameState, country, 0.2f, change_name: true);
    }
    if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
    {
      switch (gameState.countries[country].zoneType)
      {
        case Country.ZoneType.NorthAmerica:
        case Country.ZoneType.SouthAmerica:
          opis.AddCountryRelations(gameState, -0.25f, Countries.USA, change_name: true);
          break;
      }
    }
    if (!gameState.countries[Countries.China].activeInGame)
      return;
    Countries? puppetOf = gameState.countries[Countries.China].puppetOf;
    Countries countries = Countries.USSR;
    if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue || gameState.countries[country].zoneType != Country.ZoneType.SouthEastAsia)
      return;
    opis.AddCountryRelations(gameState, -0.25f, Countries.China, change_name: true);
  }

  private float CalculateAverageIndustryEffectiveness(GameState gameState)
  {
    return ((IEnumerable<float>) new float[4]
    {
      gameState.AgroEffectiveness,
      gameState.LightIndustryEffectiveness,
      gameState.HeavyIndustryEffectiveness,
      gameState.ArmyIndustryEffectiveness
    }).Average() / 100f;
  }

  private void AddBaseConditions(GameState gameState, Countries country, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter usl)
  {
    Country country1 = gameState.countries[country];
    if (!((IEnumerable<Countries>) new Countries[5]
    {
      Countries.China,
      Countries.California,
      Countries.CSA,
      Countries.Chicago,
      Countries.NorthWestImperative
    }).Contains<Countries>(country))
      usl.AddCheckUnderOurInfl(gameState, country);
    if (country1.economyAlliance != Country.EconomyAllianceType.AssociativeCOMECON)
      usl.AddCountryTradeCondition(gameState, country, true);
    usl.IsCountryHasWar(gameState, country);
    switch (country1.economyAlliance)
    {
      case Country.EconomyAllianceType.EU:
      case Country.EconomyAllianceType.WAFT:
        usl.AddEconomyAllianceCondition(gameState, country, false, country1.economyAlliance);
        break;
      default:
        Country.EconomyAllianceType economyAlliance = country1.economyAlliance;
        bool yes = (economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON ? 0 : (economyAlliance != Country.EconomyAllianceType.COMECON ? 1 : 0)) == 0;
        usl.AddEconomyAllianceCondition(gameState, country, yes, Country.EconomyAllianceType.AssociativeCOMECON);
        break;
    }
    usl.AddReserveCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    usl.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    usl.AddDiplomacyVectorCondition(gameState, country, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void AddCountrySpecificConditionsCOMECON(
    GameState gameState,
    Countries country,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter uslOR,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter usl)
  {
    if (new HashSet<Countries>()
    {
      Countries.BurkinaFaso,
      Countries.Algeria,
      Countries.Angola,
      Countries.Ethiopia,
      Countries.Somali
    }.Contains(country) && !gameState.countries[country].isCoupAvailable)
    {
      if (country <= Countries.Somali)
      {
        if (country != Countries.Ethiopia)
        {
          if (country == Countries.Somali)
            usl.AddCheckEndedWar(gameState, Wars.SomaliWar);
        }
        else
          usl.AddCheckEndedWar(gameState, Wars.EthiopianWar);
      }
      else if (country != Countries.Algeria)
      {
        if (country != Countries.BurkinaFaso)
        {
          if (country == Countries.Angola)
            usl.AddCheckEndedWar(gameState, Wars.AngolanWar);
        }
        else
          usl.AddCheckDateCondition(gameState, 1, 1988, true);
      }
      else
        usl.AddCheckEndedWar(gameState, Wars.AlgerianWar);
    }
    if (country <= Countries.India)
    {
      if (country <= Countries.Finland)
      {
        if (country != Countries.China)
        {
          if (country != Countries.Finland)
            return;
          usl.AddProductionPotentialCondition(gameState, 8, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
          usl.CheckDoctrine(gameState, DoctrineType.InternationalTreaties, AbstractDoctrine.DoctrineBranchType.Top, 0, false, true);
          usl.CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, false, true);
          usl.CheckDoctrine(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false, true);
          usl.GetDoctrineType(gameState, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Bottom, 1, true, true);
        }
        else
          this.HandleChinaConditions(gameState, country, usl, uslOR);
      }
      else if (country != Countries.Iraq)
      {
        if (country != Countries.India)
          return;
        uslOR.AddCheckWarResultsWin(gameState, Wars.KashmirWar, WarInfo.WarResultStatus.FirstSideWin);
        uslOR.AddMilitaryAllianceCount(gameState, 0, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal, Country.MilitaryAllianceType.NATO);
      }
      else
      {
        if (!gameState.eventsDone.ContainsKey(223))
          return;
        usl.CheckEvent(gameState, 224 /*0xE0*/, true);
      }
    }
    else if (country <= Countries.NorthYemen)
    {
      if (country != Countries.Albania)
      {
        if (country != Countries.NorthYemen)
          return;
        uslOR.AddCondition(LanguageManager.inst["buttons_desc", $"button{this.Id}var0"], gameState.countries[Countries.UnitedYemen].activeInGame || gameState.regionsStorage[gameState.regionsStorage[Regions.MainNorthYemen]].Count > 1);
        WarEndingInfo warEndingInfo;
        uslOR.AddCheckWarResultsWin(gameState, Wars.YemeniteWar, WarInfo.WarResultStatus.FirstSideWin, true, !gameState.endedWars.TryGetValue(Wars.YemeniteWar, out warEndingInfo) || warEndingInfo.endingNum != 0, LanguageManager.inst["buttons_desc", $"button{this.Id}var1"]);
      }
      else
      {
        if (gameState.eventsDone.ContainsKey(321))
          return;
        usl.AddDiplomacyButtonActive(gameState, 138, Countries.Albania, true);
      }
    }
    else if (country != Countries.SouthYemen)
    {
      switch (country - 223)
      {
        case Countries.USSR:
          uslOR.AddCheckUnderOurInfl(gameState, country);
          uslOR.HasCountryLiberalRight(gameState, gameState.playerCountry, true);
          break;
        case Countries.USA:
          uslOR.AddCheckUnderOurInfl(gameState, country);
          uslOR.AddModifiesStatusCondition(gameState, 68, 1, true);
          uslOR.HasCountryAuthoritarianRight(gameState, gameState.playerCountry, true);
          break;
        case Countries.China:
          uslOR.AddCheckUnderOurInfl(gameState, country);
          uslOR.AddPlannedEconomyCondition(gameState, true);
          uslOR.HasCountryLeft(gameState, gameState.playerCountry, true);
          break;
        case Countries.Ukraine:
          uslOR.AddCheckUnderOurInfl(gameState, country);
          uslOR.HasCountryRight(gameState, gameState.playerCountry, true);
          break;
      }
    }
    else
    {
      uslOR.AddCondition(LanguageManager.inst["buttons_desc", $"button{this.Id}var0"], gameState.countries[Countries.UnitedYemen].activeInGame || gameState.regionsStorage[gameState.regionsStorage[Regions.MainNorthYemen]].Count > 1);
      WarEndingInfo warEndingInfo;
      uslOR.AddCheckWarResultsWin(gameState, Wars.YemeniteWar, WarInfo.WarResultStatus.SecondSideWin, true, !gameState.endedWars.TryGetValue(Wars.YemeniteWar, out warEndingInfo) || warEndingInfo.endingNum != 0, LanguageManager.inst["buttons_desc", $"button{this.Id}var2"]);
    }
  }

  private void HandleChinaConditions(
    GameState gameState,
    Countries country,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter usl,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter uslOR)
  {
    Country country1 = gameState.countries[country];
    usl.AddDiplomacyButtonActive(gameState, 60, Countries.China, true);
    switch (country1.economyAlliance)
    {
      case Country.EconomyAllianceType.COMECON:
      case Country.EconomyAllianceType.AssociativeCOMECON:
        usl.AddMilitaryAllianceCount(gameState, 0, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal, Country.MilitaryAllianceType.NATO);
        break;
      default:
        EventCompletionState eventCompletionState1;
        if (gameState.eventsDone.TryGetValue(279, out eventCompletionState1))
        {
          this.HandleChinaEvent279(gameState, eventCompletionState1.variantOfChoice.Value, usl, uslOR);
          break;
        }
        EventCompletionState eventCompletionState2;
        if (gameState.eventsDone.TryGetValue(281, out eventCompletionState2))
        {
          this.HandleChinaEvent281(gameState, eventCompletionState2.variantOfChoice.Value, usl);
          break;
        }
        WarEndingInfo warResult;
        if (gameState.endedWars.TryGetValue(Wars.ChineseWar, out warResult))
        {
          this.HandleChinaWarResult(gameState, warResult, usl);
          break;
        }
        usl.AddCheckDateCondition(gameState, 1, 1993, true);
        break;
    }
  }

  private void HandleChinaEvent279(
    GameState gameState,
    int variant,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter usl,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter uslOR)
  {
    switch (variant)
    {
      case 0:
        uslOR.AddPlannedEconomyCondition(gameState, true);
        uslOR.AddMixedEconomyCondition(gameState, true);
        usl.CheckDoctrine(gameState, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Central, 0, false, true);
        usl.CheckDoctrine(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.Central, 0, true, true);
        break;
      case 1:
        usl.AddProductionPotentialCondition(gameState, 8, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        usl.CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, false, true);
        usl.CheckDoctrine(gameState, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false, true);
        uslOR.AddMarketEconomyCondition(gameState, true);
        uslOR.AddMixedEconomyCondition(gameState, true);
        break;
      case 2:
        usl.AddMarketEconomyCondition(gameState, true);
        usl.CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false, true);
        usl.GetDoctrineType(gameState, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Bottom, 1, true, true);
        usl.CheckDoctrine(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false, true);
        break;
    }
  }

  private void HandleChinaEvent281(GameState gameState, int variant, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter usl)
  {
    switch (variant)
    {
      case 0:
        usl.HasCountryLeft(gameState, gameState.playerCountry, true);
        break;
      case 1:
        usl.HasCountryDemocratic(gameState, gameState.playerCountry, true);
        break;
      case 2:
        usl.HasCountryRight(gameState, gameState.playerCountry, true);
        break;
    }
  }

  private void HandleChinaWarResult(
    GameState gameState,
    WarEndingInfo warResult,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter usl)
  {
    if (warResult.warResultStatus == WarInfo.WarResultStatus.SecondSideWin)
    {
      usl.AddProductionPotentialCondition(gameState, 8, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      usl.HasCountryAuthoritarian(gameState, gameState.playerCountry, true);
    }
    else
    {
      if (warResult.warResultStatus != WarInfo.WarResultStatus.FirstSideWin || warResult.endingNum != 1)
        return;
      usl.AddPuppetCondition(gameState, Countries.China, Country.PuppetType.PuppetOtherState);
    }
  }
}
