using System;
using System.Collections.Generic;

namespace SocialXRClub.AppLoading.Loadables
{
    public interface IDependencyOwner : ILoadInterface
    {
        IEnumerable<Type> GetDependencies();
    }
}
