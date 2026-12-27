using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static CharStats;

[CreateAssetMenu(fileName = "EmptyWeapon", menuName = "Scriptable Objects/EmptyWeapon")]
public class EmptyWeapon : WeaponItem
{
    public int damageDie;
    public int attackAp;
    public int modifier;
    public bool power;
    public bool precision;
    public float range;

    public Sprite actionIcon;

    public AmmoWeapon loaded;

    public override AbilityAction DefaultAttack()
    {
        return new ReloadAction(name: "Shoot", icon: actionIcon, range: range, attackCost: attackAp, damageDice: damageDie, modifier: modifier, animation: "pistol", powerAttack: power, precisionAttack: precision, itemSource: EntityInventory.EquipmentInvType.holdMainHand);
    }

    public override List<AbilityAction> ItemActions(EntityInventory.EquipmentInvType sourceItem)
    {
        return new List<AbilityAction>() { new ReloadAction(name: "Shoot", icon: actionIcon, range: range, attackCost: attackAp, damageDice: damageDie, modifier: modifier, animation: "pistol", powerAttack: power, precisionAttack: precision, itemSource: sourceItem) };
        // TODO: steal ideas from 5e24's knick/etc; have minor action can take even if not proper attack
    }

    public override string FullDescription()
    {
        return loaded.FullDescription();
    }
}
