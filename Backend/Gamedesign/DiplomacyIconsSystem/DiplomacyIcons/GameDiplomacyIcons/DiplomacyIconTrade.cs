using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DiplomacyIconsSystem.DiplomacyIcons.GameDiplomacyIcons;

[DiplomacyIcon(5)]
public class DiplomacyIconTrade : AbstractDiplomacyIcon
{
  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return gameState.countries[country].trade;
  }

  public override DiplomacyIconDrawInfo GetIconDrawInfo(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    string description = this.CreateDescription(gameState, country, country1);
    return new DiplomacyIconDrawInfo()
    {
      header = LanguageManager.inst["diplomacy_country_icons", "trade"],
      description = description,
      iconId = 8
    };
  }

  public override void Tick(GameState gameState, Countries country)
  {
  }

  private string CreateDescription(GameState gameState, Countries country, Country countryInfo)
  {
    int tradeValue = CountryUtils.GetTradeValue(gameState, country);
    string str1 = ((int) CountryUtils.GetSumOfTradeValues(gameState)).ToString();
    string str2 = ((int) CountryUtils.GetTradeLimit(gameState)).ToString();
    float num = (float) ((double) CountryUtils.GetTradeValue(gameState, country) * ((double) gameState.Export / 100.0) / 1.25 * ((double) StatisticUtils.GetIPI(gameState) / 5.0));
    return Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation().AddText($"<color=blue>{LanguageManager.inst["icon_desc", "icon_infl"]}</color>").AddTradeIncome(num).AddText(LanguageManager.inst["buttons_names", "button2var2"] + ":", "blue").AddText($"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}:</b> {tradeValue}").AddText($"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_volume"]}:</b> {str1}").AddText($"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_limit"]}:</b> {str2}").AddText($"<color=#FF0000>{LanguageManager.inst["modif_desc", "modifOff"]}</color> {LanguageManager.inst["conditions", $"Adds6{(countryInfo.isCoupAvailable ? 3 : 2)}"]}").AddText($"<color=#FF0000>{LanguageManager.inst["buttons_desc", "button_deactive"]}</color> {LanguageManager.inst["buttons_desc", "button2var0"]}").Finalize();
  }
}
