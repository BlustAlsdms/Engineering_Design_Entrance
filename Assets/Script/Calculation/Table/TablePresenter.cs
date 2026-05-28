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
    [SerializeField] private TableView view;
    
    private Dictionary<int, TableView> _tableMap = new(); 
    private Dictionary<int, List<(int, MemberView)>> _memberMap = new();
    private int _nextId;
    
    private RectTransform _parentRect;
    private const float TABLE_WIDTH = 1080f;
    
    private void Awake()
    {
        _parentRect = _parent as RectTransform;
    }
    
    private void Start()
    {
        if (view == null)
        {
            CreateTable();    
        }
        else
        {
            view.Initialize(224);
            view.AddTableCallback(HandleAddTable);
            view.AddMemberCallback(CreateMember);
            view.DeleteTableCallback(ShowDeleteTableWindow);
            _tableMap.Add(224, view);
        
            UpdateParentWidth();
        }
    }

    // 테이블 생성
    public void CreateTable()
    {
        var table = Instantiate(_tablePrefab, _parent);

        int id = _nextId++;

        table.Initialize(id);
        table.AddTableCallback(HandleAddTable);
        table.AddMemberCallback(CreateMember);
        table.DeleteTableCallback(ShowDeleteTableWindow);

        _tableMap.Add(id, table);
        
        UpdateParentWidth();
    }
    
    // 멤버 생성
    private void CreateMember(int tableId)
    {
        if (_tableMap.TryGetValue(tableId, out var table))
        {
            table.CreateMember(_memberPrefab);
        }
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
        deleteTableChoiceWindow.Setting(() => DeleteTable(id));
    }
    
    // 테이블 삭제
    private bool DeleteTable(int id)
    {
        if (_tableMap.TryGetValue(id, out var table))
        {
            Destroy(table.gameObject);
            _tableMap.Remove(id);
            UpdateParentWidth();
            
            Debug.Log($"테이블 삭제 완료 : {id}");

            return true;
        }

        return false;
    }
    
    // 테이블 컨테이너 크기 갱신
    private void UpdateParentWidth()
    {
        if (_parentRect == null) return;

        int count = _tableMap.Count;
        _parentRect.sizeDelta = new Vector2(count * TABLE_WIDTH, _parentRect.sizeDelta.y);
    }
}