using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModifyMemberInputWindow : MonoBehaviour
{
    [SerializeField] private TablePresenter _tablePresenter;
    
    [Header("UI")] 
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private Button checkButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private Button deleteButton;
    
    private string _tableName;
    private string _oidMemberName;

    private void Awake()
    {
        gameObject.SetActive(false);
        checkButton.onClick.AddListener(OnClickYes);
        cancelButton.onClick.AddListener(Close);
        deleteButton.onClick.AddListener(OnClickDelete);
    }
    
    public void Setting(string tableName, string name)
    {
        gameObject.SetActive(true);

        _tableName = tableName;
        
        _oidMemberName = name;
        nameInput.text = name;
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
        
        _tablePresenter.ModifyMember(_tableName, name, _oidMemberName);
       
        Close();
    }

    private void OnClickDelete()
    {
        _tablePresenter.DeleteMember(_tableName, _oidMemberName);
        Close();
    }
    
    private void Close()
    {
        nameInput.text = "";
        
        gameObject.SetActive(false);
    }       
}