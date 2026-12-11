using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Dialogue_System.Enumerators;
using UnityEngine.UIElements;

/// <summary>
/// allows the user to create a new scriptable object of masterdailoguedata that is added to the asset folder for users project.
/// stores all main data here 
/// </summary>
[CreateAssetMenu(fileName = "New Dialogue", menuName = "Dialogue Asset", order = 1)]
public class MasterDialogueData : ScriptableObject
{
    [field: SerializeField] public string FileName { get; set; }
    [field: SerializeField] public List<Scene> sceneData { get; set; } = new();
    [field: SerializeField] public List<LanguageData> languageData { get; set; } = new();
    [field: SerializeField] public string CurrentLanguageName { get; set;}
}
// datafield for languages
[Serializable]
public class LanguageData
{
    [field: SerializeField]public string LanguageName { get; set;}
    
    
}

/// <summary>
/// in the inspector when selected the dialogue asset it will dispaly a button to open the window but this was 
/// </summary>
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
            DialogueWindow.OnOpenAsset(masterDialogueData.GetInstanceID(),0);
        }
    }
}