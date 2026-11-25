# 베기 · 타격 이펙트

Unity 6000.6.3f1, URP 17.6.0, 2D Renderer에서 확인한 데모다.
`Assets/Key/01.Scenes/KeyTestScene.unity`의 `Slash Hit Demo`에 배치되어 있다. 위치는 `(2.7, 0, 0)`이다.

## 재생

- Play 모드에서는 1.25초 간격으로 자동 재생한다. Game 뷰에 포커스를 두고 Space 또는 왼쪽 클릭으로 다시 재생할 수 있다.
- 편집 모드에서는 `Slash Hit Demo`를 선택하고 Inspector의 `Preview Effect`를 누른다. `Stop Preview`로 멈춘다.
- `Preview Time` 슬라이더로 0~0.8초 사이를 확인할 수 있다.
- 다른 씬에서는 `SlashHitEffect.prefab`을 배치한다. 빛 번짐을 위해 카메라의 HDR, Post Processing과 Volume의 Bloom이 필요하다. 현재 테스트 씬의 기존 Bloom을 사용한다.
- 게임의 공격 애니메이션이나 명중 처리에서 `Play()` 또는 `PlayAt(position, angle)`을 호출한다. 직접 호출할 때는 `_autoPlay`를 끈다.
- 타격은 `_hitDelay` 뒤에 자동으로 발생하는 시각 연출이다. 실제 충돌 판정은 게임 쪽에서 처리한다.

## 구성

| 파일 | 역할 |
| --- | --- |
| SlashHitEffect.cs | 베기 진행, 잔상, 섬광, 링, 불꽃, 입력과 반복 재생 |
| SlashHit2D.shader | URP 2D용 가산 합성 셰이더. 메시 UV와 수식으로 모양을 표시 |
| Editor/SlashHitEffectEditor.cs | Inspector 미리보기, 에셋 생성 메뉴, 렌더 캡처 |
| SlashHitEffect.prefab | 렌더러와 파티클 참조가 연결된 재사용 프리팹 |
| Materials | 베기, 섬광, 링, 불꽃용 머티리얼 4개 |
| Meshes | 베기와 잔상 곡선 메시, 섬광과 링용 평면 메시 |

## Inspector 필드

| 필드 | 용도 / 기본값 |
| --- | --- |
| `_swingRoot` | 베기와 타격 연출의 부모인 Swing Transform. 연결 완료 |
| `_slash`, `_echo` | 주 베기와 잔상 MeshRenderer. 연결 완료 |
| `_flash`, `_ring` | 타격 섬광과 확산 링 MeshRenderer. 연결 완료 |
| `_sparks` | Hit Sparks ParticleSystem. 연결 완료 |
| `_hitOffset` | Swing 기준 타격 위치. `(1.55, 0.05, 0)` |
| `_slashColor` | HDR 베기 색상. 청록색 |
| `_impactColor` | HDR 타격 색상. 금색 |
| `_slashDuration` | 베기 지속 시간. `0.26`초 |
| `_hitDelay` | 재생 시작부터 타격 발생까지의 지연. `0.115`초 |
| `_repeatInterval` | 자동 재생 간격. `1.25`초 |
| `_autoPlay` | 자동 반복 재생. 기본 켜짐 |
| `_alternateDirection` | 재생할 때마다 베기의 상하 방향을 번갈아 표시. 기본 켜짐 |

렌더러는 Default Sorting Layer에서 Order 104~110을 사용한다. 불꽃은 XY 평면으로 방출되며 World 공간에서 시뮬레이션한다.

## 메서드

| 메서드 | 역할과 호출 시점 |
| --- | --- |
| `Play()` | 파티클을 비우고 베기를 시작한다. 자동 반복, 입력 또는 외부 코드에서 호출 |
| `PlayAt(Vector3 position, float angle)` | 월드 위치와 Z축 각도를 지정한 뒤 `Play()` 호출 |
| `Stop()` | 렌더러를 숨기고 파티클을 제거. Awake와 OnDisable에서도 호출 |
| `PreviewAt(float elapsed)` | 편집 전용. 지정 시간의 메시 상태와 파티클을 표시 |
| `Awake()` / `OnEnable()` | MaterialPropertyBlock 초기화, 상태 정리, 최초 자동 재생 예약 |
| `Update()` | 입력, 자동 반복, 진행 시간과 타격 발생을 처리 |
| `UpdateVisuals(float elapsed)` | 베기 UV 진행, 섬광 크기, 링 확산과 투명도를 계산 |
| `SetSurface(MeshRenderer target, float progress, float opacity, Color color, bool visible)` | MaterialPropertyBlock으로 렌더러별 색상과 진행 값을 전달 |
| `EmitHit()` | 타격 위치에서 32개 불꽃을 방출 |
| `SlashHitEffectEditor.OnInspectorGUI()` / `TickPreview()` | 미리보기 버튼과 시간 슬라이더, 편집 중 반복 재생 |
| `SlashHitEffectSetup.Build()` | `Tools > Key VFX > Create Slash Hit Demo`. 에셋을 생성하고 테스트 씬에 데모 배치. 이미 있으면 곡선 메시를 갱신 |
| `SlashHitEffectSetup.CapturePreview()` | `Tools > Key VFX > Capture Slash Hit Preview`. 0.06/0.14/0.24/0.42초 장면을 `Library/SlashHitPreview`에 저장 |

내부 상태 변수는 Inspector에 노출하지 않는다. `_block`은 렌더러 속성 전달, `_elapsed`는 재생 경과 시간, `_nextPlayTime`은 자동 반복 예약, `_hitPlayed`는 타격 중복 방지, `_sequence`는 번갈아 재생하는 방향에 사용한다. `_colorId`, `_progressId`, `_opacityId`는 셰이더 속성 ID다. Editor의 `_previewing`, `_previewStartedAt`, `_previewTime`은 편집 미리보기 상태이며 `_folder`, `_scenePath`는 생성 대상 경로다.

기존 스크립트의 변수와 메서드는 변경하거나 삭제하지 않았다. 참조 연결과 현재 씬 배치는 완료되어 있다.

## 검증

- Unity 컴파일 완료. 새 셰이더 메시지 0개.
- 베기, 섬광, 확산 링과 불꽃의 4개 시점 렌더 확인.
- Play 모드에서 정상 메시 경계, 최초 자동 타격, PlayAt 수동 타격, 다음 자동 반복의 파티클 발생 확인.
- 키보드가 없는 배치 실행에서는 기존 Dissolve.Update가 Keyboard.current 접근으로 예외를 발생시킨다. 검증 중에만 해당 컴포넌트를 비활성화하고 오류 일시정지를 해제했다. 기존 스크립트와 씬의 해당 컴포넌트 설정은 변경하지 않았다.
- 플레이어 빌드와 실제 키보드·마우스 입력 조작은 실행하지 않았다.
