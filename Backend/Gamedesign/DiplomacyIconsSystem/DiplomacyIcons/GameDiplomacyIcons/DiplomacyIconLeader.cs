using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DiplomacyIconsSystem.DiplomacyIcons.GameDiplomacyIcons;

[DiplomacyIcon(6)]
public class DiplomacyIconLeader : AbstractDiplomacyIcon
{
  private const int LoyalThreshold = 75;
  private const int ModerateThreshold = 50;
  private const int SeparatistThreshold = 25;

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    if (country1.puppetType < Country.PuppetType.PuppetOtherState || country1.economyAlliance == Country.EconomyAllianceType.TiesDisruption)
      return true;
    if (country1.zoneType != Country.ZoneType.SovietZone)
      return false;
    if (!country1.puppetOf.HasValue)
      return true;
    Countries? puppetOf = country1.puppetOf;
    Countries playerCountry = gameState.playerCountry;
    return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue;
  }

  public override DiplomacyIconDrawInfo GetIconDrawInfo(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter opis = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    bool isNotPuppet = country1.puppetType < Country.PuppetType.PuppetOtherState;
    switch (country1.leaderType)
    {
      case Country.LeaderType.Loyal:
        this.AddLoyalInfo(opis, gameState, country, country1, isNotPuppet);
        break;
      case Country.LeaderType.Moderate:
        this.AddModerateInfo(opis, gameState, country, country1, isNotPuppet);
        break;
      case Country.LeaderType.Separatist:
        this.AddSeparatistInfo(opis, gameState, country, country1, isNotPuppet);
        break;
    }
    return new DiplomacyIconDrawInfo()
    {
      header = $"{LanguageManager.inst["leader_type_name", "Icon_name"]}: {LanguageManager.inst["leader_type_name", $"{country1.leaderType}"]}",
      description = !string.IsNullOrEmpty(opis.Finalize()) ? opis.Finalize() : (string) null,
      iconId = (int) (24 + country1.leaderType)
    };
  }

  private void AddLoyalInfo(
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter opis,
    GameState gameState,
    Countries country,
    Country countryInfo,
    bool isNotPuppet)
  {
    opis.AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue").AddPoliticalPower(1f).AddText($"{LanguageManager.inst["icon_desc", "icon11"]} {75}: {((double) countryInfo.RelationshipWithPlayer < 75.0 ? (object) "<sprite=0>" : (object) "<sprite=1>")}").AddCountryRelations(gameState, 1f, country, change_name: isNotPuppet).AddText($"{LanguageManager.inst["icon_desc", "icon13"]} {75}: {((double) countryInfo.ForeignPolicyVector < 75.0 ? (object) "<sprite=0>" : (object) "<sprite=1>")}").AddDiplomacyVector(gameState, country, 1f, change_name: isNotPuppet);
  }

  private void AddModerateInfo(
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter opis,
    GameState gameState,
    Countries country,
    Country countryInfo,
    bool isNotPuppet)
  {
    opis.AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue").AddPoliticalPower(-3f).AddText($"{LanguageManager.inst["icon_desc", "icon11"]} {50}: {((double) countryInfo.RelationshipWithPlayer < 50.0 ? (object) "<sprite=0>" : (object) "<sprite=1>")}").AddCountryRelations(gameState, 0.5f, country, change_name: isNotPuppet).AddText($"{LanguageManager.inst["icon_desc", "icon13"]} {50}: {((double) countryInfo.ForeignPolicyVector < 50.0 ? (object) "<sprite=0>" : (object) "<sprite=1>")}").AddDiplomacyVector(gameState, country, 0.5f, change_name: isNotPuppet);
  }

  private void AddSeparatistInfo(
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter opis,
    GameState gameState,
    Countries country,
    Country countryInfo,
    bool isNotPuppet)
  {
    opis.AddText($"— {LanguageManager.inst["icon_desc", "icon1"]}: 75", "#FF0000").AddText($"— {LanguageManager.inst["icon_desc", "icon3"]}: 75", "#FF0000").AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue").AddPoliticalPower(-5f).AddText($"{LanguageManager.inst["icon_desc", "icon10"]} 25: {((double) countryInfo.RelationshipWithPlayer > 25.0 ? "<sprite=0>" : "<sprite=1>")}").AddCountryRelations(gameState, -1f, country, change_name: isNotPuppet).AddText($"{LanguageManager.inst["icon_desc", "icon12"]} 25: {((double) countryInfo.ForeignPolicyVector > 25.0 ? "<sprite=0>" : "<sprite=1>")}").AddDiplomacyVector(gameState, country, -1f, change_name: isNotPuppet);
  }

  public override void Tick(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    switch (country1.leaderType)
    {
      case Country.LeaderType.Loyal:
        this.UpdateLoyal(gameState, country1);
        break;
      case Country.LeaderType.Moderate:
        this.UpdateModerate(gameState, country1);
        break;
      case Country.LeaderType.Separatist:
        this.UpdateSeparatist(gameState, country1);
        break;
    }
  }

  private void UpdateLoyal(GameState gameState, Country countryInfo)
  {
    if ((double) countryInfo.RelationshipWithPlayer < 75.0)
      ++countryInfo.RelationshipWithPlayer;
    if ((double) countryInfo.ForeignPolicyVector < 75.0)
      ++countryInfo.ForeignPolicyVector;
    ++gameState.PoliticalPower;
  }

  private void UpdateModerate(GameState gameState, Country countryInfo)
  {
    if ((double) countryInfo.RelationshipWithPlayer < 50.0)
      countryInfo.RelationshipWithPlayer += 0.5f;
    if ((double) countryInfo.ForeignPolicyVector < 50.0)
      countryInfo.ForeignPolicyVector += 0.5f;
    gameState.PoliticalPower -= 3f;
  }

  private void UpdateSeparatist(GameState gameState, Country countryInfo)
  {
    if ((double) countryInfo.RelationshipWithPlayer > 25.0)
      --countryInfo.RelationshipWithPlayer;
    if ((double) countryInfo.ForeignPolicyVector > 25.0)
      --countryInfo.ForeignPolicyVector;
    gameState.PoliticalPower -= 5f;
  }
}
