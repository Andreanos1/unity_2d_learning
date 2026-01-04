using UnityEngine;

public enum ItemType
{
    Consumable,
    Key,
    Quest,
    Misc
}

[CreateAssetMenu(menuName = "Game/Items/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemName = "New Item";
    [TextArea] public string description;
    public Sprite icon;

    public ItemType type = ItemType.Misc;

    [Header("Consumable")]
    public int healAmount = 0; // >0 если это хил

    [Header("Key")]
    public string keyId;

}

