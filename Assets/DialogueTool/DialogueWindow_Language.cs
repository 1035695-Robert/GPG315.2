using System;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

internal partial class DialogueWindow
{
    private ToolbarMenu _languageMenu;
    private VisualElement _popupOverlay;

    /// <summary>
    /// this panel was generated before anything allowing it to be the top visual for this tool while its not on screen it allow me to create a mini window for players to create new languages
    /// creating new language gets added to the master dialogue data collection
    /// adding a closed button also allowing users to cancel creating a language just to be on safe side
    ///this was also meaning that if theres no text in field it shouldnt create a language and prevents from the window closing.
    /// </summary>
    private void CreateNewLanguageMenuPopup()
    {
        _popupOverlay = new VisualElement();
        _popupOverlay.AddToClassList("popup-overlay");
        _popupOverlay.style.display = DisplayStyle.None;

        VisualElement popupwindow = new VisualElement();
        popupwindow.AddToClassList("popup-window");


        Label title = new Label { text = "Add Language", };
        var newLangaugeName = new TextField {  style = { flexDirection = FlexDirection.Column } };
        var buttons = new VisualElement();
        buttons.AddToClassList("horizontal-button-container");

        Button cancel = new Button(CancelNewLanguage) { text = "Cancel" };
        cancel.AddToClassList("button-menu");

        Button createButton = new Button(() => CreateNewLanguage(newLangaugeName.value)) { text = "create" };
        createButton.AddToClassList("button-menu");


        buttons.Add(cancel);
        buttons.Add(createButton);

        popupwindow.Add(title);
        popupwindow.Add(newLangaugeName);
        popupwindow.Add(buttons);

        _popupOverlay.Add(popupwindow);
    }

    /// <summary>
    /// setting the visiblity to false allows it to vanish but still be available for later.
    /// this is kind of similar to an object pool [generating objects and toggling it on and off rather than creating new one every time] this could be a form of optimization.
    /// </summary>
    private void CancelNewLanguage()
    {
        SetPopupVisibility(false);
    }


    /// <summary>
    /// when the button is clicked this should display a dropdown menu
    /// 
    /// </summary>
    private void LanguageDropDown()
    {
        _languageMenu = new ToolbarMenu()
        {
            text = "Language",
            style =
            {
                justifyContent = Justify.Center,
                alignItems = Align.Center,
                width = 100
            }
        };
        _languageMenu.Q<VisualElement>(className: "unity-toolbar-menu__text").style.unityTextAlign =
            TextAnchor.MiddleCenter;

        _tools.Add(_languageMenu);

        rootVisualElement.Add(_tools);

        DisplayLanguages();
        if (masterDialogueDataObject != null && !string.IsNullOrEmpty(masterDialogueDataObject.CurrentLanguageName))
        {
            _languageMenu.text = masterDialogueDataObject.CurrentLanguageName;
        }
    }

    /// <summary>
    ///when the user creates a language it checks if there is any other languages that match.
    /// if there is a match it wont create that language
    /// 
    /// all languages are added to the master dialogue data collection and is stored on the Scriptable object.
    ///
    /// the new language will be selected as the main language until changed
    /// </summary>
    private void CreateNewLanguage(string newLangaugeName)
    {
        if (string.IsNullOrWhiteSpace(newLangaugeName)) return;
        
        string trimName = newLangaugeName.Trim();
        if (masterDialogueDataObject.languageData.Any(x =>
                string.Equals(x.LanguageName, trimName, StringComparison.OrdinalIgnoreCase))) return;

        var newLanguage = new LanguageData
        {
            LanguageName = trimName,
        };

        masterDialogueDataObject.languageData.Add(newLanguage);
        masterDialogueDataObject.CurrentLanguageName = trimName;
        Debug.Log("new language: " + newLanguage.LanguageName);
        Debug.Log(string.Join(",", masterDialogueDataObject.languageData.Select(lang => lang.LanguageName)));

        DisplayLanguages();
        SelectLanguage();
        SetPopupVisibility(false);
    }

    /// <summary>
    /// this function is mainly how it the visuals of the list of languages are displayed as strings allowing you to select them.
    /// Displaying the language does several checks depending on the selected language as well as making sure nothing is empty so that it knows how to update the dailogue fields
    /// </summary>
    private void DisplayLanguages()
    {
        if (masterDialogueDataObject == null || masterDialogueDataObject.languageData == null ||
            _languageMenu == null) return;

        _languageMenu.menu.MenuItems().Clear();
        foreach (var language in masterDialogueDataObject.languageData)
        {
            if (string.IsNullOrWhiteSpace(language.LanguageName)) continue;
            string langName = language.LanguageName;

            _languageMenu.menu.AppendAction(langName,
                action =>
                {
                    masterDialogueDataObject.CurrentLanguageName = langName;
                    SelectLanguage();
                },
                action => masterDialogueDataObject.CurrentLanguageName == langName
                    ? DropdownMenuAction.Status.Checked
                    : DropdownMenuAction.Status.Normal
            );
        }

        _languageMenu.menu.allowDuplicateNames = false;
        _languageMenu.menu.AppendSeparator();
        _languageMenu.menu.AppendAction("All Languages", action =>
        {
            masterDialogueDataObject.CurrentLanguageName = "All";
            SelectLanguage();
        });
        _languageMenu.menu.AppendAction("Add Language", menuEvent => { SetPopupVisibility(true); });
        _languageMenu.menu.AppendAction("Delete",
            action => DeleteLanguage(),
            action => string.IsNullOrEmpty(masterDialogueDataObject.CurrentLanguageName) ||
                      masterDialogueDataObject.CurrentLanguageName == "All"
                ? DropdownMenuAction.Status.Disabled
                : DropdownMenuAction.Status.Normal);
    }
    
    /// <summary>
    /// it will update the label of the menu to display the text
    /// this includes if all languages is selected it will display all languages for each node.
    /// </summary>

    private void SelectLanguage()
    {
        if (masterDialogueDataObject == null) return;

        string currentLang = masterDialogueDataObject.CurrentLanguageName;
        if (currentLang == "All")
            _languageMenu.text = "ALl Languages";
        else if (string.IsNullOrEmpty(currentLang))
            _languageMenu.text = "Language";
        else
            _languageMenu.text = currentLang;

        EditorUtility.SetDirty(masterDialogueDataObject);
        //updates the graph for current selected language.
        _graphView.SwitchLanguage(currentLang);
    }

    
    /// <summary>
    /// deleting languages from the list will remove it from the Master dialogue data
    /// only the current selected language will be deleted.
    /// deleting a language may still be a little buggy as it could still store data on the nodes on scenedata 
    /// </summary>
    private void DeleteLanguage()
    {
        var selected =
            masterDialogueDataObject.languageData.FirstOrDefault(lang =>
                lang.LanguageName == masterDialogueDataObject.CurrentLanguageName);

        if (selected != null)
        {
            Debug.Log("Delete: " + selected.LanguageName);
            masterDialogueDataObject.languageData.Remove(selected);
        }

        masterDialogueDataObject.CurrentLanguageName = null;
        DisplayLanguages();
        SelectLanguage();
    }

    /// <summary>
    /// this is the toggle for the create language ui popup
    /// </summary>
    private void SetPopupVisibility(bool visibility)
    {
        _popupOverlay.style.display = visibility ? DisplayStyle.Flex : DisplayStyle.None;
    }
}