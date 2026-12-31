using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class DroppableItem : Selectable
{

    [SerializeField]
    public InventoryData itemData;
    public int stackSize = 1;

    // Start is called before the first frame update
    public override void Start()
    {
        base.Start();
        description = itemData.description;
        //Debug.Log("Droppable started");
    }

    //public override void StartHover()
    //{
    //    base.StartHover();
    //    GetComponent<NavMeshObstacle>().carving = false;
    //    GetComponent<Outline>().OutlineColor = Color.white;
    //}

    public override void EndHover()
    {
        base.EndHover();
        GetComponent<NavMeshObstacle>().carving = false;  // Droppables never carve
    }

    public override List<SelectionData> Actions()
    {
        SelectionData pickup = new SelectionData(this)
        {
            actionName = "Pick Up",
            setSelect = true,
            interaction = new PickUp()
        };

        var acts = new List<SelectionData>();
        acts.Add(pickup);
        acts.Add(inspectSelection);
        return acts;
    }

    public class PickUp : Interaction
    {
        public override void Interact(Character npc, Selectable interactable)
        {
            if (interactable.GetComponent<DroppableItem>() == null) { Debug.LogError("Can only Pick up droppable items"); }
            var droppable = interactable.GetComponent<DroppableItem>();
            int leftOver = npc.inventory.AddNewItem(droppable.itemData, droppable.stackSize);
            droppable.stackSize = leftOver;
            if (droppable.stackSize <= 0)
            {
                SceneLoader.Instance.GetCurrentSceneManager(droppable.gameObject).DeleteDroppedObject(droppable.gameObject);
            }
        }
    }
}
