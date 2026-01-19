using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable] //Used to tell Unity's internal serializer that a custom class or struct should have its data saved and displayed in the Inspector window
public class GameData
{
    public int testInt; //using to test save file

    //The values defined in this constructor are the default values the game starts with when there's no data to load
    public GameData()
    {
        this.testInt = 0; //sets testInt to 0 for new data loading
    }
}
