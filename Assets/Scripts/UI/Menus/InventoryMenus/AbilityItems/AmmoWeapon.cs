using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static CharStats;

[CreateAssetMenu(fileName = "AmmoWeapon", menuName = "Scriptable Objects/AmmoWeapon")]
public class AmmoWeapon : WeaponItem
{
    public int damageDie;
    public int attackAp;
    public int modifier;
    public bool power;
    public bool precision;
    public float range;

    public EmptyWeapon empty;

    public Sprite actionIcon;

    public override AbilityAction DefaultAttack()
    {
        return new FireAction(name: "Shoot", icon: actionIcon, range: range, attackCost: attackAp, damageDice: damageDie, modifier: modifier, animation: "pistol", powerAttack: power, precisionAttack: precision, itemSource: EntityInventory.EquipmentInvType.holdMainHand);
    }

    public override List<AbilityAction> ItemActions(EntityInventory.EquipmentInvType sourceItem)
    {
        return new List<AbilityAction>() { new FireAction(name: "Shoot", icon: actionIcon, range: range, attackCost: attackAp, damageDice: damageDie, modifier: modifier, animation: "pistol", powerAttack: power, precisionAttack: precision, itemSource: sourceItem) };
    }
}
