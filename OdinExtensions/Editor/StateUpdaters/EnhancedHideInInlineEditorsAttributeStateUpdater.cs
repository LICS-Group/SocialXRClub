using SocialXRClub.OdinExtensions.Editor.Drawers;
using SocialXRClub.OdinExtensions.Editor.StateUpdaters;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
[assembly: RegisterStateUpdater(typeof(HideInInlineEditorsAttributeStateUpdater))]
namespace SocialXRClub.OdinExtensions.Editor.StateUpdaters
{
    public sealed class HideInInlineEditorsAttributeStateUpdater : AttributeStateUpdater<HideInInlineEditorsAttribute>
    {
        public override void OnStateUpdate()
        {
            Property.State.Visible = EnhancedInlineEditorAttributeDrawer.CurrentInlineEditorDrawDepth <= 0;
        }
    }
}