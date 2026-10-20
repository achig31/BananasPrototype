using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    // Index = lane: 0 Red, 1 Blue, 2 Green, 3 Yellow
    [SerializeField] private Key[] laneKeys = { Key.A, Key.S, Key.K, Key.L };

    public event Action<int> LanePressed;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        for (int lane = 0; lane < laneKeys.Length; lane++)
        {
            if (keyboard[laneKeys[lane]].wasPressedThisFrame)
            {
                LanePressed?.Invoke(lane);
            }
        }
    }
}