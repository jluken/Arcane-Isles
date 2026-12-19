using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public class TemplePool : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        DialogueInterface.Instance.dialogueEvent += PoolDrink;
    }

    public void PoolDrink(string eventTag)
    {
        if (eventTag != "poolDrink") return;

        PartyController.Instance.activePartyMember.charStats.addModifier(CharStats.StatVal.arcana, 1, 0);
    }
}
