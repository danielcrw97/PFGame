using System;
using System.Collections.Generic;
using System.Text;

namespace PFGame.Character
{
    public static class ProficiencyHelpers
    {
        public static bool IsSavingThrow(PFProficiency proficiency)
        {
            return proficiency == PFProficiency.Will || proficiency == PFProficiency.Reflex || proficiency == PFProficiency.Fortitude;
        }

        public static bool IsSkillCheck(PFProficiency proficiency)
        {
            return proficiency >= PFProficiency.Acrobatics && proficiency <= PFProficiency.Thievery;
        }

    }
}
