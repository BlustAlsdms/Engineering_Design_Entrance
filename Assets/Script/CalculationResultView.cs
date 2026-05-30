using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CalculationResultView : MonoBehaviour
{
    [SerializeField] private TMP_Text _menuNameText;
    [SerializeField] private TMP_Text _priceText;
    [SerializeField] private TMP_Text _menusText;

    public void Setting(string memberName, float totalPrice, List<string> menus)
    {
        _menuNameText.text = memberName;
        _priceText.text = $"{totalPrice:N0}원";
        _menusText.text = BuildMenuText(menus);
    }

    private string BuildMenuText(List<string> menus)
    {
        if (menus == null || menus.Count == 0)
            return string.Empty;

        int count = Mathf.Min(10, menus.Count);

        List<string> visibleMenus = new();

        for (int i = 0; i < count; i++)
        {
            visibleMenus.Add(menus[i]);
        }

        string result = string.Join(", ", visibleMenus);

        if (menus.Count > 10)
        {
            result += " .....";
        }

        return result;
    }
}