using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.ModifsSystem.Modificators.GameModificators;

[Modificator(100)]
[ModificatorType(ModificatorStateType.Default)]
public class Modificator100 : AbstractModificator
{
  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources,
    int level,
    float progressToNextLevel)
  {
    switch (gameState.activeModificators[0].level)
    {
      case 2:
        incomeByIncomeSources[IncomeSource.Population] *= 0.8f;
        incomeByIncomeSources[IncomeSource.Agriculture] *= 0.8f;
        break;
      case 3:
        incomeByIncomeSources[IncomeSource.Population] *= 1.1f;
        incomeByIncomeSources[IncomeSource.Agriculture] *= 1.1f;
        break;
      case 4:
        incomeByIncomeSources[IncomeSource.Population] *= 0.9f;
        incomeByIncomeSources[IncomeSource.Agriculture] *= 0.9f;
        break;
    }
  }

  public override void DoInfluence(
    GameState gameState,
    ref int level,
    ref float progressToNextLevel)
  {
    switch (gameState.activeModificators[0].level)
    {
      case 1:
        gameState.CompetitivenessLevel -= 0.4f;
        gameState.OrderLevel -= 0.4f;
        gameState.HealthCare -= 0.3f;
        gameState.HealthCareAccess -= 0.3f;
        gameState.SelfFulfillment -= 0.4f;
        break;
      case 2:
        gameState.SpiritualContentment += 0.5f;
        gameState.HealthCareAccess += 0.5f;
        gameState.HealthCare += 0.5f;
        gameState.AgroEffectiveness -= 0.5f;
        gameState.OrderLevel += 0.5f;
        --gameState.countries[Countries.Russia].RelationshipWithPlayer;
        break;
      case 3:
        gameState.HealthCareAccess += 0.1f;
        gameState.IntelligentsiaLoyalty += 0.2f;
        gameState.UnityLevel -= 0.1f;
        gameState.ForgeryLevel += 0.2f;
        break;
      case 4:
        gameState.SpiritualContentment += 0.25f;
        gameState.HealthCareAccess += 0.25f;
        gameState.HealthCare += 0.25f;
        gameState.OrderLevel += 0.25f;
        gameState.ServicesEffectiveness -= 0.1f;
        gameState.countries[Countries.Russia].RelationshipWithPlayer -= 0.5f;
        break;
      case 5:
        List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
        gameState.LiberalizationLevel -= 0.5f;
        gameState.RadicalsPower -= 0.5f;
        gameState.UnityLevel += 0.5f;
        gameState.PoliticalPower += 10f;
        gameState.CompetitivenessLevel -= 0.4f;
        gameState.OrderLevel -= 0.4f;
        gameState.HealthCare -= 0.3f;
        gameState.HealthCareAccess -= 0.3f;
        gameState.SelfFulfillment -= 0.4f;
        using (List<Countries>.Enumerator enumerator = republicsOfPlayerKeys.GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            Countries current = enumerator.Current;
            gameState.countries[current].RelationshipWithPlayer += 0.25f;
          }
          break;
        }
    }
  }

  public override string GetCurrentName(GameState gameState)
  {
    return LanguageManager.inst["modif_names", "modif0"];
  }

  public override ModifDrawInfo GetModifDrawInfo(
    GameState gameState,
    int level,
    float progressToNextLevel)
  {
    ModifDrawInfo modifDrawInfo = new ModifDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "blue");
    switch (gameState.activeModificators[this.Id].level)
    {
      case 1:
        textFormatter.AddCompetitivenessLevel(-0.4f);
        textFormatter.AddOrderLevel(-0.4f);
        textFormatter.AddHealthCare(-0.3f);
        textFormatter.AddHealthCareAccess(-0.3f);
        textFormatter.AddSelfFulfillment(-0.4f);
        break;
      case 2:
        textFormatter.AddText(LanguageManager.inst["modif_desc", "modif65var6"] ?? "", "#006400");
        textFormatter.AddSpiritualContentment(0.5f);
        textFormatter.AddOrderLevel(0.5f);
        textFormatter.AddHealthCare(0.5f);
        textFormatter.AddHealthCareAccess(0.5f);
        textFormatter.AddIncomeSource(gameState, -20f, true, IncomeSource.Population);
        textFormatter.AddIncomeSource(gameState, -20f, true, IncomeSource.Agriculture);
        textFormatter.AddAgroEffectiveness(-0.5f);
        textFormatter.AddCountryRelations(gameState, -1f, Countries.Russia);
        break;
      case 3:
        textFormatter.AddIncomeSource(gameState, 10f, true, IncomeSource.Population);
        textFormatter.AddIncomeSource(gameState, 10f, true, IncomeSource.Agriculture);
        textFormatter.AddHealthCareAccess(0.1f);
        textFormatter.AddIntelligentsiaLoyalty(0.2f);
        textFormatter.AddForgeryLevel(0.2f);
        textFormatter.AddUnityLevel(-0.1f);
        break;
      case 4:
        textFormatter.AddText(LanguageManager.inst["modif_desc", "modif65var6"] ?? "", "#006400");
        textFormatter.AddSpiritualContentment(0.25f);
        textFormatter.AddHealthCareAccess(0.25f);
        textFormatter.AddHealthCare(0.25f);
        textFormatter.AddOrderLevel(0.25f);
        textFormatter.AddIncomeSource(gameState, -10f, true, IncomeSource.Population);
        textFormatter.AddIncomeSource(gameState, -10f, true, IncomeSource.Agriculture);
        textFormatter.AddServicesEffectiveness(-0.1f);
        textFormatter.AddCountryRelations(gameState, -0.5f, Countries.Russia);
        break;
      case 5:
        textFormatter.AddLiberalizationLevel(-0.5f);
        textFormatter.AddRadicalsPower(-0.5f);
        textFormatter.AddUnityLevel(0.5f);
        textFormatter.AddSubjectRels(gameState, Countries.USSR, 0.25f, change_name: true);
        textFormatter.AddPoliticalPower(10f);
        textFormatter.AddCompetitivenessLevel(-0.4f);
        textFormatter.AddOrderLevel(-0.4f);
        textFormatter.AddHealthCare(-0.3f);
        textFormatter.AddHealthCareAccess(-0.3f);
        textFormatter.AddSelfFulfillment(-0.4f);
        break;
    }
    modifDrawInfo.modificatorType = ModificatorType.PoliticalModif;
    modifDrawInfo.Id = this.Id;
    modifDrawInfo.isActive = this.IsActive(gameState);
    modifDrawInfo.title = this.GetCurrentName(gameState);
    modifDrawInfo.descriptionOfEffectsFromModif = textFormatter.Finalize();
    modifDrawInfo.descriptionOfEffectsOnModif = string.Format(LanguageManager.inst["modif_desc", $"modif{this.Id}"], (object) LanguageManager.inst["modif_desc", $"modif{this.Id}var{gameState.activeModificators[this.Id].level}"]);
    return modifDrawInfo;
  }
}
