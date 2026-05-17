using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    public float parallaxSpeed = 0.1f;  // 0 = moves with camera, 1 = doesn't move

    private Transform cam;
    private Vector3 lastCamPos;
    private float textureUnitSizeX;     // width of sprite for seamless looping

    void Start()
    {
        cam = Camera.main.transform;
        lastCamPos = cam.position;

        // get sprite width for seamless tiling
        Sprite sprite = GetComponent<SpriteRenderer>().sprite;
        Texture2D texture = sprite.texture;
        textureUnitSizeX = texture.width / sprite.pixelsPerUnit;
    }

    void LateUpdate()
    {
        // calculate how much the camera moved since last frame
        Vector3 deltaMovement = cam.position - lastCamPos;

        // move background by a fraction of camera movement — creates depth illusion
        transform.position += new Vector3(deltaMovement.x * parallaxSpeed, 0, 0);

        lastCamPos = cam.position;

        // loop the background seamlessly when camera moves far enough
        if (Mathf.Abs(cam.position.x - transform.position.x) >= textureUnitSizeX)
        {
            float offsetPositionX = (cam.position.x - transform.position.x) % textureUnitSizeX;
            transform.position = new Vector3(cam.position.x + offsetPositionX, transform.position.y, transform.position.z);
        }
    }
}