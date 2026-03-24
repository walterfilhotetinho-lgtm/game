using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Trilha do Aprendiz/Item")]
public class ItemSO : ScriptableObject
{
    public string Id;
    public string Name;
    public string Description;
    public Sprite Sprite;
}
