using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GoToGame()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("Game");
    }
    public void GoToFinishGame()
    {
        SceneManager.LoadScene("EndGame");
    }
    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void GoToScene(string name)
    {
        SceneManager.LoadScene(name);
    }

    public void SavePrefsKeyBool(string key)
    {
        PlayerPrefs.SetInt(key, 1);
    }
    public void SaveLastVisitedPlace(string key)
    {
        PlayerPrefs.SetString("LastVisited",key);
    }
    public void ClearPrefs()
    {
        PlayerPrefs.DeleteAll();
    }
    public void SetCharacter(int value)
    {
        PlayerPrefs.SetInt("Anim", value);
    }
}
