using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelCompleteMenu : MonoBehaviour
{

    [SerializeField]
    Button homeButton;

    [SerializeField]
    string homeSceneName;
    
    [SerializeField]
    Button nextLevelButton;

    [SerializeField]
    string nextLevelSceneName;

    void Awake()
    {
        homeButton.onClick.AddListener(() => SceneManager.LoadScene(homeSceneName));
        nextLevelButton.onClick.AddListener(() => SceneManager.LoadScene(nextLevelSceneName));
    } 
}
