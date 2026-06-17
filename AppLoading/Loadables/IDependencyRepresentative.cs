using System;
using System.Collections.Generic;

namespace SocialXRClub.AppLoading.Loadables
{
    public interface IDependencyRepresentative : ILoadInterface
    {
        IEnumerable<Type> GetRepresentedTypes();
    }
}
