using System;
using System.Diagnostics;
using UnityEngine;

namespace SocialXRClub.OdinExtensions.Attributes
{
    [AttributeUsage(AttributeTargets.All)]
    [Conditional("UNITY_EDITOR")]
    public class LayerFieldAttribute : PropertyAttribute
    {
    }
}
