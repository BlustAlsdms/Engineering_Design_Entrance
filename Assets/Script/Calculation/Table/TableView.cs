using TMPro;
using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;


public class TableView : MonoBehaviour
{
    private string _tableName;
    
    [Header("UI")]
    [SerializeField] private TMP_Text _tableNameText;
    [SerializeField] private TMP_Text _tablePriceText;
    [SerializeField] private LongPressButton _addButton;
    [SerializeField] private LongPressButton _tableButton;
    
    [Header("멤버 부모")]
    [SerializeField] private Transform memberContainer;
    
    [Header("설정")]
    [SerializeField] private float memberRadius = 150f;          // 멤버 배치의 기준 반지름

    private int _curMemberCount = 0;
    private float _price = 0;
    
    private Action<string> _onClickAddTable;
    private Action<string> _onClickAddMember;
    private Action<string> _onLongClickModifyTable;
    
    public string TableName => _tableName;
    public int CurMemberCount => _curMemberCount;
    public Transform MemberContainer => memberContainer;
    
    // 멤버 수 갱신
    public void UpdateCount(int count) =>  _curMemberCount = count;

    // 콜백 전달
    public void AddTableCallback(Action<string> callback) => _onClickAddTable = callback;
    public void AddMemberCallback(Action<string> callback) =>  _onClickAddMember = callback;
    public void ModifyTableCallback(Action<string> callback) =>  _onLongClickModifyTable = callback;
    
    private void AddTable() => _onClickAddTable?.Invoke(_tableName);                   // 테이블 생성
    private void AddMember() => _onClickAddMember?.Invoke(_tableName);                 // 멤버 생성
    private void ModifyTable() => _onLongClickModifyTable?.Invoke(_tableName);          // 테이블 수정
    
    // 초기 세팅
    public void Initialize(string name)
    {
        _tableName = name;
        _addButton.onClick += AddTable;
        _tableButton.onClick += AddMember;
        _tableButton.onLongPress += ModifyTable;    
        
        SetActiveState(false);
        Setting(name);
    }
    
    // 정보 세팅
    public void Setting(string tableName)
    {
        _tableName = tableName;
        _tableNameText.text = tableName;
    }
    
    // 가격 텍스트 업데이트
    public void PriceTextUpdata(float price, bool isPlus)
    {
        if (isPlus)
        {
            _price += price;
        }
        else
        {
            _price = (_price > price) ? _price - price : 0;
        }
        
        _tablePriceText.text = $"{_price}원";
    }
    
    // 테이블 활성화 여부
    public void SetActiveState(bool isActive)
    {
        _addButton.gameObject.SetActive(!isActive);
        _tableButton.gameObject.SetActive(isActive);
    }
    
    // 테이블 삭제
    public void Delete()
    {
        Destroy(gameObject);
    }
    
    // 멤버들 배열 맞추기
    public void UpdateMemberPositions(List<MemberData> members)
    {
        int count = _curMemberCount;

        float angleStep = 360f / count;

        for (int i = 0; i < count; i++)
        {
            float angle = (90f + angleStep * i) * Mathf.Deg2Rad;

            float x = Mathf.Cos(angle) * memberRadius;
            float y = Mathf.Sin(angle) * memberRadius;

            members[i].view.transform.localPosition = new Vector3(x, y, 0f);
        }
    }
}