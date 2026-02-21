using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScorePanel : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] GameObject scorePanel;

    void Start()
    {
        scorePanel.SetActive(false);
    }

    public void OpenDScorePanel()
    {
        scorePanel.SetActive(true);
    }

    public void CloseScorePanel()
    {
        scorePanel.SetActive(false);
    }



}
