using NUnit.Framework.Internal;
using PixelCrushers.DialogueSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

public class Selectable : MonoBehaviour
{

    protected Interaction interactAction;

    private ItemSelectMenu selectMenu;

    public string description;
    [TextArea] public string hoverInfo;
    //private IEnumerator displayRoutine;
    //private GameObject itemPopUpPrefab;
    //private GameObject itemPopUp;

    private string layerName;

    //private void Awake()
    //{

    //}

    // Start is called before the first frame update
    //public List<ActionName> actionNames;

    //public enum ActionName // Used for optional actions
    //{
    //    Select,
    //    Inspect,
    //    Go_Here,
    //    Talk,
    //    Trade,
    //    Recruit,
    //    Stay,
    //    Follow,
    //    Move_To,
    //    Open_Container,
    //    Open_Door,
    //    Go_To,
    //    Attack
    //};
    public SelectionData inspectSelection;
    public SelectionData goHere;
    public SelectionData combatMovement;
    public SelectionData openInventory;

    //public Dictionary<ActionName, Action> actionMapping;

    public virtual void Awake()
    {
        goHere = new SelectionData(this)
        {
            actionName = "Go Here",
            setSelect = true
        };
        inspectSelection = new SelectionData(this)
        {
            actionName = "Inspect",
            immediateAction = Inspect
        };
        openInventory = new SelectionData(this)
        {
            actionName = "Open",
            setSelect = true,
            interaction = new Open()
        };
        combatMovement = new SelectionData(this)
        {
            actionName = "Go Here",
            setSelect = true,
            //immediateAction = CombatMove
        };
    }

    public virtual void Start()
    {
        SelectionController.Instance.deselectEvent += UnsetInteraction;
        //itemPopUpPrefab = Resources.Load<GameObject>("Prefabs/ItemPopup");
        selectMenu = ItemSelectMenu.Instance;
        layerName = LayerMask.LayerToName(gameObject.layer);
        EndHover();

        //displayRoutine = DisplayText();
    }

    public virtual void Update()
    {
        if (SceneLoader.Instance.GetLevel() != null && SceneLoader.Instance.GetLevel().InsideInvisibleRegion(transform.position)) gameObject.layer = LayerMask.NameToLayer("Invisible"); //GetComponent<MeshRenderer>().enabled = false;  // TODO: possibly replace this with more elegant render blocker in mask
        else gameObject.layer = LayerMask.NameToLayer(layerName);// GetComponent<MeshRenderer>().enabled = true;
    }

    public virtual void Interact(Character npc)
    {
        interactAction?.Interact(npc, this);
        SelectionController.Instance.Deselect();
        UnsetInteraction();
        //isActive = true;
    }

    public virtual void StartHover()
    {
        //Debug.Log("Selectable Hover: " + name);
        GetComponent<NavMeshObstacle>().carving = false;
        GetComponent<Outline>().enabled = true;
        GetComponent<Outline>().OutlineWidth = 1;
        GetComponent<Outline>().OutlineColor = Color.white;
        if(!string.IsNullOrEmpty(hoverInfo)) UIController.Instance.ActivateInfobox(hoverInfo, "");
        EventHandler.Instance.TriggerObjHover(this);
    }

    public virtual void EndHover()
    {
        GetComponent<NavMeshObstacle>().carving = true;
        GetComponent<Outline>().enabled = false;
        UIController.Instance.DeactivateInfobox();
        EventHandler.Instance.TriggerObjUnhover(this);
    }

    public void SetInteractAction(Interaction activeAct)
    {
        interactAction = activeAct;
    }

    public void UnsetInteraction()
    {
        interactAction = null;
    }

    public virtual List<SelectionData> Actions()
    {
        var acts = new List<SelectionData>() { inspectSelection, goHere };
        return acts;
    }

    public void Inspect()
    {
        DialogueInterface.Instance.DescriptionBark(this);
    }

    //IEnumerator DisplayText()
    //{
    //    var height = gameObject.GetComponent<MeshRenderer>().bounds.max.y;
    //    Destroy(itemPopUp);
    //    itemPopUp = Instantiate(itemPopUpPrefab, transform.position, itemPopUpPrefab.transform.rotation);
    //    itemPopUp.transform.SetParent(transform);
    //    itemPopUp.transform.localPosition = new Vector3(0, (height / 2) + 2, 0);
    //    itemPopUp.GetComponent<TMP_Text>().text = description;
    //    itemPopUp.SetActive(true);
    //    yield return new WaitForSeconds(3);
    //    Destroy(itemPopUp);  // TODO: fade out animation? [UI]
    //}
}

public abstract class Interaction
{
    public abstract void Interact(Character npc, Selectable interactable);
}

public class Open : Interaction
{
    public override void Interact(Character npc, Selectable interactable)
    {
        if (interactable.GetComponent<Container>() == null  && interactable.GetComponent<Character>() == null) { Debug.LogError("Can only open objects with inventories"); }
        var container = interactable.GetComponent<Container>();
        if (container == null) UIController.Instance.ActivateContainerScreen(interactable.GetComponent<Character>().inventory);
        else UIController.Instance.ActivateContainerScreen(container.inventory);
    }
}
