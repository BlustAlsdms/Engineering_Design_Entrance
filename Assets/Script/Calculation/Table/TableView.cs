using System;
using UnityEngine;
using UnityEngine.UI;

public class TableView : MonoBehaviour
{
    private int _id;
 
    [Header("UI")]
    [SerializeField] private LongPressButton _addButton;
    [SerializeField] private LongPressButton _tableButton;
    
    private Action<int> _onClickAddTable;
    private Action _onClickAddMember;
    private Action<int> _onLongClickDeleteTable;
    
    // 초기 세팅
    public void Initialize(int id)
    {
        _id = id;
        
        _addButton.onClick += () => AddTable();
        _tableButton.onClick += () => AddMember();
        _tableButton.onLongPress += () => DeleteTable();
        
        SetEmptyState();
    }

    public void AddTableCallback(Action<int> callback) => _onClickAddTable = callback;
    public void AddMamberCallback(Action callback) =>  _onClickAddMember = callback;
    public void DeleteTableCallback(Action<int> callback) => _onLongClickDeleteTable = callback;

    // 테이블 생성
    private void AddTable()
    {
        _onClickAddTable?.Invoke(_id);
    }
    
    // 멤버 생성
    private void AddMember()
    {
        _onClickAddMember?.Invoke();
    }
    
    // 테이블 삭제
    private void DeleteTable()
    {
        _onLongClickDeleteTable?.Invoke(_id);
    }
    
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
    
    // 테이블 삭제
    private void OnDestroy()
    {
        Destroy(gameObject);
    }
}