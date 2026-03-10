using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Core.FeiShaMiniGameSdk
{

    public class PrivacyPanel : MonoBehaviour
    {
        protected GameObject PrivacyDetailPanel_Hor;

        protected GameObject PrivacyDetailPanel_Ver;

        protected GameObject PrivacyRetryLoginPanel_Hor;

        protected GameObject PrivacyRetryLoginPanel_Ver;
        
        protected Button AgreePrivacyButton;
        
        protected Button DisagreePrivacyButton;

        protected Button AgreeRetryButton;

        protected Button DisagreeRetryButton;

        private bool _isLandscape = false;
        
        public void Awake()
        {
            GetScreenOrientation();
            GetRelyComponent();
            RegisterEvent();
            Debug.Log("PrivacyPanel Awake");
            MiniGameSdkManager.InitAsync("mg1xgkz9wcbqnetx","com.game.pigeonpop.rg.ticktok","1.0.0",EMiniGamePlatformType.TikTok);
        }

        /// <summary>
        /// 根据屏幕方向来自适应显示
        /// </summary>
        private void GetScreenOrientation()
        {
            ScreenOrientation orientation = Screen.orientation;

            if (orientation == ScreenOrientation.Portrait || orientation == ScreenOrientation.PortraitUpsideDown)
            {
                _isLandscape = true;
            }
            else if (orientation == ScreenOrientation.LandscapeLeft || orientation == ScreenOrientation.LandscapeRight)
            {
                _isLandscape = false;
            }
            
            LogUtility.Log("当前屏幕方向:"+_isLandscape);
        }

        private void GetRelyComponent()
        {
            Transform curRoot;
            Transform curRetryLoginRoot;
            if (_isLandscape)
            {
                PrivacyDetailPanel_Ver = transform.Find("ContentRoot/PrivacyDetailPanel_Ver").gameObject;
                PrivacyRetryLoginPanel_Ver  = transform.Find("ContentRoot/PrivacyRetryLoginPanel_Ver").gameObject;
                curRoot = PrivacyDetailPanel_Ver.transform;
                curRetryLoginRoot = PrivacyRetryLoginPanel_Ver.transform;
            }
            else
            {
                PrivacyDetailPanel_Hor = transform.Find("ContentRoot/PrivacyDetailPanel_Hor").gameObject;
                PrivacyRetryLoginPanel_Hor = transform.Find("ContentRoot/PrivacyRetryLoginPanel_Hor").gameObject;
                curRoot = PrivacyDetailPanel_Hor.transform;
                curRetryLoginRoot = PrivacyRetryLoginPanel_Hor.transform;
            }
            
            AgreePrivacyButton = curRoot.Find("Buttons/AgreePrivacyButton").GetComponent<Button>();
            DisagreePrivacyButton = curRoot.Find("Buttons/DisagreePrivacyButton").GetComponent<Button>();
            
            AgreeRetryButton = curRetryLoginRoot.Find("Buttons/AgreeRetryButton").GetComponent<Button>();
            DisagreeRetryButton  = curRetryLoginRoot.Find("Buttons/DisagreeRetryButton").GetComponent<Button>();
        }
        
        private void RegisterEvent()
        {
            AgreePrivacyButton.onClick.AddListener(AgreePrivacy);
            DisagreePrivacyButton.onClick.AddListener(DisagreePrivacy);
            
            AgreeRetryButton.onClick.AddListener(AgreesRetryLogin);
            DisagreeRetryButton.onClick.AddListener(DisagreeRetryLogin);
            
            GlobalEvents.On(SdkEventNames.ShowPrivacy, () =>
            {
                ShowPrivacyPanel();
            });
            
            GlobalEvents.On(SdkEventNames.SdkInitOverButLoginFailed, () =>
            {
                ShowRetryLoginPanel();
            });
        }
        
        private void OnDestroy()
        {
            UnregisterEvent();
        }

        private void UnregisterEvent()
        {
            GlobalEvents.Off(SdkEventNames.ShowPrivacy);
        }

        private void ShowPrivacyPanel()
        {
            if (_isLandscape)
            {
                PrivacyDetailPanel_Ver.SetActive(true);
            }
            else
            {
                PrivacyDetailPanel_Hor.SetActive(true);
            }
        }
        
        private void ShowRetryLoginPanel()
        {
            if (_isLandscape)
            {
                PrivacyRetryLoginPanel_Ver.SetActive(true);
            }
            else
            {
                PrivacyRetryLoginPanel_Hor.SetActive(true);
            }
        }

        private void AgreesRetryLogin()
        {
            GlobalEvents.Emit(SdkEventNames.SdkInitOverTryLogin);
        }

        private void DisagreeRetryLogin()
        {
            GlobalEvents.Emit(SdkEventNames.TryExitGame);
        }

        private void AgreePrivacy()
        {
            GlobalEvents.Emit(SdkEventNames.AgreePrivacy);
            StorageUtility.SetInt("isAgree", 1);
        }

        private void DisagreePrivacy()
        {
            GlobalEvents.Emit(SdkEventNames.DisagreePrivacy);
            StorageUtility.SetInt("isAgree", 0);
        }
    }
}

