using UnityEngine;

public class PlayButtonArray : MonoBehaviour
{   

    [SerializeField]
    GameManager gameManager;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPlayPause()
    {
        if (gameManager.stopped)
        {
            gameManager.Play();
        }
        else{
            gameManager.Stop();
        }
    }

    public void OnStep()
    {
        gameManager.Step(false);
    }

    public void OnReset()
    {
        gameManager.Reset();
    }

}
