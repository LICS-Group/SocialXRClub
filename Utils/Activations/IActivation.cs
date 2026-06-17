// Author: František Holubec
// Created: 04.09.2025

using System;
using SocialXRClub.OdinExtensions.Attributes;

namespace SocialXRClub.Utils.Activations
{
    [EnhancedTypeSelector(true, 1)]
    public interface IActivation
    {
        public void RegisterActivationListener(Action onActivate);
        public void UnregisterActivationListener(Action onActivate);
    }
}
