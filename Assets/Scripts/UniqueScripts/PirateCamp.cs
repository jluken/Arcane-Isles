using PixelCrushers.DialogueSystem;
using UnityEngine;

public class PirateCamp : MonoBehaviour
{

    public GameObject shoreBoat;
    public GameObject seaBoat;
    public Character lucy;
    public Character capn;

    public void Start()
    {
        DialogueInterface.Instance.dialogueEvent += RowOut;
        DialogueInterface.Instance.dialogueEvent += RowIn;
        DialogueInterface.Instance.dialogueEvent += Mutiny;
        DialogueInterface.Instance.dialogueEvent += PirateCampFight;
        DialogueInterface.Instance.dialogueEvent += PirateCampRollCall;
        DialogueInterface.Instance.dialogueEvent += PiratesDisappear;
        DialogueInterface.Instance.dialogueEvent += KillPirates;
    }

    public void OnDestroy()
    {
        DialogueInterface.Instance.dialogueEvent -= RowOut;
        DialogueInterface.Instance.dialogueEvent -= RowIn;
        DialogueInterface.Instance.dialogueEvent -= Mutiny;
        DialogueInterface.Instance.dialogueEvent -= PirateCampFight;
        DialogueInterface.Instance.dialogueEvent -= PirateCampRollCall;
        DialogueInterface.Instance.dialogueEvent -= PiratesDisappear;
        DialogueInterface.Instance.dialogueEvent -= KillPirates;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!DialogueLua.GetVariable("SwirlingIsle.PirateCamp.Arrived").asBool && other.gameObject.GetComponent<PartyMember>() != null)
        {
            DialogueLua.SetVariable("SwirlingIsle.PirateCamp.Arrived", true);
            DialogueInterface.Instance.ActivateQuestEntry("Stranded", 7);
            var player = PartyController.Instance.playerChar;
            DialogueInterface.Instance.StartPlayerObjConversation("SwirlingIsle.PirateCamp.Arrival", player, player);
        }
    }

    public void RowOut(string eventTag)
    {
        if (eventTag != "rowOut") return;

        SceneLoader.Instance.SetToLevelSpawn(null, 2);
        shoreBoat.SetActive(false);
        seaBoat.SetActive(true);
        DialogueLua.SetVariable("SwirlingIsle.PirateCamp.OnBoat", true);
    }

    public void RowIn(string eventTag)
    {
        if (eventTag != "rowIn") return;

        SceneLoader.Instance.SetToLevelSpawn(null, 1);
        shoreBoat.SetActive(true);
        seaBoat.SetActive(false);
        DialogueLua.SetVariable("SwirlingIsle.PirateCamp.OnBoat", false);
    }

    public void Mutiny(string eventTag)
    {
        if (eventTag != "mutiny") return;

        lucy.combatantType = CombatManager.CombatantType.Ally;
        capn.FightMe();

    }

    public void PirateCampFight(string eventTag)
    {
        if (eventTag != "PirateCampFight") return;

        lucy.FightMe();
        capn.FightMe();
        //DialogueLua.SetVariable("SwirlingIsle.PirateCamp.PiratesAvailable", false);
    }

    public void PirateCampRollCall(string eventTag)
    {
        if (eventTag != "pirateCampRollCall") return;

        if ((lucy.combatantType == CombatManager.CombatantType.Dead && capn.combatantType == CombatManager.CombatantType.Dead))
        {
            DialogueLua.SetVariable("SwirlingIsle.PirateCamp.PiratesAvailable", false);
            DialogueInterface.Instance.ActivateQuestEntry("Stranded", 8);
        }
        if ((lucy.combatantType == CombatManager.CombatantType.Ally && capn.combatantType == CombatManager.CombatantType.Dead))
        {
            DialogueLua.SetVariable("SwirlingIsle.PirateCamp.Mutiny", true);
            DialogueInterface.Instance.ActivateQuestEntry("Stranded", 9);
        }


    }

    public void PiratesDisappear(string eventTag)
    {
        if (eventTag != "PiratesDisappear") return;

        capn.gameObject.SetActive(false);
        lucy.gameObject.SetActive(false);
        DialogueLua.SetVariable("SwirlingIsle.PirateCamp.PiratesAvailable", false);
        DialogueInterface.Instance.ActivateQuestEntry("Stranded", 8);
        //DialogueLua.SetVariable("SwirlingIsle.PirateCamp.PiratesAvailable", false);
    }

    public void KillPirates(string eventTag)  // TODO: replace with unconscious
    {
        if (eventTag != "killPirates" && eventTag != "PoisonPirates") return;

        capn.Die();
        lucy.Die();
        DialogueLua.SetVariable("SwirlingIsle.PirateCamp.PiratesAvailable", false);
        DialogueInterface.Instance.ActivateQuestEntry("Stranded", 8);
        //DialogueLua.SetVariable("SwirlingIsle.PirateCamp.PiratesAvailable", false);
    }
}
