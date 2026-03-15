@echo off
chcp 65001 >nul
echo ========================================
echo   AudioChanger 빌드 및 설치 파일 생성
echo ========================================
echo.

:: 설정 변수
set DOTNET_PATH=C:\Program Files\dotnet\dotnet.exe
set INNO_SETUP_PATH=C:\Program Files (x86)\Inno Setup 6\ISCC.exe
set PROJECT_PATH=%~dp0
set OUTPUT_DIR=%PROJECT_PATH%bin\Release\net8.0-windows7.0

:: 색상 설정
set GREEN=[92m
set RED=[91m
set YELLOW=[93m
set RESET=[0m

echo [1단계] 프로젝트 정리...
echo.
echo bin 및 obj 폴더 정리 중...
if exist "%PROJECT_PATH%bin" (
    rmdir /s /q "%PROJECT_PATH%bin" 2>nul
    echo bin 폴더 삭제 완료
)
if exist "%PROJECT_PATH%obj" (
    rmdir /s /q "%PROJECT_PATH%obj" 2>nul
    echo obj 폴더 삭제 완료
)
echo.

echo [2단계] NuGet 패키지 복원...
echo.

if not exist "%DOTNET_PATH%" (
    echo %RED%.NET이 설치되지 않았습니다.%RESET%
    echo 경로: %DOTNET_PATH%
    pause
    exit /b 1
)

"%DOTNET_PATH%" restore "%PROJECT_PATH%AudioChanger.csproj"

if %ERRORLEVEL% neq 0 (
    echo.
    echo %RED%NuGet 복원 실패!%RESET%
    pause
    exit /b 1
)

echo.
echo [3단계] .NET 프로젝트 빌드...
echo.

"%DOTNET_PATH%" build "%PROJECT_PATH%AudioChanger.csproj" --configuration Release --no-restore -v m

if %ERRORLEVEL% neq 0 (
    echo.
    echo %RED%빌드 실패!%RESET%
    echo.
    echo ========================================
    echo 문제 해결 방법:
    echo ========================================
    echo.
    echo 방법 1: Visual Studio 사용 (권장)
    echo   1. Visual Studio 2022 설치
    echo   2. AudioChanger.csproj 파일 열기
    echo   3. 빌드 → 솔루션 빌드 (Ctrl+Shift+B)
    echo   4. 빌드 성공 후 다시 build_setup.bat 실행
    echo.
    echo 방법 2: VS Code 완전 재시작
    echo   1. 모든 VS Code 창 닫기
    echo   2. 다시 VS Code 실행
    echo   3. build_setup.bat 다시 실행
    echo.
    echo 방법 3: .NET SDK 재설치
    echo   1. https://dotnet.microsoft.com/download/dotnet/8.0
    echo   2. .NET 8.0 SDK 다운로드 및 설치
    echo   3. 컴퓨터 재시작
    echo   4. build_setup.bat 다시 실행
    echo.
    echo 방법 4: 다른 컴퓨터에서 빌드
    echo   1. 프로젝트 폴더를 다른 PC로 복사
    echo   2. dotnet build 실행
    echo   3. bin\Release\net8.0-windows\ 폴더 복사
    echo   4. 현재 PC의 같은 폴더에 붙여넣기
    echo   5. 다시 build_setup.bat 실행
    echo.
    echo 현재 오류는 .NET 기본 타입(List, IDisposable 등)
    echo 을 찾지 못하는 문제입니다.
    echo 이는 컴파일러 또는 SDK 설정의 문제일 수 있습니다.
    echo ========================================
    pause
    exit /b 1
)

echo.
echo %GREEN%✓ 빌드 성공!%RESET%
echo.

:: 빌드 파일 확인
if not exist "%OUTPUT_DIR%\AudioChanger.exe" (
    echo %RED%오류: AudioChanger.exe를 찾을 수 없습니다%RESET%
    echo 경로: %OUTPUT_DIR%
    pause
    exit /b 1
)

echo [4단계] 빌드된 파일 확인...
echo.
echo 다음 파일들이 생성되었습니다:
dir /b "%OUTPUT_DIR%\*.exe"
dir /b "%OUTPUT_DIR%\*.dll"
dir /b "%OUTPUT_DIR%\*.json"
echo.

:: Inno Setup 체크
if not exist "%INNO_SETUP_PATH%" (
    echo [5단계] Inno Setup 컴파일러 체크...
    echo.
    echo %RED%Inno Setup이 설치되지 않았습니다.%RESET%
    echo 경로: %INNO_SETUP_PATH%
    echo.
    echo Inno Setup을 다운로드하세요:
    echo https://jrsoftware.org/isdl.php
    echo.
    echo 설치 후 다음 경로로 이동하여 다시 실행하세요:
    echo %PROJECT_PATH%build_setup.bat
    pause
    exit /b 1
)

echo [5단계] 설치 파일 생성...
echo.

:: setup.iss가 있는지 확인
if not exist "%PROJECT_PATH%setup.iss" (
    echo %RED%오류: setup.iss를 찾을 수 없습니다%RESET%
    echo 경로: %PROJECT_PATH%setup.iss
    pause
    exit /b 1
)

:: Inno Setup 컴파일러 실행
echo Inno Setup 컴파일러 실행 중...
"%INNO_SETUP_PATH%" "%PROJECT_PATH%setup.iss" /O"%PROJECT_PATH%Output"

if %ERRORLEVEL% neq 0 (
    echo.
    echo %RED%설치 파일 생성 실패!%RESET%
    echo Inno Setup 컴파일 오류가 발생했습니다.
    pause
    exit /b 1
)

echo.
echo %GREEN%========================================%RESET%
echo %GREEN%   설치 파일 생성 완료!%RESET%
echo %GREEN%========================================%RESET%
echo.

:: 생성된 파일 표시
if exist "%PROJECT_PATH%Output\AudioChanger-Setup.exe" (
    echo %GREEN%✓ 설치 파일이 생성되었습니다:%RESET%
    echo %YELLOW%%PROJECT_PATH%Output\AudioChanger-Setup.exe%RESET%
    
    :: 파일 크기 표시
    for %%A in ("%PROJECT_PATH%Output\AudioChanger-Setup.exe") do (
        echo 크기: %%~zA 바이트
    )
) else (
    echo %RED%오류: AudioChanger-Setup.exe를 찾을 수 없습니다%RESET%
    echo 경로: %PROJECT_PATH%Output\
)

echo.
echo ========================================
echo   설치 파일이 준비되었습니다!
echo   AudioChanger-Setup.exe를 배포하세요.
echo ========================================
echo.
pause