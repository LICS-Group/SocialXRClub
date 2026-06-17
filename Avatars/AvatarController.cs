// Author: František Holubec
// Created: 16.06.2025

using SocialXRClub.StateHandling.ToggleStates;
using SocialXRClub.VisualPresets.Presets;
using SocialXRClub.VisualPresets.Switchers;
using PurrNet;
using UnityEngine;

namespace SocialXRClub.Avatars
{
    public class AvatarController : NetworkBehaviour
    {
        [SerializeField]
        private ARigFollow _RigFollow;

        [SerializeField]
        private AToggleState _LocalPlayerToggle;
        
        [SerializeField]
        private VisualSwitcher _AvatarSwitcher;
        
        public ARigFollow RigFollow => _RigFollow;
        
        public void SetLocalPlayer(bool isLocal)
        {
            if(_LocalPlayerToggle)
                _LocalPlayerToggle.SetState(isLocal);
        }
        
        public void ApplyCustomizationPreset(VisualPreset preset)
        {
            if (_AvatarSwitcher != null && preset != null) 
                _AvatarSwitcher.Apply(preset);
        }
    }
}
