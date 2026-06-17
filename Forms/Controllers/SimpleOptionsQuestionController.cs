// Author: Michal Petr
// Created: 14.04.2026

using SocialXRClub.Forms.Questions;
using TMPro;
using UnityEngine;

namespace SocialXRClub.Forms.Controllers
{
    public class SimpleOptionsQuestionController : AOptionsQuestionController<SimpleOptionsQuestion>
    {
        [SerializeField]
        private TMP_Text _DescriptionText;

        protected override void Initialize()
        {
            base.Initialize();
            if (_DescriptionText)
                _DescriptionText.text = Question.Description;
        }
    }
}
