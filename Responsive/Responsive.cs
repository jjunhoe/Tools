// Responsive.cs - 기종별 반응형 UI 도우미. 파일 하나라 다른 프로젝트에 복사만 하면 됨
// UnityEngine, uGUI 만 씀. 쓰는 법은 README.md
//
// 단위 3개
//  디자인 px : 피그마 기준 화면(기본 393×852) px
//  캔버스 단위: CanvasScaler 기준(기본 1080×1920) 단위. RectTransform 값은 이거임
//  화면 픽셀 : 진짜 기기 픽셀 (Screen.width, Screen.safeArea)
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Responsive
{
    /// <summary>기준 해상도, 배율, 안전 영역 계산. 값은 Configure 로 바꾸면 됨</summary>
    public static class Layout
    {
        // ── 기준 값 (바꿀 수 있음) ──
        /// <summary>디자인 기준 화면 (피그마 프레임). 기본 393×852</summary>
        public static Vector2 Design { get; private set; } = new Vector2(393f, 852f);
        /// <summary>CanvasScaler 기준 해상도. 기본 1080×1920</summary>
        public static Vector2 CanvasRef { get; private set; } = new Vector2(1080f, 1920f);

        /// <summary>기준 해상도 바꿈. 앱 시작할 때 UI 만들기 전에 한 번 부르면 됨</summary>
        public static void Configure(Vector2 design, Vector2 canvasRef)
        {
            if (design.x <= 0f || design.y <= 0f || canvasRef.x <= 0f || canvasRef.y <= 0f)
                throw new ArgumentException("[Responsive] 기준 해상도는 0 보다 커야 합니다");
            Design = design;
            CanvasRef = canvasRef;
        }

        /// <summary>디자인 1px = 캔버스 K (CanvasRef.x / Design.x). 너비 기준임</summary>
        public static float K => CanvasRef.x / Design.x;

        // ── 디자인 px → 캔버스 단위 ──
        /// <summary>디자인 px → 캔버스 단위 (가로세로 같은 배율). 크기, 간격, 글자에 씀</summary>
        public static float Px(float design) => design * K;
        /// <summary>Px 반올림한 정수 (글자 크기 같은 거)</summary>
        public static int PxInt(float design) => Mathf.RoundToInt(design * K);
        /// <summary>가로 위치. 캔버스 너비에 비례해서 늘림 (넓은 화면이면 더 멀리 감)</summary>
        public static float PxX(float designX, RectTransform canvas = null) => designX / Design.x * CanvasSize(canvas).x;
        /// <summary>세로 위치. 캔버스 높이에 비례해서 늘림</summary>
        public static float PxY(float designY, RectTransform canvas = null) => designY / Design.y * CanvasSize(canvas).y;
        public static Vector2 Px(Vector2 design) => design * K;

        /// <summary>디자인 1px 이 화면 몇 픽셀인지 (Setup 으로 맞췄을 때)</summary>
        public static float ScreenPxPerDesign => ScaleFactor * K;
        /// <summary>디자인 px → 화면 픽셀</summary>
        public static float ScreenPx(float design) => design * ScreenPxPerDesign;
        /// <summary>화면 픽셀 → 디자인 px</summary>
        public static float DesignFromScreenPx(float px) => px / Mathf.Max(0.0001f, ScreenPxPerDesign);

        /// <summary>캔버스 배율 (화면 픽셀 / 캔버스 단위). 폰은 너비 맞춤, 아이패드·가로는 높이 맞춤</summary>
        public static float ScaleFactor
        {
            get
            {
                Vector2 s = ScreenSize;
                return MatchHeight(s) ? s.y / CanvasRef.y : s.x / CanvasRef.x;
            }
        }
        /// <summary>기준 비율보다 넓으면 높이 맞춤 = true</summary>
        public static bool MatchHeight(Vector2 screen) => screen.x / Mathf.Max(1f, screen.y) > CanvasRef.x / CanvasRef.y;

        /// <summary>캔버스 전체 크기 (캔버스 단위). canvas 넣으면 그 크기</summary>
        public static Vector2 CanvasSize(RectTransform canvas = null)
        {
            if (canvas != null && canvas.rect.width > 0f) return canvas.rect.size;
            return ScreenSize / Mathf.Max(0.0001f, ScaleFactor);
        }

        // ── 화면, 안전 영역 (흉내 값 있으면 그거 씀) ──
        /// <summary>화면 크기 (픽셀). Simulator 켜져 있으면 흉내 기종 크기</summary>
        public static Vector2 ScreenSize => Simulator.Active != null ? Simulator.Active.Size : new Vector2(Screen.width, Screen.height);

        /// <summary>안전 영역 (픽셀, 왼쪽 아래 원점). 노치, 홈 막대, 펀치홀, 가로 옆 노치 뺀 곳</summary>
        public static Rect SafeAreaPx
        {
            get
            {
                var d = Simulator.Active;
                if (d != null) return d.SafeRect;
                Rect safe = Screen.safeArea;
                // 시험용 덮어쓰기 (Simulator.ExtraInsets). 진짜 안전 영역보다 더 좁힘
                Vector4 e = Simulator.ExtraInsetsPx;
                if (e != Vector4.zero)
                {
                    safe.xMin = Mathf.Max(safe.xMin, e.x); safe.yMin = Mathf.Max(safe.yMin, e.y);
                    safe.xMax = Mathf.Min(safe.xMax, Screen.width - e.z); safe.yMax = Mathf.Min(safe.yMax, Screen.height - e.w);
                }
                return safe;
            }
        }

        /// <summary>안전 영역 밖 여백 (픽셀). x 왼, y 아래, z 오른, w 위</summary>
        public static Vector4 InsetsPx
        {
            get
            {
                Rect s = SafeAreaPx; Vector2 size = ScreenSize;
                return new Vector4(Mathf.Max(0f, s.xMin), Mathf.Max(0f, s.yMin), Mathf.Max(0f, size.x - s.xMax), Mathf.Max(0f, size.y - s.yMax));
            }
        }
        /// <summary>안전 영역 밖 여백 (디자인 px)</summary>
        public static Vector4 InsetsDesign => InsetsPx / Mathf.Max(0.0001f, ScreenPxPerDesign);
        /// <summary>안전 영역 밖 여백 (캔버스 단위)</summary>
        public static Vector4 InsetsCanvas => InsetsPx / Mathf.Max(0.0001f, ScaleFactor);

        public static bool IsLandscape => ScreenSize.x > ScreenSize.y;
        /// <summary>화면 비율 (긴 변 / 짧은 변). 16:9 = 1.78, 19.5:9 = 2.17, 4:3 = 1.33</summary>
        public static float Aspect { get { var s = ScreenSize; return Mathf.Max(s.x, s.y) / Mathf.Max(1f, Mathf.Min(s.x, s.y)); } }
        /// <summary>태블릿인지 (비율 1.6 미만. 아이패드 4:3, 10:7 같은 거)</summary>
        public static bool IsTablet => Aspect < 1.6f;

        // ── 노치 기종 compact ──
        /// <summary>위(가로면 옆) 여백이 디자인 threshold px 넘으면 compact. 기본 30이면 노치 아이폰은 켜지고 SE, 안드로이드 대부분은 안 켜짐</summary>
        public static bool IsCompact(float thresholdDesign = 30f)
        {
            Vector4 i = InsetsDesign;
            float notch = IsLandscape ? Mathf.Max(i.x, i.z) : i.w;
            return notch > thresholdDesign;
        }
        /// <summary>compact 면 compactValue, 아니면 normal</summary>
        public static float Pick(float normal, float compactValue, float thresholdDesign = 30f) => IsCompact(thresholdDesign) ? compactValue : normal;

        /// <summary>막대를 노치, 홈 막대 자리까지 얼마나 밀 수 있는지 (캔버스 단위, 최대 maxDesign px)</summary>
        public static float Slack(bool top, float maxDesign)
        {
            Vector4 i = InsetsCanvas;
            return Mathf.Min(Px(maxDesign), top ? i.w : i.y);
        }

        // ── RectTransform 한 번에 놓기 ──
        /// <summary>디자인 좌표(왼쪽 위 원점) 상자를 그 모서리 기준으로 놓음. TopLeft 면 왼쪽·위에서, BottomRight 면 오른쪽·아래에서 잰 값</summary>
        public static RectTransform Place(RectTransform rt, Corner corner, float x, float y, float w, float h)
        {
            Vector2 a = CornerAnchor(corner);
            rt.anchorMin = rt.anchorMax = rt.pivot = a;
            rt.sizeDelta = new Vector2(Px(w), Px(h));
            float sx = a.x < 0.25f ? 1f : a.x > 0.75f ? -1f : 1f;
            float sy = a.y > 0.75f ? -1f : 1f;
            rt.anchoredPosition = new Vector2(Px(x) * sx, Px(y) * sy);
            return rt;
        }
        public static RectTransform TopLeft(RectTransform rt, float x, float y, float w, float h) => Place(rt, Corner.TopLeft, x, y, w, h);
        public static RectTransform TopRight(RectTransform rt, float x, float y, float w, float h) => Place(rt, Corner.TopRight, x, y, w, h);
        public static RectTransform BottomLeft(RectTransform rt, float x, float y, float w, float h) => Place(rt, Corner.BottomLeft, x, y, w, h);

        /// <summary>피그마 프레임 안 상자(왼쪽 위 x, y, w, h) 그대로 놓음. 가로는 가운데 기준, 세로는 위 절반이면 위 기준 아래 절반이면 아래 기준</summary>
        public static RectTransform FromDesign(RectTransform rt, float x, float y, float w, float h)
        {
            bool upper = y + h * 0.5f < Design.y * 0.5f;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, upper ? 1f : 0f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(Px(w), Px(h));
            float cx = x + w * 0.5f - Design.x * 0.5f, cy = y + h * 0.5f;
            rt.anchoredPosition = new Vector2(Px(cx), upper ? -Px(cy) : Px(Design.y - cy));
            return rt;
        }

        /// <summary>부모 꽉 채움 (여백은 디자인 px, 왼 아래 오른 위)</summary>
        public static RectTransform Stretch(RectTransform rt, Vector4 marginDesign = default)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(Px(marginDesign.x), Px(marginDesign.y));
            rt.offsetMax = new Vector2(-Px(marginDesign.z), -Px(marginDesign.w));
            return rt;
        }

        /// <summary>rt 를 안전 영역에 맞춤. rt 는 캔버스 꽉 채우는 자리에 있어야 됨</summary>
        public static void FitSafeArea(RectTransform rt)
        {
            Rect s = SafeAreaPx; Vector2 size = ScreenSize;
            if (size.x <= 0f || size.y <= 0f) return;
            rt.anchorMin = new Vector2(s.xMin / size.x, s.yMin / size.y);
            rt.anchorMax = new Vector2(s.xMax / size.x, s.yMax / size.y);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        /// <summary>CanvasScaler 를 이 규칙대로 맞춤. 화면 바뀌면 다시 불러야 되는데 SafeAreaFitter 쓰면 알아서 함</summary>
        public static void Setup(CanvasScaler scaler)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = CanvasRef;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = MatchHeight(new Vector2(Screen.width, Screen.height)) ? 1f : 0f;
        }

        static Vector2 CornerAnchor(Corner c)
        {
            switch (c)
            {
                case Corner.TopLeft: return new Vector2(0f, 1f);
                case Corner.TopRight: return new Vector2(1f, 1f);
                case Corner.BottomLeft: return new Vector2(0f, 0f);
                case Corner.BottomRight: return new Vector2(1f, 0f);
                case Corner.Top: return new Vector2(0.5f, 1f);
                case Corner.Bottom: return new Vector2(0.5f, 0f);
                default: return new Vector2(0.5f, 0.5f);
            }
        }
    }

    public enum Corner { TopLeft, TopRight, BottomLeft, BottomRight, Top, Bottom, Center }

    /// <summary>compact 때 바꿀 값 묶음. 기본값은 Eternal 인게임 아래 칸 (칸 63 → 52, 판 22 내림, 얼굴 34 → 28)</summary>
    [Serializable]
    public class CompactRule
    {
        [Tooltip("위(가로면 옆) 안전 영역 밖 여백이 이 디자인 px 를 넘으면 compact")] public float thresholdDesign = 30f;
        public float slotHeight = 63f, slotHeightCompact = 52f;
        public float shiftDown = 0f, shiftDownCompact = 22f;
        public float iconSize = 34f, iconSizeCompact = 28f;

        public bool On => Layout.IsCompact(thresholdDesign);
        public float SlotHeight => On ? slotHeightCompact : slotHeight;
        public float ShiftDown => On ? shiftDownCompact : shiftDown;
        public float IconSize => On ? iconSizeCompact : iconSize;
        /// <summary>아무 값 한 쌍에 같은 규칙 씀</summary>
        public float Pick(float normal, float compactValue) => On ? compactValue : normal;
    }

    /// <summary>기종 하나. 화면 픽셀이랑 안전 영역 밖 여백 (픽셀, 세로 기준)</summary>
    [Serializable]
    public class Device
    {
        public string id, label;
        public int width, height;
        /// <summary>안전 영역 밖 여백 (픽셀). 위, 아래, 왼, 오른</summary>
        public float top, bottom, left, right;
        public string note;

        public Device(string id, string label, int width, int height, float top, float bottom, float left = 0f, float right = 0f, string note = "")
        {
            this.id = id; this.label = label; this.width = width; this.height = height;
            this.top = top; this.bottom = bottom; this.left = left; this.right = right; this.note = note;
        }

        public Vector2 Size => new Vector2(width, height);
        /// <summary>안전 영역 (픽셀, 왼쪽 아래 원점)</summary>
        public Rect SafeRect => new Rect(left, bottom, width - left - right, height - top - bottom);
        /// <summary>화면 비율 (긴 변 / 짧은 변)</summary>
        public float Aspect => Mathf.Max(width, height) / (float)Mathf.Max(1, Mathf.Min(width, height));
        /// <summary>캔버스 배율 (화면 픽셀 / 캔버스 단위)</summary>
        public float ScaleFactor => Layout.MatchHeight(Size) ? height / Layout.CanvasRef.y : width / Layout.CanvasRef.x;
        /// <summary>적용 배율. 디자인 1px = 화면 몇 픽셀</summary>
        public float DesignScale => ScaleFactor * Layout.K;
        /// <summary>위(가로면 옆) 노치가 디자인 threshold px 넘는지</summary>
        public bool Compact(float thresholdDesign = 30f) => (width > height ? Mathf.Max(left, right) : top) / DesignScale > thresholdDesign;
        /// <summary>가로로 돌린 같은 기종 (노치 왼쪽, 홈 막대 아래)</summary>
        public Device Landscape(float homeBarPx = -1f) =>
            new Device(id + "_land", label + " (가로)", height, width, 0f, homeBarPx >= 0f ? homeBarPx : bottom * 0.6f, top, top, "가로 모드: 노치가 옆으로 간다 (양옆 같은 폭으로 비운다)");

        public override string ToString() =>
            $"{label} {width}×{height} ({Aspect:0.00}:1) 안전 밖 위{top} 아래{bottom} 왼{left} 오{right} · 배율 {DesignScale:0.000} · compact {Compact()}";
    }

    /// <summary>기종 표. Eternal 에서 시험·조정에 쓴 거 전부 + 안드로이드 주요 비율. 여백은 실기기 Screen.safeArea 픽셀 값 (iOS 는 pt × 배수)</summary>
    public static class Devices
    {
        public static readonly List<Device> All = new List<Device>
        {
            // 아이폰
            new Device("iphone_se", "iPhone SE (2·3세대)", 750, 1334, 40f, 0f, note: "16:9, 홈 단추, 상태 막대 20pt×2"),
            new Device("iphone_13mini", "iPhone 13 mini", 1080, 2340, 150f, 102f, note: "노치 50pt×3, 홈 막대 34pt×3"),
            new Device("iphone_14", "iPhone 13·14", 1170, 2532, 141f, 102f, note: "노치 47pt×3 (SmokeTest 기본 캡처 크기)"),
            new Device("iphone_15", "iPhone 15·16", 1179, 2556, 177f, 102f, note: "다이내믹 아일랜드 59pt×3 (인게임 조정 기준)"),
            new Device("iphone_16promax", "iPhone 16 Pro Max", 1320, 2868, 186f, 102f, note: "다이내믹 아일랜드 62pt×3"),
            // 아이패드
            new Device("ipad", "iPad Air·Pro 11", 1668, 2388, 48f, 40f, note: "10:7, 상태 막대 24pt×2, 홈 막대 20pt×2"),
            new Device("ipad_43", "iPad 4:3 (9.7)", 1536, 2048, 40f, 0f, note: "4:3, 홈 단추 (SmokeTest 아이패드 캡처)"),
            // 안드로이드 주요 비율
            new Device("android_16x9", "안드로이드 16:9 (1080p)", 1080, 1920, 0f, 0f, note: "SmokeTest 기본 크기, 상태 막대 밖 전체 화면"),
            new Device("android_small", "안드로이드 작은 16:9 (720p)", 720, 1280, 48f, 0f, note: "상태 막대 24dp×2"),
            new Device("android_large", "안드로이드 20:9 (펀치홀)", 1080, 2400, 84f, 0f, note: "갤럭시 S·A 류 펀치홀, 제스처 막대는 안전 영역 안"),
            new Device("android_195x9", "안드로이드 19.5:9", 1080, 2340, 80f, 0f, note: "19.5:9 펀치홀 (예: 갤럭시 S10e·픽셀 류)"),
            new Device("android_fold_inner", "안드로이드 폴더블 안쪽", 1812, 2176, 72f, 0f, note: "거의 정사각 (6:5) — 태블릿 규칙(높이 맞춤)"),
        };

        /// <summary>id 로 찾음 (없으면 null). 뒤에 _land 붙이면 가로 기종</summary>
        public static Device Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            bool land = id.EndsWith("_land");
            string key = land ? id.Substring(0, id.Length - 5) : id;
            var d = All.Find(x => x.id == key);
            return d == null ? null : land ? d.Landscape() : d;
        }
    }

    /// <summary>시험용 기종 흉내. 켜면 화면 크기, 안전 영역, compact 판단이 그 기종 값으로 됨. 실제 렌더 크기는 안 바뀜 (캡처는 RenderTexture 나 Game 창 크기로 맞춰야 됨)</summary>
    public static class Simulator
    {
        /// <summary>지금 흉내 중인 기종 (없으면 실제 화면)</summary>
        public static Device Active { get; private set; }
        /// <summary>실제 화면에서 여백만 더 좁힘 (픽셀). x 왼, y 아래, z 오른, w 위</summary>
        public static Vector4 ExtraInsetsPx;

        public static void Use(Device d) => Active = d;
        public static bool Use(string id) { Active = Devices.Find(id); return Active != null; }
        public static void UseInsets(float topPx, float bottomPx, float leftPx = 0f, float rightPx = 0f) => ExtraInsetsPx = new Vector4(leftPx, bottomPx, rightPx, topPx);
        public static void Clear() { Active = null; ExtraInsetsPx = Vector4.zero; }

        /// <summary>using 안에서만 흉내 냄. using (Simulator.Scope("iphone_15")) { ... }</summary>
        public static IDisposable Scope(string id)
        {
            var prev = Active;
            Use(id);
            return new Restore(() => Active = prev);
        }

        sealed class Restore : IDisposable
        {
            readonly Action undo;
            public Restore(Action undo) { this.undo = undo; }
            public void Dispose() => undo();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Clear();

        /// <summary>전 기종 배율, compact 로그로 찍음 (확인용)</summary>
        public static string Report()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"[Responsive] 디자인 {Layout.Design.x}×{Layout.Design.y} · 캔버스 기준 {Layout.CanvasRef.x}×{Layout.CanvasRef.y} · K {Layout.K:0.0000}");
            foreach (var d in Devices.All) sb.AppendLine(d.ToString());
            return sb.ToString();
        }
    }

    /// <summary>캔버스 꽉 채우는 자식에 붙이면 매 프레임 안전 영역 맞추고 CanvasScaler 도 맞춤. 화면 돌리거나 크기 바뀌면 Changed 알림</summary>
    [RequireComponent(typeof(RectTransform))]
    public class SafeAreaFitter : MonoBehaviour
    {
        public static event Action Changed;
        Rect lastSafe; Vector2 lastSize; Device lastSim;
        CanvasScaler scaler;

        void Awake() => scaler = GetComponentInParent<CanvasScaler>();

        void LateUpdate()
        {
            if (scaler != null) Layout.Setup(scaler);
            Rect safe = Layout.SafeAreaPx; Vector2 size = Layout.ScreenSize;
            if (safe == lastSafe && size == lastSize && lastSim == Simulator.Active) return;
            lastSafe = safe; lastSize = size; lastSim = Simulator.Active;
            Layout.FitSafeArea((RectTransform)transform);
            Changed?.Invoke();
        }

        /// <summary>캔버스 + 안전 영역 자리 한 번에 만듦. 안전 영역 자리를 돌려줌</summary>
        public static RectTransform CreateCanvas(string name = "ResponsiveCanvas")
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            Layout.Setup(go.GetComponent<CanvasScaler>());
            var safe = new GameObject("SafeArea", typeof(RectTransform));
            safe.transform.SetParent(go.transform, false);
            var rt = (RectTransform)safe.transform;
            Layout.Stretch(rt);
            safe.AddComponent<SafeAreaFitter>();
            return rt;
        }
    }
}
