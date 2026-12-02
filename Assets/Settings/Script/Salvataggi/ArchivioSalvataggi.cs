using System;
using System.IO;
using UnityEngine;

public static class ArchivioSalvataggi
{

    private static DatiPartita caricamentoInAttesa;
    public static string Percorso => Path.Combine(Application.persistentDataPath, "partita.json");
    public static bool Esiste => File.Exists(Percorso);
  
   public static bool Scrivi(DatiPartita dati)
   {
        try
        {
            Directory.CreateDirectory(Application.persistentDataPath);
            string temporaneo = Percorso + ".tmp";
            File.WriteAllText(
                temporaneo, JsonUtility.ToJson(dati, true));
            if (File.Exists(Percorso))
            {
                File.Delete(Percorso);
            }
            File.Move(temporaneo, Percorso);
            return true;
        }
        catch(Exception errore)
        {
            Debug.LogError("Salvataggio non riuscito: " + errore.Message);
            return false;
        }
   }

   public static bool PreparaCaricamento()
    {
        caricamentoInAttesa = null;
        if (!Esiste)
        {
            return false;
        }

        try
        {
            DatiPartita dati = JsonUtility.FromJson<DatiPartita>(File.ReadAllText(Percorso));
            if (dati == null ||
                dati.versione != 1 ||
                dati.scena != "Scena_Test" ||
                dati.missioni == null ||
                dati.livello < 1 ||
                dati.vitaAttuale < 1) return false;
            caricamentoInAttesa = dati;
            return true;
        }
        catch(Exception errore)
        {
            Debug.LogError("Lettura del salvataggio non riusciuta: " + errore.Message);
            return false;
        }
    }

    public static DatiPartita ConsumaCaricamento()
    {
        DatiPartita dati = caricamentoInAttesa;
        caricamentoInAttesa = null;
        return dati;
    }

    public static void NuovaPartita()
    {
        caricamentoInAttesa = null;
    }
   

}
