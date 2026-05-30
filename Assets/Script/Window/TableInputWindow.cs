using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TableInputWindow : MonoBehaviour
{
    [SerializeField] private TablePresenter _tablePresenter;
    
    [Header("UI")] 
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private Button checkButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private Button deleteButton;
    
    private string _tableName;
    
    private void Awake()
    {
        gameObject.SetActive(false);
        checkButton.onClick.AddListener(OnClickYes);
        cancelButton.onClick.AddListener(Close);
        deleteButton.onClick.AddListener(OnClickDelete);
    }

    public void Setting(string name)
    {
        gameObject.SetActive(true);
        _tableName = name;
        nameInput.text = $"{_tableName}";
    }
    
    private void OnClickYes()
    {
        var name = nameInput.text;

        if (string.IsNullOrWhiteSpace(name))
        {
            FloatingTextManager.Instance.ShowText("테이블 이름을 입력하세요.");
            return;
        }
        
        if (TableManager.Instance.HasTable(name))
        {
            FloatingTextManager.Instance.ShowText("이미 존재하는 테이블입니다.");
            return;
        }
        
        _tablePresenter.ModifyTable(name, _tableName);
       
        Close();
    }

    private void OnClickDelete()
    {
        _tablePresenter.DeleteTable(_tableName);
        Close();
    }
    
    private void Close()
    {
        gameObject.SetActive(false);
    }
    
}