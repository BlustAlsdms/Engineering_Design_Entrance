using TMPro;
using UnityEngine;

public class MenuView : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text _text;

    private string affiliation;
    private string menuName;
    private float price;
    
    public string Affiliation => affiliation;
    public string MenuName => menuName;
    public float Price => price;

    public void SetMenu(string affiliation , string menuName, string price = "0")
    {
        this.affiliation = affiliation;
        this.menuName = menuName;
        this.price = float.TryParse(price, out float parsedPrice) ? parsedPrice : 0f;

        _text.text = $"{menuName} : {price}원";
    }
}