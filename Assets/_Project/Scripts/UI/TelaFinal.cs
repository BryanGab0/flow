using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TelaFinal : MonoBehaviour
{
    [Header("Painel")]
    [SerializeField] private GameObject painel;

    [Header("Textos")]
    [SerializeField] private TextMeshProUGUI vidaText;
    [SerializeField] private TextMeshProUGUI tempoText;
    [SerializeField] private TextMeshProUGUI moedasText;
    [SerializeField] private TextMeshProUGUI pontosText;

    [Header("Cenas")]
    [SerializeField] private string cenaDoMenu = "Menu";

    private int totalMoedas;

    public bool EstaAberta => painel.activeSelf;

    private void Start()
    {
        painel.SetActive(false);

        totalMoedas = FindObjectsByType<Coin>(FindObjectsSortMode.None).Length;
    }

    public void Mostrar(PlayerHealth vida)
    {
        int restantes = FindObjectsByType<Coin>(FindObjectsSortMode.None).Length;
        int coletadas = totalMoedas - restantes;

        float tempo = Time.timeSinceLevelLoad;
        int minutos = (int)(tempo / 60f);
        int segundos = (int)(tempo % 60f);

        vidaText.text = $"Vida: {vida.CurrentHealth}/{vida.MaxHealth}";
        tempoText.text = $"Tempo: {minutos:00}:{segundos:00}";
        moedasText.text = $"Moedas: {coletadas}/{totalMoedas}";

        if (pontosText != null && GameManager.Instance != null)
        {
            pontosText.text = $"Pontos: {GameManager.Instance.Pontos}";
        }

        painel.SetActive(true);
    }

    public void JogarNovamente()
    {
        if (GameManager.Instance != null) GameManager.Instance.ReiniciarPartida();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VoltarAoMenu()
    {
        if (GameManager.Instance != null) GameManager.Instance.ReiniciarPartida();
        SceneManager.LoadScene(cenaDoMenu);
    }
}