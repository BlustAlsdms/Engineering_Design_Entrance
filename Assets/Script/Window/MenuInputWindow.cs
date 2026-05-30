using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuInputWindow : MonoBehaviour
{
    [SerializeField] private MenuPresenter _menuPresenter;

    [Header("UI")]
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_InputField priceInput;
    [SerializeField] private Button checkButton;
    [SerializeField] private Button cancelButton;
    
    [Header("디버깅")]
    [SerializeField] private string _categoryName;

    private bool _creationPurpose;
    private string _oidMenuName;

    private void Awake()
    {
        checkButton.onClick.AddListener(OnClickYes);
        cancelButton.onClick.AddListener(Close);

        gameObject.SetActive(false);
    }

    public void Setting(string categoryName, bool creationPurpose, string name = null, float price = 0)
    {
        gameObject.SetActive(true);

        _categoryName = categoryName;
        _oidMenuName = name;

        nameInput.text = name ?? "";
        priceInput.text = price.ToString();

        _creationPurpose = creationPurpose;
    }

    private void OnClickYes()
    {
        var menuName = nameInput.text;
        var menuPrice = priceInput.text;

        if (string.IsNullOrWhiteSpace(menuName) || string.IsNullOrWhiteSpace(menuPrice))
        {
            FloatingTextManager.Instance.ShowText("메뉴 이름과 가격을 입력하세요");
            return;
        }

        if (!int.TryParse(menuPrice, out int price))
        {
            FloatingTextManager.Instance.ShowText("가격은 숫자여야만 합니다.");
            return;
        }

        if (MenuManager.Instance.HasMenu(_categoryName, menuName) && _creationPurpose)
        {
            FloatingTextManager.Instance.ShowText("이미 존재하는 메뉴 이름입니다.");
            return;
        }
        
        if (_creationPurpose)
        {
            _menuPresenter.CreateMenu(_categoryName, menuName, menuPrice);
        }
        else
        {
            _menuPresenter.ModifyMenu(_categoryName, _oidMenuName , menuName, menuPrice);
        }
        
        Close();
    }

    private void Close()
    {
        _categoryName = "";
        nameInput.text = "";
        priceInput.text = "";
        gameObject.SetActive(false);
    }
}