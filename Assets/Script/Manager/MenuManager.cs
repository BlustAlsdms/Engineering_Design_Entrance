using System;
using System.Collections.Generic;
using UnityEngine;

public class MenuManager : Singleton<MenuManager>
{
    [SerializeField]
    private List<CategoryData> _categories = new List<CategoryData>();

    #region ===================== CATEGORY =====================

    /// <summary>
    /// 새로운 카테고리 생성
    /// </summary>
    public bool CreateCategory(string categoryName, CategoryView view)
    {
        if (GetCategoryData(categoryName) != null)
        {
            Debug.LogWarning($"이미 존재하는 카테고리 : {categoryName}");
            return false;
        }

        _categories.Add(new CategoryData
        {
            CategoryName = categoryName,
            View = view
        });

        return true;
    }

    /// <summary>
    /// 카테고리 View 가져오기
    /// </summary>
    public CategoryView GetCategoryView(string categoryName)
    {
        var category = GetCategoryData(categoryName);
        return category?.View;
    }

    /// <summary>
    /// 카테고리 삭제
    /// </summary>
    public bool DeleteCategory(string categoryName)
    {
        var category = GetCategoryData(categoryName);

        if (category == null)
        {
            Debug.LogWarning($"카테고리 없음 : {categoryName}");
            return false;
        }

        return _categories.Remove(category);
    }

    /// <summary>
    /// 카테고리 이름 변경
    /// </summary>
    public bool RenameCategory(string oldName, string newName)
    {
        var category = GetCategoryData(oldName);

        if (category == null)
        {
            Debug.LogWarning($"카테고리 없음 : {oldName}");
            return false;
        }

        if (GetCategoryData(newName) != null)
        {
            Debug.LogWarning($"이미 존재하는 이름 : {newName}");
            return false;
        }

        category.CategoryName = newName;
        return true;
    }
    
    /// <summary>
    /// 카테고리 이름으로 메뉴 리스트 반환
    /// </summary>
    public List<MenuData> GetMenus(string categoryName)
    {
        var category = GetCategoryData(categoryName);

        return category?.Menus;
    }

    /// <summary>
    /// 카테고리 내부 메뉴 전체 삭제
    /// </summary>
    public bool ClearCategory(string categoryName)
    {
        var category = GetCategoryData(categoryName);

        if (category == null)
            return false;

        category.Menus.Clear();
        return true;
    }

    #endregion

    #region ===================== MENU =====================

    /// <summary>
    /// 메뉴 생성
    /// </summary>
    public bool CreateMenu(string categoryName, string menuName, MenuView menuView)
    {
        var category = GetCategoryData(categoryName);

        if (category == null)
        {
            Debug.LogWarning($"카테고리 없음 : {categoryName}");
            return false;
        }

        if (GetMenuData(category, menuName) != null)
        {
            Debug.LogWarning($"이미 존재하는 메뉴 : {menuName}");
            return false;
        }

        category.Menus.Add(new MenuData
        {
            MenuName = menuName,
            Price = menuView.Price,
            View = menuView
        });

        return true;
    }

    /// <summary>
    /// 메뉴 View 가져오기
    /// </summary>
    public MenuView GetMenu(string categoryName, string menuName)
    {
        var category = GetCategoryData(categoryName);

        if (category == null)
            return null;

        var menu = GetMenuData(category, menuName);
        return menu?.View;
    }

    /// <summary>
    /// 메뉴 정보 갱신
    /// </summary>
    public bool UpdateMenu(string categoryName, string menuName, MenuView newMenuView = null)
    {
        var menu = GetMenuData(categoryName, menuName);

        if (menu == null)
        {
            Debug.LogWarning($"메뉴 없음 : {menuName}");
            return false;
        }

        if (newMenuView != null)
        {
            menu.View = newMenuView;   
        }
        
        return true;
    }

    /// <summary>
    /// 메뉴 삭제
    /// </summary>
    public bool DeleteMenu(string categoryName, string menuName)
    {
        var category = GetCategoryData(categoryName);

        if (category == null)
            return false;

        var menu = GetMenuData(category, menuName);

        if (menu == null)
            return false;

        return category.Menus.Remove(menu);
    }

    /// <summary>
    /// 메뉴를 다른 카테고리로 이동
    /// </summary>
    public bool MoveMenu(string oldCategory, string newCategory, string menuName)
    {
        var from = GetCategoryData(oldCategory);
        var to = GetCategoryData(newCategory);

        if (from == null || to == null)
        {
            Debug.LogWarning("카테고리 없음");
            return false;
        }

        var menu = GetMenuData(from, menuName);

        if (menu == null)
        {
            Debug.LogWarning("메뉴 없음");
            return false;
        }

        if (GetMenuData(to, menuName) != null)
        {
            Debug.LogWarning("이미 동일 메뉴 존재");
            return false;
        }

        from.Menus.Remove(menu);
        to.Menus.Add(menu);

        return true;
    }
    
    /// <summary>
    /// 메뉴 이름 및 가격 변경
    /// </summary>
    public bool RenameMenu(string categoryName, string oldMenuName, string newMenuName, float newPrice)
    {
        var category = GetCategoryData(categoryName);

        if (category == null)
        {
            Debug.LogWarning($"카테고리 없음 : {categoryName}");
            return false;
        }

        var menu = GetMenuData(category, oldMenuName);

        if (menu == null)
        {
            Debug.LogWarning($"메뉴 없음 : {oldMenuName}");
            return false;
        }

        // 이름이 바뀌는 경우만 중복 검사
        if (oldMenuName != newMenuName &&
            GetMenuData(category, newMenuName) != null)
        {
            Debug.LogWarning($"이미 존재하는 메뉴 이름 : {newMenuName}");
            return false;
        }

        menu.MenuName = newMenuName;
        menu.Price = newPrice;

        return true;
    }

    #endregion

    #region ===================== CHECK =====================

    /// <summary>
    /// 카테고리 존재 여부 확인
    /// </summary>
    public bool HasCategory(string categoryName)
        => GetCategoryData(categoryName) != null;

    /// <summary>
    /// 메뉴 존재 여부 확인
    /// </summary>
    public bool HasMenu(string categoryName, string menuName)
        => GetMenu(categoryName, menuName) != null;

    #endregion

    #region ===================== GETTER =====================

    /// <summary>
    /// 전체 카테고리 리스트 반환
    /// </summary>
    public List<CategoryData> GetAllCategory()
        => _categories;

    /// <summary>
    /// 전체 카테고리 개수 반환
    /// </summary>
    public int GetCategoryCount()
        => _categories.Count;

    /// <summary>
    /// 특정 카테고리의 메뉴 개수 반환
    /// </summary>
    public int GetMenuCount(string categoryName)
    {
        var category = GetCategoryData(categoryName);
        return category?.Menus.Count ?? 0;
    }

    #endregion

    #region ===================== HELPERS =====================

    /// <summary>
    /// 카테고리 데이터 검색
    /// </summary>
    public CategoryData GetCategoryData(string categoryName)
    {
        return _categories.Find(c => c.CategoryName == categoryName);
    }

    /// <summary>
    /// 특정 카테고리 내부 메뉴 데이터 검색
    /// </summary>
    private MenuData GetMenuData(CategoryData category, string menuName)
    {
        return category.Menus.Find(m => m.MenuName == menuName);
    }

    /// <summary>
    /// 카테고리 이름과 메뉴 이름으로 메뉴 데이터 검색
    /// </summary>
    private MenuData GetMenuData(string categoryName, string menuName)
    {
        var category = GetCategoryData(categoryName);

        return category == null
            ? null
            : GetMenuData(category, menuName);
    }

    #endregion
}

#region ===================== DATA =====================

/// <summary>
/// 카테고리 데이터
/// </summary>
[Serializable]
public class CategoryData
{
    public string CategoryName;
    public CategoryView View;

    // 카테고리 내부 메뉴 목록
    public List<MenuData> Menus = new List<MenuData>();
}

/// <summary>
/// 메뉴 데이터
/// </summary>
[Serializable]
public class MenuData
{
    public string MenuName;
    public float Price;
    public MenuView View;
}

#endregion