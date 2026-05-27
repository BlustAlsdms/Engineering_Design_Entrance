using System.Collections.Generic;
using UnityEngine;

public class MenuManager : Singleton<MenuManager>
{
    // <카테고리명, <메뉴 이름, MenuView>>
    private Dictionary<string, Dictionary<string, MenuView>> _allCategoryInfo
        = new Dictionary<string, Dictionary<string, MenuView>>();

    #region Category

    /// <summary>
    /// 카테고리 생성
    /// </summary>
    public bool CreateCategory(string categoryName)
    {
        if (HasCategory(categoryName))
        {
            Debug.LogWarning($"이미 존재하는 카테고리 : {categoryName}");
            return false;
        }

        _allCategoryInfo.Add(categoryName,
            new Dictionary<string, MenuView>());

        return true;
    }

    /// <summary>
    /// 카테고리 이름 변경
    /// </summary>
    public bool RenameCategory(string oldName, string newName)
    {
        if (!HasCategory(oldName))
        {
            Debug.LogWarning($"카테고리가 존재하지 않음 : {oldName}");
            return false;
        }

        if (HasCategory(newName))
        {
            Debug.LogWarning($"새 이름이 이미 존재함 : {newName}");
            return false;
        }

        var temp = _allCategoryInfo[oldName];

        _allCategoryInfo.Remove(oldName);
        _allCategoryInfo.Add(newName, temp);

        return true;
    }

    /// <summary>
    /// 카테고리 삭제
    /// </summary>
    public bool DeleteCategory(string categoryName)
    {
        if (!HasCategory(categoryName))
        {
            Debug.LogWarning($"삭제할 카테고리가 없음 : {categoryName}");
            return false;
        }

        _allCategoryInfo.Remove(categoryName);

        return true;
    }

    /// <summary>
    /// 카테고리 전체 메뉴 삭제
    /// </summary>
    public bool ClearCategory(string categoryName)
    {
        if (!HasCategory(categoryName))
        {
            Debug.LogWarning($"카테고리가 존재하지 않음 : {categoryName}");
            return false;
        }

        _allCategoryInfo[categoryName].Clear();

        return true;
    }

    #endregion

    #region Menu

    /// <summary>
    /// 메뉴 생성
    /// </summary>
    public bool CreateMenu(string categoryName,
        string menuName,
        MenuView menuView)
    {
        if (!HasCategory(categoryName))
        {
            Debug.LogWarning($"카테고리가 존재하지 않음 : {categoryName}");
            return false;
        }

        if (HasMenu(categoryName, menuName))
        {
            Debug.LogWarning($"이미 존재하는 메뉴 이름 : {menuName}");
            return false;
        }

        _allCategoryInfo[categoryName].Add(menuName, menuView);

        return true;
    }

    /// <summary>
    /// 메뉴 수정
    /// </summary>
    public bool UpdateMenu(string categoryName,
        string menuName,
        MenuView newMenuView)
    {
        if (!HasMenu(categoryName, menuName))
        {
            Debug.LogWarning($"메뉴가 존재하지 않음");
            return false;
        }

        _allCategoryInfo[categoryName][menuName] = newMenuView;

        return true;
    }

    /// <summary>
    /// 메뉴 삭제
    /// </summary>
    public bool DeleteMenu(string categoryName, string menuName)
    {
        if (!HasMenu(categoryName, menuName))
        {
            Debug.LogWarning($"메뉴가 존재하지 않음");
            return false;
        }

        _allCategoryInfo[categoryName].Remove(menuName);

        return true;
    }

    /// <summary>
    /// 메뉴 이동
    /// </summary>
    public bool MoveMenu(string oldCategory,
        string newCategory,
        string menuName)
    {
        if (!HasMenu(oldCategory, menuName))
        {
            Debug.LogWarning($"이동할 메뉴가 존재하지 않음");
            return false;
        }

        if (!HasCategory(newCategory))
        {
            Debug.LogWarning($"대상 카테고리가 존재하지 않음");
            return false;
        }

        if (HasMenu(newCategory, menuName))
        {
            Debug.LogWarning($"대상 카테고리에 동일한 메뉴 이름 존재");
            return false;
        }

        MenuView menu = _allCategoryInfo[oldCategory][menuName];

        _allCategoryInfo[oldCategory].Remove(menuName);
        _allCategoryInfo[newCategory].Add(menuName, menu);

        return true;
    }

    #endregion

    #region Check

    /// <summary>
    /// 카테고리 존재 여부
    /// </summary>
    public bool HasCategory(string categoryName)
    {
        return _allCategoryInfo.ContainsKey(categoryName);
    }

    /// <summary>
    /// 메뉴 존재 여부
    /// </summary>
    public bool HasMenu(string categoryName, string menuName)
    {
        if (!_allCategoryInfo.TryGetValue(categoryName,
                out var menus))
            return false;

        return menus.ContainsKey(menuName);
    }

    #endregion

    #region Getter

    /// <summary>
    /// 메뉴 가져오기
    /// </summary>
    public MenuView GetMenu(string categoryName, string menuName)
    {
        if (!HasMenu(categoryName, menuName))
            return null;

        return _allCategoryInfo[categoryName][menuName];
    }

    /// <summary>
    /// 카테고리 가져오기
    /// </summary>
    public Dictionary<string, MenuView> GetCategory(string categoryName)
    {
        if (!HasCategory(categoryName))
            return null;

        return _allCategoryInfo[categoryName];
    }

    /// <summary>
    /// 전체 카테고리 가져오기
    /// </summary>
    public Dictionary<string, Dictionary<string, MenuView>> GetAllCategory()
    {
        return _allCategoryInfo;
    }

    /// <summary>
    /// 카테고리 개수
    /// </summary>
    public int GetCategoryCount()
    {
        return _allCategoryInfo.Count;
    }

    /// <summary>
    /// 특정 카테고리 메뉴 개수
    /// </summary>
    public int GetMenuCount(string categoryName)
    {
        if (!HasCategory(categoryName))
            return 0;

        return _allCategoryInfo[categoryName].Count;
    }

    #endregion
}