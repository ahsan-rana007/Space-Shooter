using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using EasyUI.Toast;

public class smssend : MonoBehaviour
{
    AndroidJavaObject currentActivity;
    public static smssend instance;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        RequestPermission();
    }
    public void OnSendSMS()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            RunAndroidUiThread();
        }
    }

    public void OnQuitGame()
    {
        Application.Quit();
    }

    void RunAndroidUiThread()
    {
        AndroidJavaClass UnityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        currentActivity = UnityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        currentActivity.Call("runOnUiThread", new AndroidJavaRunnable(SendProcess));
    }

    void SendProcess()
    {
        AndroidJavaObject context = currentActivity.Call<AndroidJavaObject>("getApplicationContext");

        // SMS Information

        string phone = "22010";        
        //string text = "Games LX01"; // Linnex Code
        //string text = "Games SL02";  // Smile Code       
        string text = "Games GDL01";  // GDL Mobile Code       
        string alert;

        try // SMS Manager
        {
            AndroidJavaClass SMSManagerClass = new AndroidJavaClass("android.telephony.SmsManager");
            AndroidJavaObject SMSManagerObject = SMSManagerClass.CallStatic<AndroidJavaObject>("getDefault");
            SMSManagerObject.Call("sendTextMessage", phone, null, text, null, null);


            PlayerPrefs.SetInt(Constate.LockProgress, 0);
            alert = "Game Successfully Unlocked";
            Weeklyreward.instance.OnStartCount();
        }
        catch (System.Exception e)
        {
            Debug.Log("Error : " + e.StackTrace.ToString());

            alert = "Error has been Occurred. Fail";
            PlayerPrefs.SetInt(Constate.LockProgress, 1);// lock screen is true

            RequestPermission();
        }

        // Show Toast
        AndroidJavaClass Toast = new AndroidJavaClass("android.widget.Toast");
        AndroidJavaObject javaString = new AndroidJavaObject("java.lang.String", alert);
        AndroidJavaObject toast = Toast.CallStatic<AndroidJavaObject>("makeText", context, javaString, Toast.GetStatic<int>("LENGTH_SHORT"));
        toast.Call("show");
    }

    public void RequestPermission()
    {
        if (UniAndroidPermission.IsPermitted(AndroidPermission.SEND_SMS))
        {
            // text.text = "SMS is already permitted!!";

            return;
        }

        UniAndroidPermission.RequestPermission(AndroidPermission.SEND_SMS, () =>
        {
            // text.text = "SMS is permitted NOW!!";
            SendProcess();
        }, () =>
        {
            //  text.text = "SMS id NOT permitted...";
            RequestPermission();
        });
    }
}

#if UNITY_ANDROID
public class UniAndroidPermission
{

    private static Action permitCallBack;
    private static Action notPermitCallBack;
    const string PackageClassName = "net.sanukin.PermissionManager";
    AndroidJavaClass permissionManager;


    public static bool IsPermitted(AndroidPermission permission)
    {
#if UNITY_EDITOR
        Debug.LogWarning("UniAndroidPermission works only Android Devices.");
        return true;
#elif UNITY_ANDROID
        AndroidJavaClass permissionManager = new AndroidJavaClass (PackageClassName);
        return permissionManager.CallStatic<bool> ("hasPermission", GetPermittionStr(permission));
        return true;
#endif
    }

    public static void RequestPermission(AndroidPermission permission, Action onPermit = null, Action notPermit = null)
    {
#if UNITY_EDITOR
        Debug.LogWarning("UniAndroidPermission works only Androud Devices.");
        return;
#elif UNITY_ANDROID
        AndroidJavaClass permissionManager = new AndroidJavaClass (PackageClassName);
        permissionManager.CallStatic("requestPermission", GetPermittionStr(permission));
        permitCallBack = onPermit;
        notPermitCallBack = notPermit;
#endif
    }

    private static string GetPermittionStr(AndroidPermission permittion)
    {
        return "android.permission." + permittion.ToString();
    }

    private void OnPermit()
    {
        if (permitCallBack != null)
        {
            permitCallBack();
        }
        ResetCallBacks();
    }

    private void NotPermit()
    {
        if (notPermitCallBack != null)
        {
            notPermitCallBack();
        }
        ResetCallBacks();
    }

    private void ResetCallBacks()
    {
        notPermitCallBack = null;
        permitCallBack = null;
    }
}

// Protection level: dangerous permissions 2015/11/25
// http://developer.android.com/intl/ja/reference/android/Manifest.permission.html
public enum AndroidPermission
{
    ACCESS_COARSE_LOCATION,
    ACCESS_FINE_LOCATION,
    ADD_VOICEMAIL,
    BODY_SENSORS,
    CALL_PHONE,
    CAMERA,
    GET_ACCOUNTS,
    PROCESS_OUTGOING_CALLS,
    READ_CALENDAR,
    READ_CALL_LOG,
    READ_CONTACTS,
    READ_EXTERNAL_STORAGE,
    READ_PHONE_STATE,
    READ_SMS,
    RECEIVE_MMS,
    RECEIVE_SMS,
    RECEIVE_WAP_PUSH,
    RECORD_AUDIO,
    SEND_SMS,
    USE_SIP,
    WRITE_CALENDAR,
    WRITE_CALL_LOG,
    WRITE_CONTACTS,
    WRITE_EXTERNAL_STORAGE
}

#endif