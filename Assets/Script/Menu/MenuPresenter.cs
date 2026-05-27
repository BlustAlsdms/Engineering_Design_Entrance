using System;
using UnityEngine;
using System.Collections.Generic;

public class MenuPresenter : MonoBehaviour
{
    [SerializeField] private MenuCommandView _menuCommandView;
    [SerializeField] private Transform _parent;
    
    [Header("프리팹")] 
    [SerializeField] private GameObject _categoryPrefab;
    [SerializeField] private GameObject _menuPrefab;
    
    [Header("Window")]
    [SerializeField] private MenuInputWindow _menuInputWindow;

    private CategoryView _targetCategory;
    private MenuView _targetMenu;
    private int _curCategoryN = 0;
    
    private void Awake()
    {
        _menuCommandView.AddCategoryCallback(CreateCategory);
        _menuCommandView.AddMenuCallback(AddMenu);
    }

    // 카테고리 생성
    private void CreateCategory()
    {
        var category = Instantiate(_categoryPrefab, _parent);
        _curCategoryN++;
        
        var view = category.GetComponent<CategoryView>();
        var newName = MakeCategoryName(_curCategoryN);
        
        view.Setting(newName);
        view.SelectCategory(GetCategoryTarget);


        MenuManager.Instance.CreateCategory(newName);
    }

    // 카테고리 선택
    private void GetCategoryTarget(CategoryView target)
    {
        if (_targetCategory == target)
        {
            _targetCategory.SelectDisplay(false);
            _targetCategory = null;
            return;
        }
        
        if (_targetCategory != null)
        {
            _targetCategory.SelectDisplay(false);
        }
        
        _targetCategory = target;
        _targetCategory.SelectDisplay(true);
    }
    
    // 카테고리 기본 이름 생성
    private string MakeCategoryName(int n)
    {
        return $"메뉴 {n}";
    }
    
    // 메뉴 추가
    private void AddMenu()
    {
        if (_targetCategory == null)
        {
            Debug.Log("카테고리 타겟이 존재하지 않습니다!");
            return;
        }

        if (_targetMenu != null)
        {
            Debug.Log("카테고리를 선택해주세요!");
            return;
        }

        EnterMenuInfo();
    }
    
    // 메뉴 정보 입력 창 표시
    private void EnterMenuInfo(MenuView info = null)
    {
        if (info == null)
        {
            _menuInputWindow.Setting(_targetCategory.name);
            return;
        }

        _menuInputWindow.Setting(_targetCategory.name, info.MenuName, info.Price);
    }
    
    // 메뉴 생성
    public void CreateMenu(string categoryName ,string menuName, string price)
    {
        var menu = Instantiate(_menuPrefab, _targetCategory.GetMenuContainer());
        var view = menu.GetComponent<MenuView>();
        
        view.SetMenu(categoryName, menuName, price);
        
        MenuManager.Instance.CreateMenu(categoryName, menuName, view);
        
        _targetCategory.ContainerSizeUpdate();
    }
}