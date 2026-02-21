using Google.XR.ARCoreExtensions.GeospatialCreator.Internal;
using UnityEngine;

public class ObjectEditor : MonoBehaviour
{
    public ARGeospatialCreatorAnchor anchor;
    private float currentHeight = 0f;

    private void Start()
    {
        currentHeight = transform.position.y;
    }
    public void SetScale(string value)
    {
        if (float.TryParse(value, out float scale))
        {
            transform.localScale = new Vector3(scale, scale, scale);
        }
    }

    public void SetHeight(string value)
    {
        if (float.TryParse(value, out float height))
        {
            Vector3 position = transform.position;
            position.y = currentHeight + height;
            transform.position = position;
        }
    }
}
