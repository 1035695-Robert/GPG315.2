using System;
using Dialogue_System.Elements;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;
namespace Dialogue_System.ElementUtility
{
    using Elements;

    internal static class DialogueElementUtility
    {
        /// <summary>
        /// most of there elements are created based off indie wafflus videos as it simplifies the coding for creating new Elements
        /// </summary>
       
        public static Button CreateButton(string text, Action onClick = null)
        {
            Button button = new Button(onClick)
            {
                text = text
            };
            return button;
        }
        
        public static Port CreatePort(this DialogueNode node, string portName = "",
            Orientation orientation = Orientation.Horizontal, Direction direction = Direction.Output,
            Port.Capacity capacity = Port.Capacity.Single)
        {
            Port port = node.InstantiatePort(orientation, direction, capacity, typeof(bool));
            port.portName = portName;
            return port;
        }

        public static Foldout CreateFoldout(string title, bool Collapsed = false)
        {
            Foldout foldout = new Foldout
            {
                text = title,
                value = Collapsed
            };
            return foldout;
        }

        public static TextField CreateTextField(string value = null,
            EventCallback<ChangeEvent<string>> onValueChange = null)
        {
            TextField textField = new TextField()
            {
                value = value,
            };
            if (onValueChange != null)
            {
                textField.RegisterValueChangedCallback(onValueChange);
            }

            return textField;
        }

        public static TextField CreateTextArea(string value = null,
            EventCallback<ChangeEvent<string>> onValueChange = null)
        {
            TextField textArea = CreateTextField(value, onValueChange);
            textArea.multiline = true;
            textArea.style.maxWidth = 300;

            return textArea;
        }

        public static ObjectField CreateObjectField(Object obj = null,
            Type objectType = null, EventCallback<ChangeEvent<Object>> onValueChanged = null)
        {
            ObjectField objectField = new ObjectField()
            {
                value = obj,
                objectType = objectType ?? typeof(Object),
                allowSceneObjects = false,
            };
            if (onValueChanged != null)
            {
                objectField.RegisterValueChangedCallback(onValueChanged);
            }
            return objectField;
        }
    }
}