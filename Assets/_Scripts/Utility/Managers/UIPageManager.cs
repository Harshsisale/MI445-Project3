using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIPageManager : MonoBehaviour
{
    [Serializable]
    public class Page
    {
        public string name;
        public GameObject gameObject;
        public Selectable firstSelected;
    }

    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private List<Page> menuPages = new List<Page>();
    [SerializeField] private string mainPageName = "PausePage";

    void Update()
    {
        if (RebindKey.IsRebinding) return;
    }

    public void SetPage(string pageName)
    {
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
            if (page.name == "PausePage") continue;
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
        Time.timeScale = 1f;
    }
}
