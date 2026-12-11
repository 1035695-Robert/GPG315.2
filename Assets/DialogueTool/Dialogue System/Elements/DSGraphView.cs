using System;
using System.Collections.Generic;
using System.Linq;
using Dialogue_System.Elements;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using Dialogue_System.Enumerators;
using Edge = UnityEditor.Experimental.GraphView.Edge;

internal class DSGraphView : GraphView
{
    private MiniMap miniMap;
    public Scene CurrentScene;

    public DSGraphView()
    {
        AddManipulators();
        AddGridBackground();
        AddMiniMap();
        AddStyle();
        AddMiniMapStyles();
        onGraphVeiwChange();
    }

    public string ActiveLanguage { get; private set; }

    
    public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
    {
        List<Port> compatiblePorts = new List<Port>();
        ports.ForEach(port =>
        {
            if (startPort == port) return;
            if (startPort.node == port.node) return;
            if (startPort.direction == port.direction) return;
            compatiblePorts.Add(port);
        });
        return compatiblePorts;
    }

    //sets up all the manipulators that allow you to interact with the graph view.
    private void AddManipulators()
    {
        SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);

        this.AddManipulator(new ContentDragger());
        this.AddManipulator(new SelectionDragger());
        this.AddManipulator(new RectangleSelector());
    }

    /// <summary>
    /// when creating a node it checks with type of node it is allowing it to call either single or multichoice child scripts of dialogue node.
    /// allowing for the correct node to be created.
    /// </summary>
    public void CreateNode(DialogueData data)
    {
        DialogueNode node = data.Type == DialogueType.SingleChoice
            ? new DialogueSingleChoice()
            : new DialogueMultipleChoice();

        node.Initialize(data, this);
        node.Draw();
        AddElement(node);
    }

    //minimap is just a feature that was added that could help navigate the tool
    private void AddMiniMap()
    {
        miniMap = new MiniMap()
        {
            anchored = false,
        };
        miniMap.SetPosition(new Rect(15, 50, 200, 200));
        Add(miniMap);
    }

    //uses the style sheet
    private void AddStyle()
    {
        StyleSheet sheet = (StyleSheet)EditorGUIUtility.Load("DSGraphViewStyle.uss");
        styleSheets.Add(sheet);
    }

    /// <summary>
    /// create a grid background
    /// </summary>
    private void AddGridBackground()
    {
        GridBackground gridBackground = new GridBackground();
        gridBackground.StretchToParentSize();
        Insert(0, gridBackground);
    }

    /// <summary>
    /// updates the visual style of the minimap
    /// this could of been added to the USS.
    /// 
    /// </summary>
    private void AddMiniMapStyles()
    {
        StyleColor backgroundColor = new StyleColor(new Color32(29, 29, 30, 255));
        StyleColor borderColour = new StyleColor(new Color32(51, 51, 51, 255));
        miniMap.style.backgroundColor = backgroundColor;
        miniMap.style.borderBottomColor = borderColour;
        miniMap.style.borderTopColor = borderColour;
        miniMap.style.borderLeftColor = borderColour;
        miniMap.style.borderRightColor = borderColour;
    }

    //stores the current scene from windows class. 
    public void SetSceneData(Scene selectedScene)
    {
        CurrentScene = selectedScene;
    }

    /// <summary>
    /// updates the graph view when certain things change.
    /// connect Nodes, delete nodes and move nodes
    /// all of these are then updated in the scene data and saved/setdirty
    /// </summary>
    private void onGraphVeiwChange()
    {
        graphViewChanged = (changes) =>
        {
            if (CurrentScene == null) return changes;
            if (changes.edgesToCreate != null)
            {
                foreach (var edge in changes.edgesToCreate)
                {
                    if (edge.input.node is DialogueNode nextNode && edge.output.userData is ChoiceSaveData choiceData)
                    {
                        choiceData.NodeId = nextNode.ID;
                    }
                }
            }

            if (changes.elementsToRemove != null)
            {
                foreach (GraphElement element in changes.elementsToRemove)
                {
                    if (element is Edge edge && edge.output.userData is ChoiceSaveData choiceData)
                    {
                        choiceData.NodeId = "";
                    }
                    else if (element is DialogueNode node)
                    {
                        CurrentScene.DialogueList.Remove(node.Data);
                    }
                }
            }

            if (changes.movedElements != null)
            {
                foreach (GraphElement element in changes.movedElements)
                {
                    if (element is DialogueNode node)
                    {
                        node.Data.Position = node.GetPosition().position;
                    }
                }
            }

            EditorUtility.SetDirty(CurrentScene);
            return changes;
        };
    }

    /// <summary>
    /// saves any changes useing set dirty.
    /// </summary>
    public void SaveChanges()
    {
        if (CurrentScene != null)
            EditorUtility.SetDirty(CurrentScene);
    }

    /// <summary>
    /// deletes current scene and any elements that were displayed
    /// </summary>
    public void ClearGraph()
    {
        CurrentScene = null;
        DeleteElements(graphElements.ToList());
    }

    /// <summary>
    /// loads all the connections using Node IDs that are stored in each dialogue data list in scene,
    /// this allows all nodes to be reconnected to the correct nodes in order.
    /// </summary>
    public void LoadConnections()
    {
        List<DialogueNode> allNodes = nodes.ToList().OfType<DialogueNode>().ToList();
        Dictionary<string, DialogueNode> nodeLookup = allNodes.ToDictionary(node => node.ID);
        foreach (DialogueNode node in allNodes)
        {
            foreach (Port outputPort in node.outputContainer.Children().OfType<Port>())
            {
                if (outputPort.userData is ChoiceSaveData choiceData && !string.IsNullOrEmpty(choiceData.NodeId))
                {
                    if (nodeLookup.TryGetValue(choiceData.NodeId, out DialogueNode nextNode))
                    {
                        Port input = nextNode.inputContainer.Children().OfType<Port>().FirstOrDefault();


                        if (input != null)
                        {
                            Edge edge = outputPort.ConnectTo(input);
                            AddElement(edge);
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// updates the active language.
    ///then for each graph element [node] it will update the selected language 
    /// </summary>
    public void SwitchLanguage(string languageKey)
    {
        ActiveLanguage = languageKey;
        graphElements.ForEach(element =>
        {
            if (element is DialogueNode node)
            {
                node.SwitchLanguage(ActiveLanguage);
            }
        });
    }

    public Func<List<string>> GetLanguagesCallback;

    /// <summary>
    /// requesting a list of languages
    /// and filters out every language besides all
    /// </summary>
    public List<string> GetAllLanguages()
    {
        var languages = GetLanguagesCallback?.Invoke();
        if (languages == null) return new List<string>();

        return languages.FindAll(lang => !string.IsNullOrWhiteSpace(lang) && lang != "All");
    }
}