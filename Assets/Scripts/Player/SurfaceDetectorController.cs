using UnityEngine;

// RE Siase Student Number: 222052986
// Game Mechanic: Surface detector that identifies when the player lands on special surfaces like ice or rubber, and triggers UI labels to inform the player of the surface type and its effects. It also ensures that labels only show when
// landing on a new surface type to avoid spamming the same label repeatedly.
public class SurfaceDetectorController : MonoBehaviour
{
    private string lastSurface = "";  // tracks last surface to avoid repeat labels

    void OnCollisionEnter2D(Collision2D collision)
    {
        string surfaceName = collision.gameObject.name;
        string label = "";

        // check which tilemap the player just landed on
        if (surfaceName.Contains("Ice"))
            label = "Ice! Slippery!";
        else if (surfaceName.Contains("Rubber"))
            label = "Rubber! Bouncy!";
        else
            return;  // normal ground — no label needed

        // only show if different from last surface
        if (label == lastSurface) return;
        lastSurface = label;

        // call UIManager to show the label
        FindObjectOfType<UIManager>().ShowSurfaceLabel(label);
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        // reset last surface when player leaves
        if (collision.gameObject.name.Contains("Ice") ||
            collision.gameObject.name.Contains("Rubber"))
            lastSurface = "";
    }
}