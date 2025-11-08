using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DiplomacyIconsSystem.DiplomacyIcons.GameDiplomacyIcons;

[DiplomacyIcon(0)]
public class DiplomacyIconMilitary : AbstractDiplomacyIcon
{
  private (float rel, float lib) GetRelationsAndLiberalization(GameState gameState)
  {
    DoctrineState doctrine = gameState.doctrines[DoctrineType.COMECON];
    (float, float) andLiberalization;
    switch (doctrine.branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (doctrine.number == 0)
        {
          andLiberalization = (-0.2f, 0.2f);
          break;
        }
        goto default;
      case AbstractDoctrine.DoctrineBranchType.Top:
        (float, float) valueTuple1;
        switch (doctrine.number)
        {
          case 0:
            valueTuple1 = (-0.2f, -0.2f);
            break;
          case 1:
            valueTuple1 = (-0.4f, -0.4f);
            break;
          case 2:
            valueTuple1 = (-0.6f, -0.6f);
            break;
          default:
            valueTuple1 = (0.0f, 0.0f);
            break;
        }
        andLiberalization = valueTuple1;
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        (float, float) valueTuple2;
        switch (doctrine.number)
        {
          case 0:
            valueTuple2 = (-0.4f, 0.4f);
            break;
          case 1:
            valueTuple2 = (-0.6f, 0.6f);
            break;
          default:
            valueTuple2 = (0.0f, 0.0f);
            break;
        }
        andLiberalization = valueTuple2;
        break;
      default:
        andLiberalization = (0.0f, 0.0f);
        break;
    }
    return andLiberalization;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return gameState.countries[country].militaryAlliance != Country.MilitaryAllianceType.None;
  }

  public override DiplomacyIconDrawInfo GetIconDrawInfo(GameState gameState, Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[country];
    (float rel, float lib) = this.GetRelationsAndLiberalization(gameState);
    switch (country1.militaryAlliance)
    {
      case Country.MilitaryAllianceType.NATO:
        textFormatter.AddAmericanEconomyLevel(gameState, -0.1f).AddAmericanArmyLevel(gameState, 0.05f);
        break;
      case Country.MilitaryAllianceType.PartnershipNATO:
        textFormatter.AddAmericanEconomyLevel(gameState, -0.1f).AddAmericanArmyLevel(gameState, 0.02f);
        if (gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.NATO || gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.PartnershipNATO)
          textFormatter.AddCountryRelations(gameState, -1f, country);
        textFormatter.AddDiplomacyVector(gameState, country, -1f);
        break;
      case Country.MilitaryAllianceType.WarsawPact:
        if (gameState.countries[gameState.playerCountry].militaryAlliance == Country.MilitaryAllianceType.WarsawPact)
        {
          textFormatter.AddAmericanArmyLevel(gameState, -1f);
          textFormatter.AddCountryRelations(gameState, rel, country);
          textFormatter.AddCountryLiberalization(gameState, lib, country);
          break;
        }
        break;
      case Country.MilitaryAllianceType.OfficialNeutrality:
        textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon3"]}: 75", "#FF0000").AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: 25", "#006400");
        break;
    }
    return new DiplomacyIconDrawInfo()
    {
      header = CountryUtils.GetMilitaryAllianceName(gameState, country1.militaryAlliance),
      description = country != gameState.playerCountry || country != Countries.USSR ? (country1.militaryAlliance != Country.MilitaryAllianceType.OfficialNeutrality ? $"<color=blue>{LanguageManager.inst["icon_desc", "icon_infl"]}\n{textFormatter.FinalizeInColor()}" : textFormatter.Finalize()) : (string) null,
      iconId = (int) country1.militaryAlliance
    };
  }

  public override void Tick(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    (float rel, float lib) = this.GetRelationsAndLiberalization(gameState);
    switch (country1.militaryAlliance)
    {
      case Country.MilitaryAllianceType.NATO:
        gameState.AmericanEconomyLevel -= 0.1f;
        gameState.AmericanArmyLevel += 0.05f;
        break;
      case Country.MilitaryAllianceType.PartnershipNATO:
        gameState.AmericanEconomyLevel -= 0.1f;
        gameState.AmericanArmyLevel += 0.02f;
        if (gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.NATO && gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.PartnershipNATO)
          --country1.RelationshipWithPlayer;
        --country1.ForeignPolicyVector;
        break;
      case Country.MilitaryAllianceType.WarsawPact:
        if (gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.WarsawPact)
          break;
        country1.RelationshipWithPlayer += rel;
        country1.LiberalizationVector += lib;
        break;
    }
  }
}
