using System;
using System.Collections;
using TMPro;
using UnityEngine;
using static CharStats;
using static UnityEngine.GraphicsBuffer;

public class ReloadAction : AbilityAction
{

    public ReloadAction(int attackCost, int damageDice, int modifier, bool precisionAttack = false, bool powerAttack = false, string name = "", Sprite icon = null, float range = 0f, Character actor = null, Selectable target = null, string animation = null, EntityInventory.EquipmentInvType itemSource = EntityInventory.EquipmentInvType.na) 
        : base(name: name, actionCost: attackCost, icon: icon, range: range, actor: actor, animation: animation, itemSource: itemSource, isImmediate: true)
    {
    }

    public override bool CheckValidAction()
    {
        return !CombatManager.Instance.combatActive;  // TODO: perk to allow this during combat
    }

    public override IEnumerator UseAbility()
    {
        var currentEmptyWeapon = actor.inventory.GetEquipment(itemSource) as EmptyWeapon;
        Debug.Log("itemSource: " + itemSource);
        Debug.Log("equipment: " + actor.inventory.GetEquipment(itemSource));
        Debug.Log("empty weapon: " + currentEmptyWeapon);
        actor.inventory.SetEquipment(itemSource, currentEmptyWeapon.loaded);
        CombatManager.Instance.FinishAction(); // TODO: enforce this being present
        yield return null;
    }

    public override int GetActionCost()
    {
        return actionCost;
    }

    public override void SetTarget(Vector3 point)
    {
    }

    public override void SetTarget(Selectable newTarget)  // TODO: look into some abilities triggering immediately
    {
    }

    public override void DisplayTarget()
    {
        if (CanUseAbility()) Cursor.SetCursor(CombatManager.Instance.attackCursor, Vector2.zero, CursorMode.Auto); // TODO: reload cursor
        else Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    public override string ActionInfo()
    {
        return CheckValidAction() ? "Reload weapon" : "Cannot load during combat";
    }
}
