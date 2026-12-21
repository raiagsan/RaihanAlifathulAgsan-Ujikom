using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{

    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _uiClick;

    private void Start()
    {
        PlaySFX();
    }

    public void LoadGameplayScene()
    {
        SceneManager.LoadScene("Gameplay");
    }

    public void Exit()
    {
        Application.Quit();
    }

    private void PlaySFX()
    {
        if (_audioSource == null) return;

        _audioSource.Play();
    }

    public void PlayUIClick()
    {
        if (_uiClick == null) return;

        _audioSource.PlayOneShot(_uiClick);
    }
}
