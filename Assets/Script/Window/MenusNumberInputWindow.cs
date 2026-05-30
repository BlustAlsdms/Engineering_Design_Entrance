using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenusNumberInputWindow : MonoBehaviour
{
    [SerializeField] private MenuPresenter _menuPresenter;

    [Header("UI")] 
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private Button checkButton;
    [SerializeField] private Button cancelButton;

    private MenuView view;
    
    private void Awake()
    {
        checkButton.onClick.AddListener(OnClickYes);
        cancelButton.onClick.AddListener(Close);

        gameObject.SetActive(false);
    }

    public void Setting(MenuView info)
    {
        gameObject.SetActive(true);
        nameInput.text = "1";
        view = info;
    }
    
    private void OnClickYes()
    {
        var name = nameInput.text;

        if (!int.TryParse(name, out int n))
        {
            FloatingTextManager.Instance.ShowText("수량은 숫자여야 합니다.");
            return;
        }

        if (n <= 0)
        {
            FloatingTextManager.Instance.ShowText("수량은 0과 음수가 아니여야 합니다.");
            return;
        }

        _menuPresenter.OnCalculationMode(view, n);
        Close();
    }
    
    private void Close()
    {
        view = null;
        gameObject.SetActive(false);
    }
}