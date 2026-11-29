using System.Collections.Generic;
using DialogueSystem.Elements;
using DialogueSystem.ElementUtility;
using DialogueSystem.Enumerators;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

internal class DialogueMultipleChoice : DialogueNode
{
    private readonly Dictionary<ChoiceSaveData, TextField> _choiceTextField =
        new Dictionary<ChoiceSaveData, TextField>();

    public override void Initialize(DialogueData data, DSGraphView graphView)
    {
        base.Initialize(data, graphView);
        DialogueType = DialogueType.MultiChoice;
        if (Choices.Count == 0)
        {
            Choices.Add(CreateNewChoiceData());
        }
    }

    private ChoiceSaveData CreateNewChoiceData()
    {
        return new ChoiceSaveData
        {
            LocalisedChoiceTexts = new List<LocalisedDialogueData>
            {
                new LocalisedDialogueData
                {
                    Language = GraphView.ActiveLanguage,
                    Text = "new Choice"
                }
            }
        };
    }

    public override void Draw()
    {
        _choiceTextField.Clear();
        base.Draw();

        Button addChoiceButton = DialogueElementUtility.CreateButton("Add Choice", () =>
        {
            ChoiceSaveData choiceData = CreateNewChoiceData();
            Choices.Add(choiceData);

            Port choicePort = CreateChoicePort(choiceData);
            outputContainer.Add(choicePort);
        });

        TextContainer.Add(addChoiceButton);

        foreach (ChoiceSaveData choice in Choices)
        {
            Port choicePort = CreateChoicePort(choice);
            outputContainer.Add(choicePort);
        }

        RefreshExpandedState();
    }

    private Port CreateChoicePort(object userdata)
    {
        Port choicePort = this.CreatePort();
        choicePort.userData = userdata;
        ChoiceSaveData choiceData = (ChoiceSaveData)userdata;
        Button deleteChoiceButton = DialogueElementUtility.CreateButton("X", () =>
        {
            if (Choices.Count == 1) return;
            if (choicePort.connected)
            {
                GraphView.DeleteElements(choicePort.connections);
            }

            Choices.Remove(choiceData);
            _choiceTextField.Remove(choiceData);
            outputContainer.Remove(choicePort);
            GraphView.SaveChanges();
        });
        choiceData.LocalisedChoiceTexts ??= new List<LocalisedDialogueData>();
        var entry = GetOrCreateEntry(choiceData.LocalisedChoiceTexts, _currentLanguage);
        string currentText = string.IsNullOrEmpty(entry.Text) ? "new Choice" : entry.Text;


        TextField choiceText =
            DialogueElementUtility.CreateTextField(currentText, evt =>
            {
                GetOrCreateEntry(choiceData.LocalisedChoiceTexts, _currentLanguage).Text = evt.newValue;
            });
        
        _choiceTextField[choiceData] = choiceText;
        
        choicePort.Add(deleteChoiceButton);
        choicePort.Add(choiceText);
        return choicePort;
    }
}