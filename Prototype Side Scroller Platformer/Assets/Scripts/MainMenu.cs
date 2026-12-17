using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public static bool SkipMenuNextLoad;   // set by the death screen's Restart button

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
        if (SkipMenuNextLoad)
        {
            SkipMenuNextLoad = false;
            SetMenu(false);   // restarted: jump straight into the run
        }
        else
        {
            SetMenu(true);    // normal start: show the menu
        }
    }
    private void Update()
    {
        if (DeathScreen.IsDead) return;   

        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (shopPanel.activeSelf) CloseShop();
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
        menuPanel.SetActive(false);
        shopPanel.SetActive(true);
    }
    private void CloseShop()
    {
        shopPanel.SetActive(false);
        menuPanel.SetActive(true);
    }
    private void SetMenu(bool open)
    {
        isOpen = open;
        menuPanel.SetActive(open);
        shopPanel.SetActive(false);
        Time.timeScale = open ? 0f : 1f;
    }
}