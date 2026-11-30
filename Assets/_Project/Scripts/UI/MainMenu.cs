using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Painéis")]
    [SerializeField] private GameObject coverPanel;
    [SerializeField] private GameObject creditsPanel;

    [Header("Cena do jogo")]
    [SerializeField] private string gameSceneName = "Main";

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ShowCover();
    }

    public void Play()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void ShowCredits()
    {
        coverPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void ShowCover()
    {
        coverPanel.SetActive(true);
        creditsPanel.SetActive(false);
    }
}