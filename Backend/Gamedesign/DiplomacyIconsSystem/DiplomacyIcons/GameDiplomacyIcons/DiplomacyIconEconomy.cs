using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyIconsSystem.DiplomacyIcons.GameDiplomacyIcons;

[DiplomacyIcon(1)]
public class DiplomacyIconEconomy : AbstractDiplomacyIcon
{
  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return gameState.countries[country].economyAlliance != Country.EconomyAllianceType.None;
  }

  public override DiplomacyIconDrawInfo GetIconDrawInfo(GameState gameState, Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[country];
    Country country2 = gameState.countries[gameState.playerCountry];
    int num = 0;
    IReadOnlyCollection<Regions> source = gameState.regionsStorage[country];
    switch (country1.economyAlliance)
    {
      case Country.EconomyAllianceType.EU:
        if (country2.economyAlliance != Country.EconomyAllianceType.EU)
        {
          textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon3"]}: 60", "#FF0000");
          Countries? puppetOf = gameState.countries[country].puppetOf;
          Countries countries = Countries.USSR;
          if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue || gameState.countries[country].puppetType != Country.PuppetType.PuppetOtherState)
            textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: 10", "#006400");
        }
        else
        {
          Countries? puppetOf = gameState.countries[country].puppetOf;
          Countries countries = Countries.USSR;
          if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue || gameState.countries[country].puppetType != Country.PuppetType.PuppetOtherState)
          {
            textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon2"]}: 20", "#006400");
            textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: 10", "#006400");
          }
        }
        if (gameState.countries[Countries.France].economyAlliance == Country.EconomyAllianceType.EU)
          textFormatter.AddText($"<b>{LanguageManager.inst["conditions", $"capturedMarketOf{(Enum) MarketEuropeZone.France}"]}:</b> {gameState.marketCaptured[MarketEuropeZone.France]}");
        if (gameState.countries[Countries.Britain].economyAlliance == Country.EconomyAllianceType.EU)
          textFormatter.AddText($"<b>{LanguageManager.inst["conditions", $"capturedMarketOf{(Enum) MarketEuropeZone.Britain}"]}:</b> {gameState.marketCaptured[MarketEuropeZone.Britain]}");
        if (gameState.countries[gameState.regionsStorage[Regions.MainFRG]].economyAlliance == Country.EconomyAllianceType.EU)
          textFormatter.AddText($"<b>{LanguageManager.inst["conditions", $"capturedMarketOf{(Enum) MarketEuropeZone.Germany}"]}:</b> {gameState.marketCaptured[MarketEuropeZone.Germany]}");
        if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
        {
          if (!c.Value.activeInGame || c.Value.economyAlliance != Country.EconomyAllianceType.EU)
            return false;
          Countries key = c.Key;
          switch (key)
          {
            case Countries.France:
            case Countries.FRG:
            case Countries.Britain:
              return false;
            default:
              return key != Countries.UnitedGermany;
          }
        })))
          textFormatter.AddText($"<b>{LanguageManager.inst["conditions", $"capturedMarketOf{(Enum) MarketEuropeZone.SmallCountries}"]}:</b> {gameState.marketCaptured[MarketEuropeZone.SmallCountries]}");
        textFormatter.AddText($"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}:</b> {CountryUtils.GetAllianceTradeValue(gameState, country)}");
        textFormatter.AddText($"<b>{LanguageManager.inst["icon_desc", "icon67"]} {CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.EU)}:</b> {CountryUtils.GetTradeValueOfEconomyAlliance(gameState, Country.EconomyAllianceType.EU)}");
        if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.EU)
        {
          textFormatter.AddText("— " + string.Format(LanguageManager.inst["icon_desc", "lowCup"], (object) LanguageManager.inst["statistic_values_names", "ServicesEffectiveness"], (object) 25), "#006400");
          textFormatter.AddText("— " + string.Format(LanguageManager.inst["icon_desc", "lowCup"], (object) LanguageManager.inst["statistic_values_names", "Export"], (object) 25), "#006400");
          textFormatter.AddText("— " + string.Format(LanguageManager.inst["icon_desc", "lowCup"], (object) LanguageManager.inst["statistic_values_names", "HeavyIndustryEffectiveness"], (object) 25), "#006400");
          EventCompletionState eventCompletionState;
          if (!gameState.eventsDone.TryGetValue(316, out eventCompletionState) || eventCompletionState.choice != 0)
          {
            textFormatter.AddText("— " + string.Format(LanguageManager.inst["icon_desc", "hightCup"], (object) LanguageManager.inst["statistic_values_names", "AgroEffectiveness"], (object) 75), "#FF0000");
            textFormatter.AddText("— " + string.Format(LanguageManager.inst["icon_desc", "hightCup"], (object) LanguageManager.inst["statistic_values_names", "ArmyIndustryEffectiveness"], (object) 75), "#FF0000");
            textFormatter.AddText("— " + string.Format(LanguageManager.inst["icon_desc", "hightCup"], (object) LanguageManager.inst["statistic_values_names", "LightIndustryEffectiveness"], (object) 75), "#FF0000");
          }
        }
        textFormatter.AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue").AddTradeIncome((float) ((double) CountryUtils.GetAllianceTradeValue(gameState, country) * ((double) gameState.Export / 100.0) / 1.25 * ((double) StatisticUtils.GetIPI(gameState) / 5.0)));
        break;
      case Country.EconomyAllianceType.COMECON:
        if (country2.economyAlliance == Country.EconomyAllianceType.COMECON)
        {
          textFormatter.AddText($"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}:</b> {CountryUtils.GetAllianceTradeValue(gameState, country)}");
          textFormatter.AddText($"<b>{LanguageManager.inst["icon_desc", "icon67"]} {CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.COMECON)}:</b> {CountryUtils.GetTradeValueOfEconomyAlliance(gameState, Country.EconomyAllianceType.COMECON)}");
          textFormatter.AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue").AddTradeIncome((float) ((double) CountryUtils.GetAllianceTradeValue(gameState, country) * ((double) gameState.Export / 100.0) / 1.25 * ((double) StatisticUtils.GetIPI(gameState) / 5.0))).AddAmericanEconomyLevel(gameState, -1f);
          if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
          {
            switch (country1.zoneType)
            {
              case Country.ZoneType.NorthAmerica:
              case Country.ZoneType.SouthAmerica:
                textFormatter.AddCountryRelations(gameState, -0.25f, Countries.USA, change_name: true);
                break;
            }
          }
          if (gameState.countries[Countries.China].activeInGame)
          {
            Countries? puppetOf = gameState.countries[Countries.China].puppetOf;
            Countries countries = Countries.USSR;
            if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) && gameState.countries[country].zoneType == Country.ZoneType.SouthEastAsia)
            {
              textFormatter.AddCountryRelations(gameState, -0.25f, Countries.China, change_name: true);
              break;
            }
            break;
          }
          break;
        }
        break;
      case Country.EconomyAllianceType.AssociativeCOMECON:
        if (country2.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON || country2.economyAlliance == Country.EconomyAllianceType.COMECON)
        {
          textFormatter.AddText($"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}:</b> {CountryUtils.GetAllianceTradeValue(gameState, country)}");
          textFormatter.AddText($"<b>{LanguageManager.inst["icon_desc", "icon67"]} {CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.COMECON)}:</b> {CountryUtils.GetTradeValueOfEconomyAlliance(gameState, Country.EconomyAllianceType.COMECON)}");
          textFormatter.AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue").AddTradeIncome((float) ((double) CountryUtils.GetAllianceTradeValue(gameState, country) * ((double) gameState.Export / 100.0) / 1.25 * ((double) StatisticUtils.GetIPI(gameState) / 5.0)));
          if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
            textFormatter.AddCountryLiberalization(gameState, -0.5f, country, change_name: true);
          else
            textFormatter.AddDiplomacyVector(gameState, country, 0.2f, change_name: true);
          if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
          {
            switch (country1.zoneType)
            {
              case Country.ZoneType.NorthAmerica:
              case Country.ZoneType.SouthAmerica:
                textFormatter.AddCountryRelations(gameState, -0.25f, Countries.USA, change_name: true);
                break;
            }
          }
          if (gameState.countries[Countries.China].activeInGame)
          {
            Countries? puppetOf = gameState.countries[Countries.China].puppetOf;
            Countries countries = Countries.USSR;
            if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) && gameState.countries[country].zoneType == Country.ZoneType.SouthEastAsia)
            {
              textFormatter.AddCountryRelations(gameState, -0.25f, Countries.China, change_name: true);
              break;
            }
            break;
          }
          break;
        }
        break;
      case Country.EconomyAllianceType.WAFT:
        textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon1"]}: 75", "#FF0000").AddText($"— {LanguageManager.inst["icon_desc", "icon3"]}: 50", "#FF0000");
        break;
      case Country.EconomyAllianceType.TiesDisruption:
        if (gameState.playerCountry == Countries.USSR)
        {
          textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon3"]}: 90", "#FF0000");
          textFormatter.AddText(LanguageManager.inst["conditions", "EveryMonth"], "blue");
          textFormatter.AddDiplomacyVector(gameState, country, -1f);
          switch (country)
          {
            case Countries.Ukraine:
              if (!source.Contains<Regions>(Regions.Ruthenia))
                ++num;
              if (!source.Contains<Regions>(Regions.UkraineLemki))
                ++num;
              if (!source.Contains<Regions>(Regions.GaliciaUk))
                ++num;
              if (!source.Contains<Regions>(Regions.Transcarpathia))
                ++num;
              Countries? puppetOf1 = gameState.countries[Countries.Moldavia].puppetOf;
              Countries countries1 = Countries.USSR;
              if (puppetOf1.GetValueOrDefault() == countries1 & puppetOf1.HasValue && gameState.countries[Countries.Moldavia].puppetType < Country.PuppetType.PuppetOtherState)
                textFormatter.AddCountryRelations(gameState, -1f, Countries.Moldavia, change_name: true);
              if (source.Contains<Regions>(Regions.KharkivDniproKirovograd))
                textFormatter.AddPhysicsPoints(-3f).AddCyberneticPoints(-3f).AddMilitaryPoints(-3f).AddCivilianPoints(-3f);
              if (source.Contains<Regions>(Regions.Crimea))
                textFormatter.AddCombatability(-10f);
              if (source.Contains<Regions>(Regions.Donbass))
                textFormatter.AddLightIndustryEffectiveness((float) (num - 10)).AddHeavyIndustryEffectiveness((float) (num - 10)).AddArmyIndustryEffectiveness((float) (num - 10));
              if (source.Contains<Regions>(Regions.Novorussia))
              {
                textFormatter.AddAgroEffectiveness((float) (num - 10));
                break;
              }
              break;
            case Countries.Belorussia:
              Countries? puppetOf2 = gameState.countries[Countries.Litva].puppetOf;
              Countries countries2 = Countries.USSR;
              if (puppetOf2.GetValueOrDefault() == countries2 & puppetOf2.HasValue && gameState.countries[Countries.Litva].puppetType < Country.PuppetType.PuppetOtherState)
                textFormatter.AddCountryRelations(gameState, -1f, Countries.Litva, change_name: true);
              textFormatter.AddLightIndustryEffectiveness(-5f).AddHeavyIndustryEffectiveness(-5f).AddArmyIndustryEffectiveness(-5f).AddAgroEffectiveness(-5f);
              break;
            case Countries.Moldavia:
              if (source.Contains<Regions>(Regions.Pridnestrovje))
                textFormatter.AddLightIndustryEffectiveness(-2.5f).AddHeavyIndustryEffectiveness(-2.5f).AddArmyIndustryEffectiveness(-2.5f);
              textFormatter.AddAgroEffectiveness(-5f);
              break;
            case Countries.Litva:
            case Countries.Latvia:
            case Countries.Estonia:
              Countries? puppetOf3;
              if (country != Countries.Litva)
              {
                puppetOf3 = gameState.countries[Countries.Litva].puppetOf;
                Countries countries3 = Countries.USSR;
                if (puppetOf3.GetValueOrDefault() == countries3 & puppetOf3.HasValue && gameState.countries[Countries.Litva].puppetType < Country.PuppetType.PuppetOtherState)
                  textFormatter.AddCountryRelations(gameState, -1f, Countries.Litva, change_name: true);
              }
              if (country != Countries.Estonia)
              {
                puppetOf3 = gameState.countries[Countries.Estonia].puppetOf;
                Countries countries4 = Countries.USSR;
                if (puppetOf3.GetValueOrDefault() == countries4 & puppetOf3.HasValue && gameState.countries[Countries.Estonia].puppetType < Country.PuppetType.PuppetOtherState)
                  textFormatter.AddCountryRelations(gameState, -1f, Countries.Estonia, change_name: true);
              }
              if (country != Countries.Latvia)
              {
                puppetOf3 = gameState.countries[Countries.Latvia].puppetOf;
                Countries countries5 = Countries.USSR;
                if (puppetOf3.GetValueOrDefault() == countries5 & puppetOf3.HasValue && gameState.countries[Countries.Latvia].puppetType < Country.PuppetType.PuppetOtherState)
                  textFormatter.AddCountryRelations(gameState, -1f, Countries.Latvia, change_name: true);
              }
              puppetOf3 = gameState.countries[Countries.Latvia].puppetOf;
              Countries countries6 = Countries.USSR;
              if (!(puppetOf3.GetValueOrDefault() == countries6 & puppetOf3.HasValue))
              {
                puppetOf3 = gameState.countries[Countries.Estonia].puppetOf;
                Countries countries7 = Countries.USSR;
                if (!(puppetOf3.GetValueOrDefault() == countries7 & puppetOf3.HasValue))
                {
                  puppetOf3 = gameState.countries[Countries.Litva].puppetOf;
                  Countries countries8 = Countries.USSR;
                  if (!(puppetOf3.GetValueOrDefault() == countries8 & puppetOf3.HasValue))
                  {
                    puppetOf3 = gameState.countries[Countries.Ukraine].puppetOf;
                    Countries countries9 = Countries.USSR;
                    if (puppetOf3.GetValueOrDefault() == countries9 & puppetOf3.HasValue && gameState.countries[Countries.Ukraine].puppetType < Country.PuppetType.PuppetOtherState)
                      textFormatter.AddCountryRelations(gameState, -1f, Countries.Ukraine, change_name: true);
                    puppetOf3 = gameState.countries[Countries.Belorussia].puppetOf;
                    Countries countries10 = Countries.USSR;
                    if (puppetOf3.GetValueOrDefault() == countries10 & puppetOf3.HasValue && gameState.countries[Countries.Belorussia].puppetType < Country.PuppetType.PuppetOtherState)
                      textFormatter.AddCountryRelations(gameState, -1f, Countries.Belorussia, change_name: true);
                  }
                }
              }
              if (country == Countries.Latvia && !source.Contains<Regions>(Regions.RussianLatvia))
                ++num;
              if (country == Countries.Estonia && !source.Contains<Regions>(Regions.EstonianIslands))
                ++num;
              if (country == Countries.Estonia && !source.Contains<Regions>(Regions.Tartu))
                ++num;
              textFormatter.AddCombatability((float) num - 2.5f).AddCompetitivenessLevel((float) num - 2.5f).AddLuxuryGoodsLevel((float) num - 2.5f).AddLightIndustryEffectiveness((float) (num - 5));
              break;
            case Countries.Kazakhstan:
              if (source.Contains<Regions>(Regions.WesternKazakhstan))
                ++num;
              Countries? puppetOf4;
              if (source.Contains<Regions>(Regions.Mangystau) && gameState.regionsStorage[Countries.Uzbekistan].Contains<Regions>(Regions.Mangystau))
              {
                puppetOf4 = gameState.countries[Countries.Uzbekistan].puppetOf;
                Countries countries11 = Countries.USSR;
                if (puppetOf4.GetValueOrDefault() == countries11 & puppetOf4.HasValue && gameState.countries[Countries.Uzbekistan].puppetType < Country.PuppetType.PuppetOtherState)
                  ++num;
              }
              puppetOf4 = gameState.countries[Countries.Uzbekistan].puppetOf;
              Countries countries12 = Countries.USSR;
              if (puppetOf4.GetValueOrDefault() == countries12 & puppetOf4.HasValue && gameState.countries[Countries.Uzbekistan].puppetType < Country.PuppetType.PuppetOtherState)
                textFormatter.AddCountryRelations(gameState, -1f, Countries.Uzbekistan, change_name: true);
              puppetOf4 = gameState.countries[Countries.Tajikistan].puppetOf;
              Countries countries13 = Countries.USSR;
              if (puppetOf4.GetValueOrDefault() == countries13 & puppetOf4.HasValue && gameState.countries[Countries.Tajikistan].puppetType < Country.PuppetType.PuppetOtherState)
                textFormatter.AddCountryRelations(gameState, -1f, Countries.Tajikistan, change_name: true);
              puppetOf4 = gameState.countries[Countries.Kyrgizia].puppetOf;
              Countries countries14 = Countries.USSR;
              if (puppetOf4.GetValueOrDefault() == countries14 & puppetOf4.HasValue && gameState.countries[Countries.Kyrgizia].puppetType < Country.PuppetType.PuppetOtherState)
                textFormatter.AddCountryRelations(gameState, -1f, Countries.Kyrgizia, change_name: true);
              textFormatter.AddPhysicsPoints(-5f);
              if (source.Contains<Regions>(Regions.NorthKazakhstan))
                textFormatter.AddLightIndustryEffectiveness((float) num - 2.5f).AddHeavyIndustryEffectiveness((float) num - 2.5f).AddArmyIndustryEffectiveness((float) num - 2.5f);
              textFormatter.AddAgroEffectiveness((float) (num - 5));
              break;
            case Countries.Uzbekistan:
              textFormatter.AddHeavyIndustryEffectiveness(-2.5f).AddPhysicsPoints(-3f).AddAgroEffectiveness(-5f);
              break;
            case Countries.Kyrgizia:
              if (source.Contains<Regions>(Regions.SouthKyrgizia))
                ++num;
              Countries? puppetOf5 = gameState.countries[Countries.Tajikistan].puppetOf;
              Countries countries15 = Countries.USSR;
              if (puppetOf5.GetValueOrDefault() == countries15 & puppetOf5.HasValue && gameState.countries[Countries.Tajikistan].puppetType < Country.PuppetType.PuppetOtherState)
                textFormatter.AddCountryRelations(gameState, -1f, Countries.Tajikistan, change_name: true);
              textFormatter.AddAgroEffectiveness((float) num - 2.5f);
              break;
            case Countries.Tajikistan:
              Countries? puppetOf6 = gameState.countries[Countries.Uzbekistan].puppetOf;
              Countries countries16 = Countries.USSR;
              if (puppetOf6.GetValueOrDefault() == countries16 & puppetOf6.HasValue && gameState.countries[Countries.Uzbekistan].puppetType < Country.PuppetType.PuppetOtherState)
                textFormatter.AddCountryRelations(gameState, -1f, Countries.Uzbekistan, change_name: true);
              puppetOf6 = gameState.countries[Countries.Kyrgizia].puppetOf;
              Countries countries17 = Countries.USSR;
              if (puppetOf6.GetValueOrDefault() == countries17 & puppetOf6.HasValue && gameState.countries[Countries.Kyrgizia].puppetType < Country.PuppetType.PuppetOtherState)
                textFormatter.AddCountryRelations(gameState, -1f, Countries.Kyrgizia, change_name: true);
              puppetOf6 = gameState.countries[Countries.Turkmenia].puppetOf;
              Countries countries18 = Countries.USSR;
              if (puppetOf6.GetValueOrDefault() == countries18 & puppetOf6.HasValue && gameState.countries[Countries.Turkmenia].puppetType < Country.PuppetType.PuppetOtherState)
              {
                textFormatter.AddCountryRelations(gameState, -1f, Countries.Turkmenia, change_name: true);
                break;
              }
              break;
            case Countries.Turkmenia:
              Countries? puppetOf7 = gameState.countries[Countries.Uzbekistan].puppetOf;
              Countries countries19 = Countries.USSR;
              if (puppetOf7.GetValueOrDefault() == countries19 & puppetOf7.HasValue && gameState.countries[Countries.Uzbekistan].puppetType < Country.PuppetType.PuppetOtherState)
                textFormatter.AddCountryRelations(gameState, -1f, Countries.Uzbekistan, change_name: true);
              puppetOf7 = gameState.countries[Countries.Kyrgizia].puppetOf;
              Countries countries20 = Countries.USSR;
              if (puppetOf7.GetValueOrDefault() == countries20 & puppetOf7.HasValue && gameState.countries[Countries.Kyrgizia].puppetType < Country.PuppetType.PuppetOtherState)
                textFormatter.AddCountryRelations(gameState, -1f, Countries.Kyrgizia, change_name: true);
              puppetOf7 = gameState.countries[Countries.Tajikistan].puppetOf;
              Countries countries21 = Countries.USSR;
              if (puppetOf7.GetValueOrDefault() == countries21 & puppetOf7.HasValue && gameState.countries[Countries.Tajikistan].puppetType < Country.PuppetType.PuppetOtherState)
              {
                textFormatter.AddCountryRelations(gameState, -1f, Countries.Tajikistan, change_name: true);
                break;
              }
              break;
            case Countries.Armenia:
              textFormatter.AddHeavyIndustryEffectiveness(-1f).AddAgroEffectiveness(-1f);
              break;
            case Countries.Azerbaijan:
              Countries? puppetOf8;
              if (!source.Contains<Regions>(Regions.NagornoKarabakh))
              {
                if (gameState.regionsStorage[Countries.Armenia].Contains<Regions>(Regions.NagornoKarabakh))
                {
                  puppetOf8 = gameState.countries[Countries.Armenia].puppetOf;
                  Countries countries22 = Countries.USSR;
                  if (puppetOf8.GetValueOrDefault() == countries22 & puppetOf8.HasValue && gameState.countries[Countries.Armenia].puppetType < Country.PuppetType.PuppetOtherState)
                    goto label_121;
                }
                puppetOf8 = gameState.countries[Countries.NagornoKarabakh].puppetOf;
                Countries countries23 = Countries.USSR;
                if (!(puppetOf8.GetValueOrDefault() == countries23 & puppetOf8.HasValue) || gameState.countries[Countries.NagornoKarabakh].puppetType >= Country.PuppetType.PuppetOtherState)
                  goto label_122;
label_121:
                ++num;
              }
label_122:
              if (!source.Contains<Regions>(Regions.Nakhichevan))
              {
                if (gameState.regionsStorage[Countries.Armenia].Contains<Regions>(Regions.Nakhichevan))
                {
                  puppetOf8 = gameState.countries[Countries.Nakhichevan].puppetOf;
                  Countries countries24 = Countries.USSR;
                  if (puppetOf8.GetValueOrDefault() == countries24 & puppetOf8.HasValue && gameState.countries[Countries.Nakhichevan].puppetType < Country.PuppetType.PuppetOtherState)
                    goto label_126;
                }
                puppetOf8 = gameState.countries[Countries.Nakhichevan].puppetOf;
                Countries countries25 = Countries.USSR;
                if (!(puppetOf8.GetValueOrDefault() == countries25 & puppetOf8.HasValue) || gameState.countries[Countries.Nakhichevan].puppetType >= Country.PuppetType.PuppetOtherState)
                  goto label_127;
label_126:
                ++num;
              }
label_127:
              textFormatter.AddLightIndustryEffectiveness((float) num - 3f).AddHeavyIndustryEffectiveness((float) num - 3f);
              break;
            case Countries.Georgia:
              Countries? puppetOf9;
              if (!source.Contains<Regions>(Regions.Abkhazia))
              {
                if (!gameState.regionsStorage[Countries.Russia].Contains<Regions>(Regions.Abkhazia))
                {
                  puppetOf9 = gameState.countries[Countries.Abkhazia].puppetOf;
                  Countries countries26 = Countries.USSR;
                  if (!(puppetOf9.GetValueOrDefault() == countries26 & puppetOf9.HasValue) || gameState.countries[Countries.Abkhazia].puppetType >= Country.PuppetType.PuppetOtherState)
                    goto label_132;
                }
                ++num;
              }
label_132:
              if (!source.Contains<Regions>(Regions.SouthOsetia))
              {
                if (!gameState.regionsStorage[Countries.Russia].Contains<Regions>(Regions.SouthOsetia))
                {
                  puppetOf9 = gameState.countries[Countries.SouthOsetia].puppetOf;
                  Countries countries27 = Countries.USSR;
                  if (!(puppetOf9.GetValueOrDefault() == countries27 & puppetOf9.HasValue) || gameState.countries[Countries.SouthOsetia].puppetType >= Country.PuppetType.PuppetOtherState)
                    goto label_136;
                }
                ++num;
              }
label_136:
              textFormatter.AddLightIndustryEffectiveness((float) num - 3f).AddAgroEffectiveness((float) num - 3f);
              break;
            case Countries.Chechnya:
              textFormatter.AddRadicalsPower(3f).AddLiberalizationLevel(3f).AddSubjectRels(gameState, Countries.USSR, -2f, change_name: true).AddCombatability(-2.5f).AddArmyLoyalty(-3f);
              break;
            default:
              textFormatter.AddPoliticalPower(-15f);
              textFormatter.AddLiberalizationLevel(0.5f);
              textFormatter.AddLightIndustryEffectiveness(-1f);
              textFormatter.AddServicesEffectiveness(-1f);
              textFormatter.AddAgroEffectiveness(-1f);
              textFormatter.AddHeavyIndustryEffectiveness(-1f);
              textFormatter.AddArmyIndustryEffectiveness(-1f);
              break;
          }
        }
        else
          break;
        break;
    }
    return new DiplomacyIconDrawInfo()
    {
      header = CountryUtils.GetEconomicAllianceNameForCountry(gameState, country),
      description = country != gameState.playerCountry || country != Countries.USSR ? (!string.IsNullOrWhiteSpace(textFormatter.Finalize()) ? textFormatter.Finalize() : (string) null) : (string) null,
      iconId = (int) (gameState.countries[country].economyAlliance + 5)
    };
  }

  public override void Tick(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    Country country2 = gameState.countries[gameState.playerCountry];
    int num = 0;
    Countries? puppetOf1;
    switch (country1.economyAlliance)
    {
      case Country.EconomyAllianceType.COMECON:
        --gameState.AmericanEconomyLevel;
        if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
        {
          switch (country1.zoneType)
          {
            case Country.ZoneType.NorthAmerica:
            case Country.ZoneType.SouthAmerica:
              gameState.countries[Countries.USA].RelationshipWithPlayer -= 0.25f;
              break;
          }
        }
        if (gameState.countries[Countries.China].activeInGame)
        {
          puppetOf1 = gameState.countries[Countries.China].puppetOf;
          Countries countries = Countries.USSR;
          if (!(puppetOf1.GetValueOrDefault() == countries & puppetOf1.HasValue) && gameState.countries[country].zoneType == Country.ZoneType.SouthEastAsia)
          {
            gameState.countries[Countries.China].RelationshipWithPlayer -= 0.25f;
            break;
          }
          break;
        }
        break;
      case Country.EconomyAllianceType.AssociativeCOMECON:
        if (country2.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON || country2.economyAlliance == Country.EconomyAllianceType.COMECON)
        {
          if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
            country1.LiberalizationVector -= 0.5f;
          else
            country1.ForeignPolicyVector += 0.2f;
          if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
          {
            switch (country1.zoneType)
            {
              case Country.ZoneType.NorthAmerica:
              case Country.ZoneType.SouthAmerica:
                gameState.countries[Countries.USA].RelationshipWithPlayer -= 0.25f;
                break;
            }
          }
          if (gameState.countries[Countries.China].activeInGame)
          {
            puppetOf1 = gameState.countries[Countries.China].puppetOf;
            Countries countries = Countries.USSR;
            if (!(puppetOf1.GetValueOrDefault() == countries & puppetOf1.HasValue) && gameState.countries[country].zoneType == Country.ZoneType.SouthEastAsia)
            {
              gameState.countries[Countries.USA].RelationshipWithPlayer -= 0.25f;
              break;
            }
            break;
          }
          break;
        }
        break;
    }
    if (country1.economyAlliance != Country.EconomyAllianceType.TiesDisruption || gameState.playerCountry != Countries.USSR)
      return;
    IReadOnlyCollection<Regions> source = gameState.regionsStorage[country];
    --country1.ForeignPolicyVector;
    switch (country)
    {
      case Countries.Ukraine:
        if (!source.Contains<Regions>(Regions.Ruthenia))
          ++num;
        if (!source.Contains<Regions>(Regions.UkraineLemki))
          ++num;
        if (!source.Contains<Regions>(Regions.GaliciaUk))
          ++num;
        if (!source.Contains<Regions>(Regions.Transcarpathia))
          ++num;
        puppetOf1 = gameState.countries[Countries.Moldavia].puppetOf;
        Countries countries1 = Countries.USSR;
        if (puppetOf1.GetValueOrDefault() == countries1 & puppetOf1.HasValue && gameState.countries[Countries.Moldavia].puppetType < Country.PuppetType.PuppetOtherState)
          --gameState.countries[Countries.Moldavia].RelationshipWithPlayer;
        if (source.Contains<Regions>(Regions.Crimea))
          gameState.Combatability -= 10f;
        if (source.Contains<Regions>(Regions.Donbass))
        {
          gameState.LightIndustryEffectiveness -= (float) (10 - num);
          gameState.HeavyIndustryEffectiveness -= (float) (10 - num);
          gameState.ArmyIndustryEffectiveness -= (float) (10 - num);
        }
        if (!source.Contains<Regions>(Regions.Novorussia))
          break;
        gameState.AgroEffectiveness -= (float) (10 - num);
        break;
      case Countries.Belorussia:
        puppetOf1 = gameState.countries[Countries.Litva].puppetOf;
        Countries countries2 = Countries.USSR;
        if (puppetOf1.GetValueOrDefault() == countries2 & puppetOf1.HasValue && gameState.countries[Countries.Litva].puppetType < Country.PuppetType.PuppetOtherState)
          --gameState.countries[Countries.Litva].RelationshipWithPlayer;
        gameState.LightIndustryEffectiveness -= 5f;
        gameState.HeavyIndustryEffectiveness -= 5f;
        gameState.ArmyIndustryEffectiveness -= 5f;
        gameState.AgroEffectiveness -= 5f;
        break;
      case Countries.Moldavia:
        if (source.Contains<Regions>(Regions.Pridnestrovje))
        {
          gameState.LightIndustryEffectiveness -= 2.5f;
          gameState.HeavyIndustryEffectiveness -= 2.5f;
          gameState.ArmyIndustryEffectiveness -= 2.5f;
        }
        gameState.AgroEffectiveness -= 5f;
        break;
      case Countries.Litva:
      case Countries.Latvia:
      case Countries.Estonia:
        if (country != Countries.Litva)
        {
          puppetOf1 = gameState.countries[Countries.Litva].puppetOf;
          Countries countries3 = Countries.USSR;
          if (puppetOf1.GetValueOrDefault() == countries3 & puppetOf1.HasValue && gameState.countries[Countries.Litva].puppetType < Country.PuppetType.PuppetOtherState)
            --gameState.countries[Countries.Litva].RelationshipWithPlayer;
        }
        if (country != Countries.Estonia)
        {
          puppetOf1 = gameState.countries[Countries.Estonia].puppetOf;
          Countries countries4 = Countries.USSR;
          if (puppetOf1.GetValueOrDefault() == countries4 & puppetOf1.HasValue && gameState.countries[Countries.Estonia].puppetType < Country.PuppetType.PuppetOtherState)
            --gameState.countries[Countries.Estonia].RelationshipWithPlayer;
        }
        if (country != Countries.Latvia)
        {
          puppetOf1 = gameState.countries[Countries.Latvia].puppetOf;
          Countries countries5 = Countries.USSR;
          if (puppetOf1.GetValueOrDefault() == countries5 & puppetOf1.HasValue && gameState.countries[Countries.Latvia].puppetType < Country.PuppetType.PuppetOtherState)
            --gameState.countries[Countries.Latvia].RelationshipWithPlayer;
        }
        puppetOf1 = gameState.countries[Countries.Latvia].puppetOf;
        Countries countries6 = Countries.USSR;
        if (!(puppetOf1.GetValueOrDefault() == countries6 & puppetOf1.HasValue))
        {
          puppetOf1 = gameState.countries[Countries.Estonia].puppetOf;
          Countries countries7 = Countries.USSR;
          if (!(puppetOf1.GetValueOrDefault() == countries7 & puppetOf1.HasValue))
          {
            puppetOf1 = gameState.countries[Countries.Litva].puppetOf;
            Countries countries8 = Countries.USSR;
            if (!(puppetOf1.GetValueOrDefault() == countries8 & puppetOf1.HasValue))
            {
              puppetOf1 = gameState.countries[Countries.Ukraine].puppetOf;
              Countries countries9 = Countries.USSR;
              if (puppetOf1.GetValueOrDefault() == countries9 & puppetOf1.HasValue && gameState.countries[Countries.Ukraine].puppetType < Country.PuppetType.PuppetOtherState)
                --gameState.countries[Countries.Ukraine].RelationshipWithPlayer;
              puppetOf1 = gameState.countries[Countries.Belorussia].puppetOf;
              Countries countries10 = Countries.USSR;
              if (puppetOf1.GetValueOrDefault() == countries10 & puppetOf1.HasValue && gameState.countries[Countries.Belorussia].puppetType < Country.PuppetType.PuppetOtherState)
                --gameState.countries[Countries.Belorussia].RelationshipWithPlayer;
            }
          }
        }
        if (country == Countries.Latvia && !source.Contains<Regions>(Regions.RussianLatvia))
          ++num;
        if (country == Countries.Estonia && !source.Contains<Regions>(Regions.EstonianIslands))
          ++num;
        if (country == Countries.Estonia && !source.Contains<Regions>(Regions.Tartu))
          ++num;
        gameState.Combatability -= 2.5f - (float) num;
        gameState.CompetitivenessLevel -= 2.5f - (float) num;
        gameState.LuxuryGoodsLevel -= 2.5f - (float) num;
        gameState.LightIndustryEffectiveness -= (float) (5 - num);
        break;
      case Countries.Kazakhstan:
        if (source.Contains<Regions>(Regions.WesternKazakhstan))
          ++num;
        if (source.Contains<Regions>(Regions.Mangystau) && gameState.regionsStorage[Countries.Uzbekistan].Contains<Regions>(Regions.Mangystau))
        {
          puppetOf1 = gameState.countries[Countries.Uzbekistan].puppetOf;
          Countries countries11 = Countries.USSR;
          if (puppetOf1.GetValueOrDefault() == countries11 & puppetOf1.HasValue && gameState.countries[Countries.Uzbekistan].puppetType < Country.PuppetType.PuppetOtherState)
            ++num;
        }
        puppetOf1 = gameState.countries[Countries.Uzbekistan].puppetOf;
        Countries countries12 = Countries.USSR;
        if (puppetOf1.GetValueOrDefault() == countries12 & puppetOf1.HasValue && gameState.countries[Countries.Uzbekistan].puppetType < Country.PuppetType.PuppetOtherState)
          --gameState.countries[Countries.Uzbekistan].RelationshipWithPlayer;
        puppetOf1 = gameState.countries[Countries.Tajikistan].puppetOf;
        Countries countries13 = Countries.USSR;
        if (puppetOf1.GetValueOrDefault() == countries13 & puppetOf1.HasValue && gameState.countries[Countries.Tajikistan].puppetType < Country.PuppetType.PuppetOtherState)
          --gameState.countries[Countries.Tajikistan].RelationshipWithPlayer;
        puppetOf1 = gameState.countries[Countries.Kyrgizia].puppetOf;
        Countries countries14 = Countries.USSR;
        if (puppetOf1.GetValueOrDefault() == countries14 & puppetOf1.HasValue && gameState.countries[Countries.Kyrgizia].puppetType < Country.PuppetType.PuppetOtherState)
          --gameState.countries[Countries.Kyrgizia].RelationshipWithPlayer;
        if (source.Contains<Regions>(Regions.NorthKazakhstan))
        {
          gameState.LightIndustryEffectiveness -= 2.5f - (float) num;
          gameState.HeavyIndustryEffectiveness -= 2.5f - (float) num;
          gameState.ArmyIndustryEffectiveness -= 2.5f - (float) num;
        }
        gameState.AgroEffectiveness -= (float) (5 - num);
        break;
      case Countries.Uzbekistan:
        gameState.HeavyIndustryEffectiveness -= 3f;
        gameState.AgroEffectiveness -= 5f;
        break;
      case Countries.Kyrgizia:
        if (source.Contains<Regions>(Regions.SouthKyrgizia))
          ++num;
        puppetOf1 = gameState.countries[Countries.Tajikistan].puppetOf;
        Countries countries15 = Countries.USSR;
        if (puppetOf1.GetValueOrDefault() == countries15 & puppetOf1.HasValue && gameState.countries[Countries.Tajikistan].puppetType < Country.PuppetType.PuppetOtherState)
          --gameState.countries[Countries.Tajikistan].RelationshipWithPlayer;
        gameState.AgroEffectiveness -= 2.5f - (float) num;
        break;
      case Countries.Tajikistan:
        puppetOf1 = gameState.countries[Countries.Uzbekistan].puppetOf;
        Countries countries16 = Countries.USSR;
        if (puppetOf1.GetValueOrDefault() == countries16 & puppetOf1.HasValue && gameState.countries[Countries.Uzbekistan].puppetType < Country.PuppetType.PuppetOtherState)
          --gameState.countries[Countries.Uzbekistan].RelationshipWithPlayer;
        puppetOf1 = gameState.countries[Countries.Kyrgizia].puppetOf;
        Countries countries17 = Countries.USSR;
        if (puppetOf1.GetValueOrDefault() == countries17 & puppetOf1.HasValue && gameState.countries[Countries.Kyrgizia].puppetType < Country.PuppetType.PuppetOtherState)
          --gameState.countries[Countries.Kyrgizia].RelationshipWithPlayer;
        puppetOf1 = gameState.countries[Countries.Turkmenia].puppetOf;
        Countries countries18 = Countries.USSR;
        if (!(puppetOf1.GetValueOrDefault() == countries18 & puppetOf1.HasValue) || gameState.countries[Countries.Turkmenia].puppetType >= Country.PuppetType.PuppetOtherState)
          break;
        --gameState.countries[Countries.Turkmenia].RelationshipWithPlayer;
        break;
      case Countries.Turkmenia:
        puppetOf1 = gameState.countries[Countries.Uzbekistan].puppetOf;
        Countries countries19 = Countries.USSR;
        if (puppetOf1.GetValueOrDefault() == countries19 & puppetOf1.HasValue && gameState.countries[Countries.Uzbekistan].puppetType < Country.PuppetType.PuppetOtherState)
          --gameState.countries[Countries.Uzbekistan].RelationshipWithPlayer;
        puppetOf1 = gameState.countries[Countries.Kyrgizia].puppetOf;
        Countries countries20 = Countries.USSR;
        if (puppetOf1.GetValueOrDefault() == countries20 & puppetOf1.HasValue && gameState.countries[Countries.Kyrgizia].puppetType < Country.PuppetType.PuppetOtherState)
          --gameState.countries[Countries.Kyrgizia].RelationshipWithPlayer;
        puppetOf1 = gameState.countries[Countries.Tajikistan].puppetOf;
        Countries countries21 = Countries.USSR;
        if (!(puppetOf1.GetValueOrDefault() == countries21 & puppetOf1.HasValue) || gameState.countries[Countries.Tajikistan].puppetType >= Country.PuppetType.PuppetOtherState)
          break;
        --gameState.countries[Countries.Tajikistan].RelationshipWithPlayer;
        break;
      case Countries.Armenia:
        --gameState.HeavyIndustryEffectiveness;
        --gameState.AgroEffectiveness;
        break;
      case Countries.Azerbaijan:
        if (!source.Contains<Regions>(Regions.NagornoKarabakh))
        {
          if (gameState.regionsStorage[Countries.Armenia].Contains<Regions>(Regions.NagornoKarabakh))
          {
            puppetOf1 = gameState.countries[Countries.Armenia].puppetOf;
            Countries countries22 = Countries.USSR;
            if (puppetOf1.GetValueOrDefault() == countries22 & puppetOf1.HasValue && gameState.countries[Countries.Armenia].puppetType < Country.PuppetType.PuppetOtherState)
              goto label_102;
          }
          puppetOf1 = gameState.countries[Countries.NagornoKarabakh].puppetOf;
          Countries countries23 = Countries.USSR;
          if (!(puppetOf1.GetValueOrDefault() == countries23 & puppetOf1.HasValue) || gameState.countries[Countries.NagornoKarabakh].puppetType >= Country.PuppetType.PuppetOtherState)
            goto label_103;
label_102:
          ++num;
        }
label_103:
        if (!source.Contains<Regions>(Regions.Nakhichevan))
        {
          if (gameState.regionsStorage[Countries.Armenia].Contains<Regions>(Regions.Nakhichevan))
          {
            puppetOf1 = gameState.countries[Countries.Nakhichevan].puppetOf;
            Countries countries24 = Countries.USSR;
            if (puppetOf1.GetValueOrDefault() == countries24 & puppetOf1.HasValue && gameState.countries[Countries.Nakhichevan].puppetType < Country.PuppetType.PuppetOtherState)
              goto label_107;
          }
          puppetOf1 = gameState.countries[Countries.Nakhichevan].puppetOf;
          Countries countries25 = Countries.USSR;
          if (!(puppetOf1.GetValueOrDefault() == countries25 & puppetOf1.HasValue) || gameState.countries[Countries.Nakhichevan].puppetType >= Country.PuppetType.PuppetOtherState)
            goto label_108;
label_107:
          ++num;
        }
label_108:
        gameState.LightIndustryEffectiveness -= (float) (3 - num);
        gameState.HeavyIndustryEffectiveness -= (float) (3 - num);
        break;
      case Countries.Georgia:
        if (!source.Contains<Regions>(Regions.Abkhazia))
        {
          if (!gameState.regionsStorage[Countries.Russia].Contains<Regions>(Regions.Abkhazia))
          {
            puppetOf1 = gameState.countries[Countries.Abkhazia].puppetOf;
            Countries countries26 = Countries.USSR;
            if (!(puppetOf1.GetValueOrDefault() == countries26 & puppetOf1.HasValue) || gameState.countries[Countries.Abkhazia].puppetType >= Country.PuppetType.PuppetOtherState)
              goto label_113;
          }
          ++num;
        }
label_113:
        if (!source.Contains<Regions>(Regions.SouthOsetia))
        {
          if (!gameState.regionsStorage[Countries.Russia].Contains<Regions>(Regions.SouthOsetia))
          {
            puppetOf1 = gameState.countries[Countries.SouthOsetia].puppetOf;
            Countries countries27 = Countries.USSR;
            if (!(puppetOf1.GetValueOrDefault() == countries27 & puppetOf1.HasValue) || gameState.countries[Countries.SouthOsetia].puppetType >= Country.PuppetType.PuppetOtherState)
              goto label_117;
          }
          ++num;
        }
label_117:
        gameState.LightIndustryEffectiveness -= (float) (3 - num);
        gameState.AgroEffectiveness -= (float) (3 - num);
        break;
      case Countries.Chechnya:
        foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str =>
        {
          Countries? puppetOf2 = str.Value.puppetOf;
          Countries countries28 = Countries.USSR;
          return puppetOf2.GetValueOrDefault() == countries28 & puppetOf2.HasValue && str.Value.puppetType < Country.PuppetType.PuppetOtherState;
        })))
          keyValuePair.Value.RelationshipWithPlayer -= 2f;
        gameState.RadicalsPower += 3f;
        gameState.LiberalizationLevel += 3f;
        gameState.Combatability -= 2.5f;
        gameState.ArmyLoyalty -= 3f;
        break;
      default:
        gameState.PoliticalPower -= 15f;
        gameState.LiberalizationLevel += 0.5f;
        --gameState.LightIndustryEffectiveness;
        --gameState.ServicesEffectiveness;
        --gameState.AgroEffectiveness;
        --gameState.HeavyIndustryEffectiveness;
        --gameState.ArmyIndustryEffectiveness;
        break;
    }
  }
}
