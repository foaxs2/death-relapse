using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

/// <summary>
/// Điều khiển Camera bám theo Player theo góc nhìn trên xuống nghiêng kiểu Hades (Isometric / 2.5D).
/// Hỗ trợ xoay mượt quanh nhân vật bằng giữ Chuột phải + kéo chuột (New Input System),
/// tùy chọn xoay nhanh 90° bằng phím Left Alt, và chống xuyên tường/cột đá bằng SphereCastNonAlloc (0 B GC Alloc).
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target Tracking")]
    [Tooltip("Transform của Player mục tiêu cần camera bám theo (kéo thả từ Hierarchy vào đây, không dùng Find trong Update)")]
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
    [SerializeField] private float distance = 13.2f;

    [Tooltip("Góc mở ống kính (Field of View). Kiểu Hades dùng FOV hẹp (khoảng 30°–40°) để tạo cảm giác giả isometric")]
    [Range(20f, 70f)]
    [SerializeField] private float fieldOfView = 35f;

    [Header("Mouse Orbit (Giữ Chuột phải + Kéo ngang)")]
    [Tooltip("Bật/tắt xoay góc nhìn mượt bằng cách giữ Chuột phải và di chuyển chuột ngang")]
    [SerializeField] private bool enableMouseOrbit = true;

    [Tooltip("Độ nhạy xoay camera theo chuyển động chuột ngang (độ mỗi pixel kéo chuột)")]
    [Min(0.01f)]
    [SerializeField] private float mouseRotateSensitivity = 0.25f;

    [Tooltip("Thời gian làm mượt góc xoay ngang khi kéo chuột (giây). Giá trị nhỏ cho cảm giác bám tay, không trễ")]
    [Min(0f)]
    [SerializeField] private float yawSmoothTime = 0.06f;

    [Header("Camera Angle Switch (Left Alt)")]
    [Tooltip("Bật/tắt tính năng xoay nhanh theo từng bước góc bằng phím Left Alt trong lúc chơi")]
    [FormerlySerializedAs("enableAngleSwitch")]
    [SerializeField] private bool enableLeftAltSnap = true;

    [Tooltip("Input Action tùy chọn để xoay camera. Nếu để trống, script tự lắng nghe phím Left Alt (<Keyboard>/leftAlt)")]
    [SerializeField] private InputActionReference rotateCameraAction;

    [Tooltip("Góc xoay ngang tăng thêm mỗi lần bấm Left Alt (độ). 90° giúp xoay lần lượt qua 4 hướng quanh đấu trường")]
    [SerializeField] private float yawStepAngle = 90f;

    [Tooltip("Thời gian làm mượt khi xoay nhanh bằng phím Left Alt (giây). Đặt 0 để đổi góc tức thì")]
    [Min(0f)]
    [SerializeField] private float rotationSmoothTime = 0.15f;

    [Header("Camera Collision (Chống xuyên vật thể)")]
    [Tooltip("Bật/tắt kiểm tra va chạm để kéo camera lại gần khi có tường hoặc cột đá che phía sau")]
    [SerializeField] private bool enableCameraCollision = true;

    [Tooltip("Các Layer vật cản mà camera cần tránh xuyên qua (nên chỉ chọn Default / môi trường, bỏ Player và Boss)")]
    [SerializeField] private LayerMask collisionLayers = 1;

    [Tooltip("Bán kính khối cầu dùng cho SphereCast chống xuyên tường (m)")]
    [Min(0.05f)]
    [SerializeField] private float collisionRadius = 0.3f;

    [Tooltip("Khoảng đệm lùi vào trước điểm va chạm để mặt phẳng gần (Near Clip) không cắt vào tường (m)")]
    [Min(0f)]
    [SerializeField] private float collisionPadding = 0.35f;

    [Tooltip("Khoảng cách tối thiểu cho phép kéo camera lại gần nhân vật (m)")]
    [Min(1f)]
    [SerializeField] private float minCollisionDistance = 4.0f;

    [Tooltip("Tốc độ kéo camera lại gần khi gặp vật cản (cao để tránh lọt xuyên tường)")]
    [Min(1f)]
    [SerializeField] private float collisionPullInSpeed = 18f;

    [Tooltip("Tốc độ trả camera ra khoảng cách gốc khi hết vật cản (chậm hơn kéo vào để tránh giật khung hình)")]
    [Min(1f)]
    [SerializeField] private float collisionReturnSpeed = 8f;

    [Header("Smooth Settings")]
    [Tooltip("Thời gian làm mượt chuyển động bám theo Player của điểm ngắm (giây). Giá trị càng nhỏ camera bám càng sát")]
    [Min(0f)]
    [SerializeField] private float smoothTime = 0.15f;

    [Header("UI Guard (Tự tìm trong Scene nếu để trống)")]
    [Tooltip("Tham chiếu bảng hướng dẫn lần đầu để chặn xoay camera khi bảng đang mở")]
    [SerializeField] private FirstTimeControlsOverlay controlsOverlay;

    // Cache Camera component và các tham chiếu gốc để đảm bảo 0 B GC Alloc trong LateUpdate
    private Camera cachedCamera;
    private Transform targetRoot;
    private Transform bossRoot;
    private int playerLayer;
    private int bossLayer;

    // Buffer cấp phát sẵn cho Physics.SphereCastNonAlloc (0 B GC Alloc mỗi frame)
    private readonly RaycastHit[] _collisionHits = new RaycastHit[8];

    // Điểm ngắm đã làm mượt bám theo Player (tách khỏi góc xoay để camera đi đúng cung tròn, không bị lên/xuống khi đổi góc)
    private Vector3 smoothedFocusPoint;
    private Vector3 focusPointVelocity;

    // Action lắng nghe phím Left Alt khi người dùng không gán InputActionReference trong Inspector
    private InputAction fallbackRotateAction;
    private InputAction activeRotateAction;

    // Góc yaw hiện tại, góc yaw mục tiêu và khoảng cách hiện tại sau xử lý va chạm
    private float currentYawAngle;
    private float targetYawAngle;
    private float currentYawVelocity;
    private float activeYawSmoothTime;
    private float currentDistance;

    public float CurrentYawAngle => currentYawAngle;
    public float TargetYawAngle => targetYawAngle;
    public float CurrentDistance => currentDistance;

    private void Awake()
    {
        cachedCamera = GetComponent<Camera>();
        currentYawAngle = yawAngle;
        targetYawAngle = yawAngle;
        activeYawSmoothTime = yawSmoothTime;
        currentDistance = distance;

        playerLayer = LayerMask.NameToLayer("Player");
        bossLayer = LayerMask.NameToLayer("Boss");

        if (target != null)
        {
            targetRoot = target.root;
        }

        // Tìm sẵn Boss root và ControlsOverlay một lần duy nhất ở Awake để tránh Find trong LateUpdate
        BossHealth foundBoss = FindFirstObjectByType<BossHealth>();
        if (foundBoss != null)
        {
            bossRoot = foundBoss.transform.root;
        }

        if (controlsOverlay == null)
        {
            controlsOverlay = FindFirstObjectByType<FirstTimeControlsOverlay>();
        }

        if (rotateCameraAction != null && rotateCameraAction.action != null)
        {
            activeRotateAction = rotateCameraAction.action;
        }
        else
        {
            // Tự tạo InputAction cho phím Left Alt để tính năng chạy ngay mà không phải sửa InputActionAsset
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

        if (minCollisionDistance > distance)
        {
            minCollisionDistance = distance;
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

        if (targetRoot == null)
        {
            targetRoot = target.root;
        }

        // 1. Đọc input xoay camera bằng Chuột phải (chặn khi đang tạm dừng hoặc mở bảng hướng dẫn)
        UpdateMouseOrbitInput();

        // 2. Làm mượt riêng điểm ngắm theo Player để khi xoay góc ngang camera không cắt dây cung gây nhấp nhô lên/xuống
        Vector3 desiredFocusPoint = GetTargetFocusPoint();
        if (smoothTime <= 0f)
        {
            smoothedFocusPoint = desiredFocusPoint;
        }
        else
        {
            smoothedFocusPoint = Vector3.SmoothDamp(smoothedFocusPoint, desiredFocusPoint, ref focusPointVelocity, smoothTime);
        }

        // 3. Làm mượt góc xoay ngang Yaw theo cung ngắn nhất
        if (activeYawSmoothTime <= 0f)
        {
            currentYawAngle = targetYawAngle;
        }
        else
        {
            currentYawAngle = Mathf.SmoothDampAngle(currentYawAngle, targetYawAngle, ref currentYawVelocity, activeYawSmoothTime);
        }

        // 4. Khóa góc xoay (Roll Z luôn bằng 0) và tính hướng lùi camera trên quỹ đạo tròn quanh smoothedFocusPoint
        Quaternion desiredRotation = CalculateCameraRotation(currentYawAngle);
        Vector3 desiredBackDirection = desiredRotation * Vector3.back;

        // 5. Chống xuyên vật thể bằng SphereCastNonAlloc (0 B GC Alloc), kéo vào nhanh và trả ra mượt
        float resolvedDistance = ResolveCollisionDistance(smoothedFocusPoint, desiredBackDirection);
        float blendSpeed = resolvedDistance < currentDistance ? collisionPullInSpeed : collisionReturnSpeed;
        float blendFactor = 1f - Mathf.Exp(-blendSpeed * Time.deltaTime);
        currentDistance = Mathf.Lerp(currentDistance, resolvedDistance, blendFactor);

        transform.rotation = desiredRotation;
        transform.position = smoothedFocusPoint + desiredBackDirection * currentDistance;
    }

    /// <summary>
    /// Xoay góc camera mục tiêu thêm một bước yawStepAngle (mặc định 90°).
    /// </summary>
    public void CycleCameraAngle()
    {
        activeYawSmoothTime = rotationSmoothTime;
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
        activeYawSmoothTime = yawSmoothTime;
        focusPointVelocity = Vector3.zero;
        currentDistance = distance;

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
            transform.position = CalculateCameraPosition(smoothedFocusPoint, desiredRotation, currentDistance);
        }
    }

    private void UpdateMouseOrbitInput()
    {
        if (!enableMouseOrbit || IsRotationBlockedByUI())
        {
            return;
        }

        Mouse currentMouse = Mouse.current;
        if (currentMouse == null || !currentMouse.rightButton.isPressed)
        {
            return;
        }

        float deltaX = currentMouse.delta.ReadValue().x;
        if (Mathf.Abs(deltaX) > 0.0001f)
        {
            activeYawSmoothTime = yawSmoothTime;
            targetYawAngle = Mathf.Repeat(targetYawAngle + deltaX * mouseRotateSensitivity, 360f);
        }
    }

    private bool IsRotationBlockedByUI()
    {
        if (Time.timeScale <= 0f || PauseMenuOverlay.IsGamePaused)
        {
            return true;
        }

        if (controlsOverlay != null && controlsOverlay.IsOverlayOpen)
        {
            return true;
        }

        return false;
    }

    private float ResolveCollisionDistance(Vector3 focusPoint, Vector3 backDirection)
    {
        if (!enableCameraCollision)
        {
            return distance;
        }

        int hitCount = Physics.SphereCastNonAlloc(
            focusPoint,
            collisionRadius,
            backDirection,
            _collisionHits,
            distance,
            collisionLayers,
            QueryTriggerInteraction.Ignore);

        float nearestHitDistance = distance;
        bool hasValidObstacle = false;

        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit hit = _collisionHits[i];
            Collider col = hit.collider;
            if (col == null || hit.distance <= 0.001f)
            {
                continue;
            }

            if (IsIgnoredCharacterCollider(col))
            {
                continue;
            }

            if (hit.distance < nearestHitDistance)
            {
                nearestHitDistance = hit.distance;
                hasValidObstacle = true;
            }
        }

        if (!hasValidObstacle)
        {
            return distance;
        }

        float clampedMin = Mathf.Min(minCollisionDistance, distance);
        return Mathf.Clamp(nearestHitDistance - collisionPadding, clampedMin, distance);
    }

    private bool IsIgnoredCharacterCollider(Collider col)
    {
        int colLayer = col.gameObject.layer;
        if ((playerLayer >= 0 && colLayer == playerLayer) || (bossLayer >= 0 && colLayer == bossLayer))
        {
            return true;
        }

        Transform colTransform = col.transform;
        if (targetRoot != null && colTransform.IsChildOf(targetRoot))
        {
            return true;
        }

        if (bossRoot != null && colTransform.IsChildOf(bossRoot))
        {
            return true;
        }

        return false;
    }

    private void OnRotateCameraPerformed(InputAction.CallbackContext context)
    {
        // Không xoay camera khi tính năng đang tắt hoặc game đang tạm dừng / mở hướng dẫn
        if (!enableLeftAltSnap || IsRotationBlockedByUI())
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

    private Vector3 CalculateCameraPosition(Vector3 focusPoint, Quaternion cameraRotation, float cameraDistance)
    {
        // Lùi camera ra sau theo hướng ngược với hướng nhìn một khoảng bằng cameraDistance trên quỹ đạo tròn cố định độ cao
        return focusPoint + (cameraRotation * Vector3.back * cameraDistance);
    }
}
