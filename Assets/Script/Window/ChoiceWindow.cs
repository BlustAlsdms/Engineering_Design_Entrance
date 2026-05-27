using System;
using UnityEngine;
using UnityEngine.UI;

public class ChoiceWindow : MonoBehaviour
{
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    private Func<bool> permission;

    private void Awake()
    {
        yesButton.onClick.AddListener(OnClickYes);
        noButton.onClick.AddListener(Close);
    }

    public void Setting(Func<bool> action)
    {
        permission = action;
        gameObject.SetActive(true);
    }

    private void OnClickYes()
    {
        bool result = permission?.Invoke() ?? false;

        if (result)
        {
            Close();
        }
    }

    private void Close()
    {
        gameObject.SetActive(false);
    }
}