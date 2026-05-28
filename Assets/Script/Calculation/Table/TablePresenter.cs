using System;
using UnityEngine;
using System.Collections.Generic;

public class TablePresenter : MonoBehaviour
{
    [SerializeField] private Transform _parent;
    
    [Header("프리팹")]
    [SerializeField] private TableView _tablePrefab;
    [SerializeField] private MemberView _memberPrefab;

    [Header("창 오브젝트")] 
    [SerializeField] private ChoiceWindow deleteTableChoiceWindow;

    [Header("디버깅")] 
    [SerializeField] private TableView _view;
    
    private int _nextId = 1;
    
    private RectTransform _parentRect;
    
    private const int MaxMemberCount = 8;
    private const float TABLE_WIDTH = 1080f;
    
    private void Awake()
    {
        _parentRect = _parent as RectTransform;
    }
    
    private void Start()
    {
        if (_view == null)
        {
            CreateTable();    
        }
        else
        {
            var name = "테스트";
            
            _view.Initialize(name);
            _view.AddTableCallback(HandleAddTable);
            _view.AddMemberCallback(CreateMember);
            _view.ModifyTableCallback(ModifyTable);
            
            TableManager tableManager = TableManager.Instance;
            tableManager.CreateTable(name, _view);
        
            UpdateParentWidth();
        }
    }

    // 테이블 생성
    public void CreateTable()
    {
        var table = Instantiate(_tablePrefab, _parent);

        int id = _nextId++;
        var name = $"테이블 {id}";

        table.Initialize(name);
        table.AddTableCallback(HandleAddTable);
        table.AddMemberCallback(CreateMember);
        table.ModifyTableCallback(ModifyTable);

        TableManager tableManager = TableManager.Instance;
        tableManager.CreateTable(name, table);
        
        UpdateParentWidth();
    }
    
    // 멤버 생성
    private void CreateMember(string tableName)
    {
        TableManager tableManager = TableManager.Instance;
        var table = tableManager.GetTableView(tableName);

        var name = table.TableName;
        var count = table.CurMemberCount;
        
        if (table != null)
        {
            if (count >= MaxMemberCount)
            {
                Debug.Log("최대 인원입니다.");
                return;
            }
            
            var member = Instantiate(_memberPrefab, table.MemberContainer);
            
            tableManager.CreateMember(name, $"멤버 {count}", member);
            
            var members =  tableManager.GetMembers(name);
            table.UpdateCount(count + 1);
            table.UpdateMemberPositions(members);
        }
        else
        {
            Debug.LogError($"{tableName}라는 테이블은 존재하지 않습니다.");
        }
    }
    
    // 테이블 데이터 추가
    private void HandleAddTable(string tableName)
    {
        TableManager tableManager = TableManager.Instance;
        var table = tableManager.GetTableView(tableName);
        
        if (table != null)
        {
            table.SetActiveState();
            CreateTable();
        }
        else
        {
            Debug.LogError($"{tableName}라는 테이블은 존재하지 않습니다.");
        }
    }
    
    // 테이블 수정
    private void ModifyTable(string tableName)
    {
        
    }
    
    // 테이블 컨테이너 크기 갱신
    private void UpdateParentWidth()
    {
        if (_parentRect == null) return;
        
        TableManager tableManager = TableManager.Instance;
        var count = tableManager.GetTableCount();
        
        _parentRect.sizeDelta = new Vector2(count * TABLE_WIDTH, _parentRect.sizeDelta.y);
    }
}