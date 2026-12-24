using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A short illustrated scene: full-screen pictures with one caption each, read one by one.
/// Pages that keep the same picture only change the caption; a new picture fades through black.
/// A picture can have a looping overlay animation (for example rain on a window) and a looping
/// background sound (rain, a bus engine); both stay until the picture changes.
/// Create via Assets > Create > Moonpetal > Cutscene.
/// </summary>
[CreateAssetMenu(fileName = "Cutscene", menuName = "Moonpetal/Cutscene")]
public class CutsceneData : ScriptableObject
{
    [Serializable]
    public class Page
    {
        [Tooltip("320x180 picture. Leave empty to keep the previous page's picture.")]
        [SerializeField] Sprite image;
        [Tooltip("Optional looping animation drawn over the picture (rain, snow, fireflies). Same size as the picture.")]
        [SerializeField] Sprite[] overlayFrames;
        [SerializeField, Min(0.1f)] float overlayFramesPerSecond = 12f;
        [Tooltip("Optional looping sound while this picture is shown (rain, wind, an engine).")]
        [SerializeField] AudioClip ambience;
        [SerializeField, Range(0f, 1f)] float ambienceVolume = 0.6f;
        [SerializeField, TextArea(2, 4)] string caption;

        public Sprite Image => image;
        public IReadOnlyList<Sprite> OverlayFrames => overlayFrames;
        public float OverlayFramesPerSecond => overlayFramesPerSecond;
        public AudioClip Ambience => ambience;
        public float AmbienceVolume => ambienceVolume;
        public string Caption => caption;
    }

    [SerializeField] List<Page> pages = new List<Page>();

    public IReadOnlyList<Page> Pages => pages;

    /// <summary>The first page that has a picture, or null if none has.</summary>
    public Page FirstPictured
    {
        get
        {
            foreach (Page page in pages)
            {
                if (page.Image != null)
                    return page;
            }
            return null;
        }
    }
}
