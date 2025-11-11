using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishData : MonoBehaviour
{
    [SerializeField] private int basePoints;
    private int pointModifier;
    private FishMovement fishMove;

    void Start()
    {
        fishMove = GetComponent<FishMovement>();
        pointModifier = (int)(fishMove.Speed * 3);
    }

    public int PointsMod() => pointModifier + basePoints;
}
