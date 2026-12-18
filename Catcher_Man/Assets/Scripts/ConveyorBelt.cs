using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ConveyorBelt : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player", ItemTag = "Item";
    [SerializeField, Min(0f)] private float beltSpeed = 2f;
    [SerializeField, Range(0f, 1f)] private float inputSpeedMultiplier = 0.5f;

    private const float ItemQueryHeightAboveBelt = 0.2f;
    private const float ItemQueryHalfHeight = 0.3f;
    private const float ItemBottomToleranceBelowBelt = 0.1f;
    private const float ItemBottomToleranceAboveBelt = 0.2f;

    private readonly Dictionary<Rigidbody, RigidbodyConstraints> itemConstraints = new();
    private readonly HashSet<Rigidbody> currentItems = new();
    private readonly List<Rigidbody> itemsToRelease = new();
    private readonly HashSet<Rigidbody> movedItems = new();
    private Collider beltCollider;

    public float BeltSpeed => beltSpeed;
    public float InputSpeedMultiplier => inputSpeedMultiplier;

    private void Awake()
    {
        beltCollider = GetComponent<Collider>();
    }

    private void FixedUpdate()
    {
        Bounds bounds = beltCollider.bounds;
        Vector3 queryCenter = new(bounds.center.x, bounds.max.y + ItemQueryHeightAboveBelt, bounds.center.z);
        Vector3 queryExtents = new(bounds.extents.x, ItemQueryHalfHeight, bounds.extents.z);
        Collider[] overlaps = Physics.OverlapBox(
            queryCenter,
            queryExtents,
            Quaternion.identity,
            Physics.AllLayers,
            QueryTriggerInteraction.Ignore);

        currentItems.Clear();
        movedItems.Clear();

        foreach (Collider itemCollider in overlaps)
        {
            if (itemCollider == beltCollider || !IsItem(itemCollider) ||
                itemCollider.bounds.min.y < bounds.max.y - ItemBottomToleranceBelowBelt ||
                itemCollider.bounds.min.y > bounds.max.y + ItemBottomToleranceAboveBelt)
            {
                continue;
            }

            Rigidbody itemBody = itemCollider.attachedRigidbody;
            if (itemBody == null || !currentItems.Add(itemBody) || !movedItems.Add(itemBody))
            {
                continue;
            }

            if (!itemConstraints.TryGetValue(itemBody, out RigidbodyConstraints originalConstraints))
            {
                originalConstraints = itemBody.constraints;
                itemConstraints.Add(itemBody, originalConstraints);
            }

            // 横方向へ運びながら、上下方向は重力に任せる。
            itemBody.constraints = originalConstraints &
                ~(RigidbodyConstraints.FreezePositionY |
                RigidbodyConstraints.FreezePositionZ);

            itemBody.isKinematic = false;
            itemBody.useGravity = true;

            Vector3 velocity = itemBody.linearVelocity;
            velocity.z = -beltSpeed;

            // Y方向の速度はそのまま残す。
            itemBody.linearVelocity = velocity;
        }

        itemsToRelease.Clear();
        foreach (KeyValuePair<Rigidbody, RigidbodyConstraints> item in itemConstraints)
        {
            if (item.Key == null || !currentItems.Contains(item.Key))
            {
                itemsToRelease.Add(item.Key);
            }
        }
        foreach (Rigidbody itemBody in itemsToRelease)
        {
            if (itemBody != null && itemConstraints.TryGetValue(itemBody, out RigidbodyConstraints constraints))
            {
                ItemGimmick item = itemBody.GetComponentInParent<ItemGimmick>();

                // 装備された場合は、装備側が設定した物理状態を維持する。
                if (item == null || !item.IsAttached)
                {
                    itemBody.constraints =
                        constraints & ~RigidbodyConstraints.FreezePositionY;
                }
            }
            itemConstraints.Remove(itemBody);
        }
    }

    private void OnDisable()
    {
        foreach (KeyValuePair<Rigidbody, RigidbodyConstraints> entry
                in itemConstraints)
        {
            Rigidbody body = entry.Key;

            if (body == null)
            {
                continue;
            }

            ItemGimmick item = body.GetComponentInParent<ItemGimmick>();

            // 装備中は、装備側の設定を変更しない。
            if (item == null || !item.IsAttached)
            {
                body.constraints =
                    entry.Value & ~RigidbodyConstraints.FreezePositionY;
            }
        }

        itemConstraints.Clear();
        currentItems.Clear();
        movedItems.Clear();
        itemsToRelease.Clear();
    }

    private bool IsItem(Collider candidate)
    {
        ItemGimmick item = candidate.GetComponentInParent<ItemGimmick>();
        if (item != null)
        {
            return !item.IsAttached;
        }

        return candidate.CompareTag(ItemTag) || candidate.transform.root.CompareTag(ItemTag);
    }

    public bool IsPlayer(GameObject candidate)
    {
        return candidate != null && (candidate.tag == playerTag || candidate.tag == ItemTag);
    }

    private void OnValidate()
    {
        beltSpeed = Mathf.Max(0f, beltSpeed);
        inputSpeedMultiplier = Mathf.Clamp01(inputSpeedMultiplier);
    }

}

