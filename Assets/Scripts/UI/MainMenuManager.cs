using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{

    [SerializeField]
    Button playButton;

    [SerializeField]
    Button buttonLevel1;

    [SerializeField]
    string sceneNameLevel1;

    [SerializeField]
    Button buttonLevel2;

    [SerializeField]
    string sceneNameLevel2;

    [SerializeField]
    Button buttonLevel3;

    [SerializeField]
    string sceneNameLevel3;

    [SerializeField]
    Button buttonLevel4;

    [SerializeField]
    string sceneNameLevel4;

    [SerializeField]
    Button buttonLevel5;

    [SerializeField]
    string sceneNameLevel5;

    [SerializeField]
    Button buttonLevel6;

    [SerializeField]
    string sceneNameLevel6;

    [SerializeField]
    Button buttonLevel7;

    [SerializeField]
    string sceneNameLevel7;

    [SerializeField]
    Button buttonLevel8;

    [SerializeField]
    string sceneNameLevel8;

    [SerializeField]
    Button buttonLevel9;

    [SerializeField]
    string sceneNameLevel9;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playButton.onClick.AddListener(() => SceneManager.LoadScene(sceneNameLevel1, LoadSceneMode.Single));

        buttonLevel1.onClick.AddListener(() => SceneManager.LoadScene(sceneNameLevel1, LoadSceneMode.Single));
        buttonLevel2.onClick.AddListener(() => SceneManager.LoadScene(sceneNameLevel2, LoadSceneMode.Single));
        buttonLevel3.onClick.AddListener(() => SceneManager.LoadScene(sceneNameLevel3, LoadSceneMode.Single));
        buttonLevel4.onClick.AddListener(() => SceneManager.LoadScene(sceneNameLevel4, LoadSceneMode.Single));
        buttonLevel5.onClick.AddListener(() => SceneManager.LoadScene(sceneNameLevel5, LoadSceneMode.Single));
        buttonLevel6.onClick.AddListener(() => SceneManager.LoadScene(sceneNameLevel6, LoadSceneMode.Single));
        buttonLevel7.onClick.AddListener(() => SceneManager.LoadScene(sceneNameLevel7, LoadSceneMode.Single));
        buttonLevel8.onClick.AddListener(() => SceneManager.LoadScene(sceneNameLevel8, LoadSceneMode.Single));
        buttonLevel9.onClick.AddListener(() => SceneManager.LoadScene(sceneNameLevel9, LoadSceneMode.Single));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
