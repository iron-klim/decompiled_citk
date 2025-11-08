using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Utils.UnitsOfWork;

public class UnitOfWork
{
  private readonly Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
  private readonly List<Action<GameState, GameRules, GameScenario>> actions = new List<Action<GameState, GameRules, GameScenario>>();

  public static UnitOfWork StartCreation() => new UnitOfWork();

  public void Append(UnitOfWork unitOfWork)
  {
    foreach (Action<GameState, GameRules, GameScenario> action in unitOfWork.actions)
      this.actions.Add(action);
    this.textFormatter.Append(unitOfWork.textFormatter);
  }

  public void Execute(GameState gameState, GameRules gameRules, GameScenario gameScenario)
  {
    foreach (Action<GameState, GameRules, GameScenario> action in this.actions)
      action(gameState, gameRules, gameScenario);
  }

  public void Execute(GameState gameState)
  {
    this.Execute(gameState, GameStateManager.inst.GameRules, GameStateManager.inst.GameScenario);
  }

  public bool HasFormattedTexts => !string.IsNullOrWhiteSpace(this.textFormatter.Finalize());

  public bool HasActions
  {
    get
    {
      List<Action<GameState, GameRules, GameScenario>> actions = this.actions;
      return actions != null && actions.Any<Action<GameState, GameRules, GameScenario>>();
    }
  }

  public UnitOfWork AddAction(
    Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter> stringRepresentationSettings,
    Action<GameState, GameRules, GameScenario> gameStateAction)
  {
    stringRepresentationSettings(this.textFormatter);
    this.actions.Add(gameStateAction);
    return this;
  }

  public string FinalizeInColor() => this.textFormatter.FinalizeInColor();

  public string NewFinalizeInColor() => this.textFormatter.NewFinalizeInColor();

  public string Finalize() => this.textFormatter.Finalize();
}
