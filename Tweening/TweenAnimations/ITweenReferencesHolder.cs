using System.Collections.Generic;
using UnityEngine;

namespace SocialXRClub.Tweening
{
    public interface ITweenReferencesHolder
    {
        public IDictionary<TweenObjectReference, Object> GetReferencesDictionary();
    }
}
