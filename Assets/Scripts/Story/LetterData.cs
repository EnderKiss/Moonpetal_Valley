using UnityEngine;

/// <summary>
/// A handwritten letter shown full screen by LetterView (grandma's letters, notes from villagers).
/// Create via Assets > Create > Moonpetal > Letter.
/// </summary>
[CreateAssetMenu(fileName = "Letter", menuName = "Moonpetal/Letter")]
public class LetterData : ScriptableObject
{
    [SerializeField] string greeting;
    [SerializeField, TextArea(3, 8)] string body;
    [SerializeField, TextArea(1, 3)] string signature;
    [Tooltip("Optional object that came with the letter, drawn in the bottom-left corner.")]
    [SerializeField] Sprite attachment;
    [SerializeField] string attachmentNote;

    public string Greeting => greeting;
    public string Body => body;
    public string Signature => signature;
    public Sprite Attachment => attachment;
    public string AttachmentNote => attachmentNote;
}
