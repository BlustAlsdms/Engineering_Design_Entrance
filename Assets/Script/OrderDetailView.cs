using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OrderDetailView : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text _menuNameText;
    [SerializeField] private TMP_Text _priceText;
    [SerializeField] private TMP_Text _memebersText;
    [SerializeField] private Button _deleteButton;

    private string _menuKey;

    private Action<string> _onDelete;

    private void Start()
    {
        _deleteButton.onClick.AddListener(Delete);
    }

    public void Setting(string menuKey, int quantity, float totalPrice, List<string> members, Action<string> onDelete)
    {
        _menuKey = menuKey;
        _onDelete = onDelete;

        _menuNameText.text = $"{menuKey} x{quantity}";
        _priceText.text = totalPrice.ToString("N0");
        _memebersText.text = BuildMemberText(members);
    }

    private void Delete()
    {
        _onDelete?.Invoke(_menuKey);
    }

    private string BuildMemberText(List<string> members)
    {
        if (members == null || members.Count == 0)
            return string.Empty;

        int count = Mathf.Min(5, members.Count);

        List<string> names = new();

        for (int i = 0; i < count; i++)
        {
            names.Add(members[i]);
        }

        string result = string.Join(", ", names);

        if (members.Count > 5)
        {
            result += " .....";
        }

        return result;
    }
}