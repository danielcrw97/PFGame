using PFGame.Character;
using PFGame.Equipment;
using PFGame.Weapon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PFGame.Combat;

namespace PFGame.Data
{
    public struct PFExpressionContext
    {
        public PFCharacter Character;
    }

    public abstract class PFExpression
    {
        public abstract int Evaluate(PFExpressionContext expressionContext);
    }

    public class PFExpressionConstant : PFExpression
    {
        public int ConstantValue;

        public override int Evaluate(PFExpressionContext expressionContext)
        {
            return ConstantValue;
        }

    }

    public class PFExpressionWeaponRange : PFExpression
    {
        public bool UseOffhand;

        public override int Evaluate(PFExpressionContext expressionContext)
        {
            if (!expressionContext.Character)
                return 0;

            if(expressionContext.Character is PFHero)
            {
                PFHero hero = (PFHero)expressionContext.Character;
                if (hero.TryGetComponent<PFEquipmentComponent>(out PFEquipmentComponent equipmentComp))
                {
                    Guid equippedWeapon = equipmentComp.GetEquippedWeaponGuid(UseOffhand);
                    ref readonly WeaponData weaponData = ref GuidManagerMap.WeaponManager.TryGetGuidObject(equippedWeapon, out bool success);
                    if (success)
                    {
                        return weaponData.WeaponTraits.HasFlag(WeaponTraits.Reach) ? 10 : 5;
                    }
                }
            }

            return 5;
        }
    }
    
    public class PFExpressionTouchRange : PFExpression
    {

        public override int Evaluate(PFExpressionContext expressionContext)
        {
            if (!expressionContext.Character)
                return 0;

            return CombatHelpers.GetMeleeReach(expressionContext.Character);
        }
    }
    
    
}
