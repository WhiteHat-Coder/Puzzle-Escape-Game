using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Puzzle Escape/Item")]
public class Item : ScriptableObject
{
    public bool isGrabbable;
    public AudioClip voiceClip;
    [TextArea(3, 4)]
    public string subtitle;
}