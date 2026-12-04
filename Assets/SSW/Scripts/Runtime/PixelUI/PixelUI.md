# PixelUI 사용 안내 (UIOS 98 UI 키트)

네임스페이스는 `SSW.PixelUI` 하나다. 모든 화면은 코드로 만든다. 이 문서와 공개 API만 보고 2단계(부팅·바탕화면·설정 창)를 구현할 수 있도록 정리했다.

## 1. 준비 (Unity 안에서 한 번)

1. 메뉴 `SSW/Build/Pixel Fonts` → `SSW.EditorTools.Art.PixelFontBuilder.Build()`
   - `Assets/SSW/Art/Fonts/Galmuri/`에 `Galmuri11 Pixel.asset`, `Galmuri11-Bold Pixel.asset`, `Galmuri9 Pixel.asset`, `Galmuri7 Pixel.asset` 생성(RASTER_HINTED, 동적, 1024 아틀라스, Point 필터). 다시 실행하면 설정이 같을 때는 필터만 확인하고, 다르면 같은 GUID를 유지한 채 내용을 교체한다.
2. 메뉴 `SSW/Build/Pixel Theme` → `SSW.EditorTools.PixelUI.PixelThemeBuilder.Build()`
   - `Assets/SSW/Data/PixelTheme.asset`을 만들거나 갱신한다. 빠진 파일은 Console에 경로 목록으로 오류를 남긴다.
3. 스프라이트 임포트는 자동이다. `Assets/SSW/Art/**.png`는 같은 폴더 `SpriteImport.json`(명세 §5)을 읽어 PPU 16, Point, 압축 없음, 밉맵 없음, border, pivot을 적용한다. JSON이 바뀌면 그 폴더 PNG를 다시 임포트한다.

## 2. 좌표 규칙

- 캔버스 1유닛 = 아트 1픽셀. 기준 640×360, 화면비에 따라 가상 해상도 폭/높이가 바뀐다(`PixelScreen.VirtualSize`, 짝수).
- **모든 배치는 부모의 좌상단 기준 정수 좌표, y는 아래로 증가**한다. 크기와 위치는 `RectInt(x, y, w, h)`로 넘긴다.
- 직접 노드를 만들 때는 `PixelNode.Create(name, parent)` + `PixelNode.Place(rect, x, y, w, h)` / `Stretch(rect, l, t, r, b)` / `StretchTop` / `StretchBottom` / `PlaceTopRight` / `PlaceBottomLeft` / `PlaceBottomRight`를 쓴다. 중앙 정렬 앵커(0.5)는 반 픽셀을 만들 수 있으니 쓰지 않는다.
- 텍스트 높이: 12px 글꼴(Regular/Bold)의 줄 높이는 16, 10px(Small)는 13, 8px(Tiny)는 11이다(`PixelText.Metrics(font, size).LineHeight`).
- 레이어 순서(아래→위): `Background, Desktop, Windows, Taskbar, Popups, Modal, Overlay, Transition, Cursor`. `ui.Layer(PixelLayer.Desktop)` 또는 `ui.Build(PixelLayer.Desktop)`.

## 3. 부트스트랩

```csharp
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

public sealed class TitleBoot : MonoBehaviour
{
    [SerializeField] private PixelTheme theme;

    private PixelUi ui;

    public void Init(IUiSoundPlayer sound)
    {
        PixelScreen screen = PixelScreen.Create(PixelScreenMode.UpscaleCamera, transform);
        ui = PixelUi.Create(screen, theme, sound);
    }
}
```

- `PixelScreen`이 카메라(PixelPerfectCamera, assetsPPU 16, 640×360, UpscaleRenderTexture), Screen Space - Camera 캔버스(ConstantPixelSize, scaleFactor = 정수 배율, referencePPU 16), EventSystem + InputSystemUIInputModule(포인터 동작만 바인딩)을 만든다. **씬에 다른 EventSystem이나 메인 카메라를 두지 않는다.**
- 업스케일 RT에 문제가 있으면 `PixelScreenMode.OverlayFallback`(Screen Space - Overlay, 정수 배율, 남는 부분은 가운데 정렬)으로 바꾼다. 나머지 코드는 그대로 동작한다.
- 화면 크기 변화: `screen.MetricsChanged += m => ...` (`m.Scale`, `m.VirtualSize`).
- 소리가 아직 없으면 `new SilentUiSoundPlayer()`를 넘긴다.
- `PixelUi`가 가진 것: `Screen, Kit, Theme, Sound, Tweens, Cursor, Keys, Tooltips, Windows, Menus, MessageBoxes, Balloons, Transition, Crt`.

## 4. 창 열기와 컨트롤

```csharp
OsWindowSpec spec = new OsWindowSpec
{
    Title = "UIOS에 로그온",
    Icon = ui.Theme.Icon(PixelIcons.Keys, PixelIconSize.Small),
    ClientSize = new Vector2Int(300, 110),
    Buttons = TitleBarButtons.HelpClose,
    Modal = false
};

OsWindow window = ui.Windows.Create(spec);
PixelBuilder b = ui.Build(window);
b.Icon(8, 8, PixelIcons.Keys);
b.Label(new RectInt(52, 10, 240, 16), "UIOS에 로그온하려면 암호를 입력하십시오.");
b.Label(new RectInt(52, 36, 70, 20), "사용자 이름(&U):", vertical: PixelTextVertical.Middle);
PixelTextField user = b.TextField(new RectInt(126, 36, 160, PixelTextField.PreferredHeight), System.Environment.UserName);
b.Label(new RectInt(52, 60, 70, 20), "암호(&P):", vertical: PixelTextVertical.Middle);
PixelTextField password = b.TextField(new RectInt(126, 60, 160, 20), "", new PixelTextFieldOptions { Password = true, CharacterLimit = 16 });
PixelButton ok = b.Button(new RectInt(134, 86, 72, 22), "확인", OnLogon);
PixelButton cancel = b.Button(new RectInt(214, 86, 72, 22), "취소", window.Close);
window.DefaultButton = ok;
window.CancelButton = cancel;
b.Focus(password);
ui.Windows.Show(window, zoomFrom: iconRect);
```

- `Create`는 숨긴 상태로 만든다. 내용을 채운 뒤 `Show(window, RectInt? zoomFrom)`. 한 번에 하려면 `ui.Windows.Open(spec, w => { ... }, zoomFrom)`.
- 창 크기는 `ClientSize` + 테두리(`OsWindowMetrics.FrameSize`). 클라이언트 좌표 (0,0)은 `window.Client`의 좌상단.
- `Position`을 비우면 작업 영역 가운데. 드래그는 제목 표시줄만, 작업 영역 안으로 고정된다.
- 창 메서드: `Activate()`, `MoveTo(Vector2Int)`, `RequestClose()`(X 버튼과 같음), `Close()`, `Minimize()`, `Restore()`, `ToggleMaximize()`, `Shake()`, `FlashTitle()`, `SetTitle(string)`.
- 창 이벤트: `Opened`(줌 끝나고 보일 때), `Activated`, `Deactivated`, `Minimized`, `Restored`, `CloseRequested`, `Closed`, `HelpRequested`.
- `OsWindowSpec.CloseOnRequest = false`이면 X 버튼/Esc는 `CloseRequested`만 알린다(직접 `Close()` 호출).
- `Modal = true`이면 다른 곳 클릭 시 Deny 소리 + 제목 깜빡임 + 흔들림(`DenyFeedback`로 조절). `OpenSound`로 열릴 때 소리를 바꾸거나 `null`로 끈다.

### 컨트롤 목록 (`PixelBuilder`)

| 메서드 | 반환 | 비고 |
|---|---|---|
| `Label(box, text, font, align, vertical)` / `Label(box, text, style, parseMnemonics)` | `PixelLabel` | `&`로 밑줄 단축키. 레이블 단축키는 **다음에 만드는 포커스 컨트롤**로 이동한다. 가운데 정렬도 정수 픽셀로 계산한다. `SetText`, `SetColor`, `SetEmbossed`, `TextWidth`, `TextHeight` |
| `Image(box, sprite)`, `Icon(x, y, name, size)`, `Fill(box, color)`, `Tiled(box, sprite, color)` | `Image` | 아이콘 이름은 `PixelIcons` 상수 |
| `Panel(box, PixelPanel.Raised/Sunken/SunkenFace/ThinSunken/Window/Group/Tooltip/Menu/Taskbar)` | `Image` | 9-slice 판 |
| `Separator(x, y, length, vertical)` | `Image` | 식각선 2px |
| `Button(box, text, onClick, icon, font)` / `Button(box, text, onClick, PixelButtonOptions)` | `PixelButton` | 98 버튼(호버/눌림 1px 이동/기본/비활성/포커스 점선). Click 소리. `IsDefault`, `IsLatched`(눌린 채 유지: 시작 버튼·작업 버튼), `Activate()`, `SetText`, `SetIcon`, `SetSkin`, `Clicked`, `ClickSound` |
| `Checkbox(box, text, isOn, onChanged)` | `PixelCheckbox` | `SetIsOn(value, notify)`, `ValueChanged`, Toggle 소리 |
| `RadioGroup(onChanged)` + `Radio(group, box, text)` | `PixelRadioGroup`, `PixelRadioButton` | `group.Select(index, notify)`, 방향키로 그룹 안 이동 |
| `Slider(box, min, max, value, onChanged, tickEvery)` | `PixelSlider` | 높이 `PixelSlider.PreferredHeight`(26). 단계마다 SliderTick 소리. `SetValue`, `Value`, `Normalized` |
| `TextField(box, text, options, onSubmit)` | `PixelTextField` | 높이 20. `PixelTextFieldOptions { Password, CharacterLimit, Placeholder, ReadOnly }`. 입력마다 KeyPress 소리. `Text`, `Interactable`, `Submitted`, `ValueChanged`, `Input`(TMP_InputField) |
| `Tabs(box, "소리(&S)", "화면", "게임")` | `PixelTabControl` | 탭 머리 높이 19. `GetPage(i)`에 `b.In(tabs.GetPage(i))`로 내용을 넣는다. `SelectTab(i)`, `SelectionChanged` |
| `GroupBox(box, title)` | `PixelGroupBox` | `Content`(안쪽 여백 8, 위 20)에 `b.In(group.Content)` |
| `ProgressBar(box)` | `PixelProgressBar` | 높이 16 권장. `SetValue(0..1)` → 98식 블록 |
| `ScrollText(box, text)` | `PixelScrollText` | 메모장용(흰 sunken + 세로 스크롤바, 휠 3줄). `SetText`, `ScrollTo`, `ScrollBy` |
| `WithTooltip(component, text)` | 같은 컴포넌트 | 0.5초 뒤 커서 아래 노란 툴팁 |
| `WithCursor(component, shape)` | 같은 컴포넌트 | 마우스가 올라가면 커서 모양 변경 |
| `In(rect)` | `PixelBuilder` | 같은 포커스 범위에서 부모만 바꾼다 |
| `Focus(focusable)` | | 창이 활성화될 때 처음 포커스 |

창이 아닌 곳(바탕화면, 작업 표시줄)은 `ui.Build(PixelLayer.Taskbar)`처럼 포커스 범위 없이 만든다. 작업 표시줄 버튼은 `PixelButtonOptions.Task(theme, icon)`(왼쪽 정렬, 디더 눌림), 시작 버튼은 `PixelButtonOptions.Push(theme, theme.Brand.StartLogo, PixelFontStyle.Bold)`.

## 5. 키보드

- `PixelKeyboard`(=`ui.Keys`)가 매 프레임 맨 위 핸들러 하나에만 키를 준다. 기본 핸들러는 `WindowManager`(활성 창의 `PixelFocusScope`), 팝업 메뉴가 열리면 메뉴가 위에 올라간다.
- 창 안: Tab/Shift+Tab 포커스 이동, 방향키(라디오·슬라이더·탭은 자체 처리, 그 외 포커스 이동), Enter(포커스된 버튼, 아니면 `DefaultButton`), Space(포커스 컨트롤 누름, `ui.Windows.SpacePressesControls`가 false면 무시. Space가 점프인 전투 화면에서 끈다), Esc(`CancelButton`, 없으면 X 버튼 동작), 영문/숫자 단축키(텍스트 입력 중에는 Alt+키).
- `ui.Windows.IsControlUnder(screenPosition)`은 포인터 아래 맨 위 UI가 누르기·클릭·끌기를 받는 컨트롤(제목 표시줄, 아이콘, 버튼 등)인지 알려 준다. 전투 화면은 이것으로 빈 곳 클릭만 공격으로 받는다.
- 창이 없는 화면(BIOS 스킵 등)의 전역 키는 `IPixelKeyHandler`를 구현해 `ui.Keys.Push(handler)` / `Remove(handler)`. 창보다 아래에 두려면 `PushBase`.

## 6. 메시지 상자

```csharp
ui.MessageBoxes.Show(
    "UIOS 종료",
    "UIOS를 종료하시겠습니까?",
    MessageBoxIcon.Question,
    MessageBoxButtons.YesNo,
    result =>
    {
        if (result == MessageBoxResult.Yes)
        {
            BeginShutdown();
        }
    },
    defaultButton: 1);
```

- 아이콘: `Error, Warning, Info, Question, None`. 버튼: `Ok, OkCancel, YesNo, YesNoCancel`. 결과: `Ok, Cancel, Yes, No`.
- 항상 모달. 줌(기본은 창 가운데에서, `zoomFrom`으로 출발점 지정) → 보이면 아이콘 바운스. 소리는 Error/Warning/Notify.
- 본문 줄바꿈은 `\n`으로 직접 넣는다(자동 줄바꿈 없음). `&`는 그대로 표시된다.
- `YesNo`는 X 버튼과 Esc가 없다(98과 같음). Cancel이 있으면 X/Esc = Cancel, `Ok`만 있으면 X/Esc = Ok.
- 반환된 `OsWindow`로 `Shake()` 등을 더 호출할 수 있다.

## 7. 팝업 메뉴 (시작 메뉴 포함)

```csharp
bool hasSave = saveStore.Exists();
PopupMenuItem[] items =
{
    PopupMenuItem.Command("새로 시작(&N)", StartNew, ui.Theme.Icon(PixelIcons.NewGame, PixelIconSize.Large)),
    PopupMenuItem.Command("이어하기(&C)", Continue, ui.Theme.Icon(PixelIcons.Continue, PixelIconSize.Large), hasSave),
    PopupMenuItem.Command("설정(&S)", OpenSettings, ui.Theme.Icon(PixelIcons.Settings, PixelIconSize.Large)),
    PopupMenuItem.Command("기록 지우기(&D)", EraseSave, ui.Theme.Icon(PixelIcons.Erase, PixelIconSize.Large), hasSave),
    PopupMenuItem.Separator(),
    PopupMenuItem.Command("종료(&U)...", AskShutdown, ui.Theme.Icon(PixelIcons.Shutdown, PixelIconSize.Large))
};

PopupMenuOptions options = new PopupMenuOptions { IconSize = PixelIconSize.Large, BannerWidth = 21, MinWidth = 160 };
startButton.IsLatched = true;
PixelPopupMenu menu = ui.Menus.OpenAbove(items, startButtonRect, options, () => startButton.IsLatched = false);
PixelNode.CreateStretchedImage("BannerBackground", menu.Banner, ui.Theme.Brand.StartMenuBannerBackground, Color.white);
```

- 여는 방법: `OpenAt(items, point)`(우클릭 메뉴), `OpenAbove(items, anchorRect)`(시작 메뉴, 위로 열리며 아래→위로 미끄러짐), `OpenBelow(items, anchorRect)`(메뉴 막대). 화면 밖으로 나가면 반대쪽으로 뒤집힌다.
- 항목: `Command(text, action, icon, enabled)`, `Submenu(text, children, icon, enabled)`, `Separator()`. `Checked = true`면 아이콘 자리에 체크 표시.
- 98 동작: 호버/키보드 남색 강조, 비활성 항목은 회색 음각(선택 시 Deny 소리), 하위 메뉴는 0.3초 호버 또는 →/Enter, ←/Esc로 닫기, 영문 단축키(같은 글자가 여럿이면 순환), 바깥 클릭 시 닫힘(클릭은 소비됨).
- 열림 애니메이션은 `RevealDuration`(0.14초)·`RevealSteps`(7단계) 픽셀 계단. 소리: MenuOpen, 실행 Select, 취소 MenuClose.
- `menu.Banner`는 `BannerWidth > 0`일 때 왼쪽 세로 띠 영역(RectTransform). `menu.Bounds`, `ui.Menus.IsOpen`, `ui.Menus.CloseAll()`.
- 큰 아이콘 메뉴의 항목 높이는 36, 작은 아이콘은 18(`ItemHeight`로 변경).

## 8. 화면 전환

```csharp
ui.Cursor.Push(PixelCursorShape.Busy);
ui.Transition.FadeOut(0.6f, Color.black, () => LoadDesktop());
ui.Transition.FadeIn(0.5f);
yield return ui.Transition.FadeOutRoutine(0.6f, Color.black);
ui.Transition.Cover(Color.black);
ui.Transition.Clear();
```

- 4×4 Bayer 디더(`dither_fade_00..16`)를 타일로 깔고 마스크로 색을 칠한다. 색은 자유. 레벨은 `SetLevel(0..16)`, `FadeTo(level, seconds, onComplete)`.
- 덮여 있는 동안 입력을 막는다.

## 9. 커서

```csharp
PixelCursorRequest busy = ui.Cursor.Push(PixelCursorShape.Busy);
busy.Release();
ui.Build(window).WithCursor(linkLabel, PixelCursorShape.Hand);
```

- OS 커서를 숨기고 픽셀 커서를 그린다(핫스팟 = 스프라이트 pivot). 모양: `Arrow, Hand, Text, Move, Busy(애니), Working(애니)`.
- 우선순위: `Push`한 모양(마지막이 우선) > 호버 영역(`PixelCursorRegion`, 중첩 가능) > Arrow. 텍스트 입력칸은 자동으로 Text.
- 현재 위치: `ui.Cursor.Position`(가상 픽셀, 좌상단 기준).

## 10. 트윈

```csharp
PixelTweenHandle handle = ui.Tweens.Move(rect, new Vector2Int(0, 360), new Vector2Int(0, 332), new PixelTweenSettings(0.25f, PixelEase.OutCubic).WithSteps(7));
ui.Tweens.Pixels(0, 48, new PixelTweenSettings(0.4f, PixelEase.OutBounce), y => PixelNode.Move(icon, new Vector2Int(x, y)), null, icon);
ui.Tweens.Delay(0.2f, ShowNextIcon, owner: this);
handle.Cancel();
handle.Finish();
yield return handle.Wait();
```

- 시간은 `unscaledDeltaTime`. 이징: `Linear, In/Out/InOut Quad·Cubic·Sine, InBack, OutBack, OutBounce`.
- `WithSteps(n)`은 값을 n단계로 끊는다(98식 계단). `WithLoop(PixelTweenLoop.PingPong)`, `WithDelay(s)`.
- `owner`(UnityEngine.Object)가 파괴되면 콜백 없이 자동 취소된다. `ui.Tweens.CancelAll(owner)`.
- 위치 값은 항상 정수로 반올림해서 적용한다(`Move`, `Offset`, `Pixels`).

## 11. 작업 표시줄 연동

```csharp
ui.Windows.SetWorkAreaInsets(0, 0, 0, 28);
ui.Windows.WindowOpened += AddTaskButton;
ui.Windows.WindowClosed += RemoveTaskButton;
ui.Windows.ActiveWindowChanged += RefreshTaskButtons;
ui.Windows.MinimizeTargetProvider = window => TaskButtonRect(window);
taskButton.Clicked += () => ui.Windows.ToggleFromTaskbar(window);
```

- `WindowMinimized`, `WindowRestored` 이벤트도 있다. 최소화/복원은 작업 표시줄 버튼 사각형으로 줌 애니메이션한다.
- 창은 작업 영역(`WorkArea`) 안으로만 움직이며 해상도가 바뀌면 다시 맞춰진다.
- 바탕화면(Desktop/Background 레이어)을 클릭하면 활성 창이 비활성 표시로 바뀐다.

## 12. 툴팁·말풍선·CRT

```csharp
PixelBalloon balloon = ui.Balloons.Show(startButtonTop, "UIOS 98", "여기를 눌러 시작하십시오.");
balloon.Clicked += OpenStartMenu;
balloon.Closed += () => balloonShown = false;
ui.Tooltips.Attach(trayClock.gameObject, "2026년 11월 23일 월요일");
ui.Crt.SetVisible(settings.CrtFilter);
```

- 말풍선은 꼬리 끝이 `tip` 좌표를 가리키고(꼬리 왼쪽 아래), 위아래로 3px 통통 튄다. 본문/닫기 클릭 시 닫힌다. `PointAt(tip)`으로 다시 위치.
- CRT는 별도 Overlay 캔버스(실제 해상도, 정렬 30000)에 스캔라인 + 비네트 + 미세 깜빡임.

## 13. 주의

- 모든 텍스트는 TMP 비트맵 폰트이며 `richText`를 끈다. `&`는 단축키 표기이므로 문자 그대로 쓰려면 `&&` 또는 `parseMnemonics: false`.
- 크기가 홀수인 상자 안 가운데 정렬은 왼쪽으로 내림한다.
- 런타임에 `PixelTheme`를 수정하지 않는다(공유 설정).
- 창·위젯은 `Destroy`로 지워도 되지만 창은 `Close()`를 써야 관리자 목록과 이벤트가 정리된다.
