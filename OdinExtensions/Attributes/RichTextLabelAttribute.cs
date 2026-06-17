using System;
using System.Diagnostics;

namespace SocialXRClub.OdinExtensions.Attributes
{
    [Conditional("UNITY_EDITOR")]
    public class RichTextLabelAttribute : Attribute
    { }
}
