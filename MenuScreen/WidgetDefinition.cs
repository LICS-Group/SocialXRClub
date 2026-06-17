// Author: Michal Petr
// Created: 03.03.2026

using SocialXRClub.AddressableAssets;
using SocialXRClub.AssetTranslation;
using SocialXRClub.VisualPresets.Presets;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace SocialXRClub.MenuScreen
{
    public class WidgetDefinition : AUniqueDefinition
    {
        [SerializeField]
        private VisualPreset _Visual;
        
        [SerializeField]
        [AssetReferenceTypeRestriction(typeof(WidgetView))]
        private AssetReferenceGameObject _WidgetView;
        
        public VisualPreset Visual => _Visual;
        public AssetReferenceGameObject WidgetView => _WidgetView;
    }
}
