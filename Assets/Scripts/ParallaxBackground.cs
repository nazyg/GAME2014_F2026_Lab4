using UnityEngine;

// parallax background layer (week 9: parallax scrolling camera)
// far layers move almost with the camera, closer layers move more,
// so it looks like the background has depth
// the sprite is tiled a few times wide and jumps by one tile so it never ends
public class ParallaxBackground : MonoBehaviour
{
    [Range(0f, 1f)]
    [SerializeField] private float parallaxFactor = 0.8f; // 1 = stuck to camera (very far), 0 = doesnt move
    [SerializeField] private float yOffset = 0f;          // height compared to the camera
    [SerializeField] private float tileWidth = 24f;        // width of one copy of the image in units

    private Transform cam;
    private float startX;

    void Start()
    {
        cam = Camera.main.transform;
        startX = transform.position.x;
    }

    void LateUpdate()
    {
        // how far this layer moves with the camera
        float distance = cam.position.x * parallaxFactor;
        transform.position = new Vector3(startX + distance, cam.position.y + yOffset, transform.position.z);

        // when the camera gets too far, move the layer one tile over so it keeps going
        float relative = cam.position.x * (1f - parallaxFactor);
        if (relative > startX + tileWidth) startX += tileWidth;
        else if (relative < startX - tileWidth) startX -= tileWidth;
    }
}
