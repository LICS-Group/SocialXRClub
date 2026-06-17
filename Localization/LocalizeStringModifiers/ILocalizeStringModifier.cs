// Author: Michal Petr
// Created: 25.05.2026

using SocialXRClub.OdinExtensions.Attributes;

namespace SocialXRClub.Localization.LocalizeStringModifiers
{
    [EnhancedTypeSelector(true, 1)]
    public interface ILocalizeStringModifier
    {
        string Apply(string input);
    }
}
