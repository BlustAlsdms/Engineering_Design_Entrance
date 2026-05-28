using System;
using UnityEngine;
using UnityEngine.UI;

public class MenuCommandView : MonoBehaviour
{
    [Header("UI")] 
    [SerializeField] private Button _addCategory;
    [SerializeField] private Button _addMenu;
    [SerializeField] private Button _modifyButton;
    [SerializeField] private Button _deleteButton;
    
    private Action _onClickAddCategory;
    private Action _onClickAddMenu;
    private Action _onClickModify;
    private Action _onClickDelete;
    
    // 콜백 전달
    public void AddCategoryCallback(Action callback) => _onClickAddCategory = callback;
    public void AddMenuCallback(Action callback) => _onClickAddMenu = callback;
    public void ModifyCallback(Action callback) => _onClickModify = callback;
    public void DeleteCallback(Action callback) => _onClickDelete = callback;

    private void Start()
    {
        _addCategory.onClick.AddListener(AddCategory);
        _addMenu.onClick.AddListener(AddMenu);
        _modifyButton.onClick.AddListener(Modify);
        _deleteButton.onClick.AddListener(Delete);
    }

    // 카테고리 추가
    private void AddCategory()
    {
        _onClickAddCategory?.Invoke();
    }
    
    // 메뉴 추가
    private void AddMenu()
    {
        _onClickAddMenu?.Invoke();   
    }
    
    // 수정하기
    private void Modify()
    {
        _onClickModify?.Invoke();
    }
    
    // 삭제하기
    private void Delete()
    {
        _onClickDelete?.Invoke();
    }
}