using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class QuadDrawOrder : MonoBehaviour
{
    [SerializeField] private string sortingLayerName = "Default";
    [SerializeField] private int orderInLayer = 1;

    private void Awake()
    {
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        renderer.sortingLayerName = sortingLayerName;
        renderer.sortingOrder = orderInLayer;
    }
}