using System;
using System.Collections.Generic;
using System.Linq;
using Dialogue_System.Elements;
using Dialogue_System.Enumerators;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor;

internal partial class DialogueWindow
{
    private void AddGraph()
    {
        _graphView = new DSGraphView();
        _graphView.name = "graphView";

        _graphView.GetLanguagesCallback = () =>
        {
            if (masterDialogueDataObject == null || masterDialogueDataObject.languageData == null)
                return new List<string>();
            return masterDialogueDataObject.languageData.Select(l => l.LanguageName).ToList();
        };

        _graphColumn.Add(_graphView);

        _graphView.StretchToParentSize();
    }

    private void ActivateNode(int index, DialogueType dialogueType)
    {
        var character = _selectedScene.CharacterList[index];
        character.EnsureID();
        Sprite defaultSprite = (character.CharacterSprites != null && character.CharacterSprites.Count > 0)
            ? character.CharacterSprites[0]
            : null;

        var newDialogue = new DialogueData
        {
            ID = Guid.NewGuid().ToString(),
            CharacterID = character.ID,
            Name = _selectedScene.CharacterList[index].Name,
            DialogueText = null,
            Colour = _selectedScene.CharacterList[index].Colour,
            CharacterSprite = defaultSprite,
            Type = dialogueType,
            Position = new Vector2(200, 200)
        };
        _selectedScene.DialogueList.Add(newDialogue);
        _graphView.CreateNode(newDialogue);
    }


    void RefreshGraph()
    {
        if (_selectedScene == null || _selectedScene.DialogueList == null) return;

        _charListView.itemsSource = _selectedScene.CharacterList;
        _charListView.style.display = DisplayStyle.Flex;
        _charListView.Rebuild();

        RefreshDialogueGraph();
    }

    private void RefreshDialogueGraph()
    {
        if (_selectedScene == null || _selectedScene.DialogueList == null) return;
        _graphView.ClearGraph();
        _graphView.SetSceneData(_selectedScene);

        foreach (DialogueData dialogue in _selectedScene.DialogueList)
        {
            _graphView.CreateNode(dialogue);
        }

        _graphView.LoadConnections();
    }
}