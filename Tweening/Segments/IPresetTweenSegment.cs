using System.Collections.Generic;
using UnityEngine;

namespace SocialXRClub.Tweening.Segments
{
    public interface IPresetTweenSegment : ITweenSegment
    {
#if UNITY_EDITOR
        bool TryConvertToDirectSegment(out IDirectTweenSegment result, IDictionary<TweenObjectReference, Object> targets);
#endif
    }
}
