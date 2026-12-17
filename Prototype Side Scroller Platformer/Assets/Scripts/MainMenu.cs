using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private Button shopButton;
    [SerializeField] private Button backButton;

    private bool isOpen;

    private void Awake()
    {
        playButton.onClick.AddListener(Play);
        quitButton.onClick.AddListener(Quit);
        shopButton.onClick.AddListener(OpenShop);
        backButton.onClick.AddListener(CloseShop);
    }

    private void Start()
    {
        SetMenu(true);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (shopPanel.activeSelf) CloseShop();   // from the shop, Escape goes back to the menu
            else SetMenu(!isOpen);
        }
    }

    public void Play()
    {
        SetMenu(false);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OpenShop()
    {
        menuPanel.SetActive(false);   // the main menu disappears completely
        shopPanel.SetActive(true);
    }

    private void CloseShop()
    {
        shopPanel.SetActive(false);
        menuPanel.SetActive(true);    // back to the main menu
    }

    private void SetMenu(bool open)
    {
        isOpen = open;
        menuPanel.SetActive(open);
        shopPanel.SetActive(false);   // the shop always starts closed
        Time.timeScale = open ? 0f : 1f;
    }
}