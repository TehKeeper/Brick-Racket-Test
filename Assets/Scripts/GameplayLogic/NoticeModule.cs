using System;
using TMPro;
using UnityEngine;

namespace MiniIT.GameplayLogic
{
    /// <summary>Mini-module to handle basic win-lose messages </summary>
    [Serializable]
    public class NoticeModule
    {
        [SerializeField] private GameObject noticeRoot;
        [SerializeField] private TMP_Text displayText;

        private void Activate(string message)
        {
            displayText.text = message;
            noticeRoot.SetActive(true);
        }
        
        public void ShowGameWon()
        {
            Activate("You Won!");
        }
        
        public void ShowGameLost()
        {
            Activate("Game Lost!");
        }

        public void Deactivate()
        {
            noticeRoot.SetActive(false);
        }
    }
}