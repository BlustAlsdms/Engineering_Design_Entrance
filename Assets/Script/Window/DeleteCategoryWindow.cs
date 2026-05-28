using UnityEngine;
using UnityEngine.UI;

public class DeleteCategoryWindow : MonoBehaviour
{
    [SerializeField] private MenuPresenter _menuPresenter;
    
    [Header("UI")] 
    [SerializeField] private Button checkButton;
    [SerializeField] private Button cancelButton;
    
    private void Awake()
    {
        checkButton.onClick.AddListener(OnClickYes);
        cancelButton.onClick.AddListener(Close);

        gameObject.SetActive(false);
    }
    
    public void Setting()
    {
        gameObject.SetActive(true);
    }
    
    private void OnClickYes()
    {
        _menuPresenter.DeleteCategoryTransition();
        Close();
    }
    
    private void Close()
    {
        gameObject.SetActive(false);
    }
}