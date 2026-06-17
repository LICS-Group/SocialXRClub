using System;
using Cysharp.Threading.Tasks;

namespace SocialXRClub.AppLoading.Loadables
{
    public interface ILoadable : ILoadInterface
    {
        UniTask Load(Action<float> progressCallback);
    }
}
