using UnityEngine;
using UnityEngine.SceneManagement;

public class RitornoAlMenu : MonoBehaviour
{
    public void VaiAlMenu()
    {
        GestoreImpostazioni.Istanza?.Salva();
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
