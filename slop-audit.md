# SlashHitEffect 코드 정리 검토

검토 범위는 Assets/Key/05.VFX/SlashHitEffect.cs와 연관 셰이더다. 앞선 Editor 제거 변경은 아직 커밋되지 않은 상태이며 별도 변경으로 취급한다.

## 적용할 기존 규칙

- 기존 변수명과 직렬화 필드, 공개 재생 API를 유지한다.
- 코드 주석을 추가하지 않는다. 기존 Unity C# 작업 규칙에 따라 스킬의 주석 추가 단계는 적용하지 않는다.
- 현재 이펙트 모양, 타이밍, 무작위 시드와 입자 설정을 유지한다.

## T1

없음. 이 파일에는 미사용 import, 디버그 로그, 불필요한 설명 주석이 없다. PlayAt은 앞선 사용자 요청에서 유지한 공개 재생 API이므로 호출자가 현재 없다는 이유로 제거하지 않는다.

## T2

### 1. 중복된 MaterialPropertyBlock 초기화

- 위치: Assets/Key/05.VFX/SlashHitEffect.cs, UpdateVisuals 첫 줄.
- 근거: Awake에서 _block을 생성한다. 편집 미리보기와 그 호출부는 직전 작업에서 삭제됐다. 남은 UpdateVisuals 호출은 Play와 Update다.
- 적용: Awake의 `_block = new MaterialPropertyBlock();` 한 줄을 제거하고 UpdateVisuals의 지연 초기화만 사용한다.
- 이유: 공개 메서드 PlayAt이 비활성 오브젝트에서 Awake 전에 호출될 가능성을 보존해야 하므로 UpdateVisuals의 초기화는 유지한다. Stop은 _block을 사용하지 않는다.

### 2. 같은 진행도를 여러 번 제한하는 표현

- 위치: Assets/Key/05.VFX/SlashHitEffect.cs, UpdateVisuals의 flashProgress와 ringProgress 처리.
- 제안: 각 진행도를 선언할 때 Mathf.Clamp01을 한 번 적용하고, 크기와 투명도 계산에서 같은 진행도를 사용한다.
- 보존 근거: 표시 조건의 hitTime >= 0과 progress < 1을 유지한다. 표시되는 구간에서 셰이더에 전달하는 진행도, 크기와 투명도 값은 동일하다.
- 변경 예: `float flashProgress = Mathf.Clamp01(hitTime / 0.16f);` 이후 Lerp와 Pow에서 flashProgress 직접 사용. ringProgress에도 같은 변경.

## T3

제안 없음. SetSurface는 네 효과에서 재사용하는 공통 속성 전달 코드이며, 별도 설정 클래스나 범용 이펙트 계층을 추가할 필요가 없다.

## 검증 상태와 적용 조건

- 기존 단독 컴파일 명령: Unity 6000.6.3f1에 포함된 C# 컴파일러와 Library/SlashHitNoEditorCheck/compile.rsp.
- 저장소의 사용자 작성 자동 테스트, 테스트 실행 명령, 플레이어 빌드 실행 메서드는 발견하지 못했다. Unity Test Framework 패키지의 설치만으로 프로젝트 테스트가 존재한다고 판단하지 않는다.
- 사용자가 이번 두 변경에 한해 자동 테스트와 자동 커밋 절차 대신 파일 수정과 컴파일 확인으로 진행하도록 승인했다.
- 적용 절차: 코드 파일만 수정하고 단독 컴파일로 확인한다. 커밋은 생성하지 않는다.

T2 두 건을 적용했다. 검증 결과는 slop-applied.md에 기록한다.
