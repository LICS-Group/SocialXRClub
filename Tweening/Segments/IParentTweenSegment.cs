using System.Collections.Generic;

namespace SocialXRClub.Tweening.Segments
{
    public interface IParentTweenSegment
    {
        IEnumerable<ITweenSegment> GetChildSegments();
    }
}
