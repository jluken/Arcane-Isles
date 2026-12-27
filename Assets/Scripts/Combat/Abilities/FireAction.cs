using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static CharStats;

public class FireAction : AttackAction
{

    public FireAction(int attackCost, int damageDice, int modifier, bool precisionAttack = false, bool powerAttack = false, string name = "", Sprite icon = null, float range = 0f, Character actor = null, Selectable target = null, string animation = null, EntityInventory.EquipmentInvType itemSource = EntityInventory.EquipmentInvType.na) 
        : base(name: name, attackCost: attackCost, damageDice: damageDice, modifier: modifier, precisionAttack: precisionAttack, powerAttack: powerAttack, icon: icon, range: range, actor: actor, target: target, animation: animation, itemSource: itemSource)
    {
        
    }

    public override IEnumerator UseAbility()  // TODO: possibly a to-hit penalty for ranged
    {
        yield return base.UseAbility();
        var currentAmmoWeapon = actor.inventory.GetEquipment(itemSource) as AmmoWeapon;
        Debug.Log("Swap reload");
        actor.inventory.SetEquipment(itemSource, currentAmmoWeapon.empty);

        //Debug.Log("Fire Attack");
        //var victim = target.GetComponent<Character>();
        //var damage = damageDice * Dice.RollDie(6);
        //damage = (damage > 0 ? Math.Max(damage + modifier, 1) : 0) + (powerAttack ? actor.charStats.GetCurrStat(StatVal.vigor) / 2 : 0);
        //if (CombatManager.Instance.sneaking) CombatManager.Instance.ToggleSneak();
        
        //if (actor.animator != null) actor.animator.CrossFade(animation, 0.25f);  // TODO: generalize this

        //CombatManager.Instance.LockAction(this);
        //CombatManager.Instance.SpendActionPoints(actionCost); // account for floating point and wiggle room
        //if (actor == PartyController.Instance.activePartyMember && victim.combatantType == CombatManager.CombatantType.Bystander) victim.FightMe();

        //actor.mover.RotateTowards(target.gameObject);

        //yield return new WaitForSeconds(1.0f);

        //var diceRoll = Dice.RollDie(6) + Dice.RollDie(6);
        //var hitCalc = (precisionAttack ? actor.charStats.GetCurrStat(StatVal.precision) : actor.charStats.GetCurrStat(StatVal.finesse)) + diceRoll - (victim.charStats.GetCurrStat(StatVal.finesse) + 6);
        //bool crit = diceRoll == 12 || Dice.RollDie(12) <= hitCalc;
        //if (crit)
        //{
        //    damage = (int)Math.Floor(damage * 1.5f);
        //    victim.takeDamage(damage, true); // bypass armor
        //    DialogueInterface.Instance.LogLine(actor.charStats.charName + " critically hits " + victim.charStats.charName + " for " + damage);
        //}
        //else if (hitCalc >= 0) {
        //    victim.takeDamage(damage);
        //    DialogueInterface.Instance.LogLine(actor.charStats.charName + " hits " + victim.charStats.charName + " for " + damage);
        //}
        //else DialogueInterface.Instance.LogLine(actor.charStats.charName + " misses.");
        //CombatManager.Instance.FinishAction();
        
        //yield break;
    }

    //public override int GetActionCost()
    //{
    //    return actionCost;
    //}

    //public override void DisplayTarget()
    //{
    //    if (CanUseAbility()) { 
    //        Cursor.SetCursor(CombatManager.Instance.attackCursor, Vector2.zero, CursorMode.Auto);

    //        var victim = target.GetComponent<Character>();
    //        var hitTarget = -1 * ((precisionAttack ? actor.charStats.GetCurrStat(StatVal.precision) : actor.charStats.GetCurrStat(StatVal.finesse)) - (victim.charStats.GetCurrStat(StatVal.finesse) + 6));
    //        UIController.Instance.ActivateInfobox("To hit", (Dice.TwoDSixProb(hitTarget) * 100) + "%");
    //    }
    //    else if (target != null) Cursor.SetCursor(CombatManager.Instance.attackCursorNull, Vector2.zero, CursorMode.Auto);
    //    else Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    //}

    //public override string ActionInfo()
    //{
    //    //var damageMod = modifier + (powerAttack ? actor.charStats.GetCurrStat(StatVal.vigor) / 2 : 0);
    //    var minDamage = Math.Max(1 * damageDice + modifier, 1) + (powerAttack ? actor.charStats.GetCurrStat(StatVal.vigor) / 2 : 0);
    //    var maxDamage = Math.Max(6 * damageDice + modifier, 1) + (powerAttack ? actor.charStats.GetCurrStat(StatVal.vigor) / 2 : 0);
    //    return "Action Points: " + actionCost + "\nDamage: " + ((maxDamage > minDamage) ? minDamage + "-" + maxDamage : maxDamage) + "\nRange: " + range + "m";
    //}
}
