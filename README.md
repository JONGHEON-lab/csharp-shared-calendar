# C# 기반 개인 및 공유 일정 관리 프로그램

C# WinForms와 MySQL로 만든 데스크톱 일정 관리 프로그램입니다. 개인 일정(월·주·일 보기, 검색, 카테고리, 중요도), 시간표, 다이어리·플래너·D-day를 관리하고, 공유 캘린더에서 팀원과 일정을 함께 편집하며 실시간 채팅을 할 수 있습니다.

- **기간**: 2026.08.10 ~ 2026.08.21
- **인원**: 5명 (팀 프로젝트)
- **개발 환경**: C# (.NET 6, WinForms), MySQL 8, Visual Studio 2022

## 시연영상

[![시연영상 보기](https://img.youtube.com/vi/D9rX6sw2-D4/hqdefault.jpg)](https://youtu.be/D9rX6sw2-D4)

▶ [YouTube에서 시연영상 보기](https://youtu.be/D9rX6sw2-D4)

## 주요 기능

| 구분 | 기능 |
|---|---|
| 개인 일정 | 일정 등록·수정·삭제, 반복 일정, 월·주·일 보기, 키워드 검색, 사용자 카테고리, 중요도 표시 |
| 시간표 | 요일·교시별 수업 등록·수정·삭제, 시간표 UI |
| 기록 | 다이어리, 플래너, D-day 및 알림 |
| 공유 캘린더 | 초대 코드로 방 생성·참여, 이메일 초대, 공동 일정 편집, 참여자 색상 구분 |
| 채팅 | TCP 소켓 기반 공유 캘린더 채팅 서버(`ChatServer`) |
| 기타 | 회원가입·로그인·회원 탈퇴, 공휴일 표시(공공데이터포털 API), 테마·폰트 설정 |

## 내 담당 (노종헌)

| 기능 | 주요 파일 |
|---|---|
| 일정 월·주·일 보기 | `calendar/CalendarControl.cs`, `calendar/DiaryControl.cs`, `calendar/Rendering/CalendarMonthCellRenderer.cs` |
| 일정 검색 | `calendar/CreateForm/SearchResultsForm.cs`, `calendar/SearchResultItem.cs` |
| 일정 삭제 (단일·반복 그룹) | `calendar/Services/CalendarDbRepository.cs` (`Delete`, `DeleteRepeatGroup`) |
| 카테고리·중요도 | `calendar/CreateForm/UserCategoryManagerForm.cs`, `calendar/CreateForm/UserCategoryEditorForm.cs`, `calendar/Repositories/UserCategoryStore.cs`, `calendar/Models/CalendarScheduleEntry.cs` |
| 시간표 UI 및 MySQL 쿼리 | `calendar/Timetable.cs`, `calendar/ClassScheduleDialog.cs`, `calendar/Services/TimetableDbRepository.cs`, `calendar/Models/ClassSchedule.cs` |

## 프로젝트 구조

```
calendar/            WinForms 클라이언트 (calendar4.csproj, 솔루션: Moble_Team_Project.sln)
  CreateForm/        일정 편집·목록·검색·카테고리·공유 캘린더 관리 폼
  Models/            일정·시간표·다이어리·플래너 데이터 모델
  Services/          MySQL 저장소(Repository) 및 공휴일·테마·색상 서비스
  Repositories/      카테고리·색상 저장소
  Rendering/         월간 달력 셀 렌더러
ChatServer/          공유 캘린더 채팅용 TCP 서버 (포트 5000)
teamproject.sql      MySQL 스키마 (테이블 생성 스크립트, 데이터 없음)
```

## 실행 방법

1. MySQL 8에서 `teamproject.sql`을 실행해 `teamproject` 데이터베이스와 테이블을 만듭니다.
2. 아래 **설정값**의 placeholder를 본인 환경 값으로 바꿉니다.
3. Visual Studio에서 `calendar/Moble_Team_Project.sln`을 열고 NuGet 패키지를 복원합니다 (`MySql.Data`, `MySqlConnector`).
4. 시작 프로젝트를 `calendar4`와 `ChatServer` 둘 다로 지정(여러 시작 프로젝트)한 뒤 실행합니다.

## 설정값 (공개 저장소라 비워 둠)

보안을 위해 원본의 비밀번호·키는 placeholder로 바꿨습니다.

| 항목 | 위치 | placeholder |
|---|---|---|
| MySQL 비밀번호 | `calendar/DBConnection.cs`, `calendar/DBHelper.cs`, `calendar/Mypage.cs`, `calendar/premium.cs`, `ChatServer/Program.cs` | `YOUR_DB_PASSWORD` |
| Gmail 발신 계정·앱 비밀번호 (초대 메일) | `calendar/emailSend.cs` | `YOUR_GMAIL_ADDRESS@gmail.com`, `YOUR_GMAIL_APP_PASSWORD` |
| 공휴일 API 서비스 키 (공공데이터포털) | `calendar/Services/HolidayService.cs` | `YOUR_DATA_GO_KR_SERVICE_KEY` |

> 메일 초대와 공휴일 표시는 위 값을 넣어야 동작하며, 나머지 기능은 MySQL 설정만으로 실행됩니다.
