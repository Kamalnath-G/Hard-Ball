using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject _titleScreen;
    void Start()
    {
        _titleScreen.SetActive(true);
    }

    public void Play()
    {
        SceneManager.LoadScene(1);
        _titleScreen.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
