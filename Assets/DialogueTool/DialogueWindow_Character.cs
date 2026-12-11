using System;
using System.Collections.Generic;
using System.Linq;
using Dialogue_System.Elements;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Toolbars;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.Experimental.Audio;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using PopupWindow = UnityEditor.PopupWindow;
using Dialogue_System.Enumerators;
using UnityEngine.Rendering;

internal partial class DialogueWindow
{
    EditorToolbarButton addCharacterButton;
    private TextField textName;
    private ColorField colourField;
    /// <summary>
    /// creates the top header of the Character column this also adds the PLUS icon using unity's built in icon content.
    /// only the PLUS icon only adds the Character which might change to be the whole header to make it more accessible.
    /// </summary>
    private VisualElement CharacterHeader()
    {
        var charRow = new VisualElement();
        charRow.AddToClassList("column-header");
        charRow.Add(new Label
        {
            text = "Add Character",
            style =
            {
                flexGrow = 1,
                marginLeft = 4,
                unityTextAlign = TextAnchor.MiddleLeft
            }
        });

        addCharacterButton = new EditorToolbarButton(() => AddCharacter())
        {
            iconImage = EditorGUIUtility.IconContent("d_Toolbar Plus").image as Texture2D,
        };

//uses the USS for the style that is used for both character and scene
        addCharacterButton.AddToClassList("header-buttons");
        charRow.Add(addCharacterButton);
        return charRow;
    }

 
/// <summary>
/// character list is a bit more complex than the scene listview.
/// make item creates a containter that holds several elements this includes textfield, colourfield, button,and objectfield for sprites/texture2d
/// bindItem binds events to each element allowing it to check conditions are met for an event to be called updating all visuals and data across the whole tool.
/// example is name field: a text field that checks if theres a name or is empty which prevents the user from adding dialogue and also updates the data for the object
/// additionally it automatically updates when finished and refreshs majority of the window to update this across the system.
/// </summary>

    private ListView CreateCharacterList()
    {
        _charListView = new ListView
        {
            reorderable = true,
            virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,

            makeItem = () =>
            {
                var charDropdown = new Foldout()
                {
                    name = "char-dropdown",
                    text = "New Character",
                    value = false
                };

                var nameContainer = new VisualElement
                {
                    style =
                    {
                        flexDirection = FlexDirection.Row
                    }
                };
                nameContainer.Add(new Label { text = "Name", style = { unityTextAlign = TextAnchor.MiddleLeft } });

                var headerName = new TextField
                {
                    name = "character-name-field",

                    style =
                    {
                        flexDirection = FlexDirection.RowReverse,
                        flexGrow = 1,
                        marginRight = 4,
                        alignContent = Align.FlexStart
                    },
                };

                nameContainer.Add(headerName);
                charDropdown.Add(nameContainer);

                colourField = new ColorField
                {
                    name = "character-colour-field",
                    value = Color.white,
                };

                charDropdown.Add(colourField);
                var spriteSheetField = new ObjectField("Sprite Sheet")
                {
                    name = "character-spritesheet-field",
                    objectType = typeof(Texture2D),
                    allowSceneObjects = false,
                    style =
                    {
                        flexDirection = FlexDirection.Column,
                        flexGrow = 1,
                        marginRight = 4,
                        alignContent = Align.FlexStart
                    },
                };


                charDropdown.Add(spriteSheetField);

                var addNode = (new Button()
                {
                    name = "add-node",
                    text = "Add Dialogue",
                    style =
                    {
                        height = 25,
                        alignContent = Align.Center
                    }
                });

                charDropdown.Add(addNode);

                
                //Adds a tooltip for users to know they have to name the character before they can add a dialogue node
                headerName.RegisterValueChangedCallback(evt =>
                {
                    bool isValid = !string.IsNullOrEmpty(evt.newValue);
                    addNode.SetEnabled(isValid);
                    addNode.tooltip = isValid ? "" : "add name before creating Dialogue node";

                });
                return charDropdown;
            },

            bindItem = (element, index) =>
            {
                var foldout = element.Q<Foldout>("char-dropdown");
                var textField = element.Q<TextField>("character-name-field");
                var colour = element.Q<ColorField>("character-colour-field");
                var sprite = element.Q<ObjectField>("character-spritesheet-field");
                var button = element.Q<Button>("add-node");


                if (index < _selectedScene.CharacterList.Count && _selectedScene.CharacterList[index] != null)
                {
                    var character = _selectedScene.CharacterList[index];

                    foldout.text = string.IsNullOrEmpty(character.Name)
                        ? "Character"
                        : character.Name;

                    if (foldout.userData is IManipulator oldManipulator)
                    {
                        foldout.RemoveManipulator(oldManipulator);
                    }
                    var newManipulator = CharacterSettings(character);
                    foldout.AddManipulator(newManipulator);
                    foldout.userData = newManipulator;

                    //-- name binding--
                    if (textField.userData is EventCallback<FocusOutEvent> oldName)
                    {
                        textField.UnregisterCallback(oldName);
                        textField.userData = null;
                    }

                    EventCallback<FocusOutEvent> newName = (evt) =>
                    {
                        if (textField.value == character.Name) return;
                        if (_selectedScene?.DialogueList == null) return;
                        foreach (var data in _selectedScene.DialogueList)
                        {
                            if (data.CharacterID != character.ID) continue;
                            data.Name = textField.value;
                        }

                        character.Name = textField.value;
                        foldout.text = string.IsNullOrWhiteSpace(textField.value) ? "Character" : textField.value;
                        RefreshDialogueGraph();
                    };

                    textField.RegisterCallback(newName);
                    textField.userData = newName;
                    textField.SetValueWithoutNotify(character.Name);

                    bool hasName = !string.IsNullOrEmpty(character.Name);
                    button.SetEnabled(hasName);
                    button.tooltip = hasName ? "" : "add name before creating Dialogue node";

                    // --colour Binding--
                    if (colour.userData is EventCallback < ChangeEvent<Color>> oldColour)
                    {
                        colour.UnregisterCallback(oldColour);
                        colour.userData = null;
                    }

                    bool isWaitForClose = false;
                    EventCallback<ChangeEvent<Color>> OnColourChange = (evt) =>
                    {
                        if (colour.value == character.Colour) return;

                        character.Colour = evt.newValue;

                        if (isWaitForClose) return;
                        isWaitForClose = true;

                        EditorApplication.CallbackFunction waitForColourClose = null;
                        waitForColourClose = () =>
                        {
                            if (focusedWindow != null && focusedWindow.GetType().Name == "ColorPicker")
                                return;
                            EditorApplication.update -= waitForColourClose;
                            isWaitForClose = false;

                            if (_selectedScene?.DialogueList == null) return;
                            foreach (var data in _selectedScene.DialogueList)
                            {
                                if (data.CharacterID != character.ID) continue;
                                data.Colour = colour.value;
                            }

                            RefreshDialogueGraph();
                        };

                        EditorApplication.update += waitForColourClose;
                    };

                    colour.RegisterCallback(OnColourChange);
                    colour.userData = OnColourChange;
                    colour.SetValueWithoutNotify(character.Colour);

                    if (sprite.userData is EventCallback<ChangeEvent<UnityEngine.Object>> oldSprite)
                    {
                        sprite.UnregisterCallback(oldSprite);
                        sprite.userData = null;
                    }

                    sprite.SetValueWithoutNotify(character.Profiles);

                    EventCallback<ChangeEvent<UnityEngine.Object>> newSprite = (evt) =>
                    {
                        var tex = evt.newValue as Texture2D;
                        if (sprite.value == character.Profiles) return;

                        character.Profiles = tex;
                        character.SetSprites();

                        var defaultSprite = (character.CharacterSprites != null && character.CharacterSprites.Count > 0)
                            ? character.CharacterSprites[0]
                            : null;

                        if (_selectedScene?.DialogueList == null) return;
                        foreach (var data in _selectedScene.DialogueList)
                        {
                            if (data.CharacterID != character.ID) continue;
                            data.CharacterSprite = defaultSprite;
                        }
//make sure the right refresh graph function is called as it breaks if you call the wrong one.
                        RefreshDialogueGraph();
                    };

                    sprite.RegisterValueChangedCallback(newSprite);
                    sprite.userData = newSprite;

                    if (button.userData is Action oldClick)
                    {
                        button.clicked -= oldClick;
                        button.userData = null;
                    }

                    Action onClick = () => ShowDropdownNodeTypes(button, index);
                    button.clicked += onClick;
                    button.userData = onClick;
                }
            }
        };

        if (_selectedScene == null)
        {
            _charListView.style.display = DisplayStyle.None;
            return _charListView;
        }

        _charListView.itemsSource = _selectedScene.CharacterList;
        _charListView.style.display = DisplayStyle.Flex;

        return _charListView;
    }

/// <summary>
/// this is called from the button press to add new Dialogue based on the Character.
/// this gives the user two options of dialogue: singleChoice or MultiChoice.
/// most of the style was trying to get the text centered in the panels but it was buggy trying to use USS.
/// each button will send the graph a type of dialogue to register a new node based on that.
/// </summary>
    private void ShowDropdownNodeTypes(VisualElement button, int index)
    {
        var menu = new GenericDropdownMenu();
        menu.AddItem("New Dialogue", false, () => ActivateNode(index, DialogueType.SingleChoice));
        menu.AddItem("New Choices Dialogue", false, () => ActivateNode(index, DialogueType.MultiChoice));
        menu.DropDown(button.worldBound, button, true, true);
        menu.contentContainer.Query<Label>().ForEach(label =>
        {
            label.style.unityTextAlign = TextAnchor.MiddleCenter;
            label.style.width = Length.Percent(100);
            label.style.flexGrow = 1;
            label.style.marginLeft = 0;
            label.style.marginRight = 0;
            label.style.marginBottom = 0;
            label.style.marginTop = 0;


            if (label.parent != null)
            {
                label.parent.style.width = Length.Percent(100);
                label.parent.style.flexGrow = 1;
                label.parent.style.justifyContent = Justify.Center;
            }
        });
        menu.contentContainer.Query<VisualElement>(classes: "unity-base-dropdown__checkmark").ForEach(cm => { });
    }

    /// <summary>
    /// using menuManipulator allows me to create a right click feature that allows you to select a delete button in a menu
    /// </summary>

    private IManipulator CharacterSettings(CharacterData character)
    {
        CharacterData targetChar = character;
        ContextualMenuManipulator contextualMenuManipulator =
            new ContextualMenuManipulator(menuEvent =>
                menuEvent.menu.AppendAction("Delete", action => DeleteCharacter(targetChar))
            );
        return contextualMenuManipulator;
    }
    ///from the character setting you can call the deletion from the manipulator and delete the character from the data and from the window display
    private void DeleteCharacter(CharacterData targetChar)
    {
        _selectedScene.CharacterList.Remove(targetChar);
        RefreshCharacter();
    }

/// <summary>
/// checks what scene is selected and adds a new characterdata allowing the refresh to read new data that has been added as well as adding it the the viewList for characters
/// </summary>
    private void AddCharacter()
    {
        if (_selectedScene == null) return;

        _selectedScene.CharacterList.Add(new CharacterData());

        RefreshCharacter();

        int index = _selectedScene.CharacterList.Count - 1;
        _charListView.selectedIndex = index;
        _charListView.ScrollToItem(index);
    }

/// <summary>
/// when ever a condition is met the list will always be updated allowing for consistency with the use of the tool
/// places this is called from are usually when character is updated or when new scene is selected
/// checking if it should display anything is important as you dont want users to add a character to no scene this could break the tool
/// </summary>
    private void RefreshCharacter()
    {
        if (_selectedScene == null) return;

        _selectedScene.CharacterList ??= new List<CharacterData>();
        _charListView.itemsSource = _selectedScene.CharacterList;
        _charListView.style.display = DisplayStyle.Flex;
        _charListView.Rebuild();
    }
}