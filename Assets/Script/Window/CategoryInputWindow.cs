using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CategoryInputWindow : MonoBehaviour
{
    [SerializeField] private MenuPresenter _menuPresenter;

    [Header("UI")] 
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_Dropdown colorDropdown;
    [SerializeField] private Image showColor;
    [SerializeField] private Button checkButton;
    [SerializeField] private Button cancelButton;
    
    private void Awake()
    {
        ApplyColor(colorDropdown.value);
        checkButton.onClick.AddListener(OnClickYes);
        cancelButton.onClick.AddListener(Close);
        colorDropdown.onValueChanged.AddListener(ApplyColor);

        gameObject.SetActive(false);
    }

    public void Setting(string name = null)
    {
        gameObject.SetActive(true);
        nameInput.text = name ?? "";
    }
    
    private void OnClickYes()
    {
        var name = nameInput.text;
        
        if (string.IsNullOrWhiteSpace(name))
        {
            FloatingTextManager.Instance.ShowText("카테고리를 입력하세요");
            return;
        }
        
        if (MenuManager.Instance.HasCategory(name))
        {
            FloatingTextManager.Instance.ShowText("이미 존재하는 카테고리 이름입니다.");
            return;
        }
        
        var color = GetColor(colorDropdown.value);

        _menuPresenter.ModifyCategory(name, color);
        Close();
    }
    
    private void Close()
    {
        nameInput.text = "";
        
        gameObject.SetActive(false);
    }
    
    void ApplyColor(int index)
    {
        showColor.color = GetColor(index);
    }
    
    private Color GetColor(int index)
    {
        switch (index)
        {
            case 0:
                return new Color(1f, 0.3f, 0.3f);   // 밝은 빨강
            case 1:
                return new Color(1f, 0.5f, 0f);     // 주황
            case 2:
                return Color.yellow;                        // 노랑
            case 3:
                return new Color(0.6f, 1f, 0.6f);   // 연두
            case 4:
                return new Color(0.4f, 0.8f, 1f);   // 하늘색
            case 5:
                return new Color(0.7f, 0.5f, 1f);   // 연보라
            default:
                return Color.white;
        }
    }
    
    void OnDestroy()
    {
        colorDropdown.onValueChanged.RemoveListener(ApplyColor);
    }
}