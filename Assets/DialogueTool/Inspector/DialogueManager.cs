using System.Collections.Generic;
using UnityEngine;

namespace DialogueTool.Inspector
{
    public class DialogueManager
    {
        private static int _index;
        public static string CurrentLanguage { get; private set; } = "English";

        
        
        public static void DisplayDialogue(Scene data)
        {
            var (charName, conversation) = NextLine(data);
            Debug.Log($"{charName} : {conversation}");
        }

        /// <summary>
        /// use of a tuple to return two tpyes of string data back
        /// this allows allows the line to be read
        /// only check if there is a match with dialogue and will return values. this will break out of the loop as well. 
        /// </summary>
        /// <param name="data"></param>
        private static (string name, string conversation) NextLine(Scene data)
        {
            for (int i = 0; i < data.DialogueList.Count; i++)
            {
                if (i == _index)
                {
                    string name = data.DialogueList[i].Name;
                    string conversation =GetLocalisatedText(data.DialogueList[i].DialogueText, CurrentLanguage);
                    _index++;
                    Debug.Log(conversation + name + "test");
                    return (name, conversation);
                }
            }

            Debug.Log("nothing");
            return (null, null);
        }

        /// <summary>
        /// checks what language is in the scene this will allow.
        /// </summary>
        private static string GetLocalisatedText(List<LocalisedDialogueData> list,  string language)
        {
            if(list == null || list.Count == 0) return string.Empty;

            var entry = list.Find(x => x.Language == language);
            if(entry != null && !string.IsNullOrEmpty(entry.Text))
                return entry.Text;
            
            return list[0].Text ?? string.Empty;
        }
    }
}