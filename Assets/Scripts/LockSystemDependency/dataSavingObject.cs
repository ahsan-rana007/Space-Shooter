using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu]
public class dataSavingObject : ScriptableObject
{
    public bool oneTimerChecker;
    public bool checkFirstPlay;
    public string savedTime;
    public int daysPassed;
}
