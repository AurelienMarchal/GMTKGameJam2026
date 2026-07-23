using UnityEngine;
using UnityEngine.Events;

public class CharacterManager : MonoBehaviour
{
    private Character character;

    
    private Vector3 goalPosition;

    private bool playingAnimation = false;

    public UnityEvent animationFinished = new UnityEvent();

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
        this.goalPosition = goalPosition;
        UpdateDirection();

        if (!playAnimation)
        {
            playingAnimation = false;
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

        var gloabalValueHolder = GetComponentInParent<GlobalValueHolder>();


        var distanceLeft = Vector3.Distance(transform.localPosition, goalPosition);

        if(distanceLeft < 0.01)
        {
            animationFinished.Invoke();
            playingAnimation = false;
            return;
        }

        var distanceToTravelInFrame = Time.deltaTime * gloabalValueHolder.animationSpeed;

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



    void UpdateDirection()
    {
        float angle = character.direction switch
        {
            Direction.North => 0f,
            Direction.East  => 90f,
            Direction.South => 180f,
            Direction.West  => -90f,
            _ => 0f
        };

        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

}
