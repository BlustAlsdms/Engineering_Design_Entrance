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
    [SerializeField] private CategoryInputWindow _categoryInputWindow;
    [SerializeField] private DeleteCategoryWindow _deleteCategoryWindow;

    private CategoryView _targetCategory;
    private MenuView _targetMenu;
    private int _curCategoryN = 0;
    
    private void Awake()
    {
        _menuCommandView.AddCategoryCallback(CreateCategory);
        _menuCommandView.AddMenuCallback(AddMenu);
        _menuCommandView.ModifyCallback(Modify);
        _menuCommandView.DeleteCallback(Delete);
    }

    // 카테고리 생성
    private void CreateCategory()
    {
        var category = Instantiate(_categoryPrefab, _parent);
        _curCategoryN++;
        
        var view = category.GetComponent<CategoryView>();
        var newName = MakeCategoryName(_curCategoryN);
        
        view.Setting(newName, Color.yellow);
        view.SelectCategory(GetCategoryTarget);

        MenuManager manager = MenuManager.Instance;
        manager.CreateCategory(newName, view);
    }

    // 카테고리 선택
    private void GetCategoryTarget(CategoryView target)
    {
        // 이미 선택된 카테고리 다시 클릭 → 해제
        if (_targetCategory == target)
        {
            _targetCategory?.SelectDisplay(false);
            _targetCategory = null;
            return;
        }
        
        _targetCategory?.SelectDisplay(false);

        _targetMenu?.SelectDisplay(false);
        _targetMenu = null;

        _targetCategory = target;
        _targetCategory.SelectDisplay(true);
    }

    // 카테고리 기본 이름 생성
    private string MakeCategoryName(int n)
    {
        return $"메뉴 {n}";
    }

    // 현재 선택된 카테고리 이름 가져오기
    private string GetCurrentCategoryName()
    {
        // 카테고리 직접 선택 상태
        if (_targetCategory != null)
            return _targetCategory.Name;

        // 메뉴 선택 상태
        if (_targetMenu != null)
            return _targetMenu.CategoryAffiliation;

        return null;
    }

    // 카테고리 수정
    private void EnterModifyCategoryInfo(CategoryView info)
    {
        _categoryInputWindow.Setting(info.Name);
    }
    
    // 카테고리 삭제
    private void DeleteCategory(CategoryView info)
    {
        if (_targetCategory == null)
        {
            Debug.LogError("삭제 대상 카테고리가 없습니다.");
            return;
        }

        MenuManager manager = MenuManager.Instance;
        var data = manager.GetMenus(info.Name);
        
        if (data.Count > 0)
        {
            Debug.Log("카테고리 내부에 메뉴가 존재합니다.");
            _deleteCategoryWindow.Setting();
            
        }
        else
        {
            DeleteCategoryTransition();
        }
    }
    
    // 카테고리 삭제 이행
    public void DeleteCategoryTransition()
    {
        MenuManager manager = MenuManager.Instance;
        var view = _targetCategory;
        _targetCategory = null;
        
        manager.ClearCategory(view.Name);
        manager.DeleteCategory(view.Name);

        view.Destroy();
    }
    
    // 메뉴 추가
    private void AddMenu()
    {
        string categoryName = GetCurrentCategoryName();

        if (string.IsNullOrEmpty(categoryName))
        {
            Debug.Log("카테고리 타겟이 존재하지 않습니다!");
            return;
        }

        EnterCreateMenuInfo(categoryName);
    }

    // 메뉴 생성용 입력창
    private void EnterCreateMenuInfo(string categoryName)
    {
        _menuInputWindow.Setting(categoryName, true);
    }

    // 메뉴 수정용 입력창
    private void EnterModifyMenuInfo(MenuView info)
    {
        _menuInputWindow.Setting(
            info.CategoryAffiliation,
            false,
            info.MenuName,
            info.Price
        );
    }

    // 메뉴 생성
    public void CreateMenu(string categoryName, string menuName, string price)
    {
        var manager = MenuManager.Instance;
        var category = manager.GetCategoryView(categoryName);

        if (category == null)
        {
            Debug.LogError($"CategoryView 없음: {categoryName}");
            return;
        }

        var menu = Instantiate(_menuPrefab, category.GetMenuContainer());
        var view = menu.GetComponent<MenuView>();

        view.Setting(categoryName, menuName, price);
        view.SelectMenu(GetMenuTarget);

        view.ColorDetermination(category.OriginalColor);

        manager.CreateMenu(categoryName, menuName, view);

        var menuN = manager.GetMenuCount(categoryName);
        category.ContainerSizeUpdate(menuN);
    }

    // 메뉴 선택
    private void GetMenuTarget(MenuView target)
    {
        // 같은 메뉴 다시 클릭 → 선택 해제
        if (_targetMenu == target)
        {
            _targetMenu?.SelectDisplay(false);
            _targetMenu = null;
            return;
        }

        _targetMenu?.SelectDisplay(false);

        _targetCategory?.SelectDisplay(false);
        _targetCategory = null;

        _targetMenu = target;
        _targetMenu.SelectDisplay(true);
    }

    // 수정하기
    private void Modify()
    {
        if (_targetCategory != null)
        {
            EnterModifyCategoryInfo(_targetCategory);
        }
        else if (_targetMenu != null)
        {
            EnterModifyMenuInfo(_targetMenu);
        }
        else
        {
            Debug.Log("선택된 오브젝트가 없습니다.");
        }
    }
    
    // 삭제하기
    private void Delete()
    {
        if (_targetCategory != null)
        {
            DeleteCategory(_targetCategory);
        }
        else if (_targetMenu != null)
        {
            DeleteMenu(_targetMenu);
        }
        else
        {
            Debug.Log("선택된 오브젝트가 없습니다.");
        }
    }
    
    // 카테고리 수정
    public void ModifyCategory(string name, Color color)
    {
        if (_targetCategory == null)
        {
            Debug.LogError("수정 대상 카테고리가 없습니다.");
            return;
        }

        var colorChanged = (_targetCategory.OriginalColor != color);
        
        MenuManager manager = MenuManager.Instance;
        manager.RenameCategory(_targetCategory.Name, name);
        
        _targetCategory.Setting(name, color);
            
        if (colorChanged)
        {
            MenuColorChange(color);
        }
    }

    // 메뉴 색 변경
    private void MenuColorChange(Color color)
    {
        MenuManager manager = MenuManager.Instance;
        var info = manager.GetMenus(_targetCategory.Name);

        foreach (var menu in info)
        {
            menu.View.ColorDetermination(color);
        }
    }

    // 메뉴 수정
    public void ModifyMenu(string categoryName, string oidName, string menuName, string price)
    {
        if (_targetMenu == null)
        {
            Debug.LogError("수정 대상 메뉴가 없습니다.");
            return;
        }

        MenuManager manager = MenuManager.Instance;
        manager.RenameMenu(categoryName, oidName ,menuName);
        
        _targetMenu.Setting(categoryName, menuName, price);
    }
    
    // 메뉴 삭제
    public void DeleteMenu(MenuView info)
    {
        if (_targetMenu == null)
        {
            Debug.LogError("삭제 대상 메뉴가 없습니다.");
            return;
        }
        
        // 테이블에 존재한 메뉴인지 검토하기 (추우 테이블 만들 떄 같이 만들기)
        
        DeleteMenuTransition(info.CategoryAffiliation, info.MenuName);
    }
    
    // 메뉴 삭제 이행
    private void DeleteMenuTransition(string categoryName, string menuName)
    {
        MenuManager manager = MenuManager.Instance;
        
        var view = manager.GetMenu(categoryName, menuName);
        
        if (view == null)
        {
            Debug.LogError($"메뉴를 찾을 수 없음: {categoryName} / {menuName}");
            return;
        }
        
        manager.DeleteMenu(categoryName,menuName);
        _targetMenu = null;
        view.Destroy();
        
        var category = manager.GetCategoryView(categoryName);
        var menuN = manager.GetMenuCount(categoryName);
        category.ContainerSizeUpdate(menuN);
    }
}