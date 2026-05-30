using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class TablePresenter : MonoBehaviour
{
    [SerializeField] private MenuPresenter _menuPresenter;
    [SerializeField] private TableScrollSnap _tableScrollSnap;
    [SerializeField] private Transform _parent;
    
    [Header("프리팹")]
    [SerializeField] private TableView _tablePrefab;
    [SerializeField] private MemberView _memberPrefab;

    [Header("창 오브젝트")] 
    [SerializeField] private ChoiceWindow deleteTableChoiceWindow;
    [SerializeField] private MemberInputWindow memberInputWindow;
    [SerializeField] private TableInputWindow tableInputWindow;
    [SerializeField] private ModifyMemberInputWindow modifyMemberInputWindow;
    [SerializeField] private OrderHistoryWindow _orderHistoryWindow;
    [SerializeField] private CalculationResultsWindow _calculationResultsWindow;
    
    [Header("UI")]
    [SerializeField] private Button _orderDetailViewButton;
    [SerializeField] private Button _calculationResultButton;

    [Header("디버깅")] 
    [SerializeField] private TableView _view;
    
    private int _nextId = 1;
    
    private RectTransform _parentRect;
    
    private const int MaxMemberCount = 8;
    private const float TABLE_WIDTH = 1080f;
    
    private void Awake()
    {
        _parentRect = _parent as RectTransform;

        _orderDetailViewButton.onClick.AddListener(_orderHistoryWindow.Setting);
        _calculationResultButton.onClick.AddListener(_calculationResultsWindow.Setting);

        _orderHistoryWindow.SetDeleteCallback(DeleteAssignedMenu);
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
            _view.AddMemberCallback(EnterMemberInfo);
            _view.ModifyTableCallback(EnterTableInfo);
            
            TableManager tableManager = TableManager.Instance;
            tableManager.CreateTable(name, _view);
        
            UpdateParentWidth();
        }
        
        _tableScrollSnap.UpdateCurrentTable(0);
    }

    // 테이블 생성
    public void CreateTable()
    {
        var table = Instantiate(_tablePrefab, _parent);

        int id = _nextId++;
        var name = $"테이블 {id}";

        table.Initialize(name);
        table.AddTableCallback(HandleAddTable);
        table.AddMemberCallback(EnterMemberInfo);
        table.ModifyTableCallback(EnterTableInfo);

        TableManager tableManager = TableManager.Instance;
        tableManager.CreateTable(name, table);
        
        UpdateParentWidth();
    }

    // 수정할 테이블 입력
    private void EnterTableInfo(string tableName)
    {
        tableInputWindow.Setting(tableName);
    }
    
    // 테이블 수정
    public void ModifyTable(string tableName, string oidName)
    {
        TableManager tableManager = TableManager.Instance;
        
        tableManager.RenameTable(oidName, tableName);
        
        var table = tableManager.GetTableView(tableName);
        var members = tableManager.GetMembers(tableName);
        
        table.Setting(tableName);
        
        foreach (var member in members)
        {
            member.view.Setting(tableName);
        }
    }
    
    // 테이블 삭제
    public void DeleteTable(string tableName)
    {
        TableManager tableManager = TableManager.Instance;
        
        var table = tableManager.GetTableView(tableName);
        
        var members = tableManager.GetMembers(tableName);
        
        AssignedMenuManager assignedMenuManager = AssignedMenuManager.Instance;
        
        foreach (var member in members)
        {
            var view = member.view;
            var keys = view.AssignedKeys;

            foreach (var key in keys)
            {
                var totalPrice = assignedMenuManager.GetTotalPrice(key);
                
                assignedMenuManager.RemoveMember(key, member.memberName);
                
                var allocateList = assignedMenuManager.GetMembers(key);

                if (allocateList == null) break;
                
                // ✅ 100원 단위 내림
                float baseUnit = 100f;
                var memberCount = allocateList.Count;
                
                float rawBase = totalPrice / memberCount;
                float basePrice = Mathf.Floor(rawBase / baseUnit) * baseUnit;
                float distributedTotal = basePrice * memberCount;
                float remainder = totalPrice - distributedTotal;

                for (int i = 0; i < allocateList.Count; i++)
                {
                    string memberName = allocateList[i].Member.memberName;
                    
                    float finalPrice = basePrice;
                    
                    // 첫 번째 멤버가 나머지 부담
                    if (i == 0)
                    {
                        finalPrice += remainder;
                    }

                    view.PriceUpdate(allocateList[i].AssignedPrice, false);
                    view.PriceUpdate(finalPrice, true);
                    
                    assignedMenuManager.UpdateMemberPrice(key, memberName, finalPrice);
                    
                    var priceResult =  assignedMenuManager.GetTableTotalPrice(table.TableName);
                    table.PriceTextUpdata(priceResult);
                }
            }
        }
        
        tableManager.ClearTable(tableName);
        tableManager.DeleteTable(tableName);

        table.Delete();
        UpdateParentWidth();
    }
    
    // 생성할 멤버 정보 입력
    private void EnterMemberInfo(string tableName)
    {
        memberInputWindow.Setting(tableName);
    }
    
    // 멤버 생성
    public void CreateMember(string tableName, string memberName)
    {
        TableManager tableManager = TableManager.Instance;
        var table = tableManager.GetTableView(tableName);
        
        var count = table.CurMemberCount;
        
        if (table != null)
        {
            if (count >= MaxMemberCount)
            {
                FloatingTextManager.Instance.ShowText("최대 인원입니다.");
                return;
            }
            
            var member = Instantiate(_memberPrefab, table.MemberContainer);

            member.ModifyMemberCallback(ModifyMember);
            
            member.Setting(tableName, memberName);
            tableManager.CreateMember(tableName, memberName, member);
            
            var members =  tableManager.GetMembers(tableName);
            table.UpdateCount(count + 1);
            table.UpdateMemberPositions(members);
        }
        else
        {
            FloatingTextManager.Instance.ShowText($"{tableName}라는 테이블은 존재하지 않습니다.");
        }
    }
    
    // 테이블 데이터 추가
    private void HandleAddTable(string tableName)
    {
        TableManager tableManager = TableManager.Instance;
        var table = tableManager.GetTableView(tableName);
        
        if (table != null)
        {
            table.SetActiveState(true);
            CreateTable();
        }
        else
        {
            FloatingTextManager.Instance.ShowText($"{tableName}라는 테이블은 존재하지 않습니다.");
        }
    }
    
    // 멤버 수정 입력 창
    public void ModifyMember(string tableName, string memberName)
    {
        modifyMemberInputWindow.Setting(tableName, memberName);
    }
    
    // 멤버 수정
    public void ModifyMember(string tableName, string memberName, string oidMemberName)
    {
        TableManager tableManager = TableManager.Instance;
        tableManager.RenameMember(tableName, oidMemberName, memberName);
        
        var member =  tableManager.GetMemberView(tableName, memberName);
        member.Setting(tableName, memberName);
    }
    
    // 멤버 삭제
    public void DeleteMember(string tableName, string memberName)
    {
        TableManager tableManager = TableManager.Instance;
        AssignedMenuManager assignedMenuManager = AssignedMenuManager.Instance;
        
        var table =  tableManager.GetTableView(tableName);
        var members =  tableManager.GetMembers(tableName);
        var member = tableManager.GetMemberView(tableName,  memberName);
        
        var keys = member.AssignedKeys;

        foreach (var key in keys)
        {
            var totalPrice = assignedMenuManager.GetTotalPrice(key);
                
            assignedMenuManager.RemoveMember(key, memberName);
                
            var allocateList = assignedMenuManager.GetMembers(key);

            if (allocateList == null) break;
            
            // ✅ 100원 단위 내림
            float baseUnit = 100f;
            var memberCount = allocateList.Count;
                
            float rawBase = totalPrice / memberCount;
            float basePrice = Mathf.Floor(rawBase / baseUnit) * baseUnit;
            float distributedTotal = basePrice * memberCount;
            float remainder = totalPrice - distributedTotal;

            for (int i = 0; i < allocateList.Count; i++)
            {
                MemberView memberView = allocateList[i].Member.view;
                string name = allocateList[i].Member.memberName;
                    
                float finalPrice = basePrice;
                    
                // 첫 번째 멤버가 나머지 부담
                if (i == 0)
                {
                    finalPrice += remainder;
                }

                memberView.PriceUpdate(allocateList[i].AssignedPrice, false);
                memberView.PriceUpdate(finalPrice, true);
                        
                assignedMenuManager.UpdateMemberPrice(key, name, finalPrice);
                
                var priceResult =  assignedMenuManager.GetTableTotalPrice(table.TableName);
                table.PriceTextUpdata(priceResult);
            }
        }
        
        tableManager.DeleteMember(tableName, memberName);
        member.Delete();

        if (members.Count > 0)
        {
            table.UpdateCount(table.CurMemberCount - 1);
            table.UpdateMemberPositions(members);   
        }
    }

    // 데이터 삭제로 인한 테이블과 멤버 업데이트
    private void DeleteAssignedMenu(string menuKey)
    {
        AssignedMenuManager assignedMenuManager = AssignedMenuManager.Instance;

        var tableName = assignedMenuManager.GetTableName(menuKey);
        var table = TableManager.Instance.GetTableView(tableName);
        var members = assignedMenuManager.GetMembers(menuKey);
        
        foreach (var member in members)
        {
            var memberPrice = assignedMenuManager.GetMemberPrice(menuKey, member.Member.memberName);
            member.Member.view.PriceUpdate(memberPrice, false);
        }
        
        assignedMenuManager.DeleteAssignedMenu(menuKey);
        
        var priceResult =  assignedMenuManager.GetTableTotalPrice(table.TableName);
        table.PriceTextUpdata(priceResult);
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