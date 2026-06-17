// Author: Michal Petr
// Created: 16.06.2026

using Cysharp.Threading.Tasks;
using SocialXRClub.Core;
using SocialXRClub.ServiceHub;
using SocialXRClub.ServiceHub.SaveData;
using SocialXRClub.UIElements.ColorPicker;
using SocialXRClub.VisualPresets.Presets;
using SocialXRClub.VisualPresets.VisualIDs;
using UnityEngine;

namespace SocialXRClub.Avatars.Networking
{
    public class ColorPickerAvatarCustomizationController : MonoBehaviour
    {
        [SerializeField]
        private ColorVisualID _ChangedVisualID;
        
        [SerializeField]
        private ColorPickerController _ColorPickerController;

        private SaveDataService _saveDataService;
        private AvatarPlayerSaveData _saveData;

        private void Awake()
        {
            _saveDataService = AppCore.Services.Get<ServiceHubManager>().SaveData;
            if (_saveDataService == null)
                return;
            LoadSaveData().Forget();
        }
        
        private async UniTask LoadSaveData()
        {
            var result = await _saveDataService.GetSaveData<AvatarPlayerSaveData>(AvatarPlayerSaveData.KEY);

            _saveData = result.IsSuccess && result.Value != null ? result.Value : new AvatarPlayerSaveData();
            _saveData.MarkedAsDirty += OnSaveDataMarkedAsDirty;

            if (_saveData.CustomizationPreset.TryGetRecord(_ChangedVisualID, out ColorVisualPresetRecord record))
            {
                _ColorPickerController.SetColor(record.Color, false);
            }
        }

        private void OnEnable()
        {
            _ColorPickerController.ColorChanged += OnColorChanged;
        }

        private void OnDisable()
        {
            _ColorPickerController.ColorChanged -= OnColorChanged;
        }
        
        private void OnColorChanged(Color newColor)
        {
            var preset = new ColorVisualPresetRecord(_ChangedVisualID, newColor);
            var visualPreset = new VisualPreset(preset);
            _saveData.CustomizationPreset = visualPreset;
        }
        
        private void OnSaveDataMarkedAsDirty()
        {
            var data = _saveData;
            if (_saveDataService == null || data == null)
                return;
            
            _saveDataService.SetSaveData(AvatarPlayerSaveData.KEY, data, SaveDataDirtyFlag.OnBatch).Forget();
        }
    }
}
