using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "InventoryData", menuName = "Scriptable Objects/InventoryData")]
public class InventoryData : ScriptableObject
{

    public string itemName;
    [TextArea]
    public string description;
    public Sprite sprite;
    public GameObject itemPrefab;
    public int price;
    public float weight;

    public int dt;

    public int EquipAPCost; // Cost to use/equip the item

    public int maxStackSize = 1;

    public ItemType itemType;

    public enum ItemType
    {
        consumable,
        weapon,
        torso,
        coat,
        headwear,
        face,
        legwear,
        footwear,
        neckwear,
        handwear,
        misc
    };

    // TODO: some of these should be moved to child classes of specific types

    [Serializable]
    public class EquipStatEntry
    {
        public CharStats.StatVal equipStat;
        public int value;
    }
    public List<EquipStatEntry> equipStats;

    public bool consumeOnUse;

    [Serializable]
    public class ConsumeStatEntry
    {
        public CharStats.StatVal consumeStat;
        public int value;
        public int duration; // Set to 0 for permanent
    }
    public List<ConsumeStatEntry> consumeStats;

    //public InventoryData(string name, string description, Sprite sprite)
    //{
    //    this.itemName = name;
    //    this.description = description;
    //    this.sprite = sprite;
    //}

    public void DropItem(Vector3 location, int amount = 1)
    {

        var dropped = Instantiate(itemPrefab, location, Quaternion.identity);
        dropped.GetComponent<DroppableItem>().itemData = this;
        dropped.GetComponent<DroppableItem>().stackSize = amount;
        
        var sceneName = SceneLoader.Instance.ScenesByLoc(location)[0];
        SceneLoader.Instance.SceneObjectManagers[sceneName].AddDroppedObject(dropped, location);
    }

    public virtual AbilityAction DefaultAttack()
    {
        return null;
    }

    public virtual List<AbilityAction> ItemActions(EntityInventory.EquipmentInvType itemSource)
    {
        return new List<AbilityAction>();
    }

    public virtual string FullDescription() 
    {
        return description;
    }
}
