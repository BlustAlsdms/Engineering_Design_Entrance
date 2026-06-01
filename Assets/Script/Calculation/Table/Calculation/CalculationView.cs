using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CalculationView : MonoBehaviour
{
    [SerializeField] private MenuPresenter _menuPresenter;
    
    [Header("View")]
    [SerializeField] private MenuDataView _menuDataView;
    
    [Header("UI")]
    [SerializeField] private Button _checkButton;
    [SerializeField] private Button _cancelButton;
    [SerializeField] private GameObject _cover;

    private string _tableName;
    private string _categoryName;
    private string _menuName;
    private float _price;

    private Action _onClickCheck;
    private Action _onClickCancel;
    
    public void OnClickCheckCallback(Action callback) => _onClickCheck = callback;
    public void OnClickCancelCallback(Action callback) => _onClickCancel = callback;

    private void Start()
    {
        OnDate(false);
        OnCover(false);
        OnButton(false);
        
        _checkButton.onClick.AddListener(OnClickCheck);
        _cancelButton.onClick.AddListener(OnClickCancel);
    }

    public void SettingTable(string tableName)
    {
        _tableName = tableName;
    }
    
    private void OnClickCheck() => _onClickCheck?.Invoke();
    private void OnClickCancel() => _onClickCancel?.Invoke();
    
    public void SettingCategory(string categoryName, string menuName, float price)
    {
        _categoryName = categoryName;
        _menuName = menuName;
        _price = price;
        
        _menuDataView.Setting(menuName, price);
    }
    
    // 메뉴 데이터 활성화
    public void OnDate(bool on)
    {
        _menuDataView.gameObject.SetActive(on);
    }
    
    // 버튼 활성화
    public void OnButton(bool on)
    {
        _checkButton.gameObject.SetActive(on);
        _cancelButton.gameObject.SetActive(on);
    }
    
    // 커버 관리
    public void OnCover(bool isCover)
    {
        _cover.SetActive(isCover);   
    }
}