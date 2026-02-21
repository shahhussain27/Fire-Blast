using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DailyReward : MonoBehaviour
{
    [SerializeField] GameObject dailyRewardPanel;

    void Start(){
        dailyRewardPanel.SetActive(false);
    }

    public void OpenDailyRewardPanel()
    {
        dailyRewardPanel.SetActive(true);
    }

    public void CloseDailyRewardPanel()
    {
        dailyRewardPanel.SetActive(false);
    }

    public void ClaimReward()
    {
        // Claim reward
        // Close panel
        CloseDailyRewardPanel();
    }


}
