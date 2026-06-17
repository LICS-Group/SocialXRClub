// Author: František Holubec
// Created: 27.08.2025

using SocialXRClub.Core;
using SocialXRClub.Core.Services;
using PurrNet;
using UnityEngine;

namespace SocialXRClub.Networking
{
    public abstract class ANetworkServiceBehaviour<T> : NetworkBehaviour, IService
        where T : class, IService
    {
        protected override void OnSpawned()
        {
            RegisterService();
        }

        protected override void OnDespawned()
        {
            UnregisterService();
        }

        protected void RegisterService<TService>() where TService : class, IService
        {
            if (this is not TService targetType)
            {
                Debug.LogError($"Service '{GetType()}' cannot be registered as '{typeof(TService)}'", this);
                return;
            }
            AppCore.Services.Register(targetType);
        }

        protected void UnregisterService<TService>() where TService : class, IService
        {
            if (this is not TService)
            {
                Debug.LogError($"Service '{GetType()}' cannot be unregistered as '{typeof(TService)}'", this);
                return;
            }
            AppCore.Services.Unregister<TService>();
        }

        protected virtual void RegisterService() => RegisterService<T>();
        protected virtual void UnregisterService() => UnregisterService<T>();
    }
}
