using System;
using System.Collections.Generic;
using System.Linq;
using DialogueSystem.Elements;
using DialogueSystem.Enumerators;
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
            if(masterDialogueDataObject ==  null|| masterDialogueDataObject.languageData == null)
                return new List<string>();
            return masterDialogueDataObject.languageData.Select(l => l.LanguageName).ToList();
        };
        
        _graphColumn.Add(_graphView);

        _graphView.StretchToParentSize();
    }

    private void ActivateNode(int index, DialogueType dialogueType)
    {
        var newDialogue = new DialogueData
        {
            ID = Guid.NewGuid().ToString(),
            Name = _selectedSceneData.CharacterList[index].Name,
            DialogueText = null,
            Colour = _selectedSceneData.CharacterList[index].Colour,
            Type = dialogueType,
            Position = new Vector2(200, 200)
        };
        _selectedSceneData.DialogueList.Add(newDialogue);
        _graphView.CreateNode(newDialogue);
    }


    void RefreshGraph()
    {
        if (_selectedSceneData == null || _selectedSceneData.DialogueList == null) return;

        
        _charListView.itemsSource = _selectedSceneData.CharacterList;
        _charListView.style.display = DisplayStyle.Flex;
        _charListView.Rebuild();

        _graphView.ClearGraph();
        _graphView.SetSceneData(_selectedSceneData);

        foreach (DialogueData dialogue in _selectedSceneData.DialogueList)
        {
            _graphView.CreateNode(dialogue);
        }
        _graphView.LoadConnections();
    }
}