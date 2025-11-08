using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UI;

public class FlagDisplayer : MonoBehaviour
{
  [SerializeField]
  private Image image;
  [SerializeField]
  private SimplePopUpShowerWithUpdate popUp;
  [SerializeField]
  private Sprite[] flags;

  public void DisplayFlag(int index)
  {
    GameState gs = GameStateManager.inst.GameState;
    this.image.sprite = this.flags[index];
    string newText = $"{$"{$"<b>{LanguageManager.inst["flag_desc", "flag_name"]}</b>: {CountryUtils.GetCountryName(gs, gs.playerCountry)}."}\n<b>{LanguageManager.inst["flag_desc", "flag_rulingPartyName"]}</b>: {CountryUtils.GetPartyName(gs, gs.playerCountry, gs.countries[gs.playerCountry].rulingPartyName).Item2}."}\n<b>{LanguageManager.inst["flag_desc", "flag_governmentType"]}</b>: {LanguageManager.inst["government_type", gs.countries[gs.playerCountry].governmentType.Value.ToString()]}.";
    if (gs.playerCountry == Countries.USSR || gs.playerCountry == Countries.Yugoslavia)
      newText += $"\n<b>{LanguageManager.inst["flag_desc", "flag_subjects"]}</b>: {gs.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
      {
        if (cou.Value.activeInGame)
        {
          Countries? puppetOf = cou.Value.puppetOf;
          Countries playerCountry = gs.playerCountry;
          if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
            return cou.Value.puppetType < Country.PuppetType.PuppetOtherState;
        }
        return false;
      })).Count<KeyValuePair<Countries, Country>>()}.";
    if (gs.countries[gs.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
      newText = newText + $"\n<b>{LanguageManager.inst["flag_desc", "flag_alliance"]} {CountryUtils.GetEconomicAllianceNameForCountry(gs, gs.playerCountry)}</b>: {gs.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.activeInGame && cou.Value.economyAlliance == gs.countries[gs.playerCountry].economyAlliance)).Count<KeyValuePair<Countries, Country>>()}." + $"\n<b>{LanguageManager.inst["icon_desc", "icon67"]} {CountryUtils.GetEconomicAllianceName(gs, gs.countries[gs.playerCountry].economyAlliance)}:</b> {CountryUtils.GetTradeValueOfEconomyAlliance(gs, gs.countries[gs.playerCountry].economyAlliance)}.";
    if (gs.countries[gs.playerCountry].militaryAlliance != Country.MilitaryAllianceType.None)
      newText += $"\n<b>{LanguageManager.inst["flag_desc", "flag_alliance"]} {CountryUtils.GetMilitaryAllianceNameForCountry(gs, gs.playerCountry)}</b>: {gs.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.activeInGame && cou.Value.militaryAlliance == gs.countries[gs.playerCountry].militaryAlliance)).Count<KeyValuePair<Countries, Country>>()}.";
    this.popUp.ChangeText(newText, LanguageManager.inst["flag_desc", "flag_status"]);
  }
}
