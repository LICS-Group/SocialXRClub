// Author: Michal Petr
// Created: 29.10.2025

#if UNITY_LOCALIZATION
using System;
using SocialXRClub.Localization;
using SocialXRClub.Utils.Json.TypeNames;
using SocialXRClub.VisualPresets.Presets;
using SocialXRClub.VisualPresets.VisualIDs;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace SocialXRClub.VisualPresets.Localization
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn)]
    [JsonTypeName("VisualPreset.LocalizedString")]
    [MovedFrom(true, "SocialXRClub.VisualPresets.Localization", "SocialXRClub.Localization")]
    public class LocalizedStringVisualPresetRecord : AVisualPresetRecord<StringVisualID>
    {
        [VerticalGroup("Value")]
        [SerializeField]
        [JsonProperty("Text")]
        private SafeLocalizedString _LocalizedText;
        
        public SafeLocalizedString LocalizedText
        {
            get => _LocalizedText;
            set => _LocalizedText = value;
        }
        
        public override string EditorLabel => "Localized String";

        [JsonConstructor]
        public LocalizedStringVisualPresetRecord() { }
        public LocalizedStringVisualPresetRecord(StringVisualID visualID, SafeLocalizedString localizedText) : base(visualID) { _LocalizedText = localizedText; }

        public override bool EqualsInternal(AVisualPresetRecord other)
        {
            return other is LocalizedStringVisualPresetRecord localizedPreset && Equals(LocalizedText, localizedPreset.LocalizedText);
        }

        public override int GetHashCodeInternal()
        {
            return _LocalizedText?.GetHashCode() ?? 0;
        }
    }
}
#endif
