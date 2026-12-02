using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SalvataggioNebbia : MonoBehaviour
{
    [SerializeField] private Tilemap terreno;
    [SerializeField] private Tilemap nebbia;

    public List<Vector3Int> Esporta()
    {
        List<Vector3Int> scoperte = new List<Vector3Int>();
        foreach(Vector3Int cella in terreno.cellBounds.allPositionsWithin)
        {
            if (!terreno.HasTile(cella)) continue;
            Vector3 posizione = terreno.GetCellCenterWorld(cella);
            Vector3Int cellaNebbia = nebbia.WorldToCell(posizione);
            if (!nebbia.HasTile(cellaNebbia)) scoperte.Add(cellaNebbia);
        }
        return scoperte;
    }

    public void Ripristina(List<Vector3Int> scoperte)
    {
        if (nebbia == null || scoperte == null) return;
        foreach(Vector3Int cella in scoperte)
        {
            nebbia.SetTile(cella, null);
        }
    }
}
