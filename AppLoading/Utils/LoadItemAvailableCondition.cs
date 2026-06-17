// Author: František Holubec
// Created: 05.05.2026

using System;
using SocialXRClub.AppLoading.LoadItems;
using SocialXRClub.Conditions;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SocialXRClub.AppLoading.Utils
{
    [Serializable]
    public class LoadItemAvailableCondition : ABoolCondition
    {
        [Required]
        [SerializeField]
        private LoadItemDefinition _LoadItem;

        protected override bool GetValue()
        {
            return _LoadItem == null || _LoadItem.CheckAvailability();
        }
    }
}
