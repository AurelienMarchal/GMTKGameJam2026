using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacterActionSequence", menuName = "Scriptable Objects/CharacterActionSequence")]
public class CharacterActionSequence : ScriptableObject
{
    [SerializeField]
    public List<CharacterAction> characterActions;
}
