using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [SerializeField] private GameObject menu;
    [SerializeField] private Button playButton;
    [SerializeField] private Button mapGeneratorButton;
    [SerializeField] private Button pathFinderButton;
    [SerializeField] private Button quitButton;

    public bool isMenuVisible;

    void Awake()
    {
        menu.SetActive(isMenuVisible);
        playButton.onClick.AddListener(LoadGame);
        mapGeneratorButton.onClick.AddListener(LoadMapGenerator);
        pathFinderButton.onClick.AddListener(LoadPathFinder);
        quitButton.onClick.AddListener(QuitGame);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isMenuVisible = !isMenuVisible;
            menu.SetActive(isMenuVisible);
        }
    }

    private void LoadGame()
    {
        SceneManager.LoadScene("Game");
    }

    private void LoadMapGenerator()
    {
        SceneManager.LoadScene("MapGenerationDebug");
    }

    private void LoadPathFinder()
    {
        SceneManager.LoadScene("PathFinding");
    }

    private void QuitGame()
    {
        Application.Quit();
    }
}
