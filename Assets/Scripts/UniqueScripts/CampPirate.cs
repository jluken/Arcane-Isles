using PixelCrushers.DialogueSystem;
using UnityEngine;

public class CampPirate : MonoBehaviour
{
    public void Start()
    {
        EventHandler.Instance.deathEvent += MarkDead;
        EventHandler.Instance.makeEnemy += TurnAgainst;
        //DialogueInterface.Instance.dialogueEvent += Respond;
    }

    public void MarkDead(Character npc)
    {
        if (npc != GetComponent<Character>()) return;

        DialogueInterface.Instance.SpeechEvent("pirateCampRollCall");
    }

    public void TurnAgainst(Character npc)
    {
        if (npc != GetComponent<Character>()) return;

        if (DialogueLua.GetVariable("SwirlingIsle.Camp.PiratesAvailable").AsBool && SceneLoader.Instance.GetLevelName() == "PirateCamp")
        {
            DialogueLua.SetVariable("SwirlingIsle.PirateCamp.PiratesAvailable", false);
            DialogueInterface.Instance.SpeechEvent("pirateCampFight");
        }
    }

    //public void Respond(string eventTag)
    //{
    //    if (eventTag != "enemyCrew") return;

    //    GetComponent<Character>().FightMe();
    //}
}
