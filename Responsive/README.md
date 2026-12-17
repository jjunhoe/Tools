# Responsive

기종별 반응형 UI 도우미. 그냥 Assets 아래 아무 데나 Responsive.cs 넣으면 됨. UnityEngine, uGUI 말고 다른 코드 안 씀

## 쓰는 법

```csharp
using Responsive;
var safe = SafeAreaFitter.CreateCanvas();     // 캔버스 + 안전 영역 자리. 노치, 홈 막대, 가로 모드 알아서 함
Layout.TopLeft(myRect, 21, 90, 40, 40);       // 피그마 좌표 그대로 넣으면 됨
float gap = Layout.Px(12);                    // 디자인 px → 캔버스 단위
float h = Layout.Pick(63, 52);                // 노치 기종이면 52, 아니면 63
using (Simulator.Scope("iphone_15")) { }      // 시험할 때 이 안에서는 iPhone 15 값으로 계산됨
```

PxX, PxY 는 캔버스 너비·높이에 비례해서 늘림. 넓은 화면에서 위치 벌릴 때 쓰면 됨
compact 는 위(가로면 옆) 여백이 디자인 30px 넘으면 켜짐. 값 묶음은 CompactRule
Debug.Log(Simulator.Report()) 하면 전 기종 배율이랑 compact 찍힘

## 기종 추가

Devices.All 에 한 줄 넣으면 끝. 여백은 그 기기 Screen.safeArea 픽셀 값 (iOS 는 pt × 배수)

```csharp
new Device("iphone_17", "iPhone 17", 1206, 2622, 186f, 102f, note: "다이내믹 아일랜드 62pt×3"),
```

순서는 id, 이름, 너비, 높이, 위, 아래, (왼, 오른). 가로는 id 뒤에 _land 붙이면 알아서 만들어짐

## 기준 해상도 바꾸기

UI 만들기 전에 한 번 부르면 됨. 기본은 디자인 393×852, 캔버스 1080×1920 (K 2.748)

```csharp
Layout.Configure(new Vector2(375, 812), new Vector2(1125, 2436));
```

## 기종 표 (기본 기준값)

| id | 해상도 | 비율 | 안전 영역 밖(px) | 맞춤 | 배율(디자인 1px = 화면 px) | 위 여백(디자인 px) | compact |
|---|---|---|---|---|---|---|---|
| iphone_se | 750×1334 | 1.78 | 위 40 · 아래 0 | 너비 | 1.908 | 21.0 | 아니오 |
| iphone_13mini | 1080×2340 | 2.17 | 위 150 · 아래 102 | 너비 | 2.748 | 54.6 | 예 |
| iphone_14 | 1170×2532 | 2.16 | 위 141 · 아래 102 | 너비 | 2.977 | 47.4 | 예 |
| iphone_15 | 1179×2556 | 2.17 | 위 177 · 아래 102 | 너비 | 3.000 | 59.0 | 예 |
| iphone_16promax | 1320×2868 | 2.17 | 위 186 · 아래 102 | 너비 | 3.359 | 55.4 | 예 |
| ipad | 1668×2388 | 1.43 | 위 48 · 아래 40 | 높이 | 3.418 | 14.0 | 아니오 |
| ipad_43 | 1536×2048 | 1.33 | 위 40 · 아래 0 | 높이 | 2.931 | 13.6 | 아니오 |
| android_16x9 | 1080×1920 | 1.78 | 위 0 · 아래 0 | 너비 | 2.748 | 0.0 | 아니오 |
| android_small | 720×1280 | 1.78 | 위 48 · 아래 0 | 너비 | 1.832 | 26.2 | 아니오 |
| android_large | 1080×2400 | 2.22 | 위 84 · 아래 0 | 너비 | 2.748 | 30.6 | 예 |
| android_195x9 | 1080×2340 | 2.17 | 위 80 · 아래 0 | 너비 | 2.748 | 29.1 | 아니오 |
| android_fold_inner | 1812×2176 | 1.20 | 위 72 · 아래 0 | 높이 | 3.115 | 23.1 | 아니오 |
