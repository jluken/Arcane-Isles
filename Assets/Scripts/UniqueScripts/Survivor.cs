using PixelCrushers.DialogueSystem;
using UnityEngine;

public class Survivor : MonoBehaviour
{
    public void Start()
    {
        EventHandler.Instance.deathEvent += MarkDead;
        EventHandler.Instance.makeEnemy += TurnAgainst;
        DialogueInterface.Instance.dialogueEvent += Respond;
    }

    public void OnDestroy()
    {
        EventHandler.Instance.deathEvent -= MarkDead;
        EventHandler.Instance.makeEnemy -= TurnAgainst;
        DialogueInterface.Instance.dialogueEvent -= Respond;
    }

    public void MarkDead(Character npc)
    {
        if (npc != GetComponent<Character>()) return;
    }

    public void TurnAgainst(Character npc)
    {
        if (npc != GetComponent<Character>()) return;

        if (!DialogueLua.GetVariable("SwirlingIsle.Camp.Enemies").AsBool && SceneLoader.Instance.GetLevelName() == "SurvivorCamp")
        {
            DialogueLua.SetVariable("SwirlingIsle.Camp.Enemies", true);
            DialogueInterface.Instance.ActivateQuestEntry("Stranded", 3);
            DialogueInterface.Instance.SpeechEvent("enemyCrew");
        }
    }

    public void Respond(string eventTag)
    {
        if (eventTag != "enemyCrew") return;

        GetComponent<Character>().FightMe();
    }
}
