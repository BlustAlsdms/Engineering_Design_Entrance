using System;
using UnityEngine;
using System.Collections.Generic;

public class TablePresenter : MonoBehaviour
{
    [SerializeField] private TableView _tablePrefab;
    [SerializeField] private Transform _parent;

    [Header("창 오브젝트")] 
    [SerializeField] private Window deleteTableWindow;
    
    private Dictionary<int, TableView> _tableMap = new();
    private int _nextId;
    
    private void Start()
    {
        CreateTable();
    }

    // 테이블 생성
    public void CreateTable()
    {
        var table = Instantiate(_tablePrefab, _parent);

        int id = _nextId++;

        table.Initialize(id);
        table.AddTableCallback(HandleAddTable);
        //table.AddMamberCallback();
        table.DeleteTableCallback(ShowDeleteTableWindow);

        _tableMap.Add(id, table);
    }
    
    // 테이블 데이터 추가
    private void HandleAddTable(int id)
    {
        if (_tableMap.TryGetValue(id, out var table))
        {
            table.SetActiveState();
            CreateTable();
        }
    }
    
    // 테이블 삭제 메세지 표시
    private void ShowDeleteTableWindow(int id)
    {
        deleteTableWindow.Setting(() => DeleteTable(id));
    }
    
    // 테이블 삭제
    private bool DeleteTable(int id)
    {
        if (_tableMap.TryGetValue(id, out var table))
        {
            Destroy(table.gameObject);
            _tableMap.Remove(id);

            Debug.Log($"테이블 삭제 완료 : {id}");

            return true;
        }

        return false;
    }
}