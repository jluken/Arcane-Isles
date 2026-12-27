using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using static CharStats;

[RequireComponent(typeof(CharStats))]
public class Companion : PartyMember
{
    public override bool mainChar { get; } = false;

    public CompanionData companionData;

    public bool recruited;

    public IdleState UnrecruitedState;

    public override void Start()
    {
        base.Start();
        ActivateCompanion();
        // TODO: Vis - take char model
    }

    public override void SetStates()
    {
        base.SetStates();

        var unrecruitedActs = new List<SelectionData>() { talk, inspectSelection, recruit };
        UnrecruitedState = new UnrecruitedState(this, StateMachine, unrecruitedActs);

        StateMachine.Initialize(recruited ? IdleState : UnrecruitedState);
    }

    public override void LoadState(string stateName)
    {
        base.LoadState(stateName);
        switch (stateName)
        {
            case "UnrecruitedState":
                StateMachine.ChangeState(UnrecruitedState); break;
        }
    }

    public void Recruit()
    {
        DialogueInterface.Instance.ActivateQuestEntry("Stranded", 4);  // TODO: put in custom dialogue trigger
        ActivateCompanion();
        SetIdle();
        StartCoroutine(mover.DefaultAvoidanceAsync());
        recruited = true;
    }

    public void ActivateCompanion()
    {
        charStats.charName = companionData.charName;
        charStats.charImage = companionData.charImage;
        charStats.SetStat(StatVal.vigor, companionData.Vigor);
        charStats.SetStat(StatVal.finesse, companionData.Finesse);
        charStats.SetStat(StatVal.psyche, companionData.Psyche);
        SetSkills();
    }

    public void SetSkills()
    {
        charStats.ResetSkills();
        var playerLevel = PartyController.Instance.playerChar.charStats.GetCurrStat(StatVal.level);
        charStats.SetStat(StatVal.level, playerLevel);
        for (int i = 0; i < playerLevel; i++)
        {
            var stat = companionData.statList[i];
            charStats.SetStat(stat, charStats.GetRawStat(stat) + 1);
        }
        charStats.setDerivedStats();
        charStats.maxBars();
    }

}

