using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static CharStats;

[CreateAssetMenu(fileName = "Sword", menuName = "Scriptable Objects/Sword")]
public class Sword : WeaponItem
{
    public int damageDie;
    public int swingAp;  // TODO: maybe tie this (and other features) to action scriptable, not weapon (consider multiple attacks)
    public int modifier;
    public bool power;
    public bool precision;

    public Sprite swordIcon;

    public override AbilityAction DefaultAttack()
    {
        return new AttackAction(name: "Swing", icon: swordIcon, range: 1.5f, attackCost: swingAp, damageDice: damageDie, modifier: modifier, animation: "sword", powerAttack: power, precisionAttack: precision, itemSource: EntityInventory.EquipmentInvType.holdMainHand);
    }

    public override List<AbilityAction> ItemActions(EntityInventory.EquipmentInvType itemSource)
    {
        return new List<AbilityAction>() { new AttackAction(name: "Swing", icon: swordIcon, range: 1.5f, attackCost: swingAp, damageDice: damageDie, modifier: modifier, animation: "sword", powerAttack: power, precisionAttack: precision, itemSource: itemSource) };
        // TODO: steal ideas from 5e24's knick/etc; have minor action can take even if not proper attack
    }

    public override string FullDescription()  // TODO: may need to rethink with multiple attacks
    {
        var tags = new List<string>();
        if (power) tags.Add("power");
        if (precision) tags.Add("precision");
        var tagLine = "";
        if(tags.Count > 0) tagLine = "\nTags: " + string.Join(", ", tags);

        return description + "\nDamage: " + damageDie + "D" + (modifier > 0 ? "+" + modifier : modifier < 0 ? modifier : "") + "\nAP: " + swingAp + tagLine;
    }
}
