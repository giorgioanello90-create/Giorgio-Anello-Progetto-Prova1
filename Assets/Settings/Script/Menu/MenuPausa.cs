using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuPausa : MonoBehaviour
{
    [Header("Pannelli")]
    [SerializeField] private GameObject pannelloPausa;
    [SerializeField] private GameObject pannelloImpostazioni;
    [Header("HUD")]
    [SerializeField] private GameObject HUD;
    [SerializeField] private TextMeshProUGUI testoEsito;

    [Header("Salvataggi")]
    //[SerializeField] private SistemaSalvataggio salvataggi;
    [SerializeField] private StatistichePersonaggio statisticheGiocatore;

    private InputAction azionePausa;
    private InputActionMap mappaGiocatore;
    private bool inPausa;

    private void Awake()
    {
        azionePausa = InputSystem.actions.FindAction("System/Pause", true);
        mappaGiocatore = InputSystem.actions.FindActionMap("Player", true);
        pannelloPausa.SetActive(false);
        pannelloImpostazioni.SetActive(false);
    }

    private void OnEnable()
    {
        azionePausa.Enable();
    }

    private void Update()
    {
        if (!azionePausa.WasCompletedThisFrame()) return;
        if (!inPausa && statisticheGiocatore != null && statisticheGiocatore.VitaAttuale <= 0) return; //TODO aggiungere statistichegiocatore e check sulla vita pg morto.
        if (pannelloImpostazioni.activeSelf)
        {
            ChiudiImpostazioni();
            ;
        }
        else if (inPausa)
        {
            Riprendi();
        }
        else
        {
            MettiInPausa();
        }
    }

    private void MettiInPausa()
    {
        inPausa = true;
        mappaGiocatore.Disable();
        Time.timeScale = 0f; // fermiamo il tempo di gioco.
        AudioListener.pause = true;
        HUD.SetActive(false);
        pannelloPausa.SetActive(true);
        testoEsito.text = "";
    }

    public void Riprendi()
    {
        inPausa = false;
        Time.timeScale = 1f; // riprendiamo il tempo di gioco.
        AudioListener.pause = false;
        mappaGiocatore.Enable();
        pannelloPausa.SetActive(false);
        pannelloImpostazioni.SetActive(false);
        HUD.SetActive(true);
    }

    public void ChiudiImpostazioni()
    {
        GestoreImpostazioni.Istanza?.Salva();
        pannelloImpostazioni.SetActive(false);
        pannelloPausa.SetActive(true);
    }

    public void ApriImpostazioni()
    {
        pannelloPausa.SetActive(false);
        pannelloImpostazioni.SetActive(true);
    }

    public void SalvaPartita()
    {
        testoEsito.text = inPausa //TODO
            ? "Partita Salvata"
            : "Impossibile salvare";
    }

    public void CaricaPartita()
    {
        if (!inPausa)
        {
            testoEsito.text = "Nessun salvataggio valido";
            return;
        }
        Riprendi();
        SceneManager.LoadScene("Scena_Test");
    }

    public void TornaAlMenu()
    {
        GestoreImpostazioni.Istanza?.Salva();
        Riprendi();
        // Caricare nuova partita modificando stato salvataggio a 0;
        SceneManager.LoadScene("MainMenu");
    }

    private void OnDisable()
    {
        if (inPausa)
        {
            Riprendi();
        }
        azionePausa.Disable();
    }
}
