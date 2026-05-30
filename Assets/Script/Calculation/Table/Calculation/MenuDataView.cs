using TMPro;
using System;
using UnityEngine;

public class MenuDataView : MonoBehaviour
{
    [SerializeField] private CalculationView _calculationView;
    
    [Header("UI")]
    [SerializeField] private TMP_Text _menuNameText;
    [SerializeField] private TMP_Text _menuPriceText;
    
    public void Setting(string menuName, float menuPrice)
    {
        gameObject.SetActive(true);
		
        _menuNameText.text = menuName;
        _menuPriceText.text = $"{menuPrice}원";
    }
}