using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Sets the scene's time of day once when the scene loads: reads the story flags through the
/// shared profile, tints the global light and turns on only the object groups that belong to
/// that time (street lamps, fireflies, mist...). Nothing runs per frame. A real clock can call
/// Apply later without changing the scenes.
/// </summary>
public class TimeOfDay : MonoBehaviour
{
    [Serializable]
    public class Group
    {
        [Tooltip("Active only at these times of day.")]
        public List<DayPhase> phases = new List<DayPhase>();
        public GameObject target;
    }

    [SerializeField] TimeOfDayProfile profile;
    [SerializeField] Light2D globalLight;
    [SerializeField] List<Group> groups = new List<Group>();

    public DayPhase Phase { get; private set; }

    void Start()
    {
        if (profile != null)
            Apply(profile.Pick(GameSession.Current.Flags));
    }

    public void Apply(DayPhase phase)
    {
        Phase = phase;
        if (profile != null && globalLight != null && profile.TryGetLook(phase, out TimeOfDayProfile.Look look))
        {
            globalLight.color = look.color;
            globalLight.intensity = look.intensity;
        }
        foreach (Group group in groups)
        {
            if (group.target != null)
                group.target.SetActive(group.phases.Contains(phase));
        }
    }
}
