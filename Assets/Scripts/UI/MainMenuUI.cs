using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{

    [SerializeField] Scene GamePlay;
    private void Awake()
    {
       
    }

    public void StartGame()
    {
        Loader.Load(GamePlay.name);
    }

    public void QuitGame()
    {
        Application.Quit();
        
    }
}
