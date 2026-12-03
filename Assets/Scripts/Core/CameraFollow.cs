using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Điều khiển Camera bám theo Player theo góc nhìn trên xuống nghiêng kiểu Hades (Isometric / 2.5D).
/// Cho phép chỉnh góc nghiêng (Pitch), góc xoay chéo (Yaw), khoảng cách, FOV trong Inspector
/// và bấm phím Left Alt trong lúc chơi để đổi góc quay camera tránh bị vật cản che khuất.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target Tracking")]
    [Tooltip("Transform của Player mục tiêu cần camera bám theo (kéo thả từ Hierarchy vào đây, không dùng Find)")]
    [SerializeField] private Transform target;

    [Tooltip("Độ cao điểm ngắm tính từ chân Player (giúp nhân vật nằm cân đối ở giữa khung hình)")]
    [SerializeField] private float targetHeightOffset = 1f;

    [Header("Hades Camera Angle")]
    [Tooltip("Góc nhìn chúc xuống (độ). Kiểu Hades thường từ 40° đến 45°")]
    [Range(20f, 80f)]
    [SerializeField] private float pitchAngle = 42f;

    [Tooltip("Góc xoay ngang mặc định (độ). 45° hoặc -45° tạo góc nhìn chéo isometric giống Hades; 0° nhìn thẳng trục Z")]
    [Range(-180f, 180f)]
    [SerializeField] private float yawAngle = 45f;

    [Tooltip("Khoảng cách từ Camera đến Player (m). Kết hợp FOV nhỏ để giảm méo hình phối cảnh")]
    [Min(5f)]
    [SerializeField] private float distance = 20f;

    [Tooltip("Góc mở ống kính (Field of View). Kiểu Hades dùng FOV hẹp (khoảng 30°–40°) để tạo cảm giác giả isometric")]
    [Range(20f, 70f)]
    [SerializeField] private float fieldOfView = 35f;

    [Header("Camera Angle Switch (Left Alt)")]
    [Tooltip("Bật/tắt tính năng đổi góc xoay camera bằng phím Left Alt trong lúc chơi")]
    [SerializeField] private bool enableAngleSwitch = true;

    [Tooltip("Input Action tùy chọn để xoay camera. Nếu để trống, script tự lắng nghe phím Left Alt (<Keyboard>/leftAlt)")]
    [SerializeField] private InputActionReference rotateCameraAction;

    [Tooltip("Góc xoay ngang tăng thêm mỗi lần bấm Left Alt (độ). 90° giúp xoay lần lượt qua 4 hướng quanh đấu trường")]
    [SerializeField] private float yawStepAngle = 90f;

    [Tooltip("Thời gian làm mượt khi xoay sang góc mới (giây). Đặt 0 để đổi góc tức thì")]
    [Min(0f)]
    [SerializeField] private float rotationSmoothTime = 0.15f;

    [Header("Smooth Settings")]
    [Tooltip("Thời gian làm mượt chuyển động của Camera (giây). Giá trị càng nhỏ camera bám càng sát")]
    [Min(0f)]
    [SerializeField] private float smoothTime = 0.15f;

    // Cache Camera component để chỉnh FOV không cần GetComponent lặp lại
    private Camera cachedCamera;

    // Điểm ngắm đã làm mượt bám theo Player (tách khỏi góc xoay để camera đi đúng cung tròn, không bị lên/xuống khi đổi góc)
    private Vector3 smoothedFocusPoint;
    private Vector3 focusPointVelocity;

    // Action lắng nghe phím Left Alt khi người dùng không gán InputActionReference trong Inspector
    private InputAction fallbackRotateAction;
    private InputAction activeRotateAction;

    // Góc yaw hiện tại và góc yaw mục tiêu khi đổi góc trong lúc chơi (giữ nguyên yawAngle gốc trên Inspector)
    private float currentYawAngle;
    private float targetYawAngle;
    private float currentYawVelocity;

    public float CurrentYawAngle => currentYawAngle;
    public float TargetYawAngle => targetYawAngle;

    private void Awake()
    {
        cachedCamera = GetComponent<Camera>();
        currentYawAngle = yawAngle;
        targetYawAngle = yawAngle;

        if (rotateCameraAction != null && rotateCameraAction.action != null)
        {
            activeRotateAction = rotateCameraAction.action;
        }
        else
        {
            // Tự tạo InputAction cho phím Left Alt để tính năng chạy ngay mà không phải sửa InputActionAsset hay Scene
            fallbackRotateAction = new InputAction("RotateCameraLeftAlt", InputActionType.Button, "<Keyboard>/leftAlt");
            activeRotateAction = fallbackRotateAction;
        }
    }

    private void OnEnable()
    {
        if (activeRotateAction != null)
        {
            activeRotateAction.performed += OnRotateCameraPerformed;
            activeRotateAction.Enable();
        }
    }

    private void OnDisable()
    {
        if (activeRotateAction != null)
        {
            activeRotateAction.performed -= OnRotateCameraPerformed;
            activeRotateAction.Disable();
        }
    }

    private void OnDestroy()
    {
        // Giải phóng action tự tạo để tránh rò rỉ bộ nhớ native của Input System
        fallbackRotateAction?.Dispose();
    }

    private void Start()
    {
        // Đưa Camera về đúng góc nhìn và vị trí chuẩn ngay khi vào game để tránh giật khung hình đầu tiên
        ApplyCameraSettingsImmediate();
    }

    private void OnValidate()
    {
        // Cho phép xem trước góc nhìn Hades ngay trong Scene View khi kéo thanh trượt ở Inspector
        if (cachedCamera == null)
        {
            cachedCamera = GetComponent<Camera>();
        }

        if (!Application.isPlaying)
        {
            ApplyCameraSettingsImmediate();
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        // Làm mượt riêng điểm ngắm theo Player để khi xoay góc ngang camera không cắt dây cung gây nhấp nhô lên/xuống
        Vector3 desiredFocusPoint = GetTargetFocusPoint();
        if (smoothTime <= 0f)
        {
            smoothedFocusPoint = desiredFocusPoint;
        }
        else
        {
            smoothedFocusPoint = Vector3.SmoothDamp(smoothedFocusPoint, desiredFocusPoint, ref focusPointVelocity, smoothTime);
        }

        if (rotationSmoothTime <= 0f)
        {
            currentYawAngle = targetYawAngle;
        }
        else
        {
            // Dùng SmoothDampAngle để xoay theo cung ngắn nhất, tránh bị quay ngược khi vượt qua mốc 360°
            currentYawAngle = Mathf.SmoothDampAngle(currentYawAngle, targetYawAngle, ref currentYawVelocity, rotationSmoothTime);
        }

        // Khóa góc xoay theo cấu hình (Roll Z luôn bằng 0) và đặt camera đúng trên quỹ đạo tròn quanh smoothedFocusPoint
        Quaternion desiredRotation = CalculateCameraRotation(currentYawAngle);
        transform.rotation = desiredRotation;
        transform.position = CalculateCameraPosition(smoothedFocusPoint, desiredRotation);
    }

    /// <summary>
    /// Xoay góc camera mục tiêu thêm một bước yawStepAngle (mặc định 90°).
    /// </summary>
    public void CycleCameraAngle()
    {
        targetYawAngle = Mathf.Repeat(targetYawAngle + yawStepAngle, 360f);
    }

    /// <summary>
    /// Áp dụng ngay góc xoay, FOV và vị trí bám mục tiêu (dùng khi khởi tạo hoặc tinh chỉnh trong Editor).
    /// </summary>
    public void ApplyCameraSettingsImmediate()
    {
        currentYawAngle = yawAngle;
        targetYawAngle = yawAngle;
        currentYawVelocity = 0f;
        focusPointVelocity = Vector3.zero;

        if (cachedCamera != null)
        {
            cachedCamera.orthographic = false;
            cachedCamera.fieldOfView = fieldOfView;
        }

        Quaternion desiredRotation = CalculateCameraRotation(currentYawAngle);
        transform.rotation = desiredRotation;

        if (target != null)
        {
            smoothedFocusPoint = GetTargetFocusPoint();
            transform.position = CalculateCameraPosition(smoothedFocusPoint, desiredRotation);
        }
    }

    private void OnRotateCameraPerformed(InputAction.CallbackContext context)
    {
        // Không xoay camera khi tính năng đang tắt hoặc game đang tạm dừng
        if (!enableAngleSwitch || PauseMenuOverlay.IsGamePaused || Time.timeScale <= 0f)
        {
            return;
        }

        CycleCameraAngle();
    }

    private Quaternion CalculateCameraRotation(float yaw)
    {
        // Luôn giữ trục Z = 0 để camera không bị nghiêng chân trời
        return Quaternion.Euler(pitchAngle, yaw, 0f);
    }

    private Vector3 GetTargetFocusPoint()
    {
        return target.position + Vector3.up * targetHeightOffset;
    }

    private Vector3 CalculateCameraPosition(Vector3 focusPoint, Quaternion cameraRotation)
    {
        // Lùi camera ra sau theo hướng ngược với hướng nhìn một khoảng bằng distance trên quỹ đạo tròn cố định độ cao
        return focusPoint + (cameraRotation * Vector3.back * distance);
    }
}
