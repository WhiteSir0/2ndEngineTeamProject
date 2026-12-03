# 베기 · 타격 이펙트

Unity 6000.6.3f1, URP 17.6.0, 2D Renderer에서 확인한 데모다.
`Assets/Key/01.Scenes/KeyTestScene.unity`의 `Slash Hit Effect`에 배치되어 있다. 위치는 `(2.7, 0, 0)`이다.

## 재생

- Play 모드에서는 1.25초 간격으로 자동 재생한다. Game 뷰에 포커스를 두고 Space 또는 왼쪽 클릭으로 다시 재생할 수 있다.
- 다른 씬에서는 `SlashHitEffect.prefab`을 배치한다. 빛 번짐을 위해 카메라의 HDR, Post Processing과 Volume의 Bloom이 필요하다. 현재 테스트 씬의 기존 Bloom을 사용한다.
- 게임의 공격 애니메이션이나 명중 처리에서 `Play()` 또는 `PlayAt(position, angle)`을 호출한다. 직접 호출할 때는 `_autoPlay`를 끈다.
- 타격은 `_hitDelay` 뒤에 자동으로 발생하는 시각 연출이다. 실제 충돌 판정은 게임 쪽에서 처리한다.

## 구성

| 파일 | 역할 |
| --- | --- |
| SlashHitEffect.cs | 베기 진행, 잔상, 섬광, 링, 불꽃, 입력과 반복 재생 |
| SlashHit2D.shader | URP 2D용 가산 합성 셰이더. 메시 UV와 수식으로 모양을 표시 |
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

## 불꽃 파티클 조절

Hierarchy에서 `Slash Hit Effect > Swing > Hit Sparks`를 선택하고 Particle System Inspector에서 조절한다. 다른 씬에서 프리팹 이름이 다르면 해당 프리팹의 Swing 아래 Hit Sparks를 선택한다.

| 위치 | 기본 설정 |
| --- | --- |
| Main > Start Lifetime | Random Between Two Constants, 0.18~0.55초 |
| Main > Start Speed | Random Between Two Constants, 2.8~8.5 |
| Main > Start Size | Random Between Two Constants, 0.025~0.065 |
| Main > Start Color | Random Color. 금색 약 75%, 청록색 약 25%의 고정 구간 그라디언트 |
| Main > Looping / Play On Awake | 끄기 / 끄기 |
| Emission > Rate over Time / Rate over Distance | 0 / 0 |
| Emission > Bursts | Time 0, Count 32, Cycles 1, Probability 1 |
| Shape | Circle, Radius 0.01, Arc 360도 |
| Color over Lifetime / Size over Lifetime | 투명도와 크기 감소 |
| Renderer | Stretched Billboard. Length Scale과 Speed Scale로 불꽃 길이 조절 |

스크립트는 타격 시점에 파티클 오브젝트를 `_hitOffset`의 월드 위치로 이동한 뒤 `Play()`만 호출한다. 개수, 속도, 수명, 크기, 색상과 Shape를 코드에서 덮어쓰지 않는다. Shape > Position은 타격 원점을 기준으로 추가 위치를 조절할 때 사용할 수 있다.

## 메서드

| 메서드 | 역할과 호출 시점 |
| --- | --- |
| `Play()` | 파티클을 비우고 베기를 시작한다. 자동 반복, 입력 또는 외부 코드에서 호출 |
| `PlayAt(Vector3 position, float angle)` | 월드 위치와 Z축 각도를 지정한 뒤 `Play()` 호출 |
| `Stop()` | 렌더러를 숨기고 파티클을 제거. Awake와 OnDisable에서도 호출 |
| `Awake()` / `OnEnable()` | 상태 정리, 최초 자동 재생 예약 |
| `Update()` | 입력, 자동 반복, 진행 시간과 타격 발생을 처리 |
| `UpdateVisuals(float elapsed)` | 베기 UV 진행, 섬광 크기, 링 확산과 투명도를 계산 |
| `SetSurface(MeshRenderer target, float progress, float opacity, Color color, bool visible)` | MaterialPropertyBlock으로 렌더러별 색상과 진행 값을 전달 |
| `EmitHit()` | 파티클 오브젝트를 타격 위치로 이동하고 Inspector 설정대로 재생 |

내부 상태 변수는 Inspector에 노출하지 않는다. `_block`은 렌더러 속성 전달, `_elapsed`는 재생 경과 시간, `_nextPlayTime`은 자동 반복 예약, `_hitPlayed`는 타격 중복 방지, `_sequence`는 번갈아 재생하는 방향에 사용한다. `_colorId`, `_progressId`, `_opacityId`는 셰이더 속성 ID다.

참조 연결과 현재 씬 배치는 완료되어 있다. 메시와 머티리얼은 저장된 에셋을 그대로 사용한다.

2026-11-17 변경에서 Editor 폴더와 전용 코드를 제거했다. 편집 미리보기용 `PreviewAt(float elapsed)`, `SlashHitEffectEditor`, `SlashHitEffectSetup`을 삭제했다. 해당 클래스의 `_previewing`, `_previewStartedAt`, `_previewTime`, `_folder`, `_scenePath`도 함께 제거했다. 게임 중 재생 메서드와 변수, 셰이더, 프리팹 및 메시·머티리얼은 유지한다. 추가된 변수와 Unity 설정은 없다.

## 검증

2026-11-17 불꽃 Inspector 설정 변경:

- EmitHit에서 EmitParams와 직접 방출 루프를 제거하고 Particle System의 Main, Emission Burst, Shape로 기존 설정을 옮겼다.
- Random, EmitParams 관련 지역 변수 random, position, i, angle, speed, emit을 제거했다. 새 변수나 메서드는 추가하지 않았다.
- Unity에 포함된 C# 컴파일러로 단독 컴파일 통과. 직렬화 참조 필드의 기존 CS0649 경고 6개는 동일하다.
- 프리팹의 Main 난수 범위, Random Color, Circle Shape, Time 0의 Burst 설정과 코드에서 개수·속도·수명·크기·색상을 덮어쓰지 않는 것을 확인했다.
- 현재 프로젝트가 다른 Unity 프로세스에 열려 잠금이 유지되고 있다. 별도 Unity 배치 검증은 종료 코드 1로 종료되어 임포트 성공으로 판단하지 않았다.
- 이번 변경의 Play 모드 동작과 플레이어 빌드는 별도로 실행하지 않았다.

2026-11-17 Editor 코드 제거 변경:

- Unity 6000.6.3f1에 포함된 C# 컴파일러와 UnityEngine/Input System 참조로 단독 컴파일 통과. UnityEditor DLL은 참조하지 않았다.
- 단독 컴파일에서 발생하는 CS0649 경고 6개는 Inspector 직렬화 참조 필드에 대한 경고이며, 프리팹의 해당 참조 6개가 연결되어 있음을 별도로 확인했다.
- 편집 미리보기 메서드와 공백을 제외하면 게임 재생 코드가 변경 전과 같음을 확인했다.
- 씬, 프리팹, 런타임 스크립트 GUID, 셰이더, 메시와 머티리얼의 변경이 없음을 확인했다.
- 이번 변경 후 Unity Play 모드와 플레이어 빌드는 실행하지 않았다.

아래는 이펙트 최초 구현 당시의 검증 기록이다. Editor 코드 제거 변경의 검증 결과는 별도로 구분한다.

- Unity 컴파일 완료. 새 셰이더 메시지 0개.
- 베기, 섬광, 확산 링과 불꽃의 4개 시점 렌더 확인.
- Play 모드에서 정상 메시 경계, 최초 자동 타격, PlayAt 수동 타격, 다음 자동 반복의 파티클 발생 확인.
- 키보드가 없는 배치 실행에서는 기존 Dissolve.Update가 Keyboard.current 접근으로 예외를 발생시킨다. 검증 중에만 해당 컴포넌트를 비활성화하고 오류 일시정지를 해제했다. 기존 스크립트와 씬의 해당 컴포넌트 설정은 변경하지 않았다.
- 플레이어 빌드와 실제 키보드·마우스 입력 조작은 실행하지 않았다.
