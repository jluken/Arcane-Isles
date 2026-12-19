using System.Collections;
using UnityEngine;

public class InteractionAction : AbilityAction
{
    protected Selectable target;

    public InteractionAction(string name = "", int actionCost = -1, Sprite icon = null, float range = -1f, Character actor = null, Selectable target = null, string animation = null, EntityInventory.EquipmentInvType itemSource = EntityInventory.EquipmentInvType.na) : base(name: name, actionCost: actionCost, icon: icon, range: range, actor: actor, animation: animation, itemSource: itemSource)
    {
        if (target != null) SetTarget(target);
    }

    public override bool CheckValidAction()
    {
        return CheckValidTarget(target);
    }

    public virtual bool CheckValidTarget(Selectable target)
    {
        throw new System.NotImplementedException();
    }

    public override IEnumerator UseAbility()
    {
        throw new System.NotImplementedException();
    }

    public override int GetActionCost()
    {
        throw new System.NotImplementedException();
    }

    public override void SetTarget(Vector3 point)
    {
        target = null;
    }

    public override void SetTarget(Selectable newTarget)
    {
        target = newTarget;
    }

    public override void DisplayTarget()
    {
        if (CanUseAbility()) Cursor.SetCursor(CombatManager.Instance.targetCursor, Vector2.zero, CursorMode.Auto);
    }
}
