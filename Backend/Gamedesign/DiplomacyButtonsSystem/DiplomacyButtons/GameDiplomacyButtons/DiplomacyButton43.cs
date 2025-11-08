using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(43)]
public class DiplomacyButton43 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    int price;
    int politPower;
    this.CalculateCosts(gameState, out price, out politPower);
    gameState.Reserve -= price;
    gameState.PoliticalPower -= (float) politPower;
    country1.hasNuclearWeapon = !country1.hasNuclearWeapon;
    base.DoButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    DiplomacyButtonDrawInfo buttonDrawInfo = new DiplomacyButtonDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter opis = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter final_usl = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    int price;
    int politPower;
    this.CalculateCosts(gameState, out price, out politPower);
    this.SetupConditions(gameState, country, country1, final_usl, price, politPower);
    this.SetupDescription(gameState, country, country1, opis, price, politPower);
    buttonDrawInfo.buttonName = string.Format(LanguageManager.inst["buttons_names", $"button{this.Id}var{(country1.hasNuclearWeapon ? 1 : 0)}"]);
    buttonDrawInfo.conditionsMet = final_usl.Finalize().Item1;
    buttonDrawInfo.conditionsText = final_usl.Finalize().Item2;
    buttonDrawInfo.buttonDescription = $"<color=blue>{LanguageManager.inst["buttons_names", "buttons_infl"]}</color>\n{opis.Finalize()}";
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Military;
    buttonDrawInfo.isActive = buttonDrawInfo.conditionsMet;
    return buttonDrawInfo;
  }

  private void CalculateCosts(GameState gameState, out int price, out int politPower)
  {
    int branch = (int) gameState.doctrines[DoctrineType.StateStructure].branch;
    int number = gameState.doctrines[DoctrineType.StateStructure].number;
    switch (branch)
    {
      case 0:
        if (number == 0)
        {
          price = 20;
          politPower = 80 /*0x50*/;
          return;
        }
        break;
      case 2:
        price = 15 - 5 * number;
        politPower = 60 - 20 * number;
        return;
    }
    price = 25;
    politPower = 100;
  }

  private void SetupConditions(
    GameState gameState,
    Countries country,
    Country couInfo,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter final_usl,
    int price,
    int politPower)
  {
    final_usl.HasCountryNuclearWeapon(gameState, country, couInfo.hasNuclearWeapon);
    final_usl.AddAveragePolitburoRelationsToCharacterCondition(gameState, gameState.gameCharacter, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (!gameState.politicPositions[PoliticPosition.MinisterOfDefense].HasValue)
      final_usl.AddCheckMinisterCondition(gameState, PoliticPosition.MinisterOfDefense, true);
    else
      final_usl.AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.MinisterOfDefense].Value, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    final_usl.AddReserveCondition(gameState, price, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    final_usl.AddPoliticalPowerCondition(gameState, politPower, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (couInfo.hasNuclearWeapon)
    {
      final_usl.AddRelationsWithCountryCondition(gameState, country, (float) politPower, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      final_usl.AddDiplomacyVectorCondition(gameState, country, (float) Math.Abs(100 - politPower), Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE, true);
      if (country != gameState.regionsStorage[Regions.MainRussia])
        return;
      final_usl.GetDoctrineType(gameState, DoctrineType.InternationalTreaties, AbstractDoctrine.DoctrineBranchType.Bottom, 1, true, true);
      final_usl.AddMilitaryAllianceCount(gameState, 0, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal, Country.MilitaryAllianceType.NATO);
    }
    else
    {
      int num1 = gameState.doctrines[DoctrineType.InternationalTreaties].branch != AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.InternationalTreaties].number != 1 ? 10 : 20;
      int num2 = (int) Math.Floor((double) gameState.WarheadsQuantity / (double) num1);
      int num3 = gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.hasNuclearWeapon && CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(c.Key)));
      final_usl.AddCondition($"{LanguageManager.inst["buttons_desc", "button43var2"]} {num2}", num3 < num2);
    }
  }

  private void SetupDescription(
    GameState gameState,
    Countries country,
    Country couInfo,
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter opis,
    int price,
    int politPower)
  {
    opis.AddNuclearWeapon(gameState, country, !couInfo.hasNuclearWeapon);
    opis.AddReserveAction((float) -price);
    opis.AddPoliticalPower((float) -politPower);
    if (country == gameState.regionsStorage[Regions.MainRussia])
      return;
    int num1 = gameState.doctrines[DoctrineType.InternationalTreaties].branch != AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.InternationalTreaties].number != 1 ? 10 : 20;
    int num2 = (int) Math.Floor((double) gameState.WarheadsQuantity / (double) num1);
    bool flag = gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.hasNuclearWeapon && CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(c.Key))) > num2;
    int defcon = gameState.countries[Countries.USA].activeInGame ? gameState.Defcon : 0;
    string str = couInfo.hasNuclearWeapon ? "button43var4" : "button43var3";
    opis.AddText(LanguageManager.inst["buttons_desc", str], "blue");
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.activeInGame && cou.Key != gameState.playerCountry && cou.Value.nuclearPower)))
      opis.AddCountryRelations(gameState, flag ? (float) ((0.6000000238418579 - (double) (defcon / 10)) / 2.0) : 0.6f - (float) (defcon / 10), keyValuePair.Key, change_name: true);
    opis.AddSubjectPoliticLoyality(gameState, flag ? -0.5f : 1f, country);
    opis.AddCountryRelations(gameState, flag ? -0.4f : 0.2f, country, change_name: true);
    opis.AddPoliticalPower(flag ? -10f : -5f);
    opis.AddText("— " + LanguageManager.inst["buttons_desc", "button43var0"], "#FF0000");
  }
}
