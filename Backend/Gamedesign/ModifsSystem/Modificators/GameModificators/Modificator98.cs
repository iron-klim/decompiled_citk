using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.ModifsSystem.Modificators.GameModificators;

[Modificator(98)]
[ModificatorType(ModificatorStateType.Default)]
public class Modificator98 : AbstractModificator
{
  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources,
    int level,
    float progressToNextLevel)
  {
  }

  public override void DoInfluence(
    GameState gameState,
    ref int level,
    ref float progressToNextLevel)
  {
  }

  public override string GetCurrentName(GameState gameState)
  {
    return LanguageManager.inst["modif_names", $"modif{this.Id}"];
  }

  public override ModifDrawInfo GetModifDrawInfo(
    GameState gameState,
    int level,
    float progressToNextLevel)
  {
    ModifDrawInfo modifDrawInfo = new ModifDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    modifDrawInfo.modificatorType = ModificatorType.PoliticalModif;
    modifDrawInfo.Id = this.Id;
    modifDrawInfo.type = this.Type;
    modifDrawInfo.isActive = this.IsActive(gameState);
    modifDrawInfo.title = this.GetCurrentName(gameState);
    modifDrawInfo.level = gameState.activeModificators[this.Id].level;
    modifDrawInfo.progressToNextLevel = gameState.activeModificators[this.Id].progressToNextLevel;
    modifDrawInfo.descriptionOfEffectsFromModif = $"<color=blue>{LanguageManager.inst["modif_desc", "modifInfluence"]}</color>\n{textFormatter.FinalizeInColor()}";
    modifDrawInfo.descriptionOfEffectsOnModif = string.Format(LanguageManager.inst["modif_desc", $"modif{this.Id}"], (object) level, (object) progressToNextLevel);
    return modifDrawInfo;
  }
}
