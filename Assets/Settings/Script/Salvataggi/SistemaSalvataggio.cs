using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Data;

public class SistemaSalvataggio : MonoBehaviour
{
    [SerializeField] private Giocatore giocatore;
    [SerializeField] private GestoreMissioni gestoreMissioni;
    [SerializeField] private SalvataggioNebbia nebbia;

    public static bool InRipristino { get; private set; }

    private IEnumerator Start()
    {
        yield return null;
        DatiPartita dati = ArchivioSalvataggi.ConsumaCaricamento();
        if (dati != null) { Ripristina(dati); }
    }

    public bool Salva()
    {
        if (giocatore == null || gestoreMissioni == null)
        {
            return false;
        }
        StatistichePersonaggio statistiche = giocatore.GetComponent<StatistichePersonaggio>();
        EsperienzaGiocatore progressione = giocatore.GetComponent<EsperienzaGiocatore>();
        GestionePiano piano = giocatore.GetComponent<GestionePiano>();
        if (statistiche == null || progressione == null || statistiche.VitaAttuale <= 0) return false;
        DatiPartita dati = new DatiPartita
        {
            posizioneGiocatore = giocatore.transform.position,
            piano = piano != null ? piano.PianoCorrente : 0,
            vitaAttuale = statistiche.VitaAttuale,
            vitaMassima = statistiche.VitaMassima,
            forza = statistiche.Forza,
            difesa = statistiche.Difesa,
            livello = progressione.Livello,
            esperienza = progressione.Esperienza,
            missioneTracciataId = gestoreMissioni.MissioneTracciata != null ? gestoreMissioni.MissioneTracciata.Id : ""
        };
        HashSet<string> identificatori = new HashSet<string>();
        foreach (Missione missione in gestoreMissioni.Missioni)
        {
            if (missione == null || string.IsNullOrWhiteSpace(missione.Id) || !identificatori.Add(missione.Id))
            {
                Debug.LogError("Ogni missione deve avere un ID unico.", this);
                return false;
            }
            dati.missioni.Add(missione.CreaDati());
        }
        if (nebbia != null) dati.celleScoperte = nebbia.Esporta();
        return ArchivioSalvataggi.Scrivi(dati);
    }

    public bool Carica()
    {
        if (!ArchivioSalvataggi.PreparaCaricamento()) return false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene("Scena_Test");
        return true;
    }

    private void Ripristina(DatiPartita dati)
    {
        if(giocatore == null || gestoreMissioni == null)
        {
            Debug.LogError("Riferimenti di salvataggio mancanti.", this);
            return;
        }
        StatistichePersonaggio statistiche = giocatore.GetComponent<StatistichePersonaggio>();
        EsperienzaGiocatore progressione = giocatore.GetComponent<EsperienzaGiocatore>();
        GestionePiano piano = giocatore.GetComponent<GestionePiano>();
        if (statistiche == null || progressione == null) return;
        InRipristino = true;
        try
        {
            giocatore.transform.position = dati.posizioneGiocatore;
            Rigidbody2D corpo = giocatore.GetComponent<Rigidbody2D>();
            if(corpo != null)
            {
                corpo.position = dati.posizioneGiocatore;
                corpo.linearVelocity = Vector2.zero;
            }
            if (piano != null) piano.CambiaPiano(dati.piano);
            statistiche.RipristinaValore(dati.vitaMassima, dati.vitaAttuale, dati.forza, dati.difesa);
            progressione.RipristinaValori(dati.livello, dati.esperienza);
            foreach(DatiMissione salvata in dati.missioni)
            {
                foreach(Missione missione in gestoreMissioni.Missioni)
                {
                    if (missione != null && missione.Id == salvata.id)
                    {
                        missione.Ripristina(salvata);
                        break;
                    }
                }
            }
            foreach(Missione missione in gestoreMissioni.Missioni)
            {
                if(missione != null && missione.Id == dati.missioneTracciataId)
                {
                    gestoreMissioni.ImpostaTracciata(missione);
                    break;
                }
            }
            if(nebbia != null)
            {
                nebbia.Ripristina(dati.celleScoperte);
            }
        }
        finally
        {
            InRipristino = false;
        }
    }
}

