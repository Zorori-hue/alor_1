using UnityEngine;
public enum ItemType
{
    knife,
    Spear,
    BlueBerry,
    Meat,
    Axe,
    Wood,
    CookedMeat,
    Shovel,
    Almond,
    Cheese,
    free
}


[CreateAssetMenu(fileName = "New Item", menuName = "Item/Create New Item")]
public class Items : ScriptableObject
{
    public int id;
    public string itemName;
    public Sprite icon;
    public int value;
    public ItemType itemType; 
    public GameObject spearPrefab;
    public GameObject prepareMeatPrefab;
    public GameObject shovelPrefab;
    public int num;
}


// 6ts4GpW+F9rWb#Y

