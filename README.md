# Death Relapse (`v1.0`)

> **Khó, nhưng thua là do mình.**

## 1. Giới thiệu & Câu định vị đề tài

- **Tên đề tài:** *Death Relapse – Nghiên cứu ảnh hưởng của cơ chế báo đòn (Telegraph) của Boss lên khả năng nhận đúng loại đòn và cảm giác công bằng của người chơi trong game hành động 3D (Thí nghiệm đối chứng A/B).*
- **Sinh viên thực hiện:** Nguyễn Quang Duy · **MSSV:** `2380600359` · **Lớp:** `23DTHC7` · Trường Đại học Công nghệ TP.HCM (HUTECH)
- **Học phần:** CMP436 – Đồ án chuyên ngành (Cụm Game) · **GVHD:** TS. Nguyễn Quang Trung
- **Công nghệ cốt lõi:** Unity 6.3 LTS (`6000.3.11f1`), URP, C#, Docker, FastAPI (Python 3.12), GitHub Actions CI.

**Câu định vị:** Đồ án giải quyết vấn đề người chơi game hành động khó thường thua Boss mà không biết do mình phản ứng sai hay do game báo đòn không rõ, thông qua một game Boss-rush 3D đối chứng A/B (Nhóm A: không có vùng cảnh báo mặt sàn; Nhóm B: có vùng cảnh báo mặt sàn đồng bộ hình học với hitbox) kết hợp hệ thống ghi nhận dữ liệu tự động (`T = H + D + M`) và khảo sát cảm giác công bằng sau mỗi trận thua.

**Mốc phiên bản:**
- **`v0.9` (Đóng băng thực nghiệm Pilot):** Mốc đóng băng toàn bộ dữ liệu thực nghiệm đối chứng A/B trên người chơi thật (`DR_DuLieu`), cố định gameplay, hệ thống bảo mật Telemetry và CI.
- **`v1.0` (Bản phát hành hoàn thiện):** Tích hợp vòng lặp cải tiến kỹ thuật sau Pilot gồm:
  - Shader `Assets/Shaders/URP_TelegraphOverlay.shader` (`ZTest Always`, `Queue = Transparent+100`) giúp vùng báo đòn đỏ hiển thị nổi rõ đè lên **11.550 cụm hoa 3D** trên mặt sàn đấu trường.
  - Xoay camera mượt bằng **Giữ Chuột phải + Kéo chuột** kết hợp chống xuyên tường/cột đá bằng `Physics.SphereCastNonAlloc` (tuyệt đối **0 B GC Alloc**).
  - Tinh chỉnh cảm giác chiến đấu: giảm **30% cự ly lăn né** (`rollSpeed`), hoàn thiện nhịp combo `Slash1` / `Slash2`, căn chỉnh `BladeBase` / `BladeTip` và `comboResetTime`.

---

## 2. Các liên kết Demo & Minh chứng

| Hạng mục | Liên kết / Ghi chú |
|---|---|
| Trang giới thiệu & tải bản dựng (itch.io) | [https://foaxxx.itch.io/prototype-ab](https://foaxxx.itch.io/prototype-ab) |
| GitHub Releases – Bản cuối (`v1.0`) | [https://github.com/foaxs2/death-relapse/releases/tag/v1.0](https://github.com/foaxs2/death-relapse/releases/tag/v1.0) *(sẽ phát hành kèm 2 gói Windows x64 `GroupA` / `GroupB`)* |
| GitHub Releases – Mốc đóng băng Pilot (`v0.9`) | [https://github.com/foaxs2/death-relapse/releases/tag/v0.9](https://github.com/foaxs2/death-relapse/releases/tag/v0.9) |
| Video Demo 3–5 phút (bản `v1.0`) | [Google Drive – Video Demo v1.0](https://drive.google.com/file/d/1Y3oLA6qwGoZDIQ12C9hjFiEOzLRnOIGY/view?usp=sharing) |
| Video Gameplay 30 giây | [Google Drive – Gameplay 30s](https://drive.google.com/file/d/1ZGR59J8qgP93WOdOtT_7NY4nLrlGB8Nt/view?usp=sharing) |
| Dữ liệu thực nghiệm Google Sheets (`DR_DuLieu`) | [Google Sheets – DR_DuLieu](https://docs.google.com/spreadsheets/d/1_aC3oltYBc1o_pDG25k3yU_8zsTEz_7XBcDcml-3KG8/edit?usp=sharing) |

---

## 3. Hướng dẫn chạy sản phẩm

### Cách 1: Chơi nhanh từ bản dựng Windows x64 (Standalone)

1. Tải bản dựng `DeathRelapse_v1.0_GroupA` (đối chứng, không có vùng báo đỏ mặt sàn) hoặc `DeathRelapse_v1.0_GroupB` (thực nghiệm, có vùng báo đỏ mặt sàn) từ [itch.io](https://foaxxx.itch.io/prototype-ab) hoặc GitHub Releases.
2. Giải nén toàn bộ thư mục `.zip` ra ổ đĩa cục bộ (giữ nguyên thư mục `DeathRelapse3D_Data/` cùng cấp với tệp `.exe`).
3. Chạy tệp `DeathRelapse3D.exe`.

**Bảng phím điều khiển (`v1.0`):**

| Phím / Thao tác | Chức năng |
|---|---|
| `WASD` | Di chuyển nhân vật quanh đấu trường |
| `Chuột trái` | Tấn công combo 2 nhát kiếm (`Slash1` / `Slash2`) |
| `Space` | Lăn né có khung bất tử (I-frame) |
| `Giữ Chuột phải + Kéo chuột` | Xoay góc nhìn camera mượt quanh nhân vật |
| `ESC` | Tạm dừng trò chơi (bấm phím bất kỳ để tiếp tục) |
| `H` | Bật / Tắt bảng hướng dẫn điều khiển (tự khóa tạm chiến đấu khi mở) |
| `F9` | Bật / Tắt bộ đo hiệu năng NFR (Avg FPS, 1% Low FPS, `SceneLoadMs`) |

---

### Cách 2: Mở và chạy từ Unity Editor

1. Cài đặt đúng phiên bản **Unity 6.3 LTS (`6000.3.11f1`)** (xem `ProjectSettings/ProjectVersion.txt`).
2. Clone repository và mở thư mục dự án bằng Unity Hub.
3. Mở scene chính: `Assets/Scenes/SampleScene.unity`.
4. Chọn chế độ thí nghiệm A/B: tìm GameObject chứa component `BattleLoopManager` trong Hierarchy, chỉnh trường **`Build Mode`** (`ExperimentBuildMode`) trong Inspector sang:
   - `GroupA_NoTelegraph` (Nhóm A – tắt vùng báo đỏ mặt sàn), hoặc
   - `GroupB_WithTelegraph` (Nhóm B – bật vùng báo đỏ mặt sàn).
   - Lưu scene (`Ctrl+S`) trước khi bấm **Play** hoặc xuất bản dựng (`File -> Build Profiles -> Build`).
5. *(Tùy chọn)* Cấu hình gửi Telemetry về Proxy cục bộ mà **không lộ secret vào Git**:

```powershell
# Windows PowerShell (tại thư mục gốc dự án)
Copy-Item telemetry_runtime_config.example.json telemetry_runtime_config.json
```

Sau đó chỉnh sửa `telemetryEndpoint` và `hmacSecretKey` trong `telemetry_runtime_config.json` (tệp này đã được loại trừ trong `.gitignore`).

---

### Cách 3: Khởi chạy Telemetry Security Proxy bằng Docker

1. Tạo tệp biến môi trường cục bộ từ mẫu (đã nằm trong `.gitignore`, mặc định `DRY_RUN=true`):

```powershell
# Windows PowerShell
Copy-Item .env.example .env
```

```bash
# Linux / macOS / Git Bash
cp .env.example .env
```

2. Build và khởi chạy container bằng Docker Compose:

```bash
docker compose up -d --build
docker compose ps
```

3. Kiểm tra sức khỏe dịch vụ (`HTTP 200`):

```bash
curl -i http://127.0.0.1:8080/health
```

4. Chạy kịch bản kiểm chứng bảo mật (chặn 5/5 tình huống tấn công `401 / 400 / 429`) và đo thực tế độ trễ `p50 / p95` (NFR-05):

```bash
python telemetry-service/scripts/attack_demo_and_p95.py --url http://127.0.0.1:8080 --secret change-me-local-secret
```

5. Dừng và dọn container khi kết thúc:

```bash
docker compose down
```

---

### Cách 4: Chạy trọn bộ 51 bài kiểm thử tự động

Bộ kiểm thử gồm **51 bài test** (22 .NET NUnit + 13 Python pytest + 16 Unity EditMode):

```bash
# 1) 22 bài kiểm thử lõi bảo mật & bất biến C# (.NET 8 NUnit)
dotnet test ci/DeathRelapse.CoreTests/DeathRelapse.CoreTests.csproj --verbosity normal

# 2) 13 bài kiểm thử bảo mật Telemetry Security Proxy (Python pytest)
pip install -r telemetry-service/requirements.txt
pytest -v telemetry-service/tests/
```

3) **16 bài kiểm thử Unity EditMode:** Mở Unity Editor -> `Window -> General -> Test Runner` -> thẻ **EditMode** -> bấm **Run All** (chạy 4 bộ test trong `Assets/Tests/EditMode/`).

---

## 4. Kiến trúc hệ thống & Phần mã nguồn tự phát triển

### Luồng dữ liệu Telemetry & Bảo mật

```text
Unity Client (SampleScene)
   │  (1) Gom thống kê trận (T = H + D + M) + Khảo sát công bằng
   ▼
Local Storage (Application.persistentDataPath)
   │  (2) Ký toàn vẹn recordHash (HMAC-SHA256 / SHA-256) + Hàng đợi ngoại tuyến (TC-12)
   ▼
Docker FastAPI Telemetry Security Proxy (telemetry-service/)
   │  (3) 4 lớp bảo vệ: Rate Limit (IP) -> HMAC-SHA256 & Anti-Replay (300s)
   │      -> Allow-list 12 trường & Chặn CSV/Formula Injection (OWASP A03)
   │      -> Kiểm chứng bất biến T == H + D + M (OWASP A04)
   ▼
Google Apps Script Webhook  ──►  Google Sheets (DR_DuLieu)
```

### Danh mục mã nguồn cốt lõi tự phát triển

| Thành phần | Đường dẫn thực tế trong repo | Vai trò chính |
|---|---|---|
| Lõi điều khiển Boss & Telegraph | `Assets/Scripts/Boss/BossAttackController.cs`, `BossAttackData.cs`, `BossHealth.cs`, `SwordHitbox.cs`, `BossAnimationEventRelay.cs` | State machine 2 đòn đánh (`Red Attack` hình quạt, `Strong Red Attack` `BoxLine`), đồng bộ hình học Hitbox–Telegraph, đếm `T = H + D + M` (0 B GC Alloc). |
| Shader phủ vùng báo đòn | `Assets/Shaders/URP_TelegraphOverlay.shader` | Shader URP HLSL (`ZTest Always`, `Queue = Transparent+100`) hiển thị rõ vùng cảnh báo đỏ đè lên 11.550 cụm hoa 3D. |
| Lõi điều khiển Player | `Assets/Scripts/Player/PlayerMovement.cs`, `PlayerAttackController.cs`, `PlayerDodge.cs`, `PlayerHealth.cs`, `PlayerAnimationEventRelay.cs` | Di chuyển WASD theo hướng camera, combo 2 nhát `Slash1`/`Slash2`, lăn né có I-frame, nhận sát thương. |
| Camera, Vòng lặp, Telemetry & NFR | `Assets/Scripts/Core/CameraFollow.cs`, `BattleLoopManager.cs`, `TelemetryLogger.cs`, `TelemetrySecurityCore.cs`, `NfrBenchmarkRecorder.cs` | Camera chuột phải + `SphereCastNonAlloc`, tách nhóm A/B, ghi log chống giả mạo HMAC/Offline Queue (TC-12), đo NFR (`F9`). |
| Giao diện & Âm thanh | `Assets/Scripts/UI/FirstTimeControlsOverlay.cs`, `PauseMenuOverlay.cs`, `PlayerHealthBarUI.cs`, `BossHealthBarUI.cs`, `Assets/Scripts/Audio/CombatAudioController.cs` | Bảng hướng dẫn phím `H`, màn hình `Tạm Dừng` (`ESC`), thanh máu HUD, điều phối 8 tệp SFX. |
| Dịch vụ Telemetry Security Proxy | `telemetry-service/app/main.py`, `telemetry-service/app/security.py`, `telemetry-service/scripts/attack_demo_and_p95.py`, `Dockerfile`, `docker-compose.yml` | API FastAPI bảo mật 4 lớp, container non-root, kịch bản demo tấn công và đo độ trễ p95. |
| Kiểm thử tự động & CI | `Assets/Tests/EditMode/` (16 test), `ci/DeathRelapse.CoreTests/` (22 test), `telemetry-service/tests/` (13 test), `.github/workflows/ci.yml` | Chuỗi CI 3 job (`.NET NUnit` + `Python pytest` + `Docker Smoke Test`) chạy tự động trên nhánh `main`. |

---

## 5. Kết quả Trước – Sau & Số liệu Thực nghiệm Pilot A/B

### Bảng A – Kết quả Trước và Sau đánh bóng (`DR_DuLieu`, mốc đóng băng `v0.9`)

| Giai đoạn đo | Quy mô mẫu | Tỉ lệ thắng (Win Rate) | Tỉ lệ né/tránh đòn `(D+M)/T` | Thời lượng trận TB | Quy lỗi `BossTelegraph_Unclear` |
|---|---|---:|---:|---:|---:|
| **Trước đánh bóng** (12/11–26/11) | 12 lượt (8A, 4B) | 41,67% (5/12) | 64,77% (57/88) | 53,82s | 42,86% (3/7 trận thua) |
| **Kiểm chứng `v0.9`** (03/12) | 7 lượt (4A, 3B) | 42,86% (3/7) | 69,23% (36/52) | 55,18s | 25,00% (1/4 thua; **0%** ở Nhóm B) |
| **Pilot người dùng thật `v0.9`** (04/12) | 8 sinh viên, 12 lượt (6A, 6B) · Lưu log **100%** | **58,33%** chung<br>Nhóm B **83,33%** vs Nhóm A **33,33%** (**+50,0 điểm %**) | **70,49%** chung<br>Nhóm B **80,00%** vs Nhóm A **59,65%** (**+20,35 điểm %** – đạt H1 ≥ 20%) | **88,96s** TB<br>(trung vị **96,49s**) | **0,00%** (5/5 trận thua chọn `PlayerSkill_Timing`) |

> **Ghi nhận nổi bật từ Pilot `v0.9`:** Tỉ lệ né chuẩn bằng khung bất tử I-frame (`D/T`) ở Nhóm B đạt **10,77%**, cao gấp **2 lần** so với Nhóm A (**5,26%**). Mẫu Pilot có quy mô nhỏ (8 sinh viên, 12 lượt) nên kết quả dùng để mô tả xu hướng thực nghiệm, không tuyên bố ý nghĩa thống kê tổng thể.

### Bảng B – Cải tiến kỹ thuật từ `v0.9` sang bản phát hành `v1.0`

| Hạng mục | Thực trạng ở `v0.9` (Pilot) | Cải tiến ở `v1.0` (Release) |
|---|---|---|
| Hiển thị vùng báo đòn (Telegraph) | Vùng đỏ mặt sàn bị các cụm hoa 3D che khuất một phần ở góc nhìn nghiêng. | Tạo shader `URP_TelegraphOverlay.shader` (`ZTest Always`, `Queue = Transparent+100`) gán vào `M_Telegraph_Fill` và `M_Telegraph_Outline` để phủ rõ đè lên **11.550 cụm hoa 3D**. |
| Điều khiển góc nhìn Camera | Khó quan sát Boss khi bị cột/tường chắn góc nhìn. | Hỗ trợ xoay camera mượt bằng **Giữ Chuột phải + Kéo chuột** kết hợp chống xuyên tường bằng `SphereCastNonAlloc` (**0 B GC Alloc**). |
| Cảm giác chiến đấu & Hitbox | Cự ly lăn né hơi xa gây trôi khỏi tầm phản công; combo đầu tay dễ trượt. | Giảm **30% `rollSpeed`**, tinh chỉnh đòn `Slash1`, căn lại `BladeBase` / `BladeTip` và `comboResetTime`. |

### Bảng C – Kết quả kiểm chứng 5/5 yêu cầu phi chức năng (NFR)

| Mã NFR | Tiêu chí mục tiêu | Kết quả đo thực tế | Trạng thái |
|---|---|---|:---:|
| **NFR-01** | Hiệu năng khung hình (Avg FPS ≥ 60, 1% Low ổn định) | **82,12 Avg FPS** / **54,69 1% Low FPS** | Đạt |
| **NFR-02** | Không phát sinh rác bộ nhớ vòng lặp chiến đấu | **0 B GC Alloc** trên vòng lặp chiến đấu & camera | Đạt |
| **NFR-03** | Dung lượng bản dựng Windows x64 ≤ 300 MB | **141,50 MB** (Group A) & **141,49 MB** (Group B) | Đạt |
| **NFR-04** | Thời gian nạp đấu trường `SceneLoadMs` ≤ 3.000 ms | **502,76 – 607,23 ms** | Đạt |
| **NFR-05** | Bảo mật API, độ trễ Proxy & độ tin cậy Telemetry | **p95 = 2,32 ms** (local) / **3,70 ms** (Docker); chặn **5/5** tấn công API; **0%** mất log (**TC-12 PASS**) | Đạt |

---

## 6. Nguồn tài nguyên & Giấy phép

- **Mã nguồn tự phát triển:** Phát hành theo giấy phép **MIT License** – xem chi tiết tại [`LICENSE`](LICENSE).
- **Tài nguyên bên thứ ba (Third-Party Assets):**
  - **Mô hình 3D nhân vật & vũ khí:** *Medival armored stylyzed Knight* (ValeriyUA, **CC BY 4.0**), *Stelae knight* (Muru / concept Shuohan, **CC BY 4.0**), *Moonbrand Arming Sword* (The Oakeshott Institute, **CC BY 3.0**).
  - **Hoạt ảnh (Animations):** Adobe Mixamo (Royalty-free theo Adobe Software Licensing Agreement).
  - **Âm thanh (8 tệp SFX `.mp3` trong `Assets/Audio/SFX/`):** Pixabay Content License (`Slash1`, `Slash2`, `Roll`, `Player Hurt`, `FootSteps_Knight`, `Boss Windup`, `BossSlash_1`, `BossSlash_2`).
  - **Thư viện mã nguồn mở & nền tảng:** Unity 6.3 LTS & URP, `com.unity.cloud.gltfast`, FastAPI, Uvicorn, Pydantic, HTTPX, NUnit, pytest.
  - Xem danh sách tác giả, nguồn gốc và điều khoản cấp phép đầy đủ tại [`CREDITS.md`](CREDITS.md).

---

## 7. Minh bạch sử dụng AI

Dự án có sử dụng công cụ AI (Gemini / Antigravity) hỗ trợ thiết kế kiến trúc, viết mã nguồn, tối ưu shader/camera và rà soát tài liệu; toàn bộ quá trình cộng tác được ghi nhật ký minh bạch tại [`NguCanh.md`](NguCanh.md) và đánh dấu tiền tố `[AI]` trong lịch sử commit. Mọi thay đổi đều do sinh viên trực tiếp đọc hiểu, kiểm chứng thực tế qua **51 bài kiểm thử tự động**, GitHub Actions CI (3/3 job xanh) và vòng thử nghiệm Pilot trên người chơi thật.
