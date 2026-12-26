using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class Weeklyreward : MonoBehaviour
{
    public static Weeklyreward instance;

    string runningDay;
    string startingDay;
    string startingDaydemo;

    DateTime start;
    DateTime now;

    int day;

    private void Awake()
    {
        instance = this;
        PlayerPrefs.GetString(Constate.StartDay, "");
    }

    [Obsolete]
    private void Start()
    {
        startingDay = PlayerPrefs.GetString(Constate.StartDay);
        if (startingDay != "")
        {
            StartCoroutine(GetCurrentDate());
        }
    }
    public void CheckTheDate()
    {
        //runningDay = LockSystem.instance.getCurrentDateNow();
        //LockSystem.instance.debugDate.text = runningDay + " Start Date : " + startingDay;
        print(runningDay);
        if(runningDay != startingDay)
        {
            string[] st = startingDay.Split('-');
            string[] ru = runningDay.Split('-');
            start = new DateTime(int.Parse(st[2]), int.Parse(st[0]), int.Parse(st[1]));
            now = new DateTime(int.Parse(ru[2]), int.Parse(ru[0]), int.Parse(ru[1]));
            day = (now - start).Days;

            //if (day >= LockSystem.instance.totalDays)
            //{
            //    PlayerPrefs.SetInt(Constate.LockProgress,1);
            //    //LockScreen.SetActive(true);
            //    startingDay = "";
            //    PlayerPrefs.SetString(Constate.StartDay, startingDay);
            //}
        }
    }

    [Obsolete]
    public IEnumerator GetCurrentDate()
    {
        //yield return StartCoroutine(LockSystem.instance.GetTime());
        yield return new WaitForSeconds(10f);
        CheckTheDate();
    }
    public void OnStartCount()
    {
        //startingDay = LockSystem.instance.getCurrentDateNow();
        PlayerPrefs.SetString(Constate.StartDay,startingDay);
        startingDaydemo = PlayerPrefs.GetString(Constate.StartDay, startingDay);
        
        PlayerPrefs.SetInt(Constate.LockProgress,0);
       // LockScreen.SetActive(false);
    }
}
