using System.Collections.Generic;
using Dialogue_System.Elements;
using Dialogue_System.ElementUtility;
using Dialogue_System.Enumerators;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

internal class DialogueSingleChoice : DialogueNode
{
    /// <summary>
    /// sets the type to singlechoice and creates a choice data for the dialogue node 
    /// </summary>
    public override void Initialize(DialogueData data, DSGraphView graphView)
    {
        base.Initialize(data, graphView);
        DialogueType = DialogueType.SingleChoice;

        if (Choices.Count == 0)
        {
            ChoiceSaveData saveData = new ChoiceSaveData
            {
                LocalisedChoiceTexts = new List<LocalisedDialogueData>()
            };
            
            Choices.Add(saveData);
        }
    }
/// <summary>
/// draws base function and creates a singular outport port that can be connected to input port
/// </summary>
    public override void Draw()
    {
        base.Draw();
        foreach (ChoiceSaveData choice in Choices)
        {
            Port choicePort = this.CreatePort("Next Dialogue");
            choicePort.userData = choice;
            outputContainer.Add(choicePort);
        }

        RefreshExpandedState();
    }
}