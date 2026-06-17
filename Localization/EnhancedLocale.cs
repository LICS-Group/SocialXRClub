// Author: Michal Petr
// Created: 11.03.2026

using System;
using SocialXRClub.Localization.Fonts;
using SocialXRClub.VisualPresets.Presets;
using UnityEngine;
using UnityEngine.Localization;

#if UNITY_EDITOR
using UnityEditor;
using SocialXRClub.OdinExtensions.Editor;
#endif

namespace SocialXRClub.Localization
{
    public class EnhancedLocale : Locale
    {
        [SerializeField]
        private VisualPreset _VisualPreset = new();
        
        [SerializeField]
        private LocalizedFontDefinition _FontDefinition;
        
        public VisualPreset VisualPreset => _VisualPreset;
        public LocalizedFontDefinition FontDefinition => _FontDefinition;
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(EnhancedLocale))]
    [CanEditMultipleObjects]
    public class EnhancedLocaleEditor : NativeWrapperOdinEditor<Locale>
    {
        private static Type _baseEditorType;
        
        protected override Type BaseEditorType => _baseEditorType ??= Type.GetType("UnityEditor.Localization.UI.LocaleEditor, Unity.Localization.Editor");
    }
#endif
}
