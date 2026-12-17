using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DeathScreen : MonoBehaviour
{
    public static DeathScreen Instance { get; private set; }
    public static bool IsDead { get; private set; }

    [SerializeField] private GameObject panel;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;

    private void Awake()
    {
        Instance = this;
        IsDead = false;
        panel.SetActive(false);   // hidden until you die

        restartButton.onClick.AddListener(Restart);
        menuButton.onClick.AddListener(BackToMenu);
    }

    public void Show()
    {
        if (IsDead) return;

        IsDead = true;
        panel.SetActive(true);
        Time.timeScale = 0f;      // freeze the game behind the death screen
    }

    private void Restart()
    {
        MainMenu.SkipMenuNextLoad = true;   // go straight into a new run
        Reload();
    }

    private void BackToMenu()
    {
        MainMenu.SkipMenuNextLoad = false;  // show the main menu
        Reload();
    }

    private void Reload()
    {
        Time.timeScale = 1f;
        IsDead = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}