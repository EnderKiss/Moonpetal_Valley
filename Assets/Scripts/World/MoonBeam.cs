using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Moonlight falling through a gap in the canopy, bounced from mirror to mirror by a LineRenderer.
/// The beam reaches the first mirror, and travels on to the next one only while the current one
/// faces the right way. When it reaches the moonstone, the stone lights up and a flag is set
/// (e.g. the mist on the path clears). Once solved, the mirrors stay locked in place.
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class MoonBeam : MonoBehaviour
{
    [SerializeField] Transform source;
    [SerializeField] List<MoonMirror> mirrors = new List<MoonMirror>();
    [SerializeField] Transform target;
    [Tooltip("Light on the moonstone, switched on when the beam arrives.")]
    [SerializeField] Light2D targetLight;
    [SerializeField] string solvedFlag;
    [Tooltip("Height above each pivot where the beam touches (mirror face, not its feet).")]
    [SerializeField] float beamHeight = 0.45f;

    LineRenderer line;
    readonly List<Vector3> points = new List<Vector3>();
    bool solved;

    void Start()
    {
        line = GetComponent<LineRenderer>();
        solved = !string.IsNullOrEmpty(solvedFlag) && GameSession.Current.Flags.Has(solvedFlag);
        if (solved)
        {
            foreach (MoonMirror mirror in mirrors)
                mirror.LockCorrect();
        }
    }

    void Update()
    {
        points.Clear();
        Vector3 lift = new Vector3(0f, beamHeight, 0f);
        points.Add(source.position);

        bool reached = true;
        foreach (MoonMirror mirror in mirrors)
        {
            points.Add(mirror.transform.position + lift);
            if (!mirror.IsCorrect)
            {
                reached = false;
                break;
            }
        }
        if (reached)
            points.Add(target.position + lift);

        line.positionCount = points.Count;
        line.SetPositions(points.ToArray());
        if (targetLight != null)
            targetLight.enabled = reached;

        if (reached && !solved)
        {
            solved = true;
            foreach (MoonMirror mirror in mirrors)
                mirror.LockCorrect();
            if (!string.IsNullOrEmpty(solvedFlag))
                GameSession.Current.Flags.Set(solvedFlag);
            Debug.Log("[Puzzle] The moonlight reached the moonstone.");
        }
    }
}
