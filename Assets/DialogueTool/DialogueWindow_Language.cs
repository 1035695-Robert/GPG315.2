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
    private void CreateNewLanguageMenuPopup()
    {
        _popupOverlay = new VisualElement();
        _popupOverlay.AddToClassList("popup-overlay");
        _popupOverlay.style.display = DisplayStyle.None;

        VisualElement popupwindow = new VisualElement();
        popupwindow.AddToClassList("popup-window");


        Label title = new Label { text = "title", };
        var newLangaugeName = new TextField { label = "name", style = { flexDirection = FlexDirection.Column } };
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

    private void CancelNewLanguage()
    {
        SetPopupVisibility(false);
    }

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

    private void CreateNewLanguage(string newLangaugeName)
    {
        if (string.IsNullOrWhiteSpace(newLangaugeName)) return;


        string trimName = newLangaugeName.Trim();
        if (masterDialogueDataObject.languageData.Any(x => string.Equals(x.LanguageName,trimName,StringComparison.OrdinalIgnoreCase))) return;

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

    private void DisplayLanguages()
    {
        if (masterDialogueDataObject == null || masterDialogueDataObject.languageData == null ||
            _languageMenu == null) return;

        _languageMenu.menu.MenuItems().Clear();
        foreach (var language in masterDialogueDataObject.languageData)
        {
            if(string.IsNullOrWhiteSpace(language.LanguageName))continue;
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
        _graphView.SwitchLanguage(currentLang);
    }

    private void DeleteLanguage()
    {
        var selected =
            masterDialogueDataObject.languageData.FirstOrDefault(lang => lang.LanguageName == masterDialogueDataObject.CurrentLanguageName);

        if (selected != null)
        {
            Debug.Log("Delete: " + selected.LanguageName);
            masterDialogueDataObject.languageData.Remove(selected);
        }

        masterDialogueDataObject.CurrentLanguageName = null;
        DisplayLanguages();
        SelectLanguage();
    }

    private void SetPopupVisibility(bool visibility)
    {
        _popupOverlay.style.display = visibility ? DisplayStyle.Flex : DisplayStyle.None;
    }
}