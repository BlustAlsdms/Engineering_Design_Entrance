using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MemberView : MonoBehaviour
{
    private string _affiliatedTable;
    private string _memberName;
    private int _price = 0;

    [Header("UI")]
    [SerializeField] private LongPressButton _memberButton;
    [SerializeField] private TMP_Text _memberNameText;
    [SerializeField] private TMP_Text _memberPriceText;

    private Action<string, string> _onLongClickModifyMember;
    
    public string MemberName => _memberName;
    
    public void ModifyMemberCallback(Action<string, string> callback) =>  _onLongClickModifyMember = callback;

    private void ModifyMember() => _onLongClickModifyMember?.Invoke(_affiliatedTable, _memberName);        // 멤버 수정

    private void Start()
    {
        _memberPriceText.text = $"({_price}원)";
    }

    public void Setting(string tableName, string memberName)
    {
        _affiliatedTable = tableName;
        _memberName = memberName;

        _memberButton.onLongPress += ModifyMember;
        
        _memberNameText.text = _memberName;
    }

    public void Delete()
    {
        Destroy(gameObject);
    }

    public void PriceSetting(int price)
    {
        _memberPriceText.text = price.ToString();   
    }
}