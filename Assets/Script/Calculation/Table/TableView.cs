using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;


public class TableView : MonoBehaviour
{
    private int _id;
 
    [Header("UI")]
    [SerializeField] private LongPressButton _addButton;
    [SerializeField] private LongPressButton _tableButton;
    
    [Header("멤버 부모")]
    [SerializeField] private Transform memberContainer;
    
    [Header("설정")]
    [SerializeField] private float memberRadius = 150f;          // 멤버 배치의 기준 반지름
    
    private List<MemberView> _members = new();
    private const int MaxMemberCount = 8;
    
    private Action<int> _onClickAddTable;
    private Action<int> _onClickAddMember;
    private Action<int> _onLongClickDeleteTable;
    
    // 초기 세팅
    public void Initialize(int id)
    {
        _id = id;
        
        _addButton.onClick += AddTable;
        _tableButton.onClick += AddMember;
        _tableButton.onLongPress += DeleteTable;    
        
        SetEmptyState();
    }

    // 콜백 전달
    public void AddTableCallback(Action<int> callback) => _onClickAddTable = callback;
    public void AddMemberCallback(Action<int> callback) =>  _onClickAddMember = callback;
    public void DeleteTableCallback(Action<int> callback) => _onLongClickDeleteTable = callback;
    
    private void AddTable() => _onClickAddTable?.Invoke(_id);                   // 테이블 생성
    private void AddMember() => _onClickAddMember?.Invoke(_id);                 // 멤버 생성
    private void DeleteTable() => _onLongClickDeleteTable?.Invoke(_id);         // 테이블 삭제
    
    // 테이블 비활성화
    public void SetEmptyState()
    {
        _addButton.gameObject.SetActive(true);
        _tableButton.gameObject.SetActive(false);
    }
    
    // 테이블 활성화
    public void SetActiveState()
    {
        _addButton.gameObject.SetActive(false);
        _tableButton.gameObject.SetActive(true);
    }
    
    // 멤버 생성
    public void CreateMember(MemberView memberPrefab)
    {
        if (_members.Count >= MaxMemberCount)
        {
            Debug.Log("최대 인원입니다.");
            return;
        }

        var member = Instantiate(memberPrefab, memberContainer);

        _members.Add(member);

        UpdateMemberPositions();
    }
    
    // 테이블 삭제
    private void OnDestroy()
    {
        Destroy(gameObject);
    }
    
    private void UpdateMemberPositions()
    {
        int count = _members.Count;

        float angleStep = 360f / count;

        for (int i = 0; i < count; i++)
        {
            float angle = (90f + angleStep * i) * Mathf.Deg2Rad;

            float x = Mathf.Cos(angle) * memberRadius;
            float y = Mathf.Sin(angle) * memberRadius;

            _members[i].transform.localPosition = new Vector3(x, y, 0f);
        }
    }
}