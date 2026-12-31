using System;
using System.Collections;
using TMPro;
using UnityEngine;
using static CharStats;

public class AttackAction : InteractionAction
{
    public int damageDice;
    public int modifier;
    public bool precisionAttack;
    public bool powerAttack;

    public AttackAction(int attackCost, int damageDice, int modifier, bool precisionAttack = false, bool powerAttack = false, string name = "", Sprite icon = null, float range = 0f, Character actor = null, Selectable target = null, string animation = null, EntityInventory.EquipmentInvType itemSource = EntityInventory.EquipmentInvType.na) : 
        base(name: name, actionCost: attackCost, icon: icon, range: range, actor: actor, target: target, animation: animation, itemSource: itemSource)
    {
        this.damageDice = damageDice;
        this.modifier = modifier;
        this.precisionAttack = precisionAttack;
        this.powerAttack = powerAttack;
    }

    public override bool CheckValidTarget(Selectable target)
    {
        if (target == null || target == actor.GetComponent<Selectable>()) return false;
        var dist = Vector3.Distance(actor.gameObject.transform.position, target.gameObject.GetComponent<Collider>().ClosestPoint(actor.gameObject.transform.position));
        if (target.GetComponent<Character>() != null && dist < range)
        {
            return Utils.LineOfSight(actor.gameObject, target.gameObject);
        }
        return false;
    }

    public override IEnumerator UseAbility()
    {
        Debug.Log("Attack");
        var victim = target.GetComponent<Character>();
        var damage = damageDice * Dice.RollDie(6);
        damage = (damage > 0 ? Math.Max(damage + modifier, 1) : 0) + (powerAttack ? actor.charStats.GetCurrStat(StatVal.vigor) / 2 : 0);
        if (CombatManager.Instance.sneaking) CombatManager.Instance.ToggleSneak();
        
        if (actor.animator != null) actor.animator.CrossFade(animation, 0.1f);  // TODO: generalize this

        CombatManager.Instance.LockAction(this);
        CombatManager.Instance.SpendActionPoints(actionCost); // account for floating point and wiggle room
        if (actor == PartyController.Instance.activePartyMember && victim.combatantType == CombatManager.CombatantType.Bystander) victim.FightMe();

        actor.mover.RotateTowards(target.gameObject);

        var animationTime = 1.0f;
        if (animation == "sword") animationTime = 2.0f;
        else if (animation == "attack1") animationTime = 1.0f;
        else if (animation == "punch") animationTime = 1.0f;
        else if (animation == "shoot") animationTime = 0.5f;

        yield return new WaitForSeconds(animationTime);  // Based off animation time. TODO: tie them together

        var diceRoll = Dice.RollDie(6) + Dice.RollDie(6);  // TODO: consolidate dodge mechanics
        var toHit = diceRoll + (precisionAttack ? actor.charStats.GetCurrStat(StatVal.precision) : actor.charStats.GetCurrStat(StatVal.finesse));
        var dodge = 6 + victim.charStats.GetCurrStat(StatVal.finesse);
        var hitCalc = toHit - dodge;
        bool crit = diceRoll == 12 || Dice.RollDie(12) <= hitCalc;
        if (crit)
        {
            damage = (int)Math.Floor(damage * 1.5f);
            victim.takeDamage(damage, true); // bypass armor
            DialogueInterface.Instance.LogLine(actor.charStats.charName + " critically hits " + victim.charStats.charName + " for " + damage);
        }
        else if (hitCalc >= 0) {
            var total = victim.takeDamage(damage);
            if(total <= 0) DialogueInterface.Instance.LogLine(actor.charStats.charName + " is unable to break through " + victim.charStats.charName + "'s armor.");
            else DialogueInterface.Instance.LogLine(actor.charStats.charName + " hits " + victim.charStats.charName + " for " + total);
        }
        else {
            damage = damage / 2;
            var total = victim.takeDamage(damage);
            if(damage <= 0) DialogueInterface.Instance.LogLine(actor.charStats.charName + " grazes " + victim.charStats.charName + " for no damage.");
            else if (total <= 0) DialogueInterface.Instance.LogLine(actor.charStats.charName + " is unable to break through " + victim.charStats.charName + "'s armor.");
            else DialogueInterface.Instance.LogLine(actor.charStats.charName + " grazes " + victim.charStats.charName + " for " + total);
        }
        //else DialogueInterface.Instance.LogLine(actor.charStats.charName + " misses."); // TODO: maybe "graze" for half damage?
        CombatManager.Instance.FinishAction();
        
        yield break;
    }

    public override int GetActionCost()
    {
        return actionCost;
    }

    public override void DisplayTarget()
    {
        if (CanUseAbility())
        {
            Cursor.SetCursor(CombatManager.Instance.attackCursor, Vector2.zero, CursorMode.Auto);

            var victim = target.GetComponent<Character>();

            var hitTarget = (6 + victim.charStats.GetCurrStat(StatVal.finesse)) - (precisionAttack ? actor.charStats.GetCurrStat(StatVal.precision) : actor.charStats.GetCurrStat(StatVal.finesse));
            UIController.Instance.ActivateInfobox("To hit", (Dice.TwoDSixProb(hitTarget) * 100) + "%");
        }
        else if (target != null) Cursor.SetCursor(CombatManager.Instance.attackCursorNull, Vector2.zero, CursorMode.Auto);
        else Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    public override string ActionInfo()
    {
        //var damageMod = modifier + (powerAttack ? actor.charStats.GetCurrStat(StatVal.vigor) / 2 : 0);
        var minDamage = Math.Max(1 * damageDice + modifier, 1) + (powerAttack ? actor.charStats.GetCurrStat(StatVal.vigor) / 2 : 0);
        var maxDamage = Math.Max(6 * damageDice + modifier, 1) + (powerAttack ? actor.charStats.GetCurrStat(StatVal.vigor) / 2 : 0);
        return "Action Points: " + actionCost + "\nDamage: " + ((maxDamage > minDamage) ? minDamage + "-" + maxDamage : maxDamage) + "\nRange: " + range + "m";
    }
}
