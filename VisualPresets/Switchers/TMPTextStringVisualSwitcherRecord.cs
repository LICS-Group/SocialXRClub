// Author: Michal Petr
// Created: 29.10.2025

using System;
using SocialXRClub.NativeUtils;
using SocialXRClub.VisualPresets.Presets;
using SocialXRClub.VisualPresets.VisualIDs;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Scripting;

namespace SocialXRClub.VisualPresets.Switchers
{
    [Serializable]
    public class TMPTextStringVisualSwitcherRecord : AVisualSwitcherRecord<StringVisualID>
    {
        [VerticalGroup("Value")]
        [SerializeField]
        private TMP_Text _Text;
        public TMP_Text Text => _Text;
        
        public override string EditorLabel => "TMP Text";
        public override Type EditorIconTargetType => typeof(TextMeshProUGUI);
    }
    
    [Preserve]
    public class TMPTextStringVisualSwitcherStrategy : AVisualSwitcherStrategy<StringVisualID, StringVisualPresetRecord, TMPTextStringVisualSwitcherRecord>
    {
        protected override IDisposable Apply(StringVisualPresetRecord presetRecord, TMPTextStringVisualSwitcherRecord switcherRecord)
        {
            if (switcherRecord.Text == null) 
                return DisposableUtils.Empty;
            
            switcherRecord.Text.text = presetRecord.Text;
            return DisposableUtils.Empty;
        }
    }
}
