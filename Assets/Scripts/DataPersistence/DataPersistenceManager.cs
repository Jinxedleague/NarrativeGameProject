//This class is a singleton class, it is restricted to a single instance
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataPersistenceManager : MonoBehaviour
{
    private GameData gameData; //Private variable to reference GameData for saving

    public static DataPersistenceManager instance { get; private set; } //Instance of DPM able to be read publicly but only modified privately

    //Called automatically when a script instance is being loaded, even if the script component itself is disabled, provided the GameObject is active
    private void Awake()
    {
        //Checks to see if an instance of DataPersistenceManager already exists in the scene, throwing an error if so (There should only be one at any given time)
        if(instance != null)
        {
            Debug.LogError("Found more than one DataPersistenceManager in the scene"); //Throws an error in the console letting dev know there is more than on DPM
        }
        instance = this; //Sets instance variable reference to this instance of the class
    }

    //Initializes gameData to be a new GameData object
    public void NewGame()
    {
        this.gameData = new GameData(); //creates new GameData object and sets the gameData reference to that object
    }

    public void LoadGame()
    {
        //TODO: Load save data from a file using data handler(not made yet) - If no data to load, initialize to new game

        //Checks to see if there is any saved data. Runs the following code if none is found
        if(this.gameData == null)
        {
            Debug.Log("No data was found. Initializing data to defaults"); //Prints no found data message to console
            NewGame(); //Creates a new game file if no data was found
        }

        //TODO: Push loaded data to all other scripts that need it
    }

    public void SaveGame()
    {
        //TODO: Pass the data to other scripts so they can update it

        //TODO: Save the data to a file using the data handler
    }
}
