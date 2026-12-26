using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class saveLoadSystem
{

    public static int panelOpen = 0;
    public static bool intToBool(int given)
    {
        if (given == 0)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    public static int boolToInt(bool given)
    {
        if (!given)
        {
            return 0;
        }
        else
        {
            return 1;
        }
    }


    public static void setData(dataSavingObject data)
    {
        PlayerPrefs.SetInt("daysPassed", data.daysPassed);
        PlayerPrefs.SetString("savedTime", data.savedTime);
        PlayerPrefs.SetInt("check", boolToInt(data.oneTimerChecker));
        PlayerPrefs.SetInt("checkFirst", boolToInt(data.checkFirstPlay));
    }

    public static void getData(dataSavingObject data)
    {
        data.daysPassed = PlayerPrefs.GetInt("daysPassed");
        data.savedTime = PlayerPrefs.GetString("savedTime");
        data.oneTimerChecker = intToBool(PlayerPrefs.GetInt("check"));
        data.checkFirstPlay = intToBool(PlayerPrefs.GetInt("checkFirst"));
    }

}
