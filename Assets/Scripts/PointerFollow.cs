using UnityEngine;

public class PointerFollow : MonoBehaviour
{
    public Camera camera;

    // Update is called once per frame
    void Update()
    {
        Vector3 mousePos = camera.ScreenToWorldPoint(Input.mousePosition);
        mousePos = new Vector3(mousePos.x, mousePos.y);
        this.transform.position = mousePos;
    }
}
