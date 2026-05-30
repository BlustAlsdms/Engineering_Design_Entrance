using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CalculationResultsWindow : MonoBehaviour
{
    [SerializeField] private CalculationResultView _orderDetailView;

    [Header("UI")]
    [SerializeField] private Button _closeButton;
    [SerializeField] private Transform _container;

    private readonly List<CalculationResultView> views = new();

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

        List<AssignedMenuData> assignedMenus = AssignedMenuManager.Instance.GetAssignedMenus();

        Dictionary<string, MemberCalculationResult> results = new();

        foreach (var menu in assignedMenus)
        {
            foreach (var member in menu.AssignedMembers)
            {
                string memberName = member.Member.memberName;

                if (!results.TryGetValue(memberName, out var result))
                {
                    result = new MemberCalculationResult
                    {
                        MemberName = memberName
                    };

                    results.Add(memberName, result);
                }

                result.TotalPrice += member.AssignedPrice;

                result.Menus.Add(
                    $"{menu.OriginalMenuName}(x{menu.Quantity})" +
                    $"{{{member.AssignedPrice:N0}원}}");
            }
        }

        foreach (var result in results.Values)
        {
            CalculationResultView view =
                Instantiate(_orderDetailView, _container);

            view.Setting(
                result.MemberName,
                result.TotalPrice,
                result.Menus);

            views.Add(view);
        }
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

[Serializable]
public class MemberCalculationResult
{
    public string MemberName;
    public float TotalPrice;
    public List<string> Menus = new();
}