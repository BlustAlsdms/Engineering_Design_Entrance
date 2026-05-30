using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MemberView : MonoBehaviour
{
    private string _affiliatedTable;
    private string _memberName;
    private float _price = 0;
    
    private List<string> assignedKeys =  new List<string>();

    [Header("UI")]
    [SerializeField] private LongPressButton _memberButton;
    [SerializeField] private TMP_Text _memberNameText;
    [SerializeField] private TMP_Text _memberPriceText;
    
    [SerializeField] private Image _backgroundImage;

    private Color _originColor;
    private bool isSelected = false;

    private Action<string, string> _onLongClickModifyMember;
    private Action<string, string> _onClickAllocation;

    private bool modifLock = false;

    public string MemberName => _memberName;
    public string AffiliatedTable => _affiliatedTable;
    public List<string> AssignedKeys =>  assignedKeys;

    public void ModifyMemberCallback(Action<string, string> callback) => _onLongClickModifyMember = callback;

    public void SetAllocationCallback(Action<string, string> callback) => _onClickAllocation = callback;

    private void Start()
    {
        _memberPriceText.text = $"({_price}원)";

        // 원래 색 저장
        _originColor = _backgroundImage.color;

        _memberButton.onClick += SetAllocation;
        _memberButton.onLongPress += ModifyMember;
    }

    public void Setting(string tableName, string memberName = null)
    {
        _affiliatedTable = tableName;

        if (memberName != null)
        {
            _memberName = memberName;
            _memberNameText.text = _memberName;
        }
    }

    // 가격 갱신
    public void PriceUpdate(float price, bool isPlus)
    {
        if (isPlus)
        {
            _price += price;
        }
        else
        {
            _price = (_price > price) ? _price - price : 0;
        }

        _memberPriceText.text = $"({_price}원)";
        Debug.Log($"{_memberName} / {_price}");
    }

    // 멤버 수정
    private void ModifyMember()
    {
        if (modifLock) return;

        _onLongClickModifyMember?.Invoke(_affiliatedTable, _memberName);
    }
    
    // 할당된 키 저장
    public void UpdateAssignedKey(string key, bool isSave)
    {
        if (isSave)
        {
            assignedKeys.Add(key);   
        }
        else
        {
            assignedKeys.Remove(key);
        }
    }
    
    

    private void SetAllocation()
    {
        if (!modifLock) return;

        ToggleSelectionColor();
        _onClickAllocation?.Invoke(_affiliatedTable, _memberName);
    }

    // 색상 토글
    private void ToggleSelectionColor()
    {
        isSelected = !isSelected;

        if (isSelected)
        {
            _backgroundImage.color = Color.yellow;
        }
        else
        {
            RestoreColor();
        }
    }

    // 원래 색 복구
    public void RestoreColor()
    {
        isSelected = false;
        _backgroundImage.color = _originColor;
    }

    public void OnLock(bool locked)
    {
        modifLock = locked;
    }

    public void Delete()
    {
        Destroy(gameObject);
    }

    public void PriceSetting(float price)
    {
        _memberPriceText.text = price.ToString();
    }
}