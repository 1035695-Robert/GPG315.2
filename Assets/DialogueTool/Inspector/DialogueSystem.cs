using System;
using Dialogue_System.Enumerators;
using UnityEngine;

namespace DialogueTool.Inspector
{
    public class DialogueSystem : MonoBehaviour
    {
        public Scene scene;
        [HideInInspector] public int LanguageIndex;


        void Start()
        {
            Debug.Log(LanguageIndex);
            int zeroBaseIndex = LanguageIndex - 1;
            for (int i = 0; i < scene.DialogueList.Count; i++)
            {
                var charName = scene.DialogueList[i].Name;
                var text = scene.DialogueList[i].DialogueText;
                if (scene.DialogueList[i].Type == DialogueType.MultiChoice)
                {
                    scene.DialogueList[i].Choices.ForEach(choice => Debug.Log(choice.LocalisedChoiceTexts[zeroBaseIndex].Language));
                }
                if (zeroBaseIndex >= 0 && zeroBaseIndex < text.Count)
                {
                    Debug.Log($"{charName}:{text[zeroBaseIndex].Text}");
                }
            }
        }
    }
}