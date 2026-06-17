using System;
using System.Diagnostics;

namespace SocialXRClub.OdinExtensions.Attributes
{
    [AttributeUsage(AttributeTargets.All)]
    [Conditional("UNITY_EDITOR")]
    public class PasswordFieldAttribute : Attribute
    {
        
    }
}
