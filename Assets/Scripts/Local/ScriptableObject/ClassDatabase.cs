using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Class Database")]
public class ClassDatabase : ScriptableObject
{
    [SerializeField, Header("Settings")] private List<ClassData> classes;

    private Dictionary<ClassType, ClassData> classDatas;

    private void OnEnable()
    {
        InitializeDictionary();
    }

    private void InitializeDictionary()
    {
        classDatas = new Dictionary<ClassType, ClassData>();
        foreach (var data in classes)
        {
            classDatas.TryAdd(data.classType, data);
        }
    }

    public ClassData GetClassData(ClassType type)
    {
        if (classDatas == null || classDatas.Count == 0)
            InitializeDictionary();

        return classDatas.GetValueOrDefault(type);
    }
}