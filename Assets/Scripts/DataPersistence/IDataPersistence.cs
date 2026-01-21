using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Interfaces describe the methods the the implementing script needs to have
public interface IDataPersistence
{
    void LoadData(GameData data);

    //ref (Pass by Reference) allows the function to modify the original data instead of creating a copy of the the variable value(Pass by Value - default)
    void SaveData(ref GameData data);
}
