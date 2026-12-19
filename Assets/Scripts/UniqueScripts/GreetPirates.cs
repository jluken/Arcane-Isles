using PixelCrushers.DialogueSystem;
using UnityEngine;

public class GreetPirates : MonoBehaviour
{

    public Character capn;

    public void Start()
    {
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!DialogueLua.GetVariable("SwirlingIsle.PirateCamp.MetPirates").asBool && other.gameObject.GetComponent<PartyMember>() != null)
        {
            DialogueLua.SetVariable("SwirlingIsle.PirateCamp.MetPirates", true);
            var player = PartyController.Instance.playerChar;
            DialogueInterface.Instance.StartPlayerCharConversation("SwirlingIsle.PirateCamp.Captain", player, capn);
        }
    }
}
