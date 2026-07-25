using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public struct CharacterSprites
{
    public Direction direction;
    public List<Sprite> sprites;
}


public class CharacterManager : MonoBehaviour
{
    [SerializeField]
    SpriteRenderer spriteRenderer;
    private Character character;

    private Vector3 goalPosition;

    private bool playingAnimation = false;

    public UnityEvent animationFinished = new UnityEvent();

    [SerializeField]
    private CharacterSprites[] characterSprites;

    private Dictionary<Direction, List<Sprite>> spritesByDirections;

    private float timerBlocked = 0;

    [SerializeField]
    private TextMeshProUGUI nameText;

    void Awake()
    {
        spritesByDirections = new Dictionary<Direction, List<Sprite>>();

        timerBlocked = 0f;

        foreach (var pair in characterSprites)
            spritesByDirections[pair.direction] = pair.sprites;
    }

    public void ForceFinishAnimation()
    {
        if (!playingAnimation)
        {
            return;
        }
        playingAnimation = false;
        this.transform.localPosition = goalPosition;
        animationFinished.Invoke();
    }

    public void SetCharacter(Character character, Vector3 goalPosition, bool playAnimation = true)
    {

        this.character = character;
        nameText.text = character.name;
        this.goalPosition = goalPosition;
        timerBlocked = 0f;

        spriteRenderer.sprite = spritesByDirections[character.direction][0];
       

        if (!playAnimation)
        {
            this.playingAnimation = false;
            this.transform.localPosition = goalPosition;
        }
        else
        {
            playingAnimation = true;
        }
    }

    void Update()
    {

        if (!playingAnimation)
        {
            return;
        }

        var globalValueHolder = GetComponentInParent<GlobalValueHolder>();

        if(character.characterState == CharacterState.Walking)
        {
            


            var distanceLeft = Vector3.Distance(transform.localPosition, goalPosition);

            if(distanceLeft < 0.01)
            {
                animationFinished.Invoke();
                playingAnimation = false;
                return;
            }

            var distanceToTravelInFrame = Time.deltaTime * globalValueHolder.animationSpeed;

            Vector3 direction = (goalPosition - transform.localPosition).normalized;

            if(distanceToTravelInFrame > distanceLeft)
            {
                this.transform.localPosition = goalPosition;
            }
            else
            {
                this.transform.localPosition = this.transform.localPosition + (direction * distanceToTravelInFrame);
            }
        }
        else if(character.characterState == CharacterState.Blocked ||character.characterState == CharacterState.Idle)
        {
            timerBlocked += Time.deltaTime;

            if(timerBlocked > 1 / globalValueHolder.animationSpeed)
            {
                animationFinished.Invoke();
                playingAnimation = false;
                return;
            }
        }

        

    }

}
