using System;
using System.Diagnostics;

namespace SocialXRClub.OdinExtensions.Attributes
{
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Class)]
    public class ApplyToDictionaryKeysAttribute : Attribute { }
}