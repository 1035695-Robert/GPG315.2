using System;
using System.Collections.Generic;
using Dialogue_System.Enumerators;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

public class Scene : ScriptableObject
{
    [field: SerializeField] public string ID { get; set; }
    [field: SerializeField] public string SceneName { get; set; }

    [field: SerializeField] internal List<CharacterData> CharacterList { get; set; } = new();
    [field: SerializeField] internal List<DialogueData> DialogueList { get; set; } = new();

    [field: SerializeField] public List<string> OldNodeNames { get; set; }
    [field: SerializeField] public MasterDialogueData MasterDialogueData { get; set; }

    public void Initialize(string fileName, MasterDialogueData masterDialogueData)
    {
        SceneName = fileName;
        MasterDialogueData = masterDialogueData;
        DialogueList = new List<DialogueData>();
        OldNodeNames = new List<string>();
    }
}

[Serializable]
internal class CharacterData
{
    [field: SerializeField] public string Name { get; set; }

    [field: SerializeField] public string ID { get; set;} = Guid.NewGuid().ToString();
    [field: HideInInspector]
    [field: SerializeField]
    public Color Colour { get; set; }

    [field: SerializeField] public Texture2D Profiles { get; set; }
    [field: SerializeField] public List<Sprite> CharacterSprites { get; set; }
    public void EnsureID()
    {
        if (string.IsNullOrEmpty(ID))
        { 
            ID = Guid.NewGuid().ToString();
        }
    }

    public void SetSprites()
    {
        CharacterSprites = new List<Sprite>();
        if (Profiles == null) return;
        
        string path = AssetDatabase.GetAssetPath(Profiles);
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
        foreach(Object obj in assets)
        {
            if (obj is Sprite sprite)
            {
                CharacterSprites.Add(sprite);
            }
        }
    }
}

[Serializable]
internal class DialogueData
{
    [field: SerializeField] public string Name { get; set; }

    [field: HideInInspector]
    [field: SerializeField]
    public string ID { get; set; }

    [field: SerializeField] public List<LocalisedDialogueData> DialogueText { get; set; }
    [field: SerializeField] public string CharacterID { get; set; }
    [field: SerializeField] public List<ChoiceSaveData> Choices { get; set; }
    [field: SerializeField] public Color Colour { get; set; }
    [field: SerializeField] public Sprite CharacterSprite { get; set; }
    [field: SerializeField] public DialogueType Type { get; set; }
    [field: SerializeField] public Vector3 Position { get; set; }
}

[Serializable]
public class LocalisedDialogueData
{
    [field: SerializeField] public string Language { get; set; }
    [field: SerializeField] public string Text { get; set; }
}

[Serializable]
internal class ChoiceSaveData
{
    [field: SerializeField] public List<LocalisedDialogueData> LocalisedChoiceTexts { get; set; }

    [field: HideInInspector]
    [field: SerializeField]
    public string NodeId { get; set; }

    public string GetText(string languageName)
    {
        var entry = LocalisedChoiceTexts.Find(x => x.Language == languageName);
        if (entry != null && !string.IsNullOrEmpty(entry.Text))
            return entry.Text;

        return LocalisedChoiceTexts.Count > 0 ? LocalisedChoiceTexts[0].Text : string.Empty;
    }
}