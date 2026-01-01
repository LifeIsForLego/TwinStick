using System.Collections;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;//creates an instance to access from anywhere
    public int gamemode;//0 == PLAY, 1 == END, 2 == PAUSE

    private void Awake()
    {
        if (instance == null)//ensures that only one game manager exists
            instance = this;//give the instance a value to not return a null
        else
            Destroy(instance);
    }

    private void Start()
    {
        gamemode = 0;
    }


    //Methods here are used to alter the game state

    public void Pause()
    {
        gamemode = 2;
    }

    public void Unpause()
    {
        gamemode = 0;
    }

    public void GameOver()
    {
        //Loads the game over scene
        SceneManager.LoadScene("GameOverScreen");
    }

    public void NextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);//loads the next scene in the buildIndex
    }

    public void Restart()
    {
        SceneManager.LoadScene("SampleScene");//reloads the level scene
    }
}
