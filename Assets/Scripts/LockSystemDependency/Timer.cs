using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using EasyUI.Toast;

public class Constate
{
    public static string LockProgress = "SaveLockID";
    public static string StartDay = "StartDay";
    public static string FailCount = "FC";
    public static string checkFirstPlay = "firstPlay";
    public static string panelOpenCheck = "panelOpen";
}

public class Timer : MonoBehaviour
{
    public float timeRemaining = 1440;
    public bool timerIsRunning = false;
    public Text timeText;
    public dataSavingObject scripObj;
    public GameObject messageSendPanel;
    public int counterFirstPlay;
    public int checkFirstPlay;
    public int lockID;

    private void Start()
    {
        //data saving recovery scenario
        //saveLoadSystem.setData(scripObj);
        scripObj.oneTimerChecker = saveLoadSystem.intToBool(PlayerPrefs.GetInt("check"));
        // Starts the timer automatically
        timerIsRunning = true;
        //scripObj.checkFirstPlay = saveLoadSystem.intToBool(PlayerPrefs.GetInt("checkFirst"));

        if (scripObj.oneTimerChecker)
        {
            saveLoadSystem.getData(scripObj);
        }
        if (!scripObj.oneTimerChecker)
        {
            DateTime temp = DateTime.Now;
            scripObj.savedTime = temp.ToString("yyyy-MM-ddTHH:mm:sszzz");
            scripObj.oneTimerChecker = true;
            saveLoadSystem.setData(scripObj);
            checkFirstPlay = PlayerPrefs.GetInt(Constate.checkFirstPlay, 0);
        }

        checkFirstPlay = PlayerPrefs.GetInt(Constate.checkFirstPlay);
        //in case coroutine made
        //StartCoroutine(calculatingTimeDifference());

    }

    private void FixedUpdate()
    {
        calculatingTimeDifference();
    }


    public void calculatingTimeDifference()
    {
        if (scripObj.oneTimerChecker)
        {
            saveLoadSystem.getData(scripObj);
        }
        // saving a current time for comparison
        DateTime currentTime = DateTime.Now;

        //currentTime = currentTime.AddHours(5);

        //drawing from the saved one
        DateTime savedtime = DateTime.Parse(scripObj.savedTime);

        //preparing for comparison
        TimeSpan difference = currentTime.Subtract(savedtime);

        //5 days check
        #region
        TimeSpan oneDay = new TimeSpan(1, 0, 0, 0);
        TimeSpan twoDay = new TimeSpan(2, 0, 0, 0);
        TimeSpan threeDay = new TimeSpan(3, 0, 0, 0);
        TimeSpan fourDay = new TimeSpan(4, 0, 0, 0);
        TimeSpan fiveDay = new TimeSpan(5, 0, 0, 0);
        #endregion
        //5 minute check
        #region
        //TimeSpan oneDay = new TimeSpan(0, 0, 1, 0);
        //TimeSpan twoDay = new TimeSpan(0, 0, 2, 0);
        //TimeSpan threeDay = new TimeSpan(0, 0, 3, 0);
        //TimeSpan fourDay = new TimeSpan(0, 0, 4, 0);
        //TimeSpan fiveDay = new TimeSpan(0, 0, 5, 0);
        #endregion

        #region checkDays
        if (difference < oneDay)
        {
            scripObj.daysPassed = 1;
        }
        if (difference >= oneDay && difference < twoDay)
        {
            scripObj.daysPassed = 2;
            
        }
        if (difference >= twoDay /*&& difference < threeDay*/)
        {
            scripObj.daysPassed = 3;
            PlayerPrefs.SetInt(Constate.LockProgress, 1);
            PlayerPrefs.SetInt(Constate.panelOpenCheck, 1);
        }
        //if (difference >= threeDay && difference < fourDay)
        //{
        //    scripObj.daysPassed = 4;
        //}
        //if (difference >= fourDay && difference < fiveDay)
        //{
        //    scripObj.daysPassed = 5;
        //}
        //if (difference >= fiveDay)
        //{
        //    messageSendPanel.SetActive(true);
        //}

        #endregion

        //commented to be used
        #region


        //old system
        //if (difference > oneDay)
        //{
        //    DateTime temp = DateTime.UtcNow;
        //    scripObj.savedTime = temp.ToString("yyyy-MM-ddTHH:mm:sszzz");
        //    scripObj.daysPassed++;
        //}

        //if (scripObj.daysPassed%5 == 0 & scripObj.daysPassed>0)
        //{
        //    Toast.Show(scripObj.daysPassed + "  days have passed", 2f, ToastColor.Yellow);
        //    StartCoroutine(daysPassedReminder());
        //}
        #endregion
        timeText.text = scripObj.daysPassed.ToString();
        saveLoadSystem.setData(scripObj);


        //if converted to coroutine
        //yield return new WaitForSeconds(2);
        //StartCoroutine(calculatingTimeDifference());
    }
    public void turningOn()
    {
        saveLoadSystem.panelOpen = PlayerPrefs.GetInt(Constate.panelOpenCheck);
        if (saveLoadSystem.panelOpen == 1)
        {
            DateTime temp = DateTime.Now;
            scripObj.savedTime = temp.ToString("yyyy-MM-ddTHH:mm:sszzz");
            scripObj.daysPassed = 1;
            timeText.text = scripObj.daysPassed.ToString();
        }


        //commented to be used
        //messageSendPanel.SetActive(false);
        Toast.Show(" free 5 days of game ", 2f, ToastColor.Yellow);

        //scripObj.checkFirstPlay = true;
        saveLoadSystem.setData(scripObj);
    }
    public void setTrue()
    {
        //messageSendPanel.SetActive(true);
        PlayerPrefs.SetInt(Constate.LockProgress, 1);
    }
    public void setFalse()
    {
        turningOn();
        PlayerPrefs.SetInt(Constate.LockProgress, 0);
    }

    public void lockingGameFirstTime()
    {
        if (checkFirstPlay == 0)
        {
            PlayerPrefs.SetInt(Constate.LockProgress, 1);

            PlayerPrefs.SetInt(Constate.panelOpenCheck, 0);
            checkFirstPlay = 1;

            PlayerPrefs.SetInt(Constate.checkFirstPlay, 1);
            checkFirstPlay = PlayerPrefs.GetInt(Constate.checkFirstPlay);

        }
        //counterFirstPlay++;        
    }

    //commented to be used
    #region
    void Update()
    {
        lockID = PlayerPrefs.GetInt(Constate.LockProgress);

        if (lockID == 1)
        {
            messageSendPanel.SetActive(true);
        }
        else if (lockID == 0)
        {
            messageSendPanel.SetActive(false);
        }



        //if (timerIsRunning)
        //{
        //    if (timeRemaining > 0)
        //    {
        //        timeRemaining -= Time.deltaTime;
        //        DisplayTime(timeRemaining);
        //    }
        //    else
        //    {
        //        Debug.Log("Time has run out!");
        //        timeRemaining = 0;
        //        timerIsRunning = false;
        //    }
        //}
    }
    //void DisplayTime(float timeToDisplay)
    //{
    //    timeToDisplay += 1;

    //    float hours = Mathf.FloorToInt(timeToDisplay / 3600);
    //    float minutes = Mathf.FloorToInt(timeToDisplay / 60);
    //    float seconds = Mathf.FloorToInt(timeToDisplay % 60);
    //    timeText.text = string.Format("{00:00}:{01:00}:{02:00}", hours, minutes, seconds);
    //}
    #endregion

    private void OnDisable()
    {
        saveLoadSystem.setData(scripObj);
    }
}
