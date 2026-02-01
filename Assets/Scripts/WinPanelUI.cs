using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class WinPanelUI : MonoBehaviour
{
    [Header("Texts")]
    [SerializeField] private TMP_Text scoreValueText;
    [SerializeField] private TMP_Text highScoreValueText;

    [Header("Button")]
    [SerializeField] private Button playAgainButton;

    private void OnEnable()
    {
        
        Time.timeScale = 0f;

        if (playAgainButton == null) return;
        playAgainButton.onClick.RemoveAllListeners();
        playAgainButton.onClick.AddListener(OnPlayAgain);
    }

    private void OnDisable()
    {
        
        Time.timeScale = 1f;
    }

    public void Show(int score, int highScore)
    {
        gameObject.SetActive(true);
        if (scoreValueText) scoreValueText.text = score.ToString();
        if (highScoreValueText) highScoreValueText.text = highScore.ToString();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void OnPlayAgain()
    {
        
        Hide();

        GameManager.Instance.PlayAgain();
    }
}
