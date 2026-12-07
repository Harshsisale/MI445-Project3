using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    [Serializable]
    public class Page
    {
        public string name;
        public GameObject gameObject;
        public Selectable firstSelected;
    }

    public static bool IsPaused { get; private set; }

    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private List<Page> menuPages = new List<Page>();
    [SerializeField] private string mainPageName = "PausePage";

    private float previousTimeScale = 1f;

    void Start()
    {
        pauseMenu.SetActive(false);
        foreach (var page in menuPages) page.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!InputManager.pausePressed) return;
        if (RebindKey.IsRebinding) return;

        TogglePause();

    }
    
    public void TogglePause( )
    {
        IsPaused = !IsPaused;

        if (IsPaused)
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;

            pauseMenu.SetActive(true);
            Show(FindPage(mainPageName));
        }
        else
        {
            Time.timeScale = Mathf.Approximately(previousTimeScale, 0f) ? 1f : previousTimeScale;

            pauseMenu.SetActive(false);
            foreach (var page in menuPages) page.gameObject.SetActive(false);    
        }
    }

    public void SetPage(string pageName)
    {
        if (!IsPaused) return;
        Show(FindPage(pageName));
    }

    private Page FindPage(string pageName)
    {
        Page page = menuPages.Find(p => p.name == pageName);
        return page;
    }

    private void Show(Page target)
    {
        if (target == null) return;

        foreach (var page in menuPages)
        {
            page.gameObject.SetActive(page == target);
        }

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            if (target.firstSelected != null)
            {
                EventSystem.current.SetSelectedGameObject(target.firstSelected.gameObject);
            }
        }
    }

    void OnDestroy()
    {
        IsPaused = false;
        Time.timeScale = 1f;
    }
}