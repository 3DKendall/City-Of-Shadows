using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Menu Layers")]
    [SerializeField] private GameObject FirstLayer;
    [SerializeField] private GameObject MainLayer;
    [SerializeField] private GameObject OptionsLayer;
    [SerializeField] private GameObject CreditsLayer;

    [Header("Options Layer, Individual Layers")]
    [SerializeField] private GameObject VideoLayer;
    [SerializeField] private GameObject AudioLayer;
    [SerializeField] private GameObject ControllsLayer;
    [SerializeField] private GameObject SupportLayer;

    [Header("Loading Screen")]
    [SerializeField] private GameObject LoadingScreen;
    public Slider LoadingProgress;

    [Header("Audio Related")]
    public AudioSource audioSource;
    public AudioClip[] ThemeMusic;

    private void Awake()
    {
        //Prevent other layers from been open
        FirstLayer.SetActive(true);
        MainLayer.SetActive(false);
        OptionsLayer.SetActive(false);
        CreditsLayer.SetActive(false);
        LoadingScreen.SetActive(false);
    }

    private void Start()
    {
        //Start playing theme music
        if (ThemeMusic.Length > 0 && audioSource != null)
        {
            PlayRadomMusicClip();
        }

        if (ThemeMusic.Length < 0 && audioSource == null)
        {
            Debug.LogError("No music present!!");
        }
    }

    private void Update()
    {
        if (!audioSource.isPlaying)
        {
            PlayRadomMusicClip();
        }
    }

    //Play random clip
    public void PlayRadomMusicClip()
    {
        int randomIndex = Random.Range(0, ThemeMusic.Length);
        audioSource.clip = ThemeMusic[randomIndex];
        audioSource.Play();
    }

    //Allow the player to enter main layer
    public void EnterMainLayer()
    {
        FirstLayer.SetActive(false);
        MainLayer.SetActive(true);
        OptionsLayer.SetActive(false);
        CreditsLayer.SetActive(false);
    }

    public void EnterGame(int desiredSceneToLoad)
    {
        StartCoroutine(LoadSceneAsync(desiredSceneToLoad));
    }

    IEnumerator LoadSceneAsync(int desiredSceneToLoad)
    {
        //Ensure the loading screen is only active!
        MainLayer.SetActive(false);
        LoadingScreen.SetActive(true);
        
        AsyncOperation loadingOperation = SceneManager.LoadSceneAsync(desiredSceneToLoad);

        while (!loadingOperation.isDone)
        {
            float progress = Mathf.Clamp01(loadingOperation.progress / 0.9f);
            yield return null;
        }

        LoadingScreen.SetActive(false);
    }

    public void EnterOptionsLayer()
    {
        FirstLayer.SetActive(false);
        MainLayer.SetActive(false);
        OptionsLayer.SetActive(true);
        CreditsLayer.SetActive(false);

        //Show video settings by defualt
        VideoLayer.SetActive(true);
        AudioLayer.SetActive(false);
    }

    public void EnterCreditsLayer()
    {
        FirstLayer.SetActive(false);
        MainLayer.SetActive(false);
        OptionsLayer.SetActive(false);
        CreditsLayer.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    //Options Layer
    public void VideoSettings()
    {
        VideoLayer.SetActive(true);
        AudioLayer.SetActive(false);
        ControllsLayer.SetActive(false);
        SupportLayer.SetActive(false);
    }

    public void AudioSettings()
    {
        VideoLayer.SetActive(false);
        AudioLayer.SetActive(true);
        ControllsLayer.SetActive(false);
        SupportLayer.SetActive(false);
    }

    public void ControllsSettings()
    {
        VideoLayer.SetActive(false);
        AudioLayer.SetActive(false);
        ControllsLayer.SetActive(true);
        SupportLayer.SetActive(false);
    }

    public void SupportSettings()
    {
        VideoLayer.SetActive(false);
        AudioLayer.SetActive(false);
        ControllsLayer.SetActive(false);
        SupportLayer.SetActive(true);
    }

    public void ReturnToMainLayer()
    {
        //Options Layers
        VideoLayer.SetActive(false);
        AudioLayer.SetActive(false);
        ControllsLayer.SetActive(false);
        SupportLayer.SetActive(false);

        //Main Layers
        FirstLayer.SetActive(false);
        MainLayer.SetActive(true);
        OptionsLayer.SetActive(false);
        CreditsLayer.SetActive(false);
    }

    public void LoadGameTMP()
    {
        SceneManager.LoadScene(1);
    }
}
