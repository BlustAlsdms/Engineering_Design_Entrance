using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuView : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text _text; 
    
    private GameObject _menuView;
    private RectTransform _rect;
    private LongPressButton _button;
    private Image _image;
    private Color _originalColor;
    
    [SerializeField] private string categoryAffiliation;
    private string menuName;
    private float price;
    private List<string> allocatedTables = new List<string>();
    
    private Action<MenuView> _onClickSelectMenu;
    private Action<MenuView> _onClickSendMenu;
    
    public string CategoryAffiliation => categoryAffiliation;
    public string MenuName => menuName;
    public float Price => price;
    public List<string> AllocatedTables => allocatedTables;
    
    // 콜백 전달
    public void SelectMenu(Action<MenuView> callback) =>  _onClickSelectMenu = callback;
    public void SendMenu(Action<MenuView> callback) =>  _onClickSendMenu = callback;
    
    private void Awake()
    {
        _menuView = gameObject;
        _rect =  GetComponent<RectTransform>();
        _button = _menuView.GetComponent<LongPressButton>();
        _image = _menuView.GetComponent<Image>();
        _originalColor = _image.color;
    }

    public void Start()
    {
        _button.onClick += SelectMenu;
        _button.onLongPress += SendMenu;
    }

    public void Setting(string affiliation , string menuName, string price = "0")
    {
        categoryAffiliation = affiliation;
        this.menuName = menuName;
        this.price = float.TryParse(price, out float parsedPrice) ? parsedPrice : 0f;

        _text.text = $"{menuName} : {price}원";
    }
    
    // 소속된 카테고리 갱신
    public void UpdateCategory(string category)
    {
        categoryAffiliation = category;
    }
    
    // 메뉴 선택 (자신)
    private void SelectMenu()
    {
        _onClickSelectMenu?.Invoke(this);
    }
    
    // 메뉴 전송 (자신)
    private void SendMenu()
    {
        _onClickSendMenu?.Invoke(this);  
    } 
    
    // 메뉴 색 결정
    public void ColorDetermination(Color color)
    {
        _originalColor = new Color(
            Mathf.Clamp01(color.r - 0.2f),
            Mathf.Clamp01(color.g - 0.2f),
            Mathf.Clamp01(color.b - 0.2f),
            color.a
        );
        
        _image.color = _originalColor;
    }

    // 메뉴 선택 표시
    public void SelectDisplay(bool whether)
    {
        if (whether)
        {
            // 색 반전
            Color color = _originalColor;

            _image.color = new Color(
                1f - color.r,
                1f - color.g,
                1f - color.b,
                color.a
            );
        }
        else
        {
            // 원래 색 복구
            _image.color = _originalColor;
        }
    }
    
    // 할당된 테이블 저장
    public void UpdateAssignedTable(string tableName, bool isSave)
    {
        if (isSave)
        {
            allocatedTables.Add(tableName);   
        }
        else
        {
            allocatedTables.Remove(tableName);
        }
    }
    
    // 메뉴 삭제 (자기)
    public void Destroy()
    {
        Destroy(gameObject);
    }
}