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
    /// <summary>
    /// graph is mosty calling variables to the DSGraphView script
    /// this sets up the main work space for the graph. 
    /// </summary>
    private void AddGraph()
    {
        _graphView = new DSGraphView();
        _graphView.name = "graphView";

        //gets all languages data from masterdialogue data soruce depending on what language is selected.
        _graphView.GetLanguagesCallback = () =>
        {
            if (masterDialogueDataObject == null || masterDialogueDataObject.languageData == null)
                return new List<string>();
            return masterDialogueDataObject.languageData.Select(l => l.LanguageName).ToList();
        };

        _graphColumn.Add(_graphView);

        _graphView.StretchToParentSize();
    }

    ///depending on  which type of node was selected to be created it will
    ///dialogue this will send all the characters data and the node type to sync the players id allowing any changes to the character settings
    /// will update the nodes based on matching IDs
    ///
    /// the nodes are created in the Dialogue node script and the Inherited class scripts.
    private void ActivateNode(int index, DialogueType dialogueType)
    {
        var character = _selectedScene.CharacterList[index];
        character.EnsureID();
        Sprite defaultSprite = (character.CharacterSprites != null && character.CharacterSprites.Count > 0)
            ? character.CharacterSprites[0]
            : null;

        //creates a new dialogue data with correct character data and then is added to the scene scriptable object data collection before creating a node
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

/// <summary>
/// this funtion could be redundant as it is probably being used to refresh the character list as well but for now ill leave it in as it could potentially break
/// </summary>
    void RefreshGraph()
    {
        if (_selectedScene == null || _selectedScene.DialogueList == null) return;

        _charListView.itemsSource = _selectedScene.CharacterList;
        _charListView.style.display = DisplayStyle.Flex;
        _charListView.Rebuild();

        RefreshDialogueGraph();
    }
/// <summary>
/// refresh dialogue graph only updates the Graph section of the system allowing
/// this was originally combined with refresh graph but it was breaking in some sections but still needed to be acessesed from multiple points
/// mainly from character updates in the settings.
/// </summary>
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