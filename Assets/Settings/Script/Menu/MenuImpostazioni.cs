using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuImpostazioni : MonoBehaviour
{
    [Header("Grafica")]
    [SerializeField] private TMP_Dropdown dropdownRisoluzione;
    [SerializeField] private TMP_Dropdown dropdownQualita;
    [SerializeField] private Toggle toggleSchermoIntero;

    [Header("Audio")]
    [SerializeField] private Slider sliderGenerale;
    [SerializeField] private Slider sliderMusica;
    [SerializeField] private Slider sliderEffetti;

    private GestoreImpostazioni impostazioni;
    private readonly List<Vector2Int> risoluzioni = new List<Vector2Int>();

    private void Start()
    {
        impostazioni = GestoreImpostazioni.Istanza;
        if (impostazioni == null)
        {
            Debug.LogError("GestoreImpostazioni non presente.", this);
            return;
        }
        PreparaRisoluzioni();
        PreparaQualita();
        toggleSchermoIntero.SetIsOnWithoutNotify(impostazioni.SchermoIntero);
        sliderGenerale.SetValueWithoutNotify(impostazioni.VolumeMaster);
        sliderMusica.SetValueWithoutNotify(impostazioni.VolumeMusica);
        sliderEffetti.SetValueWithoutNotify(impostazioni.VolumeEffetti);
        dropdownRisoluzione.onValueChanged.AddListener(CambiaRisoluzione);
        dropdownQualita.onValueChanged.AddListener(impostazioni.CambiaQualita);
        toggleSchermoIntero.onValueChanged.AddListener(impostazioni.CambiaSchermoIntero);
        sliderGenerale.onValueChanged.AddListener(impostazioni.CambiaVolumeMaster);
        sliderMusica.onValueChanged.AddListener(impostazioni.CambiaVolumeMusica);
        sliderEffetti.onValueChanged.AddListener(impostazioni.CambiaVolumeEffetti);

    }

    private void PreparaRisoluzioni()
    {
        risoluzioni.Clear();
        foreach (Resolution risoluzione in Screen.resolutions)
        {
            Vector2Int dimensioni = new Vector2Int(risoluzione.width, risoluzione.height);
            if (!risoluzioni.Contains(dimensioni)) risoluzioni.Add(dimensioni);

        }

        if (risoluzioni.Count == 0)
        {
            risoluzioni.Add(new Vector2Int(Screen.width, Screen.height));
        }
        List<string> opzioni = new List<string>();
        int selezionata = 0;
        for (int i = 0; i < risoluzioni.Count; i++)
        {
            Vector2Int r = risoluzioni[i];
            opzioni.Add($"{r.x} x {r.y}");
            if (r.x == impostazioni.Larghezza && r.y == impostazioni.Altezza)
            {
                selezionata = i;
            }
        }
        dropdownRisoluzione.ClearOptions();
        dropdownRisoluzione.AddOptions(opzioni);
        dropdownRisoluzione.SetValueWithoutNotify(selezionata);
        dropdownRisoluzione.RefreshShownValue();
    }

    private void PreparaQualita()
    {
        List<string> opzioni = new List<string>(QualitySettings.names);
        dropdownQualita.ClearOptions();
        dropdownQualita.AddOptions(opzioni);
        if (opzioni.Count == 0) return;
        int indice = Mathf.Clamp(impostazioni.IndiceQualita, 0, opzioni.Count - 1);
        dropdownQualita.SetValueWithoutNotify(indice);
        dropdownQualita.RefreshShownValue();
    }

    private void CambiaRisoluzione(int indice)
    {
        if (indice < 0 || indice >= risoluzioni.Count) { return; }
        Vector2Int r = risoluzioni[indice];
        impostazioni.CambiaRisoluzione(r.x, r.y);

    }

    private void OnDestroy()
    {
        if (impostazioni == null) return;
        dropdownRisoluzione.onValueChanged.RemoveListener(CambiaRisoluzione);
        dropdownQualita.onValueChanged.RemoveListener(impostazioni.CambiaQualita);
        toggleSchermoIntero.onValueChanged.RemoveListener(impostazioni.CambiaSchermoIntero);
        sliderGenerale.onValueChanged.RemoveListener(impostazioni.CambiaVolumeMaster);
        sliderMusica.onValueChanged.RemoveListener(impostazioni.CambiaVolumeMusica);
        sliderEffetti.onValueChanged.RemoveListener(impostazioni.CambiaVolumeEffetti);
    }
}
