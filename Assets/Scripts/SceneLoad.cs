using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;

public class SceneLoad : MonoBehaviour
{
    //Aqui começa o nivel
    static int nivelAtual = 2;

    public void LoadScene()
    {
        // Se 
        if (SceneManager.GetActiveScene().name == "Menu")
        {
            if (nivelAtual == 2)
            {
                SceneManager.LoadScene("Nivel 2");
            }
            else if (nivelAtual == 3)
            {
                SceneManager.LoadScene("Nivel 3");
            }
        }
        else
        {
            // Quando acabas um nível, voltas ao menu
            SceneManager.LoadScene("Menu");

            // Avança para o próximo nível
            nivelAtual++;
        }
    }
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void PauseGame()
    {
        Time.timeScale = 0;
    }


}
