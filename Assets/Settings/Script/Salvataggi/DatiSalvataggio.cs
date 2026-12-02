using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DatiPartita
{
    public int versione = 1;
    public string scena = "Scena_Test";

    public Vector3 posizioneGiocatore;
    public int piano;
    public int vitaAttuale;
    public int vitaMassima;
    public int forza;
    public int difesa;
    public int livello;
    public int esperienza;
    public string missioneTracciataId;
    public List<DatiMissione> missioni = new List<DatiMissione>();
    public List<Vector3Int> celleScoperte = new List<Vector3Int>();
}

[Serializable]
public class DatiMissione
{
    public string id;
    public int stato;
    public int totale;
    public int eliminati;
    public List<DatiNemico> nemici = new List<DatiNemico>();
}

[Serializable]
public class DatiNemico
{
    public int indiceSpawn;
    public Vector3 posizione;
    public int vitaAttuale;

}
