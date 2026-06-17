// Author: František Holubec
// Created: 27.05.2025

using SocialXRClub.OdinExtensions.Attributes;
using SocialXRClub.ScriptableArchitecture.Variables.Impl;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SocialXRClub.ScriptableArchitecture.Variables.Assigners
{
    public class TransformVariableAssigner : AScriptableAssigner
    {
        [Required]
        [ShowCreateNew]
        [SerializeField]
        private AScriptableVariable<Transform> _Variable;

        protected override void AssignReferences()
        {
            if (_Variable != null)
                _Variable.SetValue(transform);
        }

        protected override void UnassignReferences()
        {
            // OnDisable/Destroy order is not guaranteed, so we do not unassign references here.
        }
    }
}
