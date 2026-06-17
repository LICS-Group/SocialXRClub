// Author: Radim Holub
// Created: 04.12.2025

using System;
using SocialXRClub.Time.TimeSpanUtils;
using SocialXRClub.UIElements.RecyclableScroller;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SocialXRClub.Replay.UI
{
    public class ReplayListElementDisplay : RecyclableScrollerItemView
    {
        [SerializeField]
        private TMP_Text _IDText;

        [SerializeField]
        private TimeSpanDisplay _DurationDisplay;
        
        [SerializeField]
        private Button _LoadButton;

        private ReplayRecordInfo _info;
        private Action<ReplayRecordInfo> _onClicked;

        public void SetReplay(ReplayRecordInfo info, Action<ReplayRecordInfo> onClicked)
        {
            _info = info;
            _onClicked = onClicked;

            if (_IDText)
                _IDText.text = info.ID;
            
            if (_DurationDisplay)
                _DurationDisplay.SetTimeSpan(TimeSpan.FromSeconds(info.Duration));
            
            if (_LoadButton) 
                _LoadButton.onClick.AddListener(OnLoadClicked);
        }

        private void OnLoadClicked()
        {
            _onClicked?.Invoke(_info);
        }
    }
}
