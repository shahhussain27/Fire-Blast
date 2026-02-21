using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Firebase;
using Firebase.Database;
using System.Linq;

public class ScoreboardTable : MonoBehaviour
{

    private Transform entryContainer;
    private Transform entryTemplate;

    // write a code for fetch all users data and display in the scoreboard name, score and rank by user score

    void Start()
    {
        // Fetch all users data and display in the scoreboard name, score and rank by user score
        FirebaseDatabase.DefaultInstance.GetReference("users").OrderByChild("score").ValueChanged += (object sender, ValueChangedEventArgs e) =>
        {
            if (e.DatabaseError != null)
            {
                Debug.LogError(e.DatabaseError.Message);
                return;
            }

            if (e.Snapshot != null && e.Snapshot.ChildrenCount > 0)
            {
                // Convert the snapshot to a list and sort in descending order
                List<DataSnapshot> userList = e.Snapshot.Children.ToList();
                userList.Sort((a, b) => int.Parse(b.Child("score").Value.ToString()).CompareTo(int.Parse(a.Child("score").Value.ToString())));

                int rank = 1;
                entryContainer = transform.Find("ScoreBoard/scoreboardEntryContainer");
                entryTemplate = entryContainer.Find("ScoreboardEntryTemplate");
                entryTemplate.gameObject.SetActive(false);

                foreach (var childSnapshot in userList)
                {
                    string name = childSnapshot.Child("name").Value.ToString();
                    string score = childSnapshot.Child("score").Value.ToString();

                    Transform entryTransform = Instantiate(entryTemplate, entryContainer);
                    RectTransform entryRectTransform = entryTransform.GetComponent<RectTransform>();

                    // Set the position based on the rank
                    entryRectTransform.anchoredPosition = new Vector2(81f, -100f * (rank - 1));

                    entryTransform.gameObject.SetActive(true);

                    string rankString;
                    switch (rank)
                    {
                        default:
                            rankString = rank.ToString();
                            break;
                        case 1:
                            rankString = "1ST";
                            break;
                        case 2:
                            rankString = "2ND";
                            break;
                        case 3:
                            rankString = "3RD";
                            break;
                    }

                    entryTransform.Find("Rank").GetComponent<TextMeshProUGUI>().text = rankString;
                    entryTransform.Find("Score").GetComponent<TextMeshProUGUI>().text = score;
                    entryTransform.Find("Name").GetComponent<TextMeshProUGUI>().text = name;

                    rank++;
                }
            }
        };
    }


    // private void Awake()
    // {

    //     entryContainer = transform.Find("ScoreBoard/scoreboardEntryContainer");
    //     entryTemplate = entryContainer.Find("ScoreboardEntryTemplate");

    //     entryTemplate.gameObject.SetActive(false);

    //     float templateHeight = 100f;


    //     for (int i = 0; i < 5; i++)
    //     {
    //         Transform entryTransform = Instantiate(entryTemplate, entryContainer);
    //         RectTransform entryRectTransform = entryTransform.GetComponent<RectTransform>();


    //         entryRectTransform.anchoredPosition = new Vector2(81f, -templateHeight * i);


    //         entryTransform.gameObject.SetActive(true);


    //         int rank = i + 1;
    //         string rankString;
    //         switch (rank)
    //         {
    //             default:
    //                 rankString = rank + ""; break;
    //             case 1: rankString = "1ST"; break;
    //             case 2: rankString = "2ND"; break;
    //             case 3: rankString = "3RD"; break;
    //         }

    //         entryTransform.Find("Rank").GetComponent<TextMeshProUGUI>().text = rankString;

    //         int score = Random.Range(0, 100);

    //         entryTransform.Find("Score").GetComponent<TextMeshProUGUI>().text = score.ToString();

    //         string name = "AAA";
    //         entryTransform.Find("Name").GetComponent<TextMeshProUGUI>().text = name;
    //     }
    // }
}
