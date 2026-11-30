using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuPausa : MonoBehaviour
{
    public static bool Pausado { get; private set; }

    [SerializeField] private GameObject painel;
    [SerializeField] private TelaFinal telaFinal;
    [SerializeField] private string cenaDoMenu = "Menu";

    private void Start()
    {
        Pausado = false;
        Time.timeScale = 1f;
        painel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (telaFinal != null && telaFinal.EstaAberta) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (Pausado) Continuar();
            else Pausar();
        }
    }

    public void Pausar()
    {
        Pausado = true;
        Time.timeScale = 0f;
        painel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Continuar()
    {
        Pausado = false;
        Time.timeScale = 1f;
        painel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void VoltarAoMenu()
    {
        Pausado = false;
        Time.timeScale = 1f;
        if (GameManager.Instance != null) GameManager.Instance.ReiniciarPartida();
        SceneManager.LoadScene(cenaDoMenu);
    }
}