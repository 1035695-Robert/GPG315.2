using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEditor.Callbacks;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UIElements;

internal partial class DialogueWindow : EditorWindow
{
    private VisualElement _sceneColumn;
    private VisualElement _graphColumn;
    private VisualElement _charColumn;
    private Toolbar _tools;

    private ListView _sceneListView;
    private ListView _charListView;

    private TwoPaneSplitView _rightSplitView;
    private VisualElement _scene;

    private TwoPaneSplitView _leftSplitView;

    private DSGraphView _graphView;

    [FormerlySerializedAs("masterDialogueObject")] [SerializeField]
    private MasterDialogueData masterDialogueDataObject;

    private SerializedObject _serializedObject;

    private Scene _selectedScene;


    /// when asset is open it finds the Main Data for that object and opens up the Window 
    /// Sets scene Dirty (Saves Data) allowing the window to be closed and opened and restores data 
    ///
    [OnOpenAsset]
    public static bool OnOpenAsset(int instanceID, int line)
    {
        MasterDialogueData asset = EditorUtility.InstanceIDToObject(instanceID) as MasterDialogueData;

        if (asset is MasterDialogueData dialogue)
        {
            var window = GetWindow<DialogueWindow>("Dialogue");
            window.ShowWindow(dialogue);

            EditorUtility.SetDirty(asset);
            window.Focus();
            return true;
        }

        return false;
    }

    //sets the main asset data as a variable and then Building out the Items to add to the lists
    private void ShowWindow(MasterDialogueData asset)
    {
        masterDialogueDataObject = asset;
        _selectedScene = null;
        _graphView?.ClearGraph();

        if (_sceneListView != null && masterDialogueDataObject != null)
        {
            _sceneListView.itemsSource = masterDialogueDataObject.sceneData;
            _sceneListView.RefreshItems();
        }

        DisplayLanguages();
        SelectLanguage();
    }

    ///the starting point after the data is loaded
    ///it sets up the style sheet to call the USS instead of adding style to every element
    /// the use of split panel view allows me to slice up the window into thirds
    /// after the columns are set up it will start generating the toolbar and each column.
    public void CreateGUI()
    {
        StyleSheet sheet = (StyleSheet)EditorGUIUtility.Load("DialogueUIVisualElements.uss");
        rootVisualElement.styleSheets.Add(sheet);
        _leftSplitView = new TwoPaneSplitView
        {
            fixedPaneIndex = 0,
            fixedPaneInitialDimension = 150,
            orientation = TwoPaneSplitViewOrientation.Horizontal
        };
        _leftSplitView.style.flexGrow = 1;
        _rightSplitView = new TwoPaneSplitView
        {
            fixedPaneIndex = 0,
            fixedPaneInitialDimension = 200,
            orientation = TwoPaneSplitViewOrientation.Horizontal
        };
        _rightSplitView.style.flexGrow = 1;

        CreateToolBar();
        CreateColumns();
    }


    //this just sets up and calls all functions within the language partial script
    private void CreateToolBar()
    {
        _tools = new Toolbar();

        CreateNewLanguageMenuPopup();
        LanguageDropDown();

        CreateSaveButton();
    }

    /// <summary>
    /// the save button was originally going to allow users to press save and it would save the data to either json files or to the scriptable object
    ///but wasnt implemented due to time constraint this was left in as it could be implemented later on.
    /// </summary>
    private void CreateSaveButton()
    {
        var saveButton = new ToolbarButton
        {
            text = "save",
            style =
            {
                justifyContent = Justify.FlexEnd,
                alignItems = Align.Center,
                marginLeft = StyleKeyword.Auto,
                width = 100
            }
        };
        _tools.Add(saveButton);
    }

/// <summary>
/// creating to columns call functions within their designated partial classes allowing this to be more organised with coding
/// creates the visual element for each columm allows the other elements be connected easily before being added to twopanesplitview
/// right splitview is added to left split view giving the 3 column effect. with the rest of lists be added in addition to the graph view.
/// </summary>
    private void CreateColumns()
    {
        _sceneColumn = new VisualElement { style = { minWidth = 150, flexGrow = 1 } };
        _graphColumn = new VisualElement { style = { minWidth = 500, flexGrow = 1 } };
        _charColumn = new VisualElement() { style = { minWidth = 200, flexGrow = 1 } };

        _sceneColumn.Add(SceneHeader());
        _sceneColumn.Add(CreateSceneList());

        _charColumn.Add(CharacterHeader());
        _charColumn.Add(CreateCharacterList());


        AddGraph();
        _leftSplitView.Add(_sceneColumn);

        _rightSplitView.Add(_charColumn);
        _rightSplitView.Add(_graphColumn);

        _leftSplitView.Add(_rightSplitView);

        rootVisualElement.Add(_leftSplitView);

        rootVisualElement.Add(_popupOverlay);
    }
}