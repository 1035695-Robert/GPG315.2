using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace DialogueTool.Inspector
{
    [CustomEditor(typeof(DialogueSystem))]
    public class DialogueSystemEditor : Editor
    {
        private SerializedProperty languageIndex;
        private string[] languages;

        private string _selectedLanguage;

        public void OnEnable()
        {
            languageIndex = serializedObject.FindProperty("LanguageIndex");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawDefaultInspector();

            DialogueSystem ds = (DialogueSystem)target;
            if (ds.scene != null && ds.scene.MasterDialogueData != null &&
                ds.scene.MasterDialogueData.languageData != null && ds.scene.MasterDialogueData.languageData.Count > 0)
            {
                var languageList = ds.scene.MasterDialogueData.languageData;
                int currentIndex = Mathf.Clamp(languageIndex.intValue, 0, languageList.Count - 1);


                if (languages == null || languages.Length != languageList.Count)
                    languages = new string[languageList.Count];
                for (int i = 0; i < languageList.Count; i++)
                    languages[i] = languageList[i].LanguageName;


                EditorGUILayout.Space();

                int newIndex = EditorGUILayout.Popup("Language", currentIndex, languages);
                if (newIndex != currentIndex)
                {
                    languageIndex.intValue = newIndex;
                    Debug.Log(languageIndex.intValue);
                    serializedObject.ApplyModifiedProperties();
                    Debug.Log(ds.LanguageIndex);
                }

                if (GUILayout.Button("Choice1"))
                {
                    ds.AdvanceDialogue(0);
                }

                if (GUILayout.Button("Choice2"))
                {
                    ds.AdvanceDialogue(1);
                }

                if (GUILayout.Button("Choice3"))
                {
                    ds.AdvanceDialogue(2);
                }
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}