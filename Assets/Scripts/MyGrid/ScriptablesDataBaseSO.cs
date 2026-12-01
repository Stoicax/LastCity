using System.Collections.Generic;
using UnityEngine;
using Sirenix;
using Sirenix.Serialization;

[CreateAssetMenu(fileName = "ScriptablesDataBaseSO", menuName = "Scriptable Objects/ScriptablesDataBaseSO")]
public class ScriptablesDataBaseSO : ScriptableObject
{
   [OdinSerialize] public List<ObjectSO> objectsData = new();
    


}
