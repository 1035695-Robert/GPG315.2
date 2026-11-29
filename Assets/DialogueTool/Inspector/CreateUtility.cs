using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class CreateUtility : MonoBehaviour
{
//help from "VR with Andrew' video on "A Custom Prefab Hierarchy Menu in Unity"
//creates a gameobject that attaches the dialogueScript this allows it to use the dialogue
    public static void CreateObject(string objectName, params Type[] type)
    {
        GameObject newObject = ObjectFactory.CreateGameObject(objectName, type);
        Place(newObject);
    }

    private static void Place(GameObject newObject)
    {
        SceneView lastView = SceneView.lastActiveSceneView;
        newObject.transform.position = lastView ? lastView.pivot : Vector3.zero;
        
        //make sure we place the object in the proper scene with relevant name
        StageUtility.PlaceGameObjectInCurrentStage(newObject);
        GameObjectUtility.EnsureUniqueNameForSibling(newObject);
        
        //record undo, and select
        Undo.RegisterCreatedObjectUndo(newObject, "Create " + newObject.name);
        Selection.activeObject = newObject;
    }
}
