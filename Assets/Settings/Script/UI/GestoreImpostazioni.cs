using UnityEngine;
using UnityEngine.Audio;
using static UnityEngine.Rendering.DebugUI;

public class GestoreImpostazioni : MonoBehaviour
{
    public static GestoreImpostazioni Istanza { get; private set; }

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer mixerAudio;

    public float VolumeMaster { get; private set; }
    public float VolumeMusica { get; private set; }
    public float VolumeEffetti { get; private set; }
    public int IndiceQualita { get; private set; }
    public int Larghezza { get; private set; }
    public int Altezza { get; private set; }
    public bool SchermoIntero { get; private set; }

    private void Awake()
    {
        if (Istanza != null && Istanza != this)
        {
            Destroy(gameObject);
            return;
        }

        Istanza = this;
        DontDestroyOnLoad(gameObject);
        VolumeMaster = PlayerPrefs.GetFloat("VolumeMaster", 1f);
        VolumeMusica = PlayerPrefs.GetFloat("VolumeMusica", 1f);
        VolumeEffetti = PlayerPrefs.GetFloat("VolumeEffetit", 1f);
        IndiceQualita = PlayerPrefs.GetInt("Qualita", QualitySettings.GetQualityLevel());
        Larghezza = PlayerPrefs.GetInt("Larghezza", Screen.width);
        Altezza = PlayerPrefs.GetInt("Altezza", Screen.height);
        SchermoIntero = PlayerPrefs.GetInt("SchermoIntero", 1) == 1;

    }

    private void Start()
    {
        ApplicaAudio();
        ApplicaQualita();
        ApplicaRisoluzione();
    }

    private void ApplicaAudio()
    {
        if (mixerAudio == null)
        {
            Debug.LogError("Audio Mixer non assegnato.", this);
            return;
        }

        ImpostaVolumeMixer("VolumeMaster", VolumeMaster);
        ImpostaVolumeMixer("VolumeMusica", VolumeMusica);
        ImpostaVolumeMixer("VolumeEffetti", VolumeEffetti);
    }

    private void ImpostaVolumeMixer(string parametro, float volume)
    {
        float decibel = volume <= 0f
            ? -80f
            : Mathf.Log10(volume) * 20f;

        mixerAudio.SetFloat(parametro, decibel);
    }

    public void CambiaVolumeMaster(float valore)
    {
        VolumeMaster = Mathf.Clamp(valore, 0, 1);
        PlayerPrefs.SetFloat("VolumeMaster", VolumeMaster);
        if (mixerAudio != null)
        {
            ImpostaVolumeMixer("VolumeMaster", VolumeMaster);
        }
    }

    public void CambiaVolumeMusica(float valore)
    {
        VolumeMusica = Mathf.Clamp(valore, 0, 1);
        PlayerPrefs.SetFloat("VolumeMusica", VolumeMusica);
        if (mixerAudio != null)
        {
            ImpostaVolumeMixer("VolumeMusica", VolumeMusica);
        }
    }
    public void CambiaVolumeEffetti(float valore)
    {
        VolumeEffetti = Mathf.Clamp(valore, 0, 1);
        PlayerPrefs.SetFloat("VolumeEffetti", VolumeEffetti);
        if (mixerAudio != null)
        {
            ImpostaVolumeMixer("VolumeEffetti", VolumeEffetti);
        }
    }

    public void CambiaQualita(int indice)
    {
        if (QualitySettings.names.Length == 0) { return; }
        IndiceQualita = Mathf.Clamp(indice, 0, QualitySettings.names.Length - 1);
        ApplicaQualita();
        PlayerPrefs.SetInt("Qualita", IndiceQualita);
    }

    private void ApplicaQualita()
    {
        if (QualitySettings.names.Length == 0) { return; }
        IndiceQualita = Mathf.Clamp(IndiceQualita, 0, QualitySettings.names.Length - 1);
        QualitySettings.SetQualityLevel(IndiceQualita, true);
    }

    public void CambiaRisoluzione(int larghezza, int altezza)
    {
        Larghezza = larghezza;
        Altezza = altezza;
        PlayerPrefs.SetInt("Larghezza", Larghezza);
        PlayerPrefs.SetInt("Altezza", Altezza);
        ApplicaRisoluzione();
    }

    public void CambiaSchermoIntero(bool attivo)
    {
        SchermoIntero = attivo;
        PlayerPrefs.SetInt("SchermoIntero", SchermoIntero ? 1 : 0);
        ApplicaRisoluzione();
    }

    private void ApplicaRisoluzione()
    {
#if !UNITY_EDITOR
        FullScreenMode modalita = SchermoIntero
            ? FullScreenMode.FullScreenWindow
            : FullScreenMode.Windowed;
        Screen.SetResolution(Larghezza, Altezza, modalita);
#endif
    }

    public void Salva()
    {
        PlayerPrefs.Save();
    }
}