using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Dialogue_System.Enumerators;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "New Dialogue", menuName = "Dialogue Asset", order = 1)]
public class MasterDialogueData : ScriptableObject
{
    [field: SerializeField] public string FileName { get; set; }
    [field: SerializeField] public List<Scene> sceneData { get; set; } = new();
    [field: SerializeField] public List<LanguageData> languageData { get; set; } = new();
    [field: SerializeField] public string CurrentLanguageName { get; set;}
}

[Serializable]
public class LanguageData
{
    [field: SerializeField]public string LanguageName { get; set;}
    
    
}


[CustomEditor(typeof(MasterDialogueData))]
public class CustomDialogue : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        MasterDialogueData masterDialogueData = (MasterDialogueData)target;

        GUILayout.Space(10);
        if (GUILayout.Button("Edit Asset window", GUILayout.Height(30)))
        {
        }
    }
}