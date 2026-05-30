using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OrderHistoryWindow : MonoBehaviour
{
    [SerializeField] private OrderDetailView _orderDetailView;

    [Header("UI")]
    [SerializeField] private Button _closeButton;
    [SerializeField] private Transform _container;

    private readonly List<OrderDetailView> views = new();
    
    private Action<string> _deleteCallback;
    
    public void SetDeleteCallback(Action<string> callback) => _deleteCallback = callback;

    private void Start()
    {
        gameObject.SetActive(false);

        if (_closeButton != null)
            _closeButton.onClick.AddListener(Close);
    }

    public void Setting()
    {
        gameObject.SetActive(true);

        ClearViews();

        List<AssignedMenuData> menus = AssignedMenuManager.Instance.GetAssignedMenus();

        foreach (var menu in menus)
        {
            OrderDetailView view = Instantiate(_orderDetailView, _container);

            List<string> members = new();

            foreach (var member in menu.AssignedMembers)
            {
                members.Add(member.Member.memberName);
            }

            view.Setting(menu.UniqueMenuKey, menu.Quantity, menu.TotalPrice, members, OnDeleteMenu);

            views.Add(view);
        }
    }
    
    private void OnDeleteMenu(string menuKey)
    {
        _deleteCallback?.Invoke(menuKey);
        Setting();
    }

    public void Close()
    {
        ClearViews();

        gameObject.SetActive(false);
    }

    private void ClearViews()
    {
        foreach (var view in views)
        {
            if (view != null)
                Destroy(view.gameObject);
        }

        views.Clear();
    }
}