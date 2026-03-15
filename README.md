# AudioChanger

단축키 기반 오디오 장치 변경 프로그램 (C# WPF)

## 개요

AudioChanger는 윈도우에서 오디오 장치를 단축키로 쉽게 변경할 수 있는 백그라운드 애플리케이션입니다. 시스템 트레이에서 실행되며, 전역 단축키로 오디오 장치를 빠르게 전환할 수 있습니다.

## 주요 기능

- ✅ **장치 이름 기반 제어**: 하드웨어 ID 대신 장치 이름으로 검색 및 변경
- ✅ **글로벌 단축키**: 백그라운드에서도 작동하는 전역 단축키 지원 (이전/다음 장치)
- ✅ **자동 실행**: 윈도우 시작 프로그램에 등록 지원
- ✅ **트레이 아이콘**: 시스템 트레이에서 백그라운드 실행
- ✅ **연결 해제 장치 예외 처리**: 연결되지 않은 장치는 자동으로 건너뜀
- ✅ **핫키 입력 개선**: 이미 설정된 키를 재입력하면 자동 선택
- ✅ **설치 파일 제공**: Inno Setup 기반 설치 프로그램 제공

## 기술 스택

- **언어/프레임워크**: C#, .NET 8, WPF
- **오디오 제어**: AudioSwitcher.AudioApi.CoreAudio
- **글로벌 단축키**: Win32 API (User32.dll)
- **트레이 아이콘**: Hardcodet.NotifyIcon.Wpf
- **데이터 저장**: System.Text.Json
- **설치 패키지**: Inno Setup 6

## 설치 방법

### 방법 1: 설치 파일 사용 (권장) ⭐

1. `Output\AudioChanger-Setup.exe`를 다운로드하세요
2. 설치 파일을 실행하세요
3. 설치 마법사를 따라 설치를 진행하세요
4. 설치 후 자동으로 프로그램이 시작됩니다

### 방법 2: 수동 빌드

#### 필수 조건

- .NET 8.0 SDK
- Windows 10/11

#### 빌드 방법

**자동화 배치 파일 사용:**
```bash
build_setup.bat
```

이 명령은 다음 작업을 자동으로 수행합니다:
1. 프로젝트 정리
2. NuGet 패키지 복원
3. .NET 프로젝트 빌드
4. 설치 파일 생성

**수동 빌드:**
```bash
dotnet restore
dotnet build --configuration Release
```

#### 실행

빌드된 실행 파일을 직접 실행:
```
bin\Release\net8.0-windows7.0\AudioChanger.exe
```

## 사용 방법

### 첫 실행

1. 애플리케이션을 실행하면 시스템 트레이 아이콘이 나타납니다
2. 트레이 아이콘을 더블 클릭하거나 우클릭 후 '설정'을 선택하세요
3. '등록된 오디오 장치' 섹션에서 사용할 장치들을 추가하세요
4. 단축키를 설정하고 '저장' 버튼을 클릭하세요
5. 필요한 경우 '시작 프로그램에 등록' 체크박스를 활성화하세요

### 단축키 사용

- **기본 단축키**:
  - 이전 장치: `Ctrl + Alt + Left`
  - 다음 장치: `Ctrl + Alt + Right`

- **단축키 형식**:
  - 수정자: `Ctrl`, `Alt`, `Shift`, `Win`
  - 키: 알파벳, 숫자, 화살표(`Left`, `Right`, `Up`, `Down`), 기능키(`F1`~`F12`) 등
  - 예시: `Ctrl+Shift+A`, `Alt+Win+F1`, `Win+Shift+Tab`

- **팁**: 이미 설정된 키를 재입력하면 자동으로 선택됩니다 (예: `Ctrl+Shift+A` 입력 후 `A`를 다시 누르면 자동 선택)

### 트레이 아이콘 메뉴

- **더블 클릭**: 설정 창 열기
- **우클릭 > 설정**: 설정 창 열기
- **우클릭 > 종료**: 애플리케이션 종료

## 설정 파일

### 설정 파일 (config.json)
```
C:\ProgramData\AudioChanger\config.json
```

설정 구조:
```json
{
  "deviceNames": [
    "스피커 (Realtek(R) Audio)",
    "헤드셋 (Bluetooth)"
  ],
  "previousDeviceHotkey": "Ctrl+Alt+Left",
  "nextDeviceHotkey": "Ctrl+Alt+Right",
  "autoStart": false
}
```

### 로그 파일 (hotkey_log.txt)
```
C:\ProgramData\AudioChanger\hotkey_log.txt
```

핫키 동작 로그가 기록됩니다. 문제 해결에 활용하세요.

**참고**: 모든 파일은 `C:\ProgramData\AudioChanger\` 폴더에 저장되며, 프로그램 제거 시 자동으로 삭제됩니다.

## 프로젝트 구조

```
AudioChanger/
├── AudioChanger.csproj          # 프로젝트 파일
├── App.xaml                     # 애플리케이션 리소스 (트레이 아이콘)
├── App.xaml.cs                  # 애플리케이션 진입점 및 초기화
├── MainWindow.xaml              # 설정 창 UI
├── MainWindow.xaml.cs           # 설정 창 로직
├── Models/
│   └── AppConfig.cs             # 설정 데이터 모델
├── Services/
│   ├── AudioDeviceManager.cs   # 오디오 장치 제어
│   ├── ConfigManager.cs        # 설정 저장/로드 및 레지스트리 관리
│   └── HotkeyManager.cs        # 글로벌 단축키 관리 (Win32 API)
├── Resources/
│   └── Icons/
│       └── audio.ico           # 트레이 아이콘 (선택 사항)
├── setup.iss                    # Inno Setup 설치 스크립트
├── build_setup.bat              # 자동 빌드 및 설치 파일 생성 배치 파일
└── Output/
    └── AudioChanger-Setup.exe   # 생성된 설치 파일
```

## 주요 클래스 설명

### AudioDeviceManager

오디오 장치 검색 및 변경을 담당합니다.
- `GetAllDeviceNames()`: 모든 활성 오디오 장치 이름 반환
- `GetCurrentDeviceName()`: 현재 기본 오디오 장치 이름 반환
- `ChangeToDevice(string)`: 지정된 이름의 장치로 변경
- `NextDevice(List<string>)`: 다음 장치로 순환
- `PreviousDevice(List<string>)`: 이전 장치로 순환

### ConfigManager

설정 저장/로드 및 레지스트리 관리를 담당합니다.
- `LoadConfig()`: config.json에서 설정 로드
- `SaveConfig(AppConfig)`: 설정을 config.json에 저장
- `SetAutoStart(bool)`: 시작 프로그램 등록/해제
- `IsAutoStartEnabled()`: 시작 프로그램 등록 여부 확인

### HotkeyManager

글로벌 단출키 등록 및 관리를 담당합니다. Win32 API를 사용합니다.
- `RegisterHotkeys()`: 단축키 등록
- `UnregisterHotkeys()`: 단축키 해제
- `ReloadConfig()`: 설정 다시 로드 및 단축키 재등록
- 자동 로깅 기능: 모든 핫키 동작이 로그 파일에 기록됨

## 문제 해결

### 단축키가 작동하지 않을 때

1. 설정 창에서 단축키 형식이 올바른지 확인하세요
2. 다른 프로그램에서 동일한 단축키를 사용하는지 확인하세요
3. 애플리케이션을 관리자 권한으로 실행해 보세요
4. 로그 파일(`C:\ProgramData\AudioChanger\hotkey_log.txt`)을 확인하여 문제를 진단하세요

### 장치를 찾을 수 없을 때

1. 장치 이름이 정확한지 확인하세요
2. 장치가 연결되어 있고 활성 상태인지 확인하세요
3. 설정 창의 '등록된 오디오 장치' 목록에 장치가 있는지 확인하세요

### 설치 파일 실행 시 오류 발생

- **"Bitmap image is not valid"**: 이 문제는 해결되었습니다. 최신 버전에서는 발생하지 않습니다.
- **.NET 8.0 필요**: .NET 8.0 런타임이 설치되어 있어야 합니다.
  - 다운로드: https://dotnet.microsoft.com/download/dotnet/8.0

### 빌드 오류

- **AudioSwitcher 경고**: `AudioSwitcher.AudioApi` 패키지는 .NET Framework용입니다. 경고가 나오지만 기능은 정상 작동합니다.

## 배포

### 설치 파일 배포

`Output\AudioChanger-Setup.exe`를 배포하세요:
- 자체 포함 설치 프로그램
- 설치/제거 기능 포함
- 바탕화면 바로가기 생성 옵션
- 시작 프로그램 자동 시작 옵션

### 요구 사항

- 운영 체제: Windows 10/11
- .NET 8.0 런타임 (설치 프로그램에서 안내)
- 권한: 사용자 권한으로 충분

## 라이선스

이 프로젝트는 개인 프로젝트입니다.

## 기여

버그 리포트나 기능 요청은 이슈를 통해 제출해 주세요.

## 변경 로그

### v1.0.0
- 초기 릴리스
- 오디오 장치 이름 기반 변경
- 글로벌 단축키 지원 (Win32 API)
- 트레이 아이콘 및 설정 UI
- 시작 프로그램 자동 실행 지원
- 핫키 입력 개선 (SelectAll 기능)
- 설정/로그 파일 경로를 ProgramData로 변경
- Inno Setup 설치 파일 생성 자동화
- 자동 로깅 기능 추가

## 빌드 명령 요약

```bash
# 전체 빌드 및 설치 파일 생성
build_setup.bat

# 개별 단계 실행
dotnet restore
dotnet build --configuration Release
"C:\Program Files (x86)\Inno Setup 6\ISCC.exe" setup.iss /OOutput
```

## 지원

문제가 발생하면 로그 파일을 확인하세요:
```
C:\ProgramData\AudioChanger\hotkey_log.txt
```

로그 파일에는 다음 정보가 포함됩니다:
- 핫키 등록/해제 로그
- 핫키 동작 로그
- 오류 메시지 및 스택 트레이스