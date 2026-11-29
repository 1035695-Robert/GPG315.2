using DialogueTool.Inspector;
using UnityEditor;
using UnityEngine;

//allows users to add dialogue manager to hierachy without a prefab already existing
//help from "VR with Andrew' video on "A Custom Prefab Hierarchy Menu in Unity"

internal static class DialogueUIObject
{
   [MenuItem("GameObject/Managers/DialogueManager")]
   public static void CreateDialgueUI(MenuCommand menuCommand)
   {
      CreateUtility.CreateObject("DialogueManager");
   }
}
