using Sirenix.OdinInspector;
using UnityEngine;

namespace SocialXRClub.GeoToolkit.WebMapServices
{
    public class WebMapServiceRequestDefinition : ScriptableObject
    {
        [InlineProperty, HideLabel]
        [SerializeField]
        private WebMapServiceRequest _Request;
        public WebMapServiceRequest Request => _Request;
    }
}