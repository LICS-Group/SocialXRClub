// Author: František Holubec
// Created: 17.11.2025

using SocialXRClub.OdinExtensions.Attributes;
using UnityEngine;

namespace SocialXRClub.GeoToolkit.Maps
{
    [EnhancedTypeSelector(true, 1)]
    public interface IMapSource
    {
        public bool IsValid { get; }
        public MapTransformData CalculateTransformData(Transform mapTransform);
    }
}
