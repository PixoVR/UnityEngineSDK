using System;
using UnityEngine;

public class CollisionIgnores : MonoBehaviour
{
    public bool disableOnStart = true;

    public Collider[] cols1;
    public Collider[] cols2;

    [SerializeField]
    private ColliderGroup[] _collidersGroup;

    private void Start()
    {
        if (disableOnStart)
        {
            DisableCollisions();
            DisableCollisionsGroup();
        }
    }

    private void Update()
    {
        DisableCollisionsGroup();
    }

    public void EnableCollisions()
    {
        for (int i = 0; i < cols1.Length; i++)
        {
            for (int j = 0; j < cols2.Length; j++)
            {
                Physics.IgnoreCollision(cols1[i], cols2[j], false);
            }
        }
    }

    public void DisableCollisions()
    {
        for (int i = 0; i < cols1.Length; i++)
        {
            for (int j = 0; j < cols2.Length; j++)
            {
                Physics.IgnoreCollision(cols1[i], cols2[j], true);
            }
        }
    }

    private void DisableCollisionsGroup()
    {
        foreach (var colliderGroup in _collidersGroup)
        {
            foreach (var collider in colliderGroup.Colliders)
            {
                Physics.IgnoreCollision(collider, colliderGroup.Collider, true);
            }
        }
    }

    private void EnableCollisionsGroup()
    {
        foreach (var colliderGroup in _collidersGroup)
        {
            foreach (var collider in colliderGroup.Colliders)
            {
                Physics.IgnoreCollision(collider, colliderGroup.Collider, false);
            }
        }
    }
}

[Serializable]
public class ColliderGroup
{
    public Collider[] Colliders;

    public Collider Collider;
}
