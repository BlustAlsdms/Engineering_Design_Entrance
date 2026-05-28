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
    
    private bool _creationPurpose;
    private string _tableName;
    private string _oidMemberName;

    private void Awake()
    {
        gameObject.SetActive(false);
        checkButton.onClick.AddListener(OnClickYes);
        cancelButton.onClick.AddListener(Close);
    }
    
    public void Setting(string tableName, bool creationPurpose, string name = null)
    {
        gameObject.SetActive(true);

        _tableName = tableName;
        _oidMemberName = name;
        
        nameInput.text = name ?? "";

        _creationPurpose = creationPurpose;
    }
    
    private void OnClickYes()
    {
        var name = nameInput.text;

        if (string.IsNullOrWhiteSpace(name))
        {
            Debug.Log("멤버 이름을 입력하세요.");
            return;
        }
        
        if (TableManager.Instance.HasMember(_tableName, name) && _creationPurpose)
        {
            Debug.Log("이미 존재하는 멤버입니다.");
            return;
        }
        
        if (_creationPurpose)
        {
            _tablePresenter.CreateMember(_tableName, name);
        }
        else
        {
            _tablePresenter.ModifyMember(_tableName, name, _oidMemberName);
        }
       
        Close();
    }
    
    private void Close()
    {
        nameInput.text = "";
        
        gameObject.SetActive(false);
    }
}