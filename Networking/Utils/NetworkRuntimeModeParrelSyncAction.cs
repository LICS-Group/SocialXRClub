// Author: František Holubec
// Created: 22.03.2025

#if UNITY_EDITOR && PARREL_SYNC
using System;
using SocialXRClub.External.ParrelSync;
using UnityEngine;

namespace SocialXRClub.Networking.Utils
{
    [Serializable]
    public class NetworkRuntimeModeParrelSyncAction : IParrelSyncAction
    {
        [SerializeField]
        private NetworkRuntimeMode _RuntimeMode;

        public void OnPlayModeStarted()
        {
            NetworkUtils.EditorRuntimeMode = _RuntimeMode;
        }
    }
}
#endif
