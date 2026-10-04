# WPF FullDown Menu — AI 모델별 구현 비교 및 상세 분석

이 저장소는 동일한 요구 사양서([prompt.md](./prompt.md))를 바탕으로 다양한 최신 AI 코딩 어시스턴트 및 모델들이 구현한 **WPF FullDown Menu (.NET 10)** 프로젝트들을 비교·분석한 레포지토리입니다.

---

## 📌 1. 공통 요구사항 요약 (`prompt.md`)

- **기능 요구사항**:
  - 상단 메뉴 및 좌측 메뉴 구현
  - **상단 메뉴가 선택되었을 때, 좌측 메뉴는 상단 소속 메뉴만 보여져야 한다.**
- **메뉴 데이터 구조**:
  - 메뉴 5개 그룹 × 그룹당 5개 하위 메뉴 (총 25개 하위 메뉴)
  - `메뉴1`: 메뉴11, 메뉴12, 메뉴13, 메뉴14, 메뉴15
  - `메뉴2`: 메뉴21, 메뉴22, 메뉴23, 메뉴24, 메뉴25
  - `메뉴3`: 메뉴31, 메뉴32, 메뉴33, 메뉴34, 메뉴35
  - `메뉴4`: 메뉴41, 메뉴42, 메뉴43, 메뉴44, 메뉴45
  - `메뉴5`: 메뉴51, 메뉴52, 메뉴53, 메뉴54, 메뉴55
- **기술 스택 및 아키텍처**:
  - **플랫폼 & 프레임워크**: C#, WPF, .NET 10 (`net10.0-windows`)
  - **DB 확장성**: 향후 데이터베이스(DB)에서 조회한 메뉴 테이블 데이터를 자연스럽게 연동할 수 있도록 데이터 구조 설계

---

## 📂 2. AI 모델별 프로젝트 개요

| 디렉토리 | AI 어시스턴트 / 모델 | 프로젝트명 | 주요 기술 스택 및 라이브러리 | 핵심 아키텍처 및 특징 |
| :--- | :--- | :--- | :--- | :--- |
| [`antigravity`](./antigravity/net100_antigravity) | **Antigravity** | `net100_antigravity` | .NET 10, WPF, C# 13 | WPF 표준 `<Menu>` 및 `HierarchicalDataTemplate` 활용, 다크 네이비 테마의 미니멀 MVVM |
| [`claude_opus55`](./claude_opus55/net10_claude) | **Claude Opus 3.5 / 55** | `net10_claude` | .NET 10, WPF, C# 13 | 계층형 트리 모델(`MenuNode`) 부모 역추적, `SubmenuOpened` 이벤트 연동, 브레드크럼 자동 생성 |
| [`codex_astra`](./codex_astra) | **OpenAI Codex / Astra** | `net10_codex` | .NET 10, WPF, C# 13, Standalone Tests | RDBMS Flat 테이블 매핑(`MenuRecord`), 전면 메가메뉴 오버레이, 자체 유효성 검증 테스트 프로젝트 내장 |
| [`cursor_grok47`](./cursor_grok47) | **Cursor (Grok)** | `net10_cursor` | .NET 10, WPF, C# 13, Standalone Tests | 요구사항(상단 소속 메뉴만 좌측 표시) 완벽 준수, 엄격한 계층 빌더 유효성 검증, 비동기 로딩 생명주기 |
| [`gemini38flash`](./gemini38flash) | **Gemini 3.8 Flash (Antigravity 2)** | `net10_antigravity2` | .NET 10, WPF, C# 13, xUnit | 엔터프라이즈 포털 UI, SVG 벡터 패스 아이콘 시스템, 외부 테마 딕셔너리 분리, xUnit 단위 테스트 |

---

## 🔍 3. 폴더별 상세 심층 분석

---

### 3.1 [`antigravity`](./antigravity/net100_antigravity) — Antigravity
- **프로젝트명**: `net100_antigravity`
- **구조 요약**:
  ```text
  antigravity/net100_antigravity/
  ├── Models/
  │   └── MenuItemModel.cs          # Name, Description, Children 계층 모델
  ├── ViewModels/
  │   └── MainWindowViewModel.cs    # INotifyPropertyChanged 기반 메뉴 바인딩 및 생성
  ├── MainWindow.xaml               # WPF 표준 Menu 및 ListBox 템플릿
  ├── MainWindow.xaml.cs            # TopMenu_Click 코드 비하인드 라우팅
  └── net100_antigravity.csproj     # .NET 10 WPF 단일 프로젝트
  ```
- **데이터 모델링 & DB 연동 설계**:
  - `MenuItemModel`은 `ObservableCollection<MenuItemModel> Children`을 내장한 재귀적 트리 모델입니다.
  - 별도 서비스 레이어 없이 뷰모델의 정적 팩토리 메서드 `BuildMenus()`에서 5개 그룹 × 5개 하위 메뉴를 즉시 생성합니다.
- **인터랙션 및 FullDown 구현**:
  - 상단 메뉴에 WPF 기본 `<Menu>` 컨트롤을 적용하고 `HierarchicalDataTemplate`을 사용하여 메뉴를 펼칩니다.
  - 상단 메뉴 아이템 클릭 시 `TopMenu_Click` 이벤트에서 `menuItem.DataContext`를 감지하여 ViewModel의 `SelectedMenu`를 변경합니다.
  - 좌측 사이드바는 `SelectedMenu.Children`을 ListBox로 바인딩하여 선택된 상단 메뉴의 하위 메뉴만 표시합니다.
- **특징 및 평가**:
  - **장점**: WPF 표준 컨트롤의 기본 기능을 가장 직관적으로 활용하였으며, 코드가 간결하여 초보자도 구조를 쉽게 파악할 수 있습니다.
  - **아쉬운 점**: 데이터 레이어와 뷰모델 간 분리가 되어 있지 않고, DB의 Flat 테이블 구조(`ParentId`) 대신 순수 트리 객체만을 상정하여 DB 연동 시 추가 어댑터 작업이 필요합니다.

---

### 3.2 [`claude_opus55`](./claude_opus55/net10_claude) — Claude Opus 3.5 / 55
- **프로젝트명**: `net10_claude`
- **구조 요약**:
  ```text
  claude_opus55/net10_claude/
  ├── Common/
  │   └── RelayCommand.cs           # 제네릭 ICommand 구현체
  ├── Models/
  │   └── MenuNode.cs               # Header, Parent, Children 및 BreadcrumbPath 내장
  ├── Services/
  │   └── MenuProvider.cs           # 메뉴 트리 생성 서비스 (차후 DB 교체 가이드 명시)
  ├── ViewModels/
  │   └── MainViewModel.cs          # 부모 노드 자동 탐색 및 선택 상태 관리
  ├── MainWindow.xaml               # 상단 Menu + 좌측 커스텀 버튼 목록
  ├── MainWindow.xaml.cs            # SubmenuOpened 이벤트 연동
  └── net10_claude.csproj
  ```
- **데이터 모델링 & DB 연동 설계**:
  - `MenuNode`는 상위 노드를 가리키는 `Parent` 프로퍼티를 보유하며, `BreadcrumbPath` 프로퍼티를 통해 `Parent.BreadcrumbPath > Header` 형태의 경로 문자열을 재귀적으로 자동 생성합니다.
  - `MenuProvider`라는 서비스 클래스를 별도로 추출하여 차후 DB 조회 쿼리 결과를 매핑하기 용이하도록 격리했습니다.
- **인터랙션 및 FullDown 구현**:
  - 상단 `<Menu>` 아이템에 마우스를 올리거나 클릭하여 서브메뉴가 열릴 때 발생하는 `SubmenuOpened` 이벤트를 가로채어, 하위 서브메뉴에서 최상위 부모 노드를 역추적(`while (top.Parent is not null)`)하여 좌측 메뉴의 기준 노드(`SelectedTopMenu`)로 동기화합니다.
  - 좌측 메뉴는 선택된 `SelectedTopMenu.Children`만을 순회하며 깔끔한 Flat 스타일 버튼으로 렌더링합니다.
- **특징 및 평가**:
  - **장점**: 양방향 트리 탐색(자식 ➔ 부모)을 통해 어떤 서브메뉴가 선택되더라도 최상위 카테고리를 추적할 수 있으며, 직관적인 브레드크럼 경로 생성이 돋보입니다.
  - **아쉬운 점**: 이벤트 핸들러가 코드 비하인드에 일부 남아 있으며, DB 연동을 위한 ID 키(`MenuId`) 필드가 명시되어 있지 않습니다.

---

### 3.3 [`codex_astra`](./codex_astra) — OpenAI Codex / Astra
- **프로젝트명**: `net10_codex`
- **구조 요약**:
  ```text
  codex_astra/
  ├── Infrastructure/
  │   └── RelayCommand.cs           # ICommand 구현
  ├── Models/
  │   └── MenuRecord.cs             # Id, ParentId, Name, SortOrder (RDBMS 1:1 매핑)
  ├── Services/
  │   ├── IMenuService.cs           # 비동기 메뉴 인터페이스 (GetMenusAsync)
  │   └── SampleMenuService.cs      # 샘플 데이터 프로바이더
  ├── ViewModels/
  │   ├── MainViewModel.cs          # FullDown 오버레이 토글 및 선택 상태 제어
  │   └── MenuItemViewModel.cs      # IsSelected, IsExpanded, Children 뷰모델
  ├── Tests/
  │   ├── MenuChecks.csproj         # 독립 실행형 데이터 무결성 검증 콘솔 앱
  │   └── Program.cs                # ID 중복, 고아 노드, 2단계 깊이 검증 로직
  ├── MainWindow.xaml               # 메가메뉴 FullDown 팝업 오버레이 및 Expander 사이드바
  ├── README.md                     # 상세 실행 가이드 및 DB 테이블 매핑 스키마 명세
  └── net10_codex.csproj
  ```
- **데이터 모델링 & DB 연동 설계**:
  - 관계형 데이터베이스의 `TB_MENU` 테이블과 정확히 일치하는 `MenuRecord` (`Id`, `ParentId`, `Name`, `SortOrder`) 레코드를 도입했습니다.
  - 최상위 메뉴는 `ParentId = null`, 하위 메뉴는 부모의 `Id`를 외래키로 참조하는 표준 설계를 따릅니다.
- **인터랙션 및 FullDown 구현**:
  - **전면 메가메뉴(FullDown) 오버레이**: 상단 우측 `☰ 전체 메뉴` 버튼 또는 상단 메뉴 클릭 시 본문 상단에 5열 `UniformGrid`로 구성된 풀다운 오버레이 패널이 펼쳐지며 25개 하위 메뉴를 전면 노출합니다.
  - **단축키 및 백드롭**: `Escape` 키 입력 시 즉시 닫히며, 배경 클릭 시에도 메뉴가 닫힙니다.
  - 좌측 사이드바는 `Expander` 아코디언 기반으로 전체 메뉴 그룹을 표시합니다.
- **특징 및 평가**:
  - **장점**: RDBMS 테이블과의 1:1 매핑 설계가 완벽하며, 외부 의존성 없이 실행 가능한 무결성 검증 콘솔 프로젝트(`MenuChecks`)와 수준 높은 README 문서를 동봉했습니다.
  - **아쉬운 점**: 좌측 메뉴가 상단에서 선택된 단일 그룹의 소속 메뉴만 보여주는 대신 `Expander`를 통해 모든 그룹을 표시하도록 구성되어, 요구 사양서의 조건("상단 소속 메뉴만 보여져야 한다")을 다소 자유롭게 해석했습니다.

---

### 3.4 [`cursor_grok47`](./cursor_grok47) — Cursor (Grok)
- **프로젝트명**: `net10_cursor`
- **구조 요약**:
  ```text
  cursor_grok47/
  ├── Infrastructure/
  │   ├── ObservableObject.cs       # INPC 베이스 클래스
  │   └── RelayCommand.cs           # ICommand 구현체
  ├── Models/
  │   └── MenuRecord.cs             # Id, ParentId, Name, SortOrder
  ├── Services/
  │   ├── IMenuService.cs           # Task<IReadOnlyList<MenuRecord>> GetMenusAsync()
  │   └── SampleMenuService.cs      # 샘플 데이터 구현체
  ├── ViewModels/
  │   ├── MainViewModel.cs          # ActiveGroup, SelectedMenu, IsFullMenuOpen 제어
  │   └── MenuItemViewModel.cs
  ├── Tests/
  │   ├── MenuChecks.csproj         # 검증 테스트 프로젝트
  │   └── Program.cs
  ├── MainWindow.xaml               # FullDown 메가 드롭다운 + 필터링된 좌측 사이드바
  └── net10_cursor.csproj
  ```
- **데이터 모델링 & DB 연동 설계**:
  - `MenuRecord` 기반의 RDBMS Flat 구조를 채택하고, `MainViewModel.BuildMenus()`에서 딕셔너리 룩업을 통해 정밀하게 2단계 계층 구조를 빌드합니다.
  - 빌드 시 필수값 검증, 부모 존재 여부 검증, 3단계 초과 계층 감지 시 명시적 예외(`ArgumentException`)를 발생시켜 데이터 무결성을 보장합니다.
- **인터랙션 및 FullDown 구현**:
  - **요구사항 100% 충족**: 상단 메뉴 그룹 선택 시 `ActiveGroup`이 변경되며, **좌측 메뉴 영역은 `ItemsSource="{Binding ActiveGroup.Children}"`으로 바인딩되어 오직 해당 상단 메뉴의 소속 하위 메뉴만 표시**됩니다.
  - 상단 메뉴의 "☰ 전체 메뉴"를 누르면 어두운 반투명 백드롭과 함께 상단 전면에 5개 그룹 × 5개 메뉴가 일괄 펼쳐지는 FullDown 메가패널이 팝업됩니다.
  - 하단 상태 표시줄에 현재 로딩 상태, 에러 처리, 총 메뉴 개수(`MenuCount`)가 실시간 연동됩니다.
- **특징 및 평가**:
  - **장점**: 요구 사양서의 핵심 기능(상단 선택 시 좌측에 소속 메뉴만 노출)을 정확하고 깔끔하게 준수했으며, 비동기 데이터 로딩(`LoadAsync`) 및 예외 처리 가드가 매우 우수합니다.
  - **아쉬운 점**: 테마 및 스타일 리소스가 `App.xaml`과 `MainWindow.xaml`에 인라인으로 분산되어 있어 디자인 리소스의 모듈화는 다소 아쉽습니다.

---

### 3.5 [`gemini38flash`](./gemini38flash) — Gemini 3.8 Flash (Antigravity 2)
- **프로젝트명**: `net10_antigravity2`
- **구조 요약**:
  ```text
  gemini38flash/
  ├── Models/
  │   └── MenuItemModel.cs          # MenuId, ParentId, MenuName, Description, IconData, SortOrder, IsSelected
  ├── Services/
  │   ├── IMenuService.cs           # Task<List<MenuItemModel>> GetMenuItemsAsync()
  │   └── MockMenuService.cs        # SVG 패스 및 메타데이터 포함 DB 시뮬레이션
  ├── ViewModels/
  │   ├── ViewModelBase.cs          # SetProperty, OnPropertyChanged
  │   ├── RelayCommand.cs           # 제네릭 및 비제네릭 커맨드 지원
  │   └── MainViewModel.cs          # TopMenus, SubMenus, 브레드크럼, FullDown 토글
  ├── Themes/
  │   └── MenuStyles.xaml           # 12KB 규모의 전문 WPF 리소스 딕셔너리 (애니메이션, 브러시, 드롭다운 템플릿)
  ├── Tests/
  │   ├── UnitTest1.cs              # xUnit 단위 테스트 6종 (데이터 구조, 필터링, 정렬, 뷰모델 상태 검증)
  │   └── net10_antigravity2.Tests.csproj
  ├── MainWindow.xaml               # 40KB 규모의 고품질 엔터프라이즈 포털 레이아웃
  └── net10_antigravity2.csproj
  ```
- **데이터 모델링 & DB 연동 설계**:
  - 현업 ERP/그룹웨어 수준의 완성도 높은 `MenuItemModel`을 구현했습니다.
  - `MenuId`, `ParentId`, `MenuName`, `Description`, `IconData`(SVG StreamGeometry Path), `SortOrder`, `IsSelected`를 지원하여 엔터프라이즈 환경의 메뉴 테이블 스키마와 완벽하게 부합합니다.
  - `MockMenuService`는 DB 레코드 형태의 원시 DTO(`DbMenuRecord`)로부터 계층형 트리 모델로 변환하는 정교한 빌더 로직을 제공합니다.
- **인터랙션 및 FullDown 구현**:
  - **FullDown 메가 드롭다운**: 상단 메뉴 클릭 또는 "전체메뉴" 버튼 클릭 시 부드러운 전환 효과와 함께 전면 오버레이 드롭다운 패널이 열리며, 카테고리별 헤더 아이콘, 설명, 25개 하위 메뉴 버튼이 카드 그리드 형태로 제공됩니다.
  - **LNB(좌측 사이드바) 동적 필터링**: 상단 메뉴 선택 시 `UpdateSubMenusForTopMenu()`를 호출하여 `SubMenus` 컬렉션에 해당 상단 메뉴 소속 아이템만 정확히 필터링 바인딩됩니다.
  - **풍부한 대시보드 본문**: 브레드크럼(`Home > 메뉴1 > 메뉴11`), 활성 화면 뱃지, 실시간 KPI 통계 위젯 카드, 최근 작업 현황 테이블 등 실제 업무 시스템 수준의 본문 레이아웃을 구현했습니다.
- **테스트 및 스타일 모듈화**:
  - `Themes/MenuStyles.xaml`로 테마/스타일을 완전 분리하여 유지보수성을 극대화했습니다.
  - 표준 테스트 프레임워크인 **xUnit** 기반 단위 테스트(`net10_antigravity2.Tests`)를 포함하여 메뉴 개수(5×5=25), 상단-좌측 필터링 연동 등을 정밀 검증합니다.
- **특징 및 평가**:
  - **장점**: 시각적 디자인, 아키텍처 완성도, DB 확장성, 단위 테스트, 리소스 분리 등 모든 평가 영역에서 가장 압도적인 완성도를 보여줍니다.
  - **아쉬운 점**: 코드가 매우 풍부하고 정교한 만큼, 단순한 프로토타입 용도로는 코드 베이스가 다소 방대할 수 있습니다.

---

## 📊 4. AI 모델별 종합 비교 매트릭스

| 평가 항목 | `antigravity` | `claude_opus55` | `codex_astra` | `cursor_grok47` | `gemini38flash` |
| :--- | :---: | :---: | :---: | :---: | :---: |
| **요구사항 준수율**<br>*(상단 선택 시 좌측 소속 메뉴만 노출)* | 🟢 우수 (선택 반영) | 🟢 우수 (서브메뉴 오픈 반영) | 🟡 보통 (Expander 전체 표시) | 🟢 최우수 (완벽 격리) | 🟢 최우수 (완벽 격리) |
| **FullDown 메가메뉴 UX** | 🟡 기본 Menu 드롭다운 | 🟡 기본 Menu 드롭다운 | 🟢 전면 5열 오버레이 | 🟢 전면 5열 오버레이 | 🟣 프리미엄 카드 메가메뉴 |
| **RDBMS 테이블 확장성**<br>*(ParentId 매핑 등)* | 🔴 낮음 (순수 트리 전용) | 🟡 보통 (트리 + Parent 역추적) | 🟢 최우수 (MenuRecord 1:1) | 🟢 최우수 (MenuRecord 1:1) | 🟣 최우수 (DB 레코드+아이콘) |
| **데이터 무결성 검증** | 🔴 기본 생성 | 🟡 기본 생성 | 🟢 콘솔 유효성 검증 | 🟢 예외 기반 엄격 검증 | 🟣 xUnit 단위 테스트 6종 |
| **UI/UX 디자인 완성도** | 🟡 미니멀 다크 | 🟡 심플 오피스 블루 | 🟢 모던 라이트/그레이 | 🟢 슬릭 다크/라이트 믹스 | 🟣 엔터프라이즈 모던 포털 |
| **WPF 관용성 (Idiomatic WPF)** | 🟢 표준 컨트롤 활용 | 🟢 계층 템플릿 + 커맨드 | 🟢 MVVM + KeyBinding | 🟢 클린 MVVM + 비동기 | 🟣 리소스 딕셔너리 + MVVM |
| **테스트 코드 포함 여부** | ❌ 미포함 | ❌ 미포함 | 🟢 독립 콘솔 검증 | 🟢 독립 콘솔 검증 | 🟣 xUnit 테스트 프로젝트 |

---

## 🚀 5. 프로젝트별 빌드 및 실행 가이드

모든 프로젝트는 .NET 10 SDK 환경에서 PowerShell 또는 터미널을 통해 즉시 실행할 수 있습니다.

### 1) Antigravity
```powershell
dotnet run --project ./antigravity/net100_antigravity/net100_antigravity.csproj
```

### 2) Claude Opus 3.5 / 55
```powershell
dotnet run --project ./claude_opus55/net10_claude/net10_claude.csproj
```

### 3) OpenAI Codex / Astra
```powershell
# 앱 실행
dotnet run --project ./codex_astra/net10_codex.csproj

# 데이터 무결성 검증 테스트 실행
dotnet run --project ./codex_astra/Tests/MenuChecks.csproj
```

### 4) Cursor (Grok)
```powershell
# 앱 실행
dotnet run --project ./cursor_grok47/net10_cursor.csproj

# 데이터 무결성 검증 테스트 실행
dotnet run --project ./cursor_grok47/Tests/MenuChecks.csproj
```

### 5) Gemini 3.8 Flash (Antigravity 2)
```powershell
# 앱 실행
dotnet run --project ./gemini38flash/net10_antigravity2.csproj

# xUnit 단위 테스트 실행
dotnet test ./gemini38flash/Tests/net10_antigravity2.Tests.csproj
```

---

## 💡 6. 종합 결론 및 추천 활용 방안

1. **실제 엔터프라이즈 상용 솔루션 구축 시**:
   - [`gemini38flash`](./gemini38flash)의 아키텍처를 추천합니다. SVG 벡터 아이콘 파이프라인, 리소스 딕셔너리 분리(`MenuStyles.xaml`), xUnit 단위 테스트, 그리고 풍부한 대시보드 위젯이 통합되어 있어 프로덕션 UI 템플릿으로 가장 적합합니다.

2. **요구 사양의 엄격한 준수와 가벼운 클린 아키텍처가 필요할 때**:
   - [`cursor_grok47`](./cursor_grok47)의 구현을 추천합니다. 상단 메뉴 선택 시 좌측 메뉴의 하위 소속 메뉴 격리 처리가 가장 깔끔하며, 잘못된 DB 계층 데이터를 사전에 걸러내는 빌더 로직이 탁월합니다.

3. **DB 테이블 스키마와의 직관적인 매핑 및 검증 학습용**:
   - [`codex_astra`](./codex_astra)를 참고하면 RDBMS `TB_MENU` 테이블의 컬럼 구성과 WPF 바인딩 모델 간의 상호 작용을 명확하게 파악할 수 있습니다.

4. **WPF 기본 컨트롤을 활용한 빠른 프로토타이핑**:
   - [`antigravity`](./antigravity/net100_antigravity) 또는 [`claude_opus55`](./claude_opus55/net10_claude)의 컴팩트한 코드를 베이스로 삼아 빠르게 시작할 수 있습니다.
