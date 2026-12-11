using System;
using System.Collections.Generic;
using Dialogue_System.Enumerators;
using UnityEngine;

namespace DialogueTool.Inspector
{
    public class DialogueSystem : MonoBehaviour
    {
        public Scene scene;
        [HideInInspector] public int LanguageIndex;

        private Dictionary<string, DialogueData> _nodeLookup = new Dictionary<string, DialogueData>();
        private DialogueData _currentNode;

        /// <summary>
        /// to test it workin:
        /// when unity runtime starts  it will find the first item on the list and debug the first information.
        /// </summary>
        void Start()
        {
            if (scene == null || scene.DialogueList == null || scene.DialogueList.Count <= 0) return;

            _nodeLookup.Clear();
            foreach (var node in scene.DialogueList)
            {
                if (!string.IsNullOrEmpty(node.ID))
                {
                    _nodeLookup[node.ID] = node;
                }
            }

            ShowNode(scene.DialogueList[0]);
        }

        /// <summary>
        /// show node finds the currect dialogue node and then debugs the information.
        /// 
        ///if the dialogue node is a multichoice node it will also display each of your options
        /// </summary>
        /// <param name="node"></param>
        private void ShowNode(DialogueData node)
        {
            _currentNode = node;
            if (LanguageIndex >= 0 && LanguageIndex < node.DialogueText.Count)
            {
                string spriteName = node.CharacterSprite != null ? node.CharacterSprite.name : "no expression";
                Debug.Log($"{node.Name} (Expression: {spriteName})\n {node.DialogueText[LanguageIndex].Text}");
            }

            if (node.Type == DialogueType.MultiChoice)
            {
                for (int i = 0; i < node.Choices.Count; i++)
                {
                    var choiceText = node.Choices[i].LocalisedChoiceTexts;
                    if (LanguageIndex >= 0 && LanguageIndex < choiceText.Count)
                    {
                        Debug.Log($"choice [{i}]: {choiceText[LanguageIndex].Text}");
                    }
                }
            }
        }

        /// <summary>
        /// if it is a multichoice node you can select mutliple buttons this will identify which node should be next in the dialogue.
        /// </summary>
        public void AdvanceDialogue(int choiceIndex = 0)
        {
            if (_currentNode == null || _currentNode.Choices == null || choiceIndex >= _currentNode.Choices.Count)
            {
                _currentNode = null;
                return;
            }

            string nextNode = _currentNode.Choices[choiceIndex].NodeId;
            if (!string.IsNullOrEmpty(nextNode) && _nodeLookup.TryGetValue(nextNode, out DialogueData nextNodeData))
            {
                ShowNode(nextNodeData);
            }
            else
            {
                _currentNode = null;
            }
        }
    }
}