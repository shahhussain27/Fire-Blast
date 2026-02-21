using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CollectCoin : MonoBehaviour
{
    [SerializeField] protected TMP_Text textCoin;

    public int coinCollect = 0;

    void Start()
    {
        if (textCoin == null)
        {
            textCoin = GetComponentInChildren<TMP_Text>();
            if (textCoin == null)
            {
                Debug.LogError("TMP_Text component not found. Please assign it in the Inspector.");
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag.Equals("coin"))
        {
            coinCollect++;
            // Debug.Log("coin+");
            if (textCoin != null)
            {
                textCoin.text = coinCollect.ToString();
            }
            // Debug.Log("coin++");
            Destroy(other.gameObject);
        }
    }
}
