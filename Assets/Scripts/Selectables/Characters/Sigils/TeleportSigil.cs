using UnityEngine;

[CreateAssetMenu(fileName = "TeleportSigil", menuName = "Scriptable Objects/Teleport Sigil")]
public class TeleportSigil: Sigil  // TODO: this should be refactored without useless Scriptables that only have one instance
{
    public int actionCost;
    public string actionName;

    public override AbilityAction action => new Teleport(icon: sprite, actionCost: actionCost, name: actionName);
}
