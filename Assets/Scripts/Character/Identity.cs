using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Identity : MonoBehaviour
{
    [SerializeField] protected string characterID;
    [SerializeField] protected string characterName;

    public string CharacterID => characterID;
    public string CharacterName => characterName;
}
