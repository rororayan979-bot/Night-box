using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileControls : MonoBehaviour
{
    public static MobileControls Instance { get; private set; }

    public Vector2 MoveInput { get; private set; }
    public bool SprintHeld { get; private set; }
    public bool ActionPressed { get; private set; }

    private RectTransform joystickHandle;
    private RectTransform joystickBase;
    private int joystickPointerId = -1;
    private Vector2 joystickStart;
    private Button actionButton;
    private Button sprintButton;

    private void Awake()
    {
        Instance = this;
        if (Application.isMobilePlatform)
            CreateControls();
    }

    private void Update()
    {
    }

    public bool ConsumeAction()
    {
        if (!ActionPressed)
            return false;
        ActionPressed = false;
        return true;
    }

    private void CreateControls()
    {
        var canvasObject = new GameObject("MobileControls");
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.AddComponent<GraphicRaycaster>();

        joystickBase = CreatePanel(canvasObject.transform, "JoystickBase",
            new Vector2(160f, 160f), new Vector2(130f, 130f),
            new Color(0.15f, 0.15f, 0.15f, 0.55f));
        joystickBase.anchorMin = Vector2.zero;
        joystickBase.anchorMax = Vector2.zero;
        joystickBase.pivot = Vector2.zero;
        joystickBase.anchoredPosition = new Vector2(40f, 40f);

        joystickHandle = CreatePanel(canvasObject.transform, "JoystickHandle",
            Vector2.zero, new Vector2(70f, 70f),
            new Color(0.85f, 0.85f, 0.85f, 0.8f));
        joystickHandle.anchorMin = Vector2.zero;
        joystickHandle.anchorMax = Vector2.zero;
        joystickHandle.pivot = Vector2.zero;

        var trigger = joystickBase.gameObject.AddComponent<JoystickTrigger>();
        trigger.owner = this;

        CreateActionButton(canvasObject.transform);
        CreateSprintButton(canvasObject.transform);
    }

    private void CreateActionButton(Transform parent)
    {
        var buttonObject = new GameObject("Action");
        buttonObject.transform.SetParent(parent, false);
        var image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.15f, 0.65f, 0.95f, 0.85f);
        actionButton = buttonObject.AddComponent<Button>();
        actionButton.onClick.AddListener(() => ActionPressed = true);
        var rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.one;
        rect.anchorMax = Vector2.one;
        rect.pivot = Vector2.one;
        rect.anchoredPosition = new Vector2(-40f, -40f);
        rect.sizeDelta = new Vector2(120f, 120f);
    }

    private void CreateSprintButton(Transform parent)
    {
        var buttonObject = new GameObject("Sprint");
        buttonObject.transform.SetParent(parent, false);
        var image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.95f, 0.45f, 0.15f, 0.85f);
        sprintButton = buttonObject.AddComponent<Button>();
        var trigger = buttonObject.AddComponent<HoldButton>();
        trigger.owner = this;

        var rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.one;
        rect.anchorMax = Vector2.one;
        rect.pivot = Vector2.one;
        rect.anchoredPosition = new Vector2(-180f, -40f);
        rect.sizeDelta = new Vector2(100f, 100f);
    }

    private static RectTransform CreatePanel(Transform parent, string name, Vector2 size,
        Vector2 handleSize, Color color)
    {
        var panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        var image = panel.AddComponent<Image>();
        image.color = color;
        var rect = panel.GetComponent<RectTransform>();
        rect.sizeDelta = size;
        return rect;
    }

    public void SetJoystick(Vector2 value)
    {
        MoveInput = Vector2.ClampMagnitude(value, 1f);
        Vector2 handlePosition = MoveInput * 45f;
        joystickHandle.anchoredPosition =
            joystickBase.anchoredPosition + joystickBase.sizeDelta * 0.5f + handlePosition -
            joystickHandle.sizeDelta * 0.5f;
    }

    public void ResetJoystick()
    {
        MoveInput = Vector2.zero;
        joystickHandle.anchoredPosition =
            joystickBase.anchoredPosition + joystickBase.sizeDelta * 0.5f -
            joystickHandle.sizeDelta * 0.5f;
    }

    public class JoystickTrigger : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        public MobileControls owner;

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            owner.ResetJoystick();
        }

        public void OnDrag(PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(owner.joystickBase,
                eventData.position, eventData.pressEventCamera, out var localPoint);
            Vector2 centered = localPoint - owner.joystickBase.sizeDelta * 0.5f;
            owner.SetJoystick(centered / 80f);
        }
    }

    public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public MobileControls owner;

        public void OnPointerDown(PointerEventData eventData)
        {
            owner.SprintHeld = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            owner.SprintHeld = false;
        }
    }
}
