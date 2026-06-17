// Author: Michal Petr
// Created: 11.05.2026

using System.Collections.Generic;
using SocialXRClub.Core;
using SocialXRClub.ServiceHub.RemoteContent.Handlers;
using SocialXRClub.ServiceHub.RemoteContent.UI;
using SocialXRClub.StateHandling.ToggleStates;
using SocialXRClub.Utils.Activations;
using UnityEngine;

namespace SocialXRClub.ServiceHub.RemoteContent
{
    public class FocusedHandlerController : MonoBehaviour
    {
        [SerializeField]
        private List<RemoteContentInfoDisplay> _Displays;

        [SerializeField]
        private AToggleState _AnyHandlerFocusedState;
        
        [SerializeReference]
        private IActivation _DeleteActivation;

        private ARemoteContentHandler _currentHandle;
        
        private void OnEnable()
        {
            if (AppCore.Services.TryGet<RemoteContentManager>(out var manager))
            {
                manager.FocusedHandlerChanged += OnFocusedHandlerChanged;
                OnFocusedHandlerChanged(manager.FocusedHandler);
            }
            
            _DeleteActivation?.RegisterActivationListener(OnDeleteActivated);
        }

        private void OnDisable()
        {
            if (AppCore.Services.TryGet<RemoteContentManager>(out var manager))
            {
                manager.FocusedHandlerChanged -= OnFocusedHandlerChanged;
                _AnyHandlerFocusedState.SetState(false);
            }
            
            _DeleteActivation?.UnregisterActivationListener(OnDeleteActivated);
        }

        private void OnFocusedHandlerChanged(ARemoteContentHandler selected)
        {
            _currentHandle = selected;
            _AnyHandlerFocusedState.SetState(_currentHandle != null);

            if (_currentHandle == null)
                return;
            
            UpdateAppliers();
        }
        
        private void UpdateAppliers()
        {
            var contentInfo = _currentHandle?.ContentInfo;
            foreach (var applier in _Displays)
            {
                applier.ApplyContentInfo(contentInfo);
            }
        }

        private void OnDeleteActivated()
        {
            if (AppCore.Services.TryGet<RemoteContentManager>(out var manager))
            {
                manager.DespawnHandler(_currentHandle);
            }
        }
    }
}
