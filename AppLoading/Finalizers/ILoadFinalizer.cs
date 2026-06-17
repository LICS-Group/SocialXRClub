using Cysharp.Threading.Tasks;
using SocialXRClub.AppLoading.Loadables;

namespace SocialXRClub.AppLoading.Finalizers
{
    public interface ILoadFinalizer : ILoadInterface
    {
        public UniTask<bool> TryFinalizeLoad();
    }
}
