using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Interfaces;
using Backend.OtherUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Utils;

public class DoctrinesManager : MonoBehaviour, IInitializable
{
  public static DoctrinesManager inst;
  [SerializeField]
  private Dictionary<DoctrineType, AbstractDoctrine> doctrines = new Dictionary<DoctrineType, AbstractDoctrine>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    DoctrinesManager doctrinesManager = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    DoctrinesManager.inst = doctrinesManager;
    doctrinesManager.OrganizeDoctrines();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void OrganizeDoctrines()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (DoctrineAttribute)))
    {
      AbstractDoctrine instance = Activator.CreateInstance(typesByAttribute) as AbstractDoctrine;
      this.doctrines.Add(instance.DoctrineNumber, instance);
      this.CheckDoctrineIncidency(instance);
    }
  }

  private void CheckDoctrineIncidency(AbstractDoctrine doctrine)
  {
    foreach (DoctrineState doctrineState in doctrine.Variants.SelectMany<KeyValuePair<AbstractDoctrine.DoctrineBranchType, int[]>, DoctrineState>((Func<KeyValuePair<AbstractDoctrine.DoctrineBranchType, int[]>, IEnumerable<DoctrineState>>) (branch => Enumerable.Range(0, branch.Value.Length).Select<int, DoctrineState>((Func<int, DoctrineState>) (i => new DoctrineState(branch.Key, i))))))
    {
      DoctrineState variant = doctrineState;
      if (doctrine.GetIncidentStates(variant).Any<DoctrineState>((Func<DoctrineState, bool>) (incidentState => !doctrine.GetIncidentStates(incidentState).Contains(variant))))
        Debug.LogError((object) $"Доктрина {doctrine.DoctrineNumber} имеет некорректный (ассиметричный) список инцидентности для состояния {variant}");
    }
  }

  public AbstractDoctrine GetDoctrine(DoctrineType tree) => this.doctrines[tree];

  public IEnumerable<AbstractDoctrine> GetAllDoctrines()
  {
    return (IEnumerable<AbstractDoctrine>) this.doctrines.Values;
  }
}
