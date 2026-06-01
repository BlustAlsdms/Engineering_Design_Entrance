using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 메뉴별 할당 멤버 관리
/// </summary>
public class AssignedMenuManager : Singleton<AssignedMenuManager>
{
    [SerializeField]
    private List<AssignedMenuData> _assignedMenus = new();

    #region ===================== MENU =====================

    /// <summary>
    /// 메뉴 생성
    /// </summary>
    public string CreateAssignedMenu(string menuName, string tableName, int quantity)
    {
        string uniqueKey = GenerateUniqueMenuKey(menuName);

        _assignedMenus.Add(new AssignedMenuData
        {
            OriginalMenuName = menuName,
            TableName = tableName,
            UniqueMenuKey = uniqueKey,
            Quantity = Mathf.Max(1, quantity)
        });

        return uniqueKey;
    }

    /// <summary>
    /// 메뉴 삭제
    /// </summary>
    public bool DeleteAssignedMenu(string uniqueMenuKey)
    {
        var menu = GetAssignedMenu(uniqueMenuKey);

        if (menu == null)
        {
            Debug.LogWarning($"메뉴 없음 : {uniqueMenuKey}");
            return false;
        }

        return _assignedMenus.Remove(menu);
    }

    /// <summary>
    /// 메뉴 데이터 반환
    /// </summary>
    public AssignedMenuData GetAssignedMenu(string uniqueMenuKey)
    {
        return _assignedMenus.Find(m => m.UniqueMenuKey == uniqueMenuKey);
    }

    /// <summary>
    /// 특정 메뉴에서 멤버가 부담하는 금액 반환
    /// </summary>
    public float GetMemberPrice(string uniqueMenuKey, string memberName)
    {
        var menu = GetAssignedMenu(uniqueMenuKey);

        if (menu == null)
        {
            Debug.LogWarning($"메뉴 없음 : {uniqueMenuKey}");
            return 0f;
        }

        var member = menu.AssignedMembers.Find(
            m => m.Member.memberName == memberName);

        if (member == null)
        {
            Debug.LogWarning(
                $"멤버 없음 : {memberName}");
            return 0f;
        }

        return member.AssignedPrice;
    }
    #endregion
    
    /// <summary>
    /// 실제 메뉴 이름으로
    /// 해당하는 모든 고유 키 반환
    /// </summary>
    public List<string> GetMenuKeys(string originalMenuName)
    {
        List<string> keys = new();

        foreach (var menu in _assignedMenus)
        {
            if (menu.OriginalMenuName == originalMenuName)
            {
                keys.Add(menu.UniqueMenuKey);
            }
        }

        return keys;
    }
    
    /// <summary>
    /// 전체 메뉴 목록 반환
    /// </summary>
    public List<AssignedMenuData> GetAssignedMenus()
    {
        return _assignedMenus;
    }

    #region ===================== MEMBER =====================

    /// <summary>
    /// 메뉴에 멤버 추가
    /// </summary>
    public bool AddMember(string uniqueMenuKey, MemberData member, float assignedPrice
    )
    {
        var menu = GetAssignedMenu(uniqueMenuKey);

        if (menu == null)
        {
            Debug.LogWarning($"메뉴 없음 : {uniqueMenuKey}");
            return false;
        }

        if (menu.AssignedMembers.Exists(
                m => m.Member.memberName == member.memberName))
        {
            Debug.LogWarning($"이미 존재하는 멤버 : {member.memberName}");
            return false;
        }

        menu.AssignedMembers.Add(new AssignedMemberData
        {
            Member = member,
            AssignedPrice = assignedPrice
        });

        // 총 금액 갱신
        CalculateTotalPrice(menu);

        return true;
    }

    /// <summary>
    /// 메뉴에서 멤버 제거
    /// </summary>
    public bool RemoveMember(string uniqueMenuKey, string memberName)
    {
        var menu = GetAssignedMenu(uniqueMenuKey);

        if (menu == null)
            return false;

        var member = menu.AssignedMembers.Find(
            m => m.Member.memberName == memberName);

        if (member == null)
            return false;

        bool removed = menu.AssignedMembers.Remove(member);

        // 멤버가 0명이 되면 메뉴 삭제
        if (menu.AssignedMembers.Count == 0)
        {
            DeleteAssignedMenu(uniqueMenuKey);

            Debug.Log($"멤버가 없어 메뉴 삭제 : {uniqueMenuKey}");
        }

        return removed;
    }

    /// <summary>
    /// 멤버 금액 수정
    /// </summary>
    public bool UpdateMemberPrice(string uniqueMenuKey, string memberName, float newPrice)
    {
        var menu = GetAssignedMenu(uniqueMenuKey);

        if (menu == null)
            return false;

        var member = menu.AssignedMembers.Find(
            m => m.Member.memberName == memberName);

        if (member == null)
            return false;

        member.AssignedPrice = newPrice;

        // 총 금액 갱신
        CalculateTotalPrice(menu);

        return true;
    }

    /// <summary>
    /// 메뉴에 할당된 멤버 반환
    /// </summary>
    public List<AssignedMemberData> GetMembers(string uniqueMenuKey)
    {
        var menu = GetAssignedMenu(uniqueMenuKey);

        return menu?.AssignedMembers;
    }

    #endregion

    #region ===================== TABLE =====================

    /// <summary>
    /// 메뉴 키로 테이블 이름 반환
    /// </summary>
    public string GetTableName(string uniqueMenuKey)
    {
        var menu = GetAssignedMenu(uniqueMenuKey);

        if (menu == null)
        {
            Debug.LogWarning($"메뉴 없음 : {uniqueMenuKey}");
            return null;
        }

        return menu.TableName;
    }
    
    #endregion

    #region ===================== QUANTITY =====================

    
    /// <summary>
    /// 메뉴 수량 반환
    /// </summary>
    public int GetMenuQuantity(string uniqueMenuKey)
    {
        var menu = GetAssignedMenu(uniqueMenuKey);

        if (menu == null)
        {
            Debug.LogWarning($"메뉴 없음 : {uniqueMenuKey}");
            return 0;
        }

        return menu.Quantity;
    }
    
    /// <summary>
    /// 메뉴 수량 수정
    /// </summary>
    public bool UpdateMenuQuantity(string uniqueMenuKey, int newQuantity)
    {
        var menu = GetAssignedMenu(uniqueMenuKey);

        if (menu == null)
        {
            Debug.LogWarning($"메뉴 없음 : {uniqueMenuKey}");
            return false;
        }

        if (newQuantity < 1)
        {
            Debug.LogWarning($"수량은 1 이상이어야 함 : {newQuantity}");
            return false;
        }

        menu.Quantity = newQuantity;

        return true;
    }
    
    #endregion
    
    #region ===================== TOTAL =====================

    /// <summary>
    /// 메뉴 총 금액 반환
    /// </summary>
    public float GetTotalPrice(string uniqueMenuKey)
    {
        var menu = GetAssignedMenu(uniqueMenuKey);

        if (menu == null)
        {
            Debug.LogWarning($"메뉴 없음 : {uniqueMenuKey}");
            return 0f;
        }

        return menu.TotalPrice;
    }
    
    /// <summary>
    /// 총 금액 계산
    /// </summary>
    private void CalculateTotalPrice(AssignedMenuData menu)
    {
        float total = 0f;

        foreach (var member in menu.AssignedMembers)
        {
            total += member.AssignedPrice;
        }

        menu.TotalPrice = total;
    }

    /// <summary>
    /// 모든 메뉴의 총 금액 합계 반환
    /// </summary>
    public float GetGrandTotalPrice()
    {
        float total = 0f;

        foreach (var menu in _assignedMenus)
        {
            total += menu.TotalPrice;
        }

        return total;
    }
    
    /// <summary>
    /// 특정 테이블에 속한 메뉴들의 총 금액 합계 반환
    /// </summary>
    public float GetTableTotalPrice(string tableName)
    {
        float total = 0f;

        foreach (var menu in _assignedMenus)
        {
            if (menu.TableName == tableName)
            {
                total += menu.TotalPrice;
            }
        }

        return total;
    }
    
    /// <summary>
    /// 메뉴 단가를 받아 총 금액 갱신
    /// 총금액 = 단가 × 수량
    /// </summary>
    public bool SetTotalPrice(string uniqueMenuKey, float price)
    {
        var menu = GetAssignedMenu(uniqueMenuKey);

        if (menu == null)
        {
            Debug.LogWarning($"메뉴 없음 : {uniqueMenuKey}");
            return false;
        }

        float totalPrice = price;

        menu.TotalPrice = Mathf.Max(0, totalPrice);
        return true;
    }
    
    #endregion

    #region ===================== HELPER =====================

    /// <summary>
    /// 메뉴 고유 키 생성
    /// ex) 김치찌개(1), 김치찌개(2)
    /// </summary>
    private string GenerateUniqueMenuKey(string menuName)
    {
        int index = 1;

        while (true)
        {
            string key = $"{menuName}({index})";

            bool exists = _assignedMenus.Exists(
                m => m.UniqueMenuKey == key);

            if (!exists)
                return key;

            index++;
        }
    }

    #endregion
}

#region ===================== DATA =====================

/// <summary>
/// 할당 메뉴 데이터
/// </summary>
[Serializable]
public class AssignedMenuData
{
    // 실제 메뉴 이름
    public string OriginalMenuName;

    // 테이블 이름
    public string TableName;

    // 내부 고유 키
    public string UniqueMenuKey;

    // 메뉴 수량
    public int Quantity = 1;

    // 총 금액
    public float TotalPrice;

    // 할당된 멤버 목록
    public List<AssignedMemberData> AssignedMembers = new();
}

/// <summary>
/// 멤버별 할당 데이터
/// </summary>
[Serializable]
public class AssignedMemberData
{
    // 멤버 데이터
    public MemberData Member;

    // 할당 금액
    public float AssignedPrice;
}

#endregion