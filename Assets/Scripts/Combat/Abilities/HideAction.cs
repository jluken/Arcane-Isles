using System;
using System.Collections;
using TMPro;
using UnityEngine;
using static CharStats;
using static UnityEngine.GraphicsBuffer;

public class HideAction : AbilityAction
{

    public HideAction(string name = "Hide", Sprite icon = null, Character actor = null) 
        : base(name: name, icon: icon, actor: actor, isImmediate: true)
    {
    }

    public override bool CheckValidAction()
    {
        return true;
    }

    public override IEnumerator UseAbility()
    {
        CombatManager.Instance.ToggleSneak();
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

    public override void SetTarget(Selectable newTarget)
    {
    }

    public override void DisplayTarget()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    public override string ActionInfo()
    {
        return CombatManager.Instance.sneaking ? "Hide" : "Unhide";
    }
}
