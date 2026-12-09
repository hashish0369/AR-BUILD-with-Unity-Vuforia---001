
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class ARDioramaController : MonoBehaviour
{
    [Header("Camera")]
    public Camera arCamera;

    [Header("3D Shapes")]
    public Transform[] shapes;

    [Header("UI Counter")]
    public TMP_Text counterText;

    private int tapCount = 0;

    private Color[] originalColors;
    private Quaternion[] originalRotations;
    private int[] colorIndexes;

    private Color[] colors =
    {
        Color.red,
        Color.yellow,
        Color.blue,
        Color.green,
        Color.magenta,
        Color.cyan
    };

    // INITIALIZATION
    void Start()
    {
        if (shapes == null)
            shapes = new Transform[0];

        originalColors = new Color[shapes.Length];
        originalRotations = new Quaternion[shapes.Length];
        colorIndexes = new int[shapes.Length];

        for (int i = 0; i < shapes.Length; i++)
        {
            if (shapes[i] == null)
                continue;

            Renderer r = shapes[i].GetComponent<Renderer>();

            if (r != null)
                originalColors[i] = r.material.color;

            originalRotations[i] = shapes[i].localRotation;
            colorIndexes[i] = 0;
        }

        UpdateCounter();
    }

    // INPUT DETECTION
    void Update()
    {
        Vector2 screenPosition = Vector2.zero;
        bool pressed = false;
        int pointerId = -1;

#if ENABLE_INPUT_SYSTEM

        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            screenPosition =
                Touchscreen.current.primaryTouch.position.ReadValue();

            pointerId = (int)Touchscreen.current.primaryTouch.touchId.ReadValue();

            pressed = true;
        }
        else if (Mouse.current != null &&
                 Mouse.current.leftButton.wasPressedThisFrame)
        {
            screenPosition =
                Mouse.current.position.ReadValue();

            pressed = true;
        }

#else

        if (Input.touchCount > 0 &&
            Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Touch touch = Input.GetTouch(0);

            screenPosition = touch.position;
            pointerId = touch.fingerId;

            pressed = true;
        }
        else if (Input.GetMouseButtonDown(0))
        {
            screenPosition = Input.mousePosition;
            pressed = true;
        }

#endif

        if (pressed)
        {
            CheckTap(screenPosition, pointerId);
        }
    }

    // DETECT WHICH OBJECT WAS TAPPED
    void CheckTap(Vector2 screenPosition, int pointerId)
    {
        if (arCamera == null)
        {
            Debug.LogWarning("AR Camera is not assigned!");
            return;
        }

        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject(pointerId))
        {
            return;
        }

        Ray ray = arCamera.ScreenPointToRay(screenPosition);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            for (int i = 0; i < shapes.Length; i++)
            {
                if (shapes[i] == null)
                    continue;

                if (hit.transform == shapes[i] ||
                    hit.transform.IsChildOf(shapes[i]))
                {
                    PerformAction(i);
                    return;
                }
            }
        }
    }

    // PERFORM ACTION WHEN SHAPE IS TAPPED
    void PerformAction(int index)
    {
        if (shapes[index] == null)
            return;

        string objectName = shapes[index].name.ToLower();

        if (objectName.Contains("sphere"))
        {
            // Rotate sphere by 45 degrees.
            shapes[index].Rotate(
                0f,
                45f,
                0f,
                Space.Self
            );

            Debug.Log("Sphere rotated!");
        }
        else
        {
            // Change colour of other shapes.
            Renderer r = shapes[index].GetComponent<Renderer>();

            if (r != null)
            {
                colorIndexes[index] =
                    (colorIndexes[index] + 1) % colors.Length;

                r.material.color = colors[colorIndexes[index]];

                Debug.Log("Shape colour changed!");
            }
        }

        tapCount++;

        UpdateCounter();
    }

    // UPDATE UI COUNTER
    void UpdateCounter()
    {
        if (counterText != null)
        {
            counterText.text = "Taps: " + tapCount;
        }
    }

    // RESET EVERYTHING
    public void ResetDiorama()
    {
        tapCount = 0;

        for (int i = 0; i < shapes.Length; i++)
        {
            if (shapes[i] == null)
                continue;

            Renderer r = shapes[i].GetComponent<Renderer>();

            if (r != null)
            {
                r.material.color = originalColors[i];
            }

            shapes[i].localRotation = originalRotations[i];

            colorIndexes[i] = 0;
        }

        UpdateCounter();

        Debug.Log("Diorama reset!");
    }
}
