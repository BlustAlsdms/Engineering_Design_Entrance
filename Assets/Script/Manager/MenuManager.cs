using System;
using System.Collections.Generic;
using UnityEngine;

public class MenuManager : Singleton<MenuManager>
{
    [SerializeField]
    private List<CategoryData> _categories = new List<CategoryData>();

    #region ===================== CATEGORY =====================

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

    public CategoryView GetCategoryView(string categoryName)
    {
        var category = GetCategoryData(categoryName);
        return category?.View;
    }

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
            View = menuView
        });

        return true;
    }

    public MenuView GetMenu(string categoryName, string menuName)
    {
        var category = GetCategoryData(categoryName);
        if (category == null) return null;

        var menu = GetMenuData(category, menuName);
        return menu?.View;
    }

    public bool UpdateMenu(string categoryName, string menuName, MenuView newMenuView)
    {
        var menu = GetMenuData(categoryName, menuName);
        if (menu == null)
        {
            Debug.LogWarning($"메뉴 없음 : {menuName}");
            return false;
        }

        menu.View = newMenuView;
        return true;
    }

    public bool DeleteMenu(string categoryName, string menuName)
    {
        var category = GetCategoryData(categoryName);
        if (category == null) return false;

        var menu = GetMenuData(category, menuName);
        if (menu == null) return false;

        return category.Menus.Remove(menu);
    }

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

    #endregion

    #region ===================== CHECK =====================

    public bool HasCategory(string categoryName)
        => GetCategoryData(categoryName) != null;

    public bool HasMenu(string categoryName, string menuName)
        => GetMenu(categoryName, menuName) != null;

    #endregion

    #region ===================== GETTER =====================

    public List<CategoryData> GetAllCategory()
        => _categories;

    public int GetCategoryCount()
        => _categories.Count;

    public int GetMenuCount(string categoryName)
    {
        var category = GetCategoryData(categoryName);
        return category?.Menus.Count ?? 0;
    }

    #endregion

    #region ===================== HELPERS =====================

    private CategoryData GetCategoryData(string categoryName)
    {
        return _categories.Find(c => c.CategoryName == categoryName);
    }

    private MenuData GetMenuData(CategoryData category, string menuName)
    {
        return category.Menus.Find(m => m.MenuName == menuName);
    }

    private MenuData GetMenuData(string categoryName, string menuName)
    {
        var category = GetCategoryData(categoryName);
        return category == null ? null : GetMenuData(category, menuName);
    }

    #endregion
}

#region ===================== DATA =====================

[Serializable]
public class CategoryData
{
    public string CategoryName;
    public CategoryView View;
    public List<MenuData> Menus = new List<MenuData>();
}

[Serializable]
public class MenuData
{
    public string MenuName;
    public MenuView View;
}

#endregion