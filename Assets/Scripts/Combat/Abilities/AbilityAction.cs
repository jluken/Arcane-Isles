using System.Collections;
using UnityEngine;
using UnityEngine.TextCore.Text;
using static CharStats;

public abstract class AbilityAction
{
    public string actionName;
    public int actionCost;
    public Sprite icon;
    public float range;
    public string animation;

    public Character actor;

    public EntityInventory.EquipmentInvType itemSource;
    public bool immediateAct;

    public AbilityAction(string name="", int actionCost = -1, Sprite icon = null, float range=-1f, Character actor=null, string animation=null, EntityInventory.EquipmentInvType itemSource= EntityInventory.EquipmentInvType.na, bool isImmediate = false)
    {
        actionName = name;
        this.actionCost = actionCost;
        this.icon = icon;
        this.actor = actor;
        this.range = range;
        this.animation = animation;
        this.itemSource = itemSource;
        this.immediateAct = isImmediate;
    }

    public virtual void SetActor(Character actor)
    {
        this.actor = actor;
    }

    public abstract void SetTarget(Vector3 point);

    public abstract void SetTarget(Selectable target);

    public abstract void DisplayTarget();

    public abstract bool CheckValidAction();

    public abstract IEnumerator UseAbility();

    public abstract int GetActionCost();

    public virtual bool CanUseAbility()
    {
        return CheckValidAction() && GetActionCost() <= CombatManager.Instance.GetCurrentAP(actor);
    }

    public static bool RunningAction(AbilityAction action)
    {
        return action is MoveToPoint;
    }

    public virtual string ActionInfo()
    {
        return "Action Points: " + actionCost;
    }
}
