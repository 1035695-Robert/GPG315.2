using System.Collections.Generic;
using Dialogue_System.Elements;
using Dialogue_System.ElementUtility;
using Dialogue_System.Enumerators;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

internal class DialogueSingleChoice : DialogueNode
{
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