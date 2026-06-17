// Author: František Holubec
// Created: 07.07.2025

using System;
using SocialXRClub.Utils.Cysharp;
using UnityEngine;

namespace SocialXRClub.Replay
{
    [Serializable]
    public class ReplayRecordingConfig : ScriptableObject
    {
        [SerializeField]
        private TimingPreset _Timing;

        public TimingPreset Timing => _Timing;
    }
}
