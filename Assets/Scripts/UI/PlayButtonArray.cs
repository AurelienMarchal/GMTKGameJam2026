using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayButtonArray : MonoBehaviour
{   

    [SerializeField]
    GameManager gameManager;

    GlobalValueHolder  globalValueHolder;

    [SerializeField]
    TwoSpriteButton playButton;

    [SerializeField]
    TwoSpriteButton stepButton;

    [SerializeField]
    TwoSpriteButton resetButton;

    [SerializeField]
    Slider animationSpeedSlider;

    [SerializeField] public Sprite spritePlayNormal;
    [SerializeField] public Sprite spritePlayPressed;

    [SerializeField] public Sprite spritePauseNormal;
    [SerializeField] public Sprite spritePausePressed;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        DeactivateOrActivateButtons();
        globalValueHolder = FindAnyObjectByType<GlobalValueHolder>();
        animationSpeedSlider.onValueChanged.AddListener((value) => globalValueHolder.animationSpeed = (value * 10f ) + 1f);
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
            playButton.spriteNormal = spritePauseNormal;
            playButton.spritePressed = spritePausePressed;
            playButton.image.sprite = playButton.pressed ? spritePausePressed : spritePauseNormal;
        }
        else{
            gameManager.Stop();
            playButton.spriteNormal = spritePlayNormal;
            playButton.spritePressed = spritePlayPressed;
            playButton.image.sprite = playButton.pressed ? spritePlayPressed : spritePlayNormal;
        }
        DeactivateOrActivateButtons();
    }

    public void OnStep()
    {
        gameManager.Step(false);
        DeactivateOrActivateButtons();
    }

    public void OnReset()
    {
        gameManager.Reset();
       
        playButton.spriteNormal = spritePlayNormal;
        playButton.spritePressed = spritePlayPressed;
        playButton.image.sprite = playButton.pressed ? spritePlayPressed : spritePlayNormal;

        DeactivateOrActivateButtons();
    }

    public void DeactivateOrActivateButtons()
    {
        if(gameManager.gamePhase == GamePhase.Play)
        {
            
            resetButton.desactivated = false;
        }
        else
        {
            
            resetButton.desactivated = true;
        }
    }

}
