using UnityEngine;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public TextMeshProUGUI vidaText;   
    public TextMeshProUGUI enemigosText;
    public TextMeshProUGUI mensajeFinal; 

    private int vidaJugador = 100;   
    private int enemigosTotales = 0; 

    void Start()
    {
        ActualizarHUD();
        if (mensajeFinal != null)
            mensajeFinal.gameObject.SetActive(false);
    }

    void ActualizarHUD()
    {
        vidaText.text = "Vida: " + vidaJugador;
        enemigosText.text = "Enemigos restantes: " + enemigosTotales;
    }

    public void QuitarVidaJugador(int dano)
    {
        vidaJugador -= dano;
        ActualizarHUD();

        if (vidaJugador <= 0 && mensajeFinal != null)
        {
            mensajeFinal.text = "GAME OVER";
            mensajeFinal.gameObject.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void RegistrarEnemigo()
    {
        enemigosTotales++;
        ActualizarHUD();
    }

    public void EnemigoEliminado()
    {
        enemigosTotales--;
        ActualizarHUD();

        if (enemigosTotales <= 0 && mensajeFinal != null)
        {
            mensajeFinal.text = "TODOS LOS ENEMIGOS ELIMINADOS!";
            mensajeFinal.gameObject.SetActive(true);
        }
    }
}
