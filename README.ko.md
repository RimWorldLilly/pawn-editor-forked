# Lilly Pawn Editor

[English guide](README.md)

Lilly Pawn Editor는 RimWorld **1.7 전용** 폰 편집 모드입니다. 원본 Pawn Editor와 Segas Wolf의 Pawn Editor Forked를 바탕으로 유지보수하며, 시작 폰 생성 화면과 진행 중인 게임에서 폰의 다양한 데이터를 편집할 수 있습니다.

> **주의:** 원본 Pawn Editor 또는 Segas Wolf의 Pawn Editor Forked와 함께 실행하지 마세요. 같은 게임 시스템을 수정하므로 이 포크 하나만 사용해야 합니다.

[변경 기록](CHANGELOG.md) · [GitHub 저장소](https://github.com/RimWorldLilly/pawn-editor-forked) · [버그 제보](https://github.com/RimWorldLilly/pawn-editor-forked/issues)

**현재 버전: v3.5.9** — RimWorld 1.7용 런타임 어셈블리가 `1.7/Assemblies/PawnEditor.dll`에 포함되어 있습니다. RimWorld 1.5 및 1.6 빌드는 제거되었습니다.

---

## 주요 기능

- **폰 편집:** 시작 폰, 정착민, 방문자, 죄수, 동물 및 메카노이드를 편집합니다. 이름, 나이, 성별, 배경, 특성, 기술, 열정, 유전자, 건강, 욕구, 관계 및 기타 데이터를 탭별로 관리합니다.
- **청사진 저장 및 불러오기:** 폰 전체 또는 선택한 데이터를 초상화와 함께 저장하고 다른 설치 환경에서 불러옵니다. 설치되지 않은 모드나 DLC의 데이터는 가능한 범위에서 건너뛰며, 적용 과정에서 변경된 내용을 알립니다.
- **복제 및 무작위화:** 장비, 건강, 유전자, 관계, 능력 및 지원되는 모드 데이터를 포함해 폰을 복제합니다. 전체 폰을 다시 생성하지 않고 선택한 항목만 무작위화할 수 있으며, 지원되는 무작위화는 되돌릴 수 있습니다.
- **외모 편집:** 실시간 폰 미리보기에서 신체 유형, 머리, 헤어, 수염, 문신 및 외형 유전자를 선택합니다. 호환 모드의 외형 옵션도 지원합니다.
- **장비 관리:** 의류, 무기, 장비 및 소지품을 관리합니다. 장착 슬롯과 소지품 사이에서 아이템을 이동하고, 지원되는 아이템 속성을 수정할 수 있습니다.
- **세력 및 정착지 도구:** 플레이어 및 비플레이어 세력의 폰, 장비, 흩어진 전리품과 정착지를 확인하고 정착민을 청사진으로 저장합니다.
- **모드 호환성:** 많은 모드의 일반 폰 Def를 별도 연동 없이 표시합니다. 복잡한 시스템은 Humanoid Alien Races, Vanilla Skills Expanded, Vanilla Psycasts Expanded, Vanilla Aspirations Expanded, Facial Animations, Character Development, Life Lessons, Progression: Education, Trauma and Integrity, Gradient Hair, Anthrosonae, Mechanoid Upgrades, Bionic Modularity, Modular Modules 및 Tactical Groups 등의 지원 연동을 사용합니다. 해당 모드가 설치된 경우에만 연동 기능을 사용할 수 있습니다.

## 사용 방법

### 새 게임의 시작 폰 편집

시작 폰 설정 화면 아래의 **폰 편집기** 버튼을 누릅니다.

모드 설정의 **Override vanilla window**를 켜면 기본 시작 폰 편집 화면을 폰 편집기로 대체합니다. 끄면 바닐라 화면을 유지하고 별도 버튼으로 편집기를 엽니다.

### 게임 진행 중 폰 편집

게임을 불러온 다음 인게임 메뉴 최상단의 **폰 편집기 열기**를 선택합니다.

다음 경로에서도 열 수 있습니다.

- **옵션 > 모드 설정 > Pawn Editor**
- **옵션 > 조작**에서 지정한 편집기 단축키
- **개발자 모드 > Debug Actions > Pawn Editor > Open Pawn Editor**
- 설정으로 활성화한 선택 폰의 **Edit** 기즈모
- 설정으로 활성화한 개발자 모드 도구 버튼

### 타이틀 화면에서 독립 편집

타이틀 화면의 **폰 편집기** 버튼은 독립형 시작 폰 편집 세션을 엽니다. 행성, 월드맵 또는 세이브를 생성하지 않습니다.

## 설정

**옵션 > 모드 설정 > Pawn Editor**에서 시작 폰 편집 화면 대체 여부, 개발자 도구 버튼, 선택 폰 Edit 기즈모, 편집 중 일시정지, 포인트 제한 및 기타 옵션을 설정할 수 있습니다.

단축키는 **옵션 > 조작**에서 지정합니다. 모드 설정의 Editor hotkey 항목에서도 현재 키를 확인하고 변경할 수 있습니다.

## 호환성 및 요구 사항

- RimWorld **1.7 전용**입니다.
- 필수 의존성: **Lilly Framework**, **Harmony**.
- DLC 및 다른 모드의 연동 기능은 해당 콘텐츠가 설치되어 있을 때만 사용할 수 있습니다.
- 원본 Pawn Editor 또는 Segas Wolf의 Pawn Editor Forked와 함께 실행하지 마세요.

## 빌드 및 런타임 어셈블리

저장소 루트에서 .NET 10 SDK가 설치된 환경으로 `Build.bat`을 실행합니다. 빌드 결과는 다음 경로에 생성되어야 합니다.

```
1.7/Assemblies/PawnEditor.dll
```

RimWorld는 `Source/` 폴더의 DLL을 런타임 어셈블리로 불러오지 않습니다. `Source/PawnEditor.dll`은 참조용 바이너리이며 게임에 복사해서는 안 됩니다.

GitHub Actions는 RimWorld 1.7 어셈블리를 빌드하고 결과 DLL을 `1.7/Assemblies/PawnEditor.dll`에 커밋하며, 워크플로 아티팩트도 게시합니다.

## 버그 제보

[GitHub Issues](https://github.com/RimWorldLilly/pawn-editor-forked/issues)에 모드 목록과 `Player.log`를 함께 첨부해 주세요.

로그는 RimWorld의 `Logs/` 폴더에서 확인할 수 있습니다.

## 원작 및 저작권

이 프로젝트는 Segas Wolf가 유지 관리한 [Pawn Editor Forked](https://github.com/segaswolf/pawn-editor-forked)를 바탕으로 한 Lilly의 RimWorld 1.7 유지보수 포크이며, 해당 포크는 [원본 Pawn Editor](https://steamcommunity.com/sharedfiles/filedetails/?id=3219801790)를 기반으로 합니다.

원작 기여자: ISOR3X, legodude17, Taranchuk, TreadTheDawnGames, mycroftjr, Inglix, fofajardo.

상위 원본 저장소에는 명시적인 라이선스 파일이 없습니다. 원본 코드의 저작권과 사용 권리는 각 원저작자에게 있으며, 이 포크의 유지보수는 원작의 권리나 라이선스를 변경하지 않습니다.
