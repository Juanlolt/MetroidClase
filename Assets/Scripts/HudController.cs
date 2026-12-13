using TMPro;
using UnityEngine;

public class HudController : MonoBehaviour
{
    public TextMeshProUGUI textoVidas, textoTiempo, textoPowerups;

    public void setVidasTexto(int Vidas)
    {
        textoVidas.text = "Vidas: " + Vidas.ToString();
    }

    public void setTiempoTexto(int Tiempo)
    {
        int minutos = Tiempo / 60;
        int segundos = Tiempo % 60;
        textoTiempo.text = string.Format("{0:00}:{1:00}", minutos, segundos);
            
    }
    public void setPowerUpsTexto(int PowerUps)
    {
        textoPowerups.text = "PowerUps: " + PowerUps.ToString();
    }

}
