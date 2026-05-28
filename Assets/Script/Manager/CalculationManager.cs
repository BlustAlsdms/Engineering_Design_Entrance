using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 계산 관련 데이터 관리 매니저
/// </summary>
public class CalculationManager : Singleton<CalculationManager>
{
    [SerializeField]
    private List<TableData> _tables = new List<TableData>();

    #region ===================== TABLE =====================

    /// <summary>
    /// 새로운 테이블 생성
    /// </summary>
    public bool CreateTable(string tableName, TableView view)
    {
        if (GetTableData(tableName) != null)
        {
            Debug.LogWarning($"이미 존재하는 테이블 : {tableName}");
            return false;
        }

        _tables.Add(new TableData
        {
            tableName = tableName,
            view = view
        });

        return true;
    }

    /// <summary>
    /// 테이블 View 반환
    /// </summary>
    public TableView GetTableView(string tableName)
    {
        var table = GetTableData(tableName);
        return table?.view;
    }

    /// <summary>
    /// 테이블 삭제
    /// </summary>
    public bool DeleteTable(string tableName)
    {
        var table = GetTableData(tableName);

        if (table == null)
        {
            Debug.LogWarning($"테이블 없음 : {tableName}");
            return false;
        }

        return _tables.Remove(table);
    }

    /// <summary>
    /// 테이블 이름 변경
    /// </summary>
    public bool RenameTable(string oldName, string newName)
    {
        var table = GetTableData(oldName);

        if (table == null)
        {
            Debug.LogWarning($"테이블 없음 : {oldName}");
            return false;
        }

        if (GetTableData(newName) != null)
        {
            Debug.LogWarning($"이미 존재하는 이름 : {newName}");
            return false;
        }

        table.tableName = newName;

        return true;
    }

    /// <summary>
    /// 특정 테이블의 멤버 리스트 반환
    /// </summary>
    public List<MemberData> GetMembers(string tableName)
    {
        var table = GetTableData(tableName);

        return table?.members;
    }

    /// <summary>
    /// 특정 테이블 내부 멤버 전체 삭제
    /// </summary>
    public bool ClearTable(string tableName)
    {
        var table = GetTableData(tableName);

        if (table == null)
            return false;

        table.members.Clear();

        return true;
    }

    #endregion

    #region ===================== MEMBER =====================

    /// <summary>
    /// 멤버 생성
    /// </summary>
    public bool CreateMember(string tableName, string memberName, MemberView memberView)
    {
        var table = GetTableData(tableName);

        if (table == null)
        {
            Debug.LogWarning($"테이블 없음 : {tableName}");
            return false;
        }

        if (GetMemberData(table, memberName) != null)
        {
            Debug.LogWarning($"이미 존재하는 멤버 : {memberName}");
            return false;
        }

        table.members.Add(new MemberData
        {
            memberName = memberName,
            view = memberView
        });

        return true;
    }

    /// <summary>
    /// 멤버 View 반환
    /// </summary>
    public MemberView GetMemberView(string tableName, string memberName)
    {
        var table = GetTableData(tableName);

        if (table == null)
            return null;

        var member = GetMemberData(table, memberName);

        return member?.view;
    }

    /// <summary>
    /// 멤버 정보 갱신
    /// </summary>
    public bool UpdateMember(string tableName, string memberName, MemberView newView = null)
    {
        var member = GetMemberData(tableName, memberName);

        if (member == null)
        {
            Debug.LogWarning($"멤버 없음 : {memberName}");
            return false;
        }

        if (newView != null)
        {
            member.view = newView;
        }

        return true;
    }

    /// <summary>
    /// 멤버 삭제
    /// </summary>
    public bool DeleteMember(string tableName, string memberName)
    {
        var table = GetTableData(tableName);

        if (table == null)
            return false;

        var member = GetMemberData(table, memberName);

        if (member == null)
            return false;

        return table.members.Remove(member);
    }

    /// <summary>
    /// 멤버를 다른 테이블로 이동
    /// </summary>
    public bool MoveMember(string oldTable, string newTable, string memberName)
    {
        var from = GetTableData(oldTable);
        var to = GetTableData(newTable);

        if (from == null || to == null)
        {
            Debug.LogWarning("테이블 없음");
            return false;
        }

        var member = GetMemberData(from, memberName);

        if (member == null)
        {
            Debug.LogWarning("멤버 없음");
            return false;
        }

        if (GetMemberData(to, memberName) != null)
        {
            Debug.LogWarning("이미 동일 이름 멤버 존재");
            return false;
        }

        from.members.Remove(member);
        to.members.Add(member);

        return true;
    }

    /// <summary>
    /// 멤버 이름 변경
    /// </summary>
    public bool RenameMember(string tableName, string oldName, string newName)
    {
        var table = GetTableData(tableName);

        if (table == null)
        {
            Debug.LogWarning($"테이블 없음 : {tableName}");
            return false;
        }

        var member = GetMemberData(table, oldName);

        if (member == null)
        {
            Debug.LogWarning($"멤버 없음 : {oldName}");
            return false;
        }

        if (GetMemberData(table, newName) != null)
        {
            Debug.LogWarning($"이미 존재하는 멤버 이름 : {newName}");
            return false;
        }

        member.memberName = newName;

        return true;
    }

    #endregion

    #region ===================== CHECK =====================

    /// <summary>
    /// 테이블 존재 여부 확인
    /// </summary>
    public bool HasTable(string tableName)
        => GetTableData(tableName) != null;

    /// <summary>
    /// 멤버 존재 여부 확인
    /// </summary>
    public bool HasMember(string tableName, string memberName)
        => GetMemberView(tableName, memberName) != null;

    #endregion

    #region ===================== GETTER =====================

    /// <summary>
    /// 전체 테이블 리스트 반환
    /// </summary>
    public List<TableData> GetAllTables()
        => _tables;

    /// <summary>
    /// 전체 테이블 개수 반환
    /// </summary>
    public int GetTableCount()
        => _tables.Count;

    /// <summary>
    /// 특정 테이블의 멤버 수 반환
    /// </summary>
    public int GetMemberCount(string tableName)
    {
        var table = GetTableData(tableName);

        return table?.members.Count ?? 0;
    }

    #endregion

    #region ===================== HELPERS =====================

    /// <summary>
    /// 테이블 데이터 검색
    /// </summary>
    public TableData GetTableData(string tableName)
    {
        return _tables.Find(t => t.tableName == tableName);
    }

    /// <summary>
    /// 특정 테이블 내부 멤버 검색
    /// </summary>
    private MemberData GetMemberData(TableData table, string memberName)
    {
        return table.members.Find(m => m.memberName == memberName);
    }

    /// <summary>
    /// 테이블 이름과 멤버 이름으로 멤버 검색
    /// </summary>
    private MemberData GetMemberData(string tableName, string memberName)
    {
        var table = GetTableData(tableName);

        return table == null
            ? null
            : GetMemberData(table, memberName);
    }

    #endregion
}

#region ===================== DATA =====================

/// <summary>
/// 테이블 데이터
/// </summary>
[Serializable]
public class TableData
{
    public string tableName;
    public TableView view;

    // 테이블 내부 멤버 목록
    public List<MemberData> members = new List<MemberData>();
}

/// <summary>
/// 멤버 데이터
/// </summary>
[Serializable]
public class MemberData
{
    public string memberName;
    public MemberView view;
}

#endregion