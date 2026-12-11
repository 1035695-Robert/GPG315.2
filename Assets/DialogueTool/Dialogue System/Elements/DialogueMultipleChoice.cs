using System.Collections.Generic;
using Dialogue_System.Elements;
using Dialogue_System.ElementUtility;
using Dialogue_System.Enumerators;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

internal class DialogueMultipleChoice : DialogueNode
{
    private readonly Dictionary<ChoiceSaveData, VisualElement> _choiceFieldContainer =
        new Dictionary<ChoiceSaveData, VisualElement>();

    /// <summary>
    /// sets the type to multichoice and creates a choice data for the dialogue node 
    /// </summary>
    public override void Initialize(DialogueData data, DSGraphView graphView)
    {
        base.Initialize(data, graphView);
        DialogueType = DialogueType.MultiChoice;
        if (Choices.Count == 0)
        {
            Choices.Add(CreateNewChoiceData());
        }
    }
/// <summary>
/// creates and returns a new choice to the choicedata.
/// also checks what language is selected allowing customisation of what the choice text would be alocated.
/// </summary>
    private ChoiceSaveData CreateNewChoiceData()
    {
        var choice = new ChoiceSaveData
        {
            LocalisedChoiceTexts = new List<LocalisedDialogueData>()
        };
        foreach (var language in GraphView.GetAllLanguages())
        {
            choice.LocalisedChoiceTexts.Add(new LocalisedDialogueData
            {
                Language = language,
                Text = "New Choice"
            });
        }

        return choice;
    }
//updates each choicefields language.
    public override void SwitchLanguage(string newLanguage)
    {
        base.SwitchLanguage(newLanguage);
        foreach (var choice in _choiceFieldContainer)
        {
            RefreshChoiceFields(choice.Key, choice.Value);
        }
    }


    /// <summary>
    /// creates a button that allows users to add more choices to the dialogue
    /// this will also add more output ports that can be connected to input ports.
    /// </summary>
    public override void Draw()
    {
        _choiceFieldContainer.Clear();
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
    /// <summary>
    /// for each port it will create a port/ labeling based on userdata for that set port.
    /// this allows for each port to be updated of the naming for the choices text
    /// </summary>
    private Port CreateChoicePort(object userdata)
    {
        Port choicePort = this.CreatePort();
        choicePort.userData = userdata;
        choicePort.style.height = StyleKeyword.Auto;
        choicePort.style.minHeight = 24;
        choicePort.style.alignItems = Align.FlexStart;
        choicePort.style.paddingTop = 4;
        choicePort.style.paddingBottom = 4;
        
        ChoiceSaveData choiceData = (ChoiceSaveData)userdata;
       
        Button deleteChoiceButton = DialogueElementUtility.CreateButton("X", () =>
        {
            if (Choices.Count == 1) return;
            if (choicePort.connected)
            {
                GraphView.DeleteElements(choicePort.connections);
            }

            Choices.Remove(choiceData);
            _choiceFieldContainer.Remove(choiceData);
            outputContainer.Remove(choicePort);
            GraphView.SaveChanges();
        });
        
       VisualElement fieldContainer = new VisualElement();

        _choiceFieldContainer[choiceData] = fieldContainer;

        RefreshChoiceFields(choiceData, fieldContainer);
        choicePort.Add(deleteChoiceButton);
        choicePort.Add(fieldContainer);
        return choicePort;
    }
    
    
/// <summary>
/// updates and refreshes fields when needed
/// this could be when languages change and will update the textfields similarly to dialogue text fields 
/// </summary>
    private void RefreshChoiceFields(ChoiceSaveData choiceKey, VisualElement container)
    {
        container.Clear();
        choiceKey.LocalisedChoiceTexts ??= new List<LocalisedDialogueData>();

        List<string> allLanguages = GraphView.GetAllLanguages();

       
        if (string.IsNullOrWhiteSpace(_currentLanguage) || allLanguages.Count == 0)
        {
            HelpBox warningbox = new HelpBox();
            warningbox.style.maxWidth = 220;
            var label = warningbox.Q<Label>("unity-help-box__label");
            if (label != null)
            {
                label.style.whiteSpace = WhiteSpace.Normal;
                label.style.flexShrink = 1;
            }

            container.Add(warningbox);
            return;
        }

        foreach ( string language in  allLanguages)
        {
            var entry = GetOrCreateEntry(choiceKey.LocalisedChoiceTexts, language);
            if (entry != null && string.IsNullOrWhiteSpace(entry.Text))
            {
                entry.Text = "new Choice";
            }
        }
        
        
        List<string> languageToShow = _currentLanguage == "All"
            ? GraphView.GetAllLanguages()
            : new List<string> { _currentLanguage };


        VisualElement targetParent = container;

        if (_currentLanguage == "All")
        {
            Foldout choiceFoldout = DialogueElementUtility.CreateFoldout("All Languages");
            container.Add(choiceFoldout);
            targetParent = choiceFoldout;
        }

        foreach (string language in languageToShow)
        {
            var entry = GetOrCreateEntry(choiceKey.LocalisedChoiceTexts, language);
            if (entry == null) continue;
            
            TextField choiceText = DialogueElementUtility.CreateTextField(entry.Text,
                evt => { GetOrCreateEntry(choiceKey.LocalisedChoiceTexts, language).Text = evt.newValue; });
            if (_currentLanguage == "All")
            {
                choiceText.label = language;
            }

            targetParent.Add(choiceText);
        }
    }
}