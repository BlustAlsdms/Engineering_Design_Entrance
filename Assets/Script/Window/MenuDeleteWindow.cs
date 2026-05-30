using UnityEngine;
using UnityEngine.UI;

public class MenuDeleteWindow : MonoBehaviour
{
    [SerializeField] private MenuPresenter _menuPresenter;
    
    [Header("UI")] 
    [SerializeField] private Button checkButton;
    [SerializeField] private Button cancelButton;

    private string _categoryName;
    private string _menuName;
    private void Awake()
    {
        checkButton.onClick.AddListener(OnClickYes);
        cancelButton.onClick.AddListener(Close);

        gameObject.SetActive(false);
    }
    
    public void Setting(string categoryName, string menuName)
    {
        gameObject.SetActive(true);
        _categoryName = categoryName;
        _menuName = menuName;
    }
    
    private void OnClickYes()
    {
        _menuPresenter.DeleteMenuTransition(_categoryName,  _menuName);
        Close();
    }
    
    private void Close()
    {
        gameObject.SetActive(false);
    }
}