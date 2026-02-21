using UnityEngine;
using TMPro;
using Firebase;
using Firebase.Database;
using System.Collections;
using System;
using Firebase.Extensions;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public int score = 0;
    public TMP_Text scoreText;
    public TextMeshProUGUI HighScoreText;

    private string userID;

    private DatabaseReference dbReference;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }


    void Start()
    {

        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                dbReference = FirebaseDatabase.DefaultInstance.RootReference;
                userID = SystemInfo.deviceUniqueIdentifier;
            }
            else
            {
                Debug.LogError("Could not resolve all Firebase dependencies: " + dependencyStatus);
            }
        });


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


    public void UpdateScore(int value)
    {
        score += value;
        scoreText.text = score.ToString();


    }
    public void UpdateScoreDB(int value)
    {

        StartCoroutine(GetScore((highScore) =>
        {
            if (score > int.Parse(highScore))
            {
                dbReference.Child("users").Child(userID).Child("score").SetValueAsync(score);
            }
        }));



        StartCoroutine(GetScore((score) =>
       {
           HighScoreText.text = score;
       }));


    }
}
