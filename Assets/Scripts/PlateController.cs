using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider))]
public sealed class PlateController : MonoBehaviour
{
    [SerializeField] private Transform plateVisual;
    [SerializeField] private float fixedPlateY = 1.7f;
    [SerializeField] private float gridSpacing = 2.5f;
    [SerializeField, Range(2, 7)] private int gridSize = 3;
    [SerializeField] private float keyRepeatDelay = 0.28f;

    private int column;
    private int row;
    private float nextMoveTime;

    private void Start()
    {
        if (plateVisual != null)
        {
            var visualPosition = plateVisual.position;
            visualPosition.y = fixedPlateY;
            plateVisual.position = visualPosition;
        }

        var halfSpan = (gridSize - 1) * 0.5f;
        column = Mathf.Clamp(Mathf.RoundToInt(transform.position.x / gridSpacing + halfSpan), 0, gridSize - 1);
        row = Mathf.Clamp(Mathf.RoundToInt(transform.position.z / gridSpacing + halfSpan), 0, gridSize - 1);
        SnapToCell();
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        var pressedNow = keyboard.leftArrowKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame ||
                         keyboard.upArrowKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame;
        var held = keyboard.leftArrowKey.isPressed || keyboard.rightArrowKey.isPressed ||
                   keyboard.upArrowKey.isPressed || keyboard.downArrowKey.isPressed;
        if (pressedNow)
            nextMoveTime = Time.time;
        else if (!held || Time.time < nextMoveTime)
            return;

        var dx = (keyboard.rightArrowKey.isPressed ? 1 : 0) - (keyboard.leftArrowKey.isPressed ? 1 : 0);
        var dz = (keyboard.upArrowKey.isPressed ? 1 : 0) - (keyboard.downArrowKey.isPressed ? 1 : 0);
        if (dx != 0) column = Mathf.Clamp(column + dx, 0, gridSize - 1);
        else if (dz != 0) row = Mathf.Clamp(row + dz, 0, gridSize - 1);
        else return;

        SnapToCell();
        nextMoveTime = Time.time + keyRepeatDelay;
    }

    private void SnapToCell()
    {
        var halfSpan = (gridSize - 1) * 0.5f;
        var target = new Vector3((column - halfSpan) * gridSpacing, transform.position.y,
                                 (row - halfSpan) * gridSpacing);
        var movement = target - transform.position;
        transform.position = target;
        if (plateVisual != null) plateVisual.position += movement;
    }
}


