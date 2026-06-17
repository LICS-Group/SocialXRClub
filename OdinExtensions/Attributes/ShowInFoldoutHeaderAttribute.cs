using System;
using System.Diagnostics;

namespace SocialXRClub.OdinExtensions.Attributes
{
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method)]
    public class ShowInFoldoutHeaderAttribute : Attribute
    {
    }
}
