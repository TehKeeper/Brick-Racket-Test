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
        private bool? checksUp;

        public bool ChecksUp => checksUp ??= VariablesCheckup();

        private void Activate(string message)
        {
            if (!ChecksUp)
            {
                return;
            }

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
            if (!ChecksUp)
            {
                return;
            }

            noticeRoot.SetActive(false);
        }

        /// <summary> Checks if variables is set in inspector</summary>
        /// <returns>True is all variables set in inspector, false if not</returns>
        private bool VariablesCheckup()
        {
            if (!noticeRoot)
            {
                Debug.LogError("Notice root is missing!");
                return false;
            }

            if (displayText)
            {
                return true;
            }

            Debug.LogError("Display text is missing!");
            return false;
        }
    }
}