using UnityEngine;

public class PauseManager : MonoBehaviour
{
    private bool pausado = false;

    public void BotonPulsado()
    {
        if (pausado == false)
        {
           pausado = true;
            Time.timeScale = 0f;
        }
        else if (pausado == true)
        {
            pausado = false;
            Time.timeScale = 1f;
        }
    }
}
