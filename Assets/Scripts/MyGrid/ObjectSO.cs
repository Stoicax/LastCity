using Sirenix.Serialization;
using UnityEngine;

[CreateAssetMenu(fileName = "ObjectSO", menuName = "Scriptable Objects/ObjectSO")]
public class ObjectSO : ScriptableObject
{
    [field: SerializeField ,OdinSerialize]
  
    public string Name { get; private set; }

    [field: SerializeField, OdinSerialize]
    public int ID { get; private set; }

    [field: SerializeField, OdinSerialize]
    public Vector2Int Size { get; private set; } = Vector2Int.one;

    [field: SerializeField, OdinSerialize]
    public GameObject Prefab { get; private set; }








}
