using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CanvasManager : MonoBehaviour
{
    public AudioClip pauseSound;
    private AudioSource audioSource;


    [Header("Buttons")]
    public Button playButton;
    public Button settingsButton;
    public Button backButton;
    public Button quitButton;

    public Button resumeGame;
    public Button returnToMenu;


    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject pauseMenuPanel;
    public GameObject victoryPanel;

    [Header("Text Elements")]
    public TMP_Text livesText;
    public TMP_Text staminaText;

    private bool isPaused = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (pauseSound != null)
        {

            TryGetComponent(out audioSource);

            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                Debug.Log("AudioSource component was missing. Added one dynamically.");
            }
        }



        if (playButton) playButton.onClick.AddListener(() => {
            Time.timeScale = 1f; // Unpause the game
            SceneManager.LoadScene(1);
        });
        if (settingsButton) settingsButton.onClick.AddListener(() => SetMenus(settingsPanel, mainMenuPanel));
        if (backButton) backButton.onClick.AddListener(() => SetMenus(mainMenuPanel, settingsPanel));
        if (backButton) backButton.onClick.AddListener(() => SetMenus(pauseMenuPanel, settingsPanel));
        if (settingsButton) settingsButton.onClick.AddListener(() => SetMenus(settingsPanel, pauseMenuPanel));
        if (quitButton) quitButton.onClick.AddListener(QuitGame);
        if (resumeGame) resumeGame.onClick.AddListener(() => {
            isPaused = false;
            Time.timeScale = 1f;
            SetMenus(null, pauseMenuPanel);
        });


        if (returnToMenu) returnToMenu.onClick.AddListener(() => SceneManager.LoadScene(0));

        if (livesText)
        {
            livesText.text = $"Lives: {GameManager.Instance.lives}";
            GameManager.Instance.OnLivesChanged += (lives) => livesText.text = $"Lives: {lives}";
        }
       
        
        
        if (staminaText)
        {
            staminaText.text = $"Stamina: {GameManager.Instance.stamina}";
            GameManager.Instance.OnStaminaChanged += (stamina) => staminaText.text = $"Stamina: {stamina}";
        }
    }





    void SetMenus(GameObject menuToActivate, GameObject menuToDeactivate)
    {
        if (menuToActivate) menuToActivate.SetActive(true);
        if (menuToDeactivate) menuToDeactivate.SetActive(false);
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowVictoryMenu()
    {
        if (victoryPanel)
        {
            victoryPanel.SetActive(true);
            Time.timeScale = 0f; // Pause the game
        }
    }
}