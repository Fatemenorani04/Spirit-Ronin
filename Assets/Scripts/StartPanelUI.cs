using UnityEngine;
using UnityEngine.UI;

public class StartPanelUI : MonoBehaviour
{
    [SerializeField] private Button startButton;

    private void OnEnable()
    {
        Time.timeScale = 0f;

        if (startButton == null) return;
        startButton.onClick.RemoveAllListeners();
        startButton.onClick.AddListener(OnStartClicked);
    }

    private void OnDisable()
    {
        Time.timeScale = 1f;
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void OnStartClicked()
    {
        
        Hide();

        GameManager.Instance.StartRun();
    }
}
