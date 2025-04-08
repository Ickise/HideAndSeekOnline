using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ClassDatabase", menuName = "Game/Class Database")]
public class ClassDatabase : ScriptableObject
{
    [SerializeField] private List<ClassData> classes;

    private Dictionary<ClassType, ClassData> lookup;

    private void OnEnable()
    {
        InitLookup();
    }

    private void InitLookup()
    {
        lookup = new Dictionary<ClassType, ClassData>();
        foreach (var data in classes)
        {
            if (!lookup.ContainsKey(data.classType))
                lookup[data.classType] = data;
        }
    }

    public ClassData GetClassData(ClassType type)
    {
        if (lookup == null || lookup.Count == 0)
            InitLookup();

        if (lookup.TryGetValue(type, out var data))
            return data;

        Debug.LogWarning($"ClassData not found for class type: {type}");
        return null;
    }
}