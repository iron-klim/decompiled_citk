using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class ParliamentState
{
  [JsonProperty]
  private int[] array;
  [JsonProperty]
  private int _targetSum;

  public void TransformFromTo(Factions from, Factions to, int value)
  {
    int num = Mathf.Min(Mathf.Min(value, this.array[(int) from]), this._targetSum - this.array[(int) to]);
    this.array[(int) from] -= num;
    this.array[(int) to] += num;
  }

  public Factions GetNumOfMax()
  {
    return (Factions) ((IEnumerable<int>) this.array).ToList<int>().IndexOf(((IEnumerable<int>) this.array).Max());
  }

  public float GetPercent(Factions fac) => (float) this.array[(int) fac] * 100f / this.GetSum();

  public float GetSum() => (float) ((IEnumerable<int>) this.array).Sum();

  [JsonIgnore]
  public int Length => this.array.Length;

  [JsonIgnore]
  public int TargetSum => this._targetSum;

  public ParliamentState(int sum, int length)
  {
    this.array = new int[length];
    this._targetSum = this.array[0] = sum;
  }

  public ParliamentState(int[] toCopy)
  {
    this.array = new int[toCopy.Length];
    toCopy.CopyTo((Array) this.array, 0);
    this._targetSum = ((IEnumerable<int>) toCopy).Sum();
  }

  [JsonConstructor]
  private ParliamentState()
  {
  }

  private void Balance(int index)
  {
    int num1 = ((IEnumerable<int>) this.array).Sum() - this.array[index];
    float num2 = (float) (this._targetSum - this.array[index]) / (float) num1;
    for (int index1 = 0; index1 < this.array.Length; ++index1)
    {
      if (index1 != index)
        this.array[index1] = Mathf.RoundToInt((float) this.array[index1] * num2);
    }
    int error = this._targetSum - ((IEnumerable<int>) this.array).Sum();
    if (error == 0)
      return;
    this.FixError(index, error);
  }

  private void FixError(int index, int error)
  {
    while (error != 0)
    {
      for (int index1 = 0; index1 < this.array.Length; ++index1)
      {
        if (index1 != index)
        {
          if (error > 0 && this.array[index1] < this._targetSum)
          {
            --error;
            ++this.array[index1];
          }
          else if (error < 0 && this.array[index1] > 0)
          {
            ++error;
            --this.array[index1];
          }
        }
      }
    }
  }

  private void SetValue(int i, int value)
  {
    this.array[i] = value;
    if (this.array[i] < 0)
      this.array[i] = 0;
    if (this.array[i] >= this._targetSum)
      this.SetMax(i);
    else
      this.Balance(i);
  }

  private void SetMax(int index)
  {
    for (int index1 = 0; index1 < this.array.Length; ++index1)
      this.array[index1] = 0;
    this.array[index] = this._targetSum;
  }

  public int[] GetUnderLyingArray() => this.array;

  public int this[int i]
  {
    get => this.array[i];
    set => this.SetValue(i, value);
  }

  public int this[Factions faction]
  {
    get => this.array[(int) faction];
    set => this.SetValue((int) faction, value);
  }
}
