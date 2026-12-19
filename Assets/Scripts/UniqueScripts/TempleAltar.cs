using PixelCrushers.DialogueSystem;
using UnityEngine;

public class TempleAltar : MonoBehaviour
{
    public Sigil newSigil;
    public GameObject spike;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DialogueInterface.Instance.dialogueEvent += EtchTeleportSigil;
        DialogueInterface.Instance.dialogueEvent += TakeSpike;
    }

    public void TakeSpike(string eventTag)
    {
        if (eventTag != "takeSpike") return;

        spike.SetActive(false);  // TODO: save this state for loading
        // TODO: build out idea of keeping spikes in inventory
        //PartyController.Instance.activePartyMember.sigils.EtchSigil(newSigil);
    }

    public void EtchTeleportSigil(string eventTag)
    {
        if (eventTag != "etchTeleportSigil") return;

        PartyController.Instance.activePartyMember.sigils.EtchSigil(newSigil);
    }
}
