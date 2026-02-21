using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase;
using Firebase.Database;
using TMPro;
using System;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Firebase.Extensions;


public class DatabaseManager : MonoBehaviour
{


    public TMP_InputField Name;
    private int Gold = 0;
    private int Score = 0;

    public TextMeshProUGUI NameText;
    public TextMeshProUGUI GoldText;

    public TextMeshProUGUI ScoreText;

    private string userID;

    private DatabaseReference dbReference;
    void Start()
    {
        // check if user not connect with internet
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            Debug.LogError("Please check your internet connection");
            SceneManager.LoadScene("Offline");
            return;
        }

        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                dbReference = FirebaseDatabase.DefaultInstance.RootReference;
                userID = SystemInfo.deviceUniqueIdentifier;
                StartCoroutine(CheckIfUserExists(userID, (exists) =>
                {
                    if (exists)
                    {
                        SceneManager.LoadScene("Main Menu");
                    }
                }));
            }
            else
            {
                Debug.LogError("Could not resolve all Firebase dependencies: " + dependencyStatus);
            }
        });


    }



    public void CreateUser()
    {
        if (dbReference == null)
        {
            Debug.LogError("Database reference is not initialized.");
            return;
        }

        Users user = new Users(Name.text, Gold.ToString(), Score.ToString());
        string json = JsonUtility.ToJson(user);
        dbReference.Child("users").Child(userID).SetRawJsonValueAsync(json);
        SceneManager.LoadScene("Main Menu");

    }

    public IEnumerator GetName(Action<string> onCallback)
    {
        var userNameData = dbReference.Child("users").Child(userID).Child("name").GetValueAsync();
        yield return new WaitUntil(predicate: () => userNameData.IsCompleted);

        if (userNameData != null)
        {
            DataSnapshot snapshot = userNameData.Result;
            onCallback.Invoke(snapshot.Value.ToString());
        }
    }

    public IEnumerator GetGold(Action<string> onCallback)
    {
        var userGoldData = dbReference.Child("users").Child(userID).Child("gold").GetValueAsync();
        yield return new WaitUntil(predicate: () => userGoldData.IsCompleted);

        if (userGoldData != null)
        {
            DataSnapshot snapshot = userGoldData.Result;
            onCallback.Invoke(snapshot.Value.ToString());
        }
    }

    public IEnumerator GetScore(Action<string> onCallback)
    {
        var userScoreData = dbReference.Child("users").Child(userID).Child("score").GetValueAsync();
        yield return new WaitUntil(predicate: () => userScoreData.IsCompleted);

        if (userScoreData != null)
        {
            DataSnapshot snapshot = userScoreData.Result;
            onCallback.Invoke(snapshot.Value.ToString());
        }
    }


    public void GetUserInfo()
    {
        StartCoroutine(GetName((name) =>
        {
            NameText.text = name;
        }));

        StartCoroutine(GetGold((gold) =>
        {
            GoldText.text = gold;
        }));

        StartCoroutine(GetScore((score) =>
        {
            ScoreText.text = score;

        }));
    }

    public void UpdateUser()
    {
        if (dbReference == null)
        {
            Debug.LogError("Database reference is not initialized.");
            return;
        }

        Users user = new Users(Name.text, Gold.ToString(), Score.ToString()); ;
        string json = JsonUtility.ToJson(user);
        dbReference.Child("users").Child(userID).SetValueAsync(json);

    }

    private IEnumerator CheckIfUserExists(string userId, Action<bool> onCallback)
    {
        var userExists = dbReference.Child("users").Child(userId).GetValueAsync();
        yield return new WaitUntil(predicate: () => userExists.IsCompleted);

        if (userExists != null)
        {
            DataSnapshot snapshot = userExists.Result;
            onCallback.Invoke(snapshot.Exists);
        }
        else
        {
            onCallback.Invoke(false);
        }
    }

    public void guestLogin()
    {
        SceneManager.LoadScene("Main Menu");
    }


}
