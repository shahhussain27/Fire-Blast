using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GoogleMobileAds;
using GoogleMobileAds.Api;

public class Banner : MonoBehaviour
{


    // These ad units are configured to always serve test ads.

    private string _adUnitId = "ca-app-pub-8667974976225934/6682511468";


    BannerView _bannerView;


    public void Start()
    {
        // Initialize the Google Mobile Ads SDK.
        MobileAds.Initialize((InitializationStatus initStatus) =>
        {
            RequestBanner();


        });
    }

    public void RequestBanner()
    {
        Debug.Log("Creating banner view");

        // Create a 320x50 banner at top of the screen
        _bannerView = new BannerView(_adUnitId, AdSize.Banner, AdPosition.Bottom);
        AdRequest request = new AdRequest();
        _bannerView.LoadAd(request);


    }






}
