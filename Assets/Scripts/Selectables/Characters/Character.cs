using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.Windows;
using static PartyData;

public class Character : Selectable
{
    public CharStats charStats => gameObject.GetComponent<CharStats>();
    public CharSigils sigils => gameObject.GetComponent<CharSigils>();
    public EntityInventory inventory => gameObject.GetComponent<EntityInventory>();
    public MoveToClick mover => gameObject.GetComponent<MoveToClick>();

    public GameObject renderBody;
    public Animator animator;

    public CharInteract interactRad;
    public float reach = 1;

    public SelectionData talk;
    public SelectionData trade;
    public SelectionData recruit;
    public SelectionData startAttack;
    public SelectionData attack;

    public CharStateMachine StateMachine;
    public ActiveState ActiveState;
    public IdleState IdleState;
    public ActiveCombatState ActiveCombatState;
    public IdleCombatState IdleCombatState;
    public DeadState DeadState;

    public WeaponItem defaultWeapon;
    public CapsuleCollider wanderZone;

    public string charConversation;

    public CombatManager.CombatantType combatantType = CombatManager.CombatantType.Bystander;
    public bool joinIn = false;  // Will character join in an active fight
    public bool onSight = false;  // Will character attack on sight
    public CombatManager.CombatantType SideToJoin = CombatManager.CombatantType.Bystander;  // Which side will they join if they see fight
    //public bool isAggroed = false;
    public BaseCombatBehavior CombatBehavior;
    public List<GameObject> AwarePlayers = new List<GameObject>();
    public AggroRad AggroRad;
    public AwareRad AwareRad;

    public bool disturbed; // Used to keep track of whether need to bump out of custom animation TODO: maybe revisit with better state idea

    public override void Awake()
    {
        talk = new SelectionData(this)
        {
            actionName = "Talk",
            setSelect = true,
            interaction = new Talk()
        };
        trade = new SelectionData(this)
        {
            actionName = "Trade",
            setSelect = true,
            interaction = new Trade()
        };
        recruit = new SelectionData(this)
        {
            actionName = "Recruit",
            setSelect = true,
            interaction = new Recruit()
        };
        startAttack = new SelectionData(this)
        {
            actionName = "Attack",
            immediateAction = BringIntoCombat
        };
        attack = new SelectionData(this)
        {
            actionName = "Attack",
            immediateAction = TargetAttack
        };
        base.Awake();
        SetStates();
    }
    public override void Start()
    {
        interactRad.character = this;
        AggroRad.enemy = this;
        AwareRad.npc = this;
        interactRad.interactCollider.radius = reach;

        CombatManager.Instance.callToArms += SetToCombat;
        CombatManager.Instance.setPeace += EndCombat;
        animator.SetBool("Disturbed", disturbed);
        base.Start();

    }

    public override void Update()
    {
        StateMachine.CurrentPlayerState.FrameUpdate();
        base.Update();
    }

    public void OnDestroy()
    {
        CombatManager.Instance.callToArms -= SetToCombat;
        CombatManager.Instance.setPeace -= EndCombat;
    }

    public void LoadFromSaveData(CharSaveData charSaveData)
    {
        charStats.LoadFromSaveData(charSaveData.charStatData);
        inventory.LoadFromSaveData(charSaveData.inventory);
        if(sigils != null) sigils.LoadFromSaveData(charSaveData.charSigils);

        //Debug.Log("Load material " + charSaveData.charMaterial);
        Debug.Log("Curr materials " + renderBody.GetComponent<SkinnedMeshRenderer>().sharedMaterials.Length);
        Debug.Log("Loading chardata for " + name);

        var materials = new Material[charSaveData.charMaterials.Length];
        for (int i = 0; i < charSaveData.charMaterials.Length; i++)
        {
            Debug.Log("Loading material " + charSaveData.charMaterials[i]);
            materials[i] = (Resources.Load<Material>("Materials/" + charSaveData.charMaterials[i]));
        }
        renderBody.GetComponent<SkinnedMeshRenderer>().sharedMaterials = materials;
        renderBody.GetComponent<SkinnedMeshRenderer>().sharedMesh = Resources.Load<Mesh>("Meshes/" + charSaveData.charMesh);

        mover.agent.Warp(new Vector3(charSaveData.pos[0], charSaveData.pos[1], charSaveData.pos[2]));
        transform.rotation = Quaternion.identity * Quaternion.Euler(charSaveData.rot[0], charSaveData.rot[1], charSaveData.rot[2]);
        if (!Enum.TryParse(charSaveData.combatantType, out combatantType)) combatantType = CombatManager.CombatantType.Bystander;
        LoadState(charSaveData.stateName);
        disturbed = charSaveData.disturbed;
        animator.SetBool("Disturbed", disturbed);
    }


    public virtual void SetStates()
    {
        StateMachine = new CharStateMachine();

        var acts = new List<SelectionData>() { talk, inspectSelection, trade, recruit, startAttack };
        var combatActs = new List<SelectionData>() { attack, inspectSelection, combatMovement };
        var deadActs = new List<SelectionData>() { inspectSelection, openInventory };

        ActiveState = new ActiveState(this, StateMachine, acts);
        IdleState = new IdleState(this, StateMachine, acts);
        ActiveCombatState = new ActiveCombatState(this, StateMachine, combatActs);
        IdleCombatState = new IdleCombatState(this, StateMachine, combatActs);
        DeadState = new DeadState(this, StateMachine, deadActs);

        StateMachine.Initialize(IdleState);
    }

    public virtual void LoadState(string stateName)
    {
        switch (stateName)
        {
            case nameof(ActiveState):
                StateMachine.ChangeState(ActiveState); break;
            case nameof(IdleState):
                StateMachine.ChangeState(IdleState); break;
            case nameof(ActiveCombatState):
                StateMachine.ChangeState(ActiveCombatState); break;
            case nameof(IdleCombatState):
                StateMachine.ChangeState(IdleCombatState); break;
            case nameof(DeadState):
                StateMachine.ChangeState(DeadState); break;
        }
    }

    public string StateName() => StateMachine.CurrentPlayerState.stateName;

    public override void StartHover()
    {
        base.StartHover();
        GetComponent<Outline>().OutlineColor = Color.yellow;
    }

    public override List<SelectionData> Actions()
    {
        //Debug.Log("Get Actions from " + charStats.charName + " at state " + StateMachine.CurrentPlayerState);
        return StateMachine.CurrentPlayerState.GetActions();
    }

    public List<AbilityAction> GetWeaponAbilities()
    {
        var totalAbilities = new List<AbilityAction>();
        var mainWeapon = inventory.GetEquipment(EntityInventory.EquipmentInvType.holdMainHand);
        if(mainWeapon != null) totalAbilities.AddRange(mainWeapon.ItemActions(EntityInventory.EquipmentInvType.holdMainHand));
        else if (defaultWeapon != null) totalAbilities.AddRange(defaultWeapon.ItemActions(EntityInventory.EquipmentInvType.na));
        var offWeapon = inventory.GetEquipment(EntityInventory.EquipmentInvType.holdOffHand);
        if (offWeapon != null) totalAbilities.AddRange(offWeapon.ItemActions(EntityInventory.EquipmentInvType.holdOffHand));
        foreach ( var action in totalAbilities) { action.SetActor(this); }
        return totalAbilities;
    }

    public List<AbilityAction> GetSigilAbilities()
    {
        if (sigils == null) return new List<AbilityAction>();
        var abilities = sigils.SigilAbilities();
        foreach (var action in abilities) { if(action != null) action.SetActor(this); }
        return abilities;
    }

    public AbilityAction GetDefaultAttack()
    {
        var weapon = inventory.GetEquipment(EntityInventory.EquipmentInvType.holdMainHand);
        if (weapon == null || weapon.DefaultAttack() == null) return defaultWeapon.DefaultAttack();
        var attack = weapon.DefaultAttack();
        attack.SetActor(this);
        return attack;
    }

    public int ArmorVal() { return charStats.naturalArmor + inventory.GetEquipmentArmor(); }

    public int takeDamage(int rawDamage, bool bypassArmor = false)
    {
        // TODO: alert
        var totalArmor = bypassArmor ? 0 : ArmorVal();
        var damage = Math.Max(rawDamage - totalArmor, 0);
        charStats.updateHealth(-1 * damage);
        return damage;
    }

    public void TargetAttack()
    {
        CombatManager.Instance.TargetObj(this);
    }

    public void TakeAction()
    {
        StartCoroutine(CombatBehavior.CombatTurn(this));
    }

    public void Alert()  // TODO: maybe move this to Character and make a more universal system?
    {
        if (onSight) { combatantType = CombatManager.CombatantType.Enemy;
            EventHandler.Instance.TriggerMakeEnemy(this); // TODO: combine and make callable
        }
    }

    private void FixedUpdate()
    {
        StateMachine.CurrentPlayerState.PhysicsUpdate();
    }

    public virtual void FightMe()
    {
        Debug.Log("Fight me for " + gameObject.name);
        combatantType = CombatManager.CombatantType.Enemy;  // TODO: handle other possible alliances (only considering player attacking rando?)
        EventHandler.Instance.TriggerMakeEnemy(this); // TODO: combine into single callable
        //isAggroed = true;
        //SetToCombat();
        CombatManager.Instance.InitiateCombat(new List<Character> { this });
    }

    public virtual void SetToCombat()
    {
        Debug.Log("Set to combat for " + gameObject.name);
        StateMachine.CurrentPlayerState.EnterCombat();
    }

    public virtual void EndCombat()
    {
        Debug.Log("Ending combat under state " + StateMachine.CurrentPlayerState + " for " + gameObject.name);
        StateMachine.CurrentPlayerState.EndCombat();
    }

    public virtual void SetActiveChar()
    {
        CombatManager.Instance.selectedIdx = -1;
        SetCharacterActions();
        StateMachine.CurrentPlayerState.SetActiveChar();
    }

    public void SetCharacterActions()
    {
        CombatManager.Instance.SetActions(this, GetWeaponAbilities(), GetSigilAbilities());
    }

    public virtual void SetIdle()
    {
        StateMachine.CurrentPlayerState.SetIdle();
    }

    public virtual void Die()
    {
        var equipSlots = inventory.equipment.Keys.ToArray();// TODO: make this a static list for iteration
        foreach (var equipSlot in equipSlots) inventory.Dequip(equipSlot);
        disturbed = true;
        animator.SetBool("Disturbed", disturbed);
        combatantType = CombatManager.CombatantType.Dead;  // TODO: should this be a state machine?
        StateMachine.ChangeState(DeadState);
        StartCoroutine(mover.PlantFeetAsync());
        EventHandler.Instance.TriggerDeathEvent(this);
    }

    public void BringIntoCombat()
    {
        CombatManager.Instance.InitiateCombat(new List<Character> { this });
    }

    //public List<AbilityAction> GetActions()
    //{
    //    var abilities = GetWeaponAbilities();
    //    abilities.Insert(0, CombatManager.Instance.defaultRun);
    //    foreach (var action in abilities) { action.SetActor(this); }
    //    return abilities;
    //}

    public virtual bool IsActive => StateMachine.CurrentPlayerState.isActive;
}

public class Talk : Interaction
{
    public override void Interact(Character player, Selectable interactable)  
    {
        if (interactable.GetComponent<Character>() == null) { Debug.LogError("Can only talk to NPCs"); }
        var npc = interactable.GetComponent<Character>();

        if(player != PartyController.Instance.playerChar)
        {
            if(npc == PartyController.Instance.playerChar) DialogueInterface.Instance.StartPlayerCharConversation(npc.charConversation, npc, player);
            else DialogueInterface.Instance.StartPlayerCharConversation(npc.charConversation, PartyController.Instance.playerChar, npc);// TODO: eventually handle better when a companion tries to talk to someone
        }
        else DialogueInterface.Instance.StartPlayerCharConversation(npc.charConversation, player, npc);
    }
}

public class Trade : Interaction
{
    public override void Interact(Character npc, Selectable interactable)
    {
        if (interactable.GetComponent<Merchant>() == null) { Debug.LogError("Can only trade with MerchantNPCs"); }
        UIController.Instance.ActivateTradeScreen(interactable.GetComponent<Merchant>(), interactable.GetComponent<Merchant>().isBuying);
    }
}

public class Recruit : Interaction
{
    public override void Interact(Character npc, Selectable interactable)
    {
        if (interactable.GetComponent<Companion>() == null) { Debug.LogError("Can only recruit Companions"); }
        // TODO: Add restrictions to NPC recruiting when more specific follower details are created
        Companion companion = interactable.GetComponent<Companion>();
        PartyController.Instance.RecruitCompanion(companion);
    }
}

