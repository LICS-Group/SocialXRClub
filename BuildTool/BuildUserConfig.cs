// Author: František Holubec
// Created: 20.03.2025

using System.Collections.Generic;
using System.Linq;
using SocialXRClub.BuildTool.BuildSetupData;
using SocialXRClub.BuildTool.PathResolving;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace SocialXRClub.BuildTool
{
    public class BuildUserConfig : ScriptableObject, IBuildDataProvider
    {
        [BoxGroup("Path Resolver")]
        [InlineProperty]
        [HideLabel]
        [SerializeField]
        private BuildPathResolver _PathResolver;

        [PropertySpace]
        [SerializeField]
        [InlineProperty]
        [HideLabel]
        private MultiPlatformBuildSetupData _BuildSetupData;

        public BuildPathResolver PathResolver => _PathResolver;
        
        public IEnumerable<string> GetBuildDefines(BuildContext context)
        {
            return _BuildSetupData.GetData(context.PlatformConfig.NamedBuildTarget, context.PlatformConfig.BuildTarget)
                .SelectMany(d => d.Defines);
        }

        public IEnumerable<IBuildCallback> GetBuildCallbacks(BuildContext context)
        {
            return _BuildSetupData.GetData(context.PlatformConfig.NamedBuildTarget, context.PlatformConfig.BuildTarget)
                .SelectMany(d => d.Actions);
        }
    }
}
