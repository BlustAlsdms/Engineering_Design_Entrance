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

    private CategoryView _targetCategory;
    private int _targetMenu = -1;
    private int _curCategoryN = 0;
    
    [Header("디버깅")]
    [SerializeField] private List<CategoryInfo> _allCategoryInfo = new List<CategoryInfo>();
    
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
        
        _allCategoryInfo.Add(new CategoryInfo
        {
            categoryName = newName,
            menus = new List<MenuView>()
        });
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
    
    // 메뉴 생성
    private void AddMenu()
    {
        if (_targetCategory == null)
        {
            Debug.Log("카테고리 타겟이 존재하지 않습니다!");
            return;
        }
        
        var menu = Instantiate(_menuPrefab, _targetCategory.GetMenuContainer());
        _targetCategory.ContainerSizeUpdate();
    }
}

[Serializable]
public class CategoryInfo
{
    public string categoryName;
    public List<MenuView> menus;
}