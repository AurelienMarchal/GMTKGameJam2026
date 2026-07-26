using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HomeButton : MonoBehaviour
{
    [SerializeField]
    Button homeButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        homeButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenuScene"));
    }

    
}
