using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MemberInputWindow : MonoBehaviour
{
    [SerializeField] private TablePresenter _tablePresenter;
    
    [Header("UI")] 
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private Button checkButton;
    [SerializeField] private Button cancelButton;
    
    private string _tableName;

    private void Awake()
    {
        gameObject.SetActive(false);
        checkButton.onClick.AddListener(OnClickYes);
        cancelButton.onClick.AddListener(Close);
    }
    
    public void Setting(string tableName)
    {
        gameObject.SetActive(true);

        _tableName = tableName;
        nameInput.text = "";
    }
    
    private void OnClickYes()
    {
        var name = nameInput.text;

        if (string.IsNullOrWhiteSpace(name))
        {
            FloatingTextManager.Instance.ShowText("멤버 이름을 입력하세요.");
            
            
            return;
        }
        
        if (TableManager.Instance.HasMember(_tableName, name))
        {
            FloatingTextManager.Instance.ShowText("이미 존재하는 멤버입니다.");
            return;
        }
        
        _tablePresenter.CreateMember(_tableName, name);
       
        Close();
    }
    
    private void Close()
    {
        nameInput.text = "";
        
        gameObject.SetActive(false);
    }
}