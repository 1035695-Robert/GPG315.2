using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;


namespace Dialogue_System.Elements
{
    using Enumerators;
    using ElementUtility;

    [Serializable]
    internal class DialogueNode : Node
    {
        public DialogueData Data { get; set; }
        public string ID { get; set; }
        private string CharacterName { get; set; }
        public List<ChoiceSaveData> Choices { get; set; }
        public string Text { get; set; }
        public Texture2D ProfileIcon { get; set; }
        public DialogueType DialogueType { get; set; }
        public Color Colour { get; set; }

        public Sprite characterSprite { get; set; }


        protected string _currentLanguage = "Default";
        private Foldout _foldout;
        private HelpBox _warning;

        private StyleSheet _styleSheet;
        public Image ImageProfile;
        protected VisualElement TextContainer;
        protected DSGraphView GraphView;

        private DropdownField expressionSelection;

        /// <summary>
        /// creation of new nodes happens here mainly setting up the data for the dialogue data within the scene
        /// </summary>
        /// <param name="data"></param>
        /// <param name="graphView"></param>
        public virtual void Initialize(DialogueData data, DSGraphView graphView)
        {
            Data = data;
            GraphView ??= graphView;
            ID = string.IsNullOrEmpty(data.ID) ? Guid.NewGuid().ToString() : Data.ID;
            CharacterName = Data.Name;
            Colour = Data.Colour;
            DialogueType = Data.Type;
            Choices = Data.Choices ??= new List<ChoiceSaveData>();
            characterSprite = data.CharacterSprite;

            data.DialogueText ??= new List<LocalisedDialogueData>();
            SwitchLanguage(GraphView.ActiveLanguage);
            SetPosition(new Rect(Data.Position, Vector2.zero));

            elementTypeColor = Colour;
            showInMiniMap = true;
        }

//when a language is selected it checks for a match if theres no match create a localised entry for each node on screen.
//prevents all languages to generate a match.
        protected LocalisedDialogueData GetOrCreateEntry(List<LocalisedDialogueData> list, string language)
        {
            if (string.IsNullOrEmpty(language) || language == "All")
            {
                return null;
            }

            var entry = list.Find(x => x.Language == language);
            if (entry == null)
            {
                entry = new LocalisedDialogueData { Language = language, Text = "" };
                list.Add(entry);
            }

            return entry;
        }
/// <summary>
///base creation of a single node this is called from two childs inheriting from this class overrideing this function.
/// </summary>
        public virtual void Draw()
        {
            TitleContainer();
            InputContainer();
            TextFieldContainer();
        }
        /// <summary>
        /// this is the top component of the nodes. [header]
        /// adding elements like label for image character image, name, and dropdown field to have a list of names of expressions
        ///
        /// expressions are only available if the character has a registered texture2d/sprite sheet attached. to be able to view the dropdown field 
        /// </summary>
        private void TitleContainer()
        {
            VisualElement container = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    height = 70,
                    width = 300
                }
            };
            titleContainer.style.height = 70;
            titleContainer.style.width = 300;
            titleContainer.style.backgroundColor = Colour;


            var imageSlot = new Image
            {
                sprite = characterSprite,
                scaleMode = ScaleMode.ScaleToFit,
                style =
                {
                    marginTop = 10,
                    marginBottom = 10,
                    height = 50,
                    width = 50,
                    backgroundColor = Color.white
                }
            };

            container.Add(imageSlot);
            TextContainer = new VisualElement
            {
                style =
                {
                    marginTop = 5,
                    marginBottom = 5,
                    flexGrow = 1,
                }
            };

            var label = new Label
            {
                text = CharacterName,
                style =
                {
                    marginLeft = 5,
                    flexGrow = 0,
                    flexShrink = 0, alignSelf = Align.FlexStart,
                    whiteSpace = WhiteSpace.NoWrap,
                    backgroundColor = new StyleColor(new Color(0, 0, 0, 0.5f))
                }
            };
            var character = GraphView.CurrentScene?.CharacterList?.Find(x => x.ID == Data.CharacterID);

            if (character != null && character.CharacterSprites != null && character.CharacterSprites.Count > 0)
            {
                List<string> spriteNames = character.CharacterSprites.Select(sprite => sprite.name).ToList();

                int currentIndex = character.CharacterSprites.IndexOf(Data.CharacterSprite);
                if (currentIndex < 0) currentIndex = 0;

                expressionSelection = new DropdownField(spriteNames, currentIndex);

                expressionSelection.RegisterValueChangedCallback(evt =>
                {
                    int selectionIndex = expressionSelection.index;
                    if (selectionIndex >= 0 && selectionIndex < character.CharacterSprites.Count)
                    {
                        characterSprite = character.CharacterSprites[selectionIndex];
                        Data.CharacterSprite = character.CharacterSprites[selectionIndex];
                        imageSlot.sprite = characterSprite;
                    }
                });

            }

            TextContainer.Add(label);
            TextContainer.Add(expressionSelection);
            container.Add(TextContainer);



            titleContainer.Insert(1, container);
        }

        /// <summary>
        /// creating input port so that an output port can connect to.
        /// </summary>
        private void InputContainer()
        {
            Port inputPort = this.CreatePort("Dialogue Connection", Orientation.Horizontal, Direction.Input,
                Port.Capacity.Multi);
            inputContainer.Add(inputPort);
        }


        private VisualElement _dialogueContainer;

        /// <summary>
        /// this section holds where the dialogue is written.
        /// </summary>
        private void TextFieldContainer()
        {
            VisualElement customContainer = new VisualElement();
            _foldout = DialogueElementUtility.CreateFoldout("Dialogue Text");

            _dialogueContainer = new VisualElement();
            _warning = new HelpBox("Create new Language to start creating dialogue text", HelpBoxMessageType.Warning)
            {
                style =
                {
                    display = DisplayStyle.None,
                    maxWidth = 250
                }
            };
            var warningLabel = _warning.Q<Label>("unity-help-box__label");
            if (warningLabel != null)
            {
                warningLabel.style.whiteSpace = WhiteSpace.Normal;
                warningLabel.style.flexShrink = 1;
            }

            _foldout.Add(_warning);

            RefreshDialogueField();

            _foldout.Add((_dialogueContainer));
            customContainer.Add(_foldout);
            extensionContainer.Add(customContainer);
        }

        //literally switches out the old language for a new.
        public virtual void SwitchLanguage(string newLanguage)
        {
            _currentLanguage = newLanguage;
            RefreshDialogueField();
        }
        /// <summary>
        /// updates the language based on the selected language
        /// clears the old textfield out and adds the new one with the updated language text
        /// if no languages are selected it will warn the user to add or seleect a language.
        /// then it will add each language that is required based on what you select
        /// all languages adds every language with individual fold fields.
        ///
        /// any text that is typed into the fields will be recorded and saved as data within the scriptable objects.
        /// </summary>
        private void RefreshDialogueField()
        {
            if (_dialogueContainer == null)
            {
                return;
            }

            _dialogueContainer.Clear();

            if (string.IsNullOrEmpty(_currentLanguage) || _currentLanguage == "Default")
            {
                _warning.style.display = DisplayStyle.Flex;
                return;
            }

            List<string> LanguageToShow = _currentLanguage == "All"
                ? GraphView.GetAllLanguages()
                : new List<string> { _currentLanguage };

            if (LanguageToShow.Count == 0)
            {
                _warning.style.display = DisplayStyle.Flex;
                return;
            }

            foreach (var language in LanguageToShow)
            {
                var entry = GetOrCreateEntry(Data.DialogueText, language);
                string currentValue = string.IsNullOrEmpty(entry.Text) ? "add text." : entry.Text;
                TextField textField = new TextField()
                {
                    value = currentValue,
                    multiline = true,
                    verticalScrollerVisibility = ScrollerVisibility.Auto,
                    selectAllOnFocus = true,
                    doubleClickSelectsWord = true,
                    tripleClickSelectsLine = true,
                    style =
                    {
                        minHeight = 10, height = StyleKeyword.Auto, maxHeight = 50,
                        width = 250,
                        whiteSpace = WhiteSpace.Normal,
                        overflow = Overflow.Hidden,
                    }
                };

                textField.RegisterValueChangedCallback(evt =>
                {
                    Text = evt.newValue;
                    GetOrCreateEntry(Data.DialogueText, language).Text = evt.newValue;
                });

                if (_currentLanguage == "All")
                {
                    _foldout.text = "All Dialogue";
                    Foldout languageFoldout = DialogueElementUtility.CreateFoldout(language);
                    languageFoldout.Add(textField);
                    _dialogueContainer.Add(languageFoldout);
                }
                else
                {
                    _foldout.text = language + " Dialogue";
                    _dialogueContainer.Add(textField);
                }

                _warning.style.display = DisplayStyle.None;
            }
        }
    }
}