using NUnit.Framework;
using PixelCrushers.DialogueSystem;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;

public class Teleport : PointAction
{

    public Teleport(int actionCost, string name, Sprite icon, Character actor = null, Vector3 point = new Vector3()) : 
        base(name, actionCost: actionCost, icon: icon, actor: actor, point: point)
    {
    }

    public override void SetActor(Character actor)
    {
        base.SetActor(actor);
        TeleportRange();
    }

    public float TeleportRange()
    {
        range = 2 * actor.charStats.GetCurrStat(CharStats.StatVal.arcana);
        return range;
    }

    public override bool CheckValidTarget(Vector3 target)
    {
        var dist = Vector3.Distance(actor.gameObject.transform.position, target);
        if (dist < TeleportRange())
        {
            return NavMesh.SamplePosition(target, out _, 0.1f, NavMesh.AllAreas) && Utils.LineOfSight(actor.gameObject, target);
        }
        return false;
    }

    public override IEnumerator UseAbility()
    {
        actor.mover.agent.Warp(target);
        CombatManager.Instance.LockAction(this);
        CombatManager.Instance.SpendActionPoints(actionCost);
        yield return new WaitForSeconds(0.5f);
        CombatManager.Instance.FinishAction();
        if (!DialogueLua.GetVariable("SwirlingIsle.WitnessedSigil").asBool)  // TODO: more elegant way to do this (tie to isle/all sigils?)
        {
            DialogueInterface.Instance.StartPlayerCharConversation("SwirlingIsle.SigilReaction", actor, actor);
            DialogueLua.SetVariable("SwirlingIsle.WitnessedSigil", true);
        }
        yield break;
    }

    public override int GetActionCost()
    {
        return actionCost;
    }

    public override void DisplayTarget()
    {
        CombatManager.Instance.abilityEffectMarker.SetActive(true);
        CombatManager.Instance.abilityEffectMarker.transform.position = target + new Vector3(0, 1, 0);
        CombatManager.Instance.abilityEffectMarker.GetComponent<DecalProjector>().size = new Vector3(1, 1, 3f); // TODO: figure out best teleport marker
    }

    public override string ActionInfo()
    {
        return "Action Points: " + actionCost + "\nRange: " + TeleportRange() + "m";
    }
}
