using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEditor.Toolbars;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;


internal partial class DialogueWindow
{
    TextField selectableLabel;
    private bool isCharacterListCreated;

    /// <summary>
    /// creates the top header of the scene column this also adds the PLUS icon using unity's built in icon content.
    /// only the PLUS icon only adds the Scene which might change to be the whole header to make it more accessible.
    /// </summary>
    /// <returns></returns>
    
    private VisualElement SceneHeader()
    {
        var sceneRow = new VisualElement();
        sceneRow.AddToClassList("column-header");

        sceneRow.Add(new Label
        {
            text = "Add Scene", style =
            {
                flexGrow = 1,
                marginLeft = 4,
                unityTextAlign = TextAnchor.MiddleLeft
            }
        });
        var toolbarButton = new EditorToolbarButton(() => AddScene())
        {
            iconImage = EditorGUIUtility.IconContent("d_Toolbar Plus").image as Texture2D,
        };
        toolbarButton.AddToClassList("header-buttons");
        sceneRow.Add(toolbarButton);
        return sceneRow;
    }
    /// <summary>
    /// creating the list is setting up the full column synced each scene added to the MasterDialogue
    /// </summary>
    /// <returns></returns>

    private ListView CreateSceneList()
    {
        _sceneListView = new ListView
        {
            reorderable = true,

            itemsSource = masterDialogueDataObject != null ? masterDialogueDataObject.sceneData : new List<Scene>(),
            fixedItemHeight = 24,
            makeItem = () =>
            {
                var label = new Label()
                {
                    style =
                    {
                        unityTextAlign = TextAnchor.MiddleLeft,
                        marginLeft = 4,
                    }
                };
                return label;
            },
            bindItem = (element, index) =>
            {
                var label = element as Label;
                if (index < masterDialogueDataObject.sceneData.Count &&
                    masterDialogueDataObject.sceneData[index] != null)
                {
                    var scene = masterDialogueDataObject.sceneData[index];
                  
                    label.text = string.IsNullOrEmpty(masterDialogueDataObject.sceneData[index].SceneName)
                        ? $"Scene {index+1}"
                        : masterDialogueDataObject.sceneData[index].SceneName;
                }
            }
        };

        _sceneListView.selectionChanged += OnSelection;

        return _sceneListView;
    }
    

/// <summary>
/// Selects the scene you want to work on
/// this will update/refresh both Graph and Character Lists
/// </summary>
/// <param name="scenes"></param>
    private void OnSelection(IEnumerable<object> scenes)
    {
        var selectedScene = scenes?.OfType<Scene>().FirstOrDefault();
        if (selectedScene == null)
        {
            _selectedScene = null;
            _graphView?.ClearGraph();
            _charListView.style.display = DisplayStyle.None;
            return;
        }

        _selectedScene = selectedScene;
        
        RefreshCharacter();
        RefreshGraph();
    }

/// <summary>
/// Adds an item to the List then selects the item.
/// ImportAsset will create the child scriptable objects in the assets folder to masterDialogueData object.
/// rebuilds the list every time it added then selects the new selected scene so you can edit it straight away
/// </summary>
    private void AddScene()
    {
        if (masterDialogueDataObject == null) return;
        
        var newScene = CreateInstance<Scene>();
        string defaultName = "Scene" + (masterDialogueDataObject.sceneData.Count + 1);
        newScene.name = defaultName;
        newScene.Initialize(defaultName, masterDialogueDataObject);
        
        AssetDatabase.AddObjectToAsset(newScene, masterDialogueDataObject);
        masterDialogueDataObject.sceneData.Add(newScene);
        
        
        
        EditorUtility.SetDirty(masterDialogueDataObject);
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(AssetDatabase.GetAssetPath(masterDialogueDataObject));
        
        _sceneListView.Rebuild();

        _selectedScene = newScene;


        int index = masterDialogueDataObject.sceneData.Count - 1;
        _sceneListView.SetSelection(new int[] { index });
    }
}