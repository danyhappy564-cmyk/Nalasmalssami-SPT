<p align="center">
  <a href="README.md"><img alt="한국어 (현재 문서)" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%98%84%EC%9E%AC%20%EB%AC%B8%EC%84%9C-1f6feb?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English" src="https://img.shields.io/badge/English-Read%20in%20English-6e7681?style=for-the-badge"></a>
</p>

# 나랏말싸미 (Nalasmalssami) — SPT 4.1 아이템 태그 한글 입력 모드

---

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

**Original Works:**

1. **FalconPilot** — SPT Tag over name
   - Repository: [FalconPilot/spt-tag-over-name](https://github.com/FalconPilot/spt-tag-over-name)
2. **acidphantasm** — More Tag Colours
   - Repository: [acidphantasm/acidphantasm-moretagcolours](https://github.com/acidphantasm/acidphantasm-moretagcolours)

- **License:** 나랏말싸미 MIT (Copyright (c) 2026 R_F). 가져온 코드의 원본도 둘 다 MIT — FalconPilot (c) 2026, acidphantasm (c) 2025. 원문은 [`THIRD-PARTY-NOTICES.md`](THIRD-PARTY-NOTICES.md)

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## 변경 이력

전체 변경 이력 10개는 [`changelog/`](changelog/) 폴더에 10개씩 나눠 있습니다 (번호가 클수록 최신, 최신 파일: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). 릴리즈별 요약은 [Releases](../../releases).

---

## 이 모드가 하는 일

| 기능 | 설명 | 출처 |
|---|---|---|
| **한글 태그 입력** | 아이템 태그에 한글을 쓸 수 있게 함 (핵심 기능) | 오리지널 |
| 한글 글꼴 보강 | 한글이 네모(□)로 보이면 한글 글꼴을 예비 글꼴로 붙임 | 오리지널 |
| 조합 중인 글자 살리기 | 마지막 글자가 밑줄(조합 중) 상태일 때 저장해도 안 사라지게 | 오리지널 |
| 입력기 강제 켜기 | 태그 칸에서 한/영 전환이 안 될 때를 위한 안전장치 | 오리지널 |
| 최대 글자 수 조절 | 태그 글자 수 한도를 바꿈(0 = 게임 기본) | 오리지널 |
| **태그를 이름 위에** | 태그가 있으면 아이템 짧은 이름을 숨겨서 태그가 잘리지 않게 | [FalconPilot / spt-tag-over-name](https://github.com/FalconPilot/spt-tag-over-name) |
| **태그 색상 확장** | 태그 색 7개 → 18개 + 회색 9단계, 색은 F12에서 직접 지정 | [acidphantasm / acidphantasm-moretagcolours](https://github.com/acidphantasm/acidphantasm-moretagcolours) |
| 색 선택 창 안전장치 | 색이 많은 모드를 쓰다 뺐을 때 태그 창이 안 열리는 문제 방지 | 오리지널 |
| **태그 글자색 자동 대비** | 밝은 색 막대(노랑·밝은 회색 등)면 글자를 검게 | 오리지널 |
| **태그 프리셋 버튼** | 태그 창 아래에 "팔 것", "퀘템" 같은 버튼 — 누르면 글자·색이 바로 들어감 | 오리지널 |
| **태그로 창고 검색** | 창고 검색(돋보기) 창에서 태그 글자로도 찾기. `#팔`처럼 쓰면 태그만 | 오리지널 |
| **태그 글자 크기·굵기·모양·위치** | 작은 칸에서 한글이 잘 보이게 | 오리지널 |

### 왜 한글이 안 써졌나 (원인)

게임의 태그 입력 칸(`ValidationInputField` — 입력값을 검사하는 입력 칸)은 글자가 바뀔 때마다
"허용 문자 목록"에 없는 글자를 지워 버립니다. 태그 칸의 목록은 영문·숫자 위주라 한글을 치면 바로 사라졌습니다.
나랏말싸미는 **태그 창 입력 칸 하나에만** 이 목록에 한글을 추가합니다(닉네임 칸 등 다른 입력 칸은 그대로).

## 설치

1. `Nalasmalssami-1.1.5.zip`을 SPT 폴더(`E:\SPT 4.1`)에 풀기 → `BepInEx\plugins\Nalasmalssami\Nalasmalssami.dll`
2. 서버 모드는 없습니다(클라이언트 전용).

## F12 설정 (바꾸면 바로 적용)

| 분류 | 설정 | 기본값 | 설명 |
|---|---|---|---|
| 0. 정보 | 원본 모드 감지 | — | 원본 두 모드 설치 여부(읽기 전용) |
| | 디버그 로그 | 끔 | 켜면 동작 하나하나를 LogOutput.log에 `[디버그]` 줄로 기록. 제보할 때만 켜기 |
| | 지금 상태 기록 (1회) | 끔 | 체크하면 기능별 켜짐/실패·설정값·입력기·열린 창 상태를 한 번 기록하고 자동으로 꺼짐 |
| 1. 한글 입력 | 한글 태그 입력 허용 | 켬 | 끄면 게임 기본 규칙 |
| | 허용 문자 범위 | 한글 | `한글` / `한글 + 일본어·한자` / `모든 문자`(제어 문자만 제외) |
| | 최대 글자 수 | 0 | 0 = 게임 기본, 최대 64 |
| | 입력기(IME) 강제 켜기 | 켬 | 태그 칸에 커서가 있을 때만 |
| | 저장 시 조합 중인 글자 살리기 | 켬 | |
| | 한글 글꼴 보강 | 켬 | 게임 안 한글 글꼴 → 없으면 윈도우 '맑은 고딕' |
| 2. 태그를 이름 위에 | 태그 있으면 아이템 이름 숨기기 | 켬 | 원본은 인벤토리를 다시 열어야 적용됐지만, 여기선 바로 적용 |
| 3. 태그 색상 확장 | 태그 색상 확장 사용 | 켬 | 끄면 게임 기본 7색 |
| | 회색 9단계 포함 | 켬 | 색 선택 창에 회색 표시 여부 |
| | 태그 창 크게 | 켬 | 450×260 |
| | 색 01 ~ 색 18 | 원본과 같음 | 색 바꾸면 인벤토리 태그 색도 바로 바뀜 |
| 4. 태그 글자 모양 | 태그 글자색 자동 대비 | 켬 | 막대가 밝으면 검은 글씨. 게임 기본 7색은 전부 흰 글씨 그대로 |
| | 검은 글씨 기준 밝기 | 0.5 | 기본값이면 2·3·4·5번 색과 밝은 회색 4단계가 검은 글씨 |
| | 태그 글자 크기 | 1.0 | 0.7 ~ 1.5배 |
| | 태그 한글 모양 | 깔끔하게 (테두리 없음) | `이름 글자처럼 (테두리)`로 바꾸면 아이템 이름과 같은 테두리 글자(두꺼워 보임) |
| | 태그 글자 굵기 | 게임 기본 | `굵게` / `안 굵게`는 강제로 켜고 끔 |
| | 태그 글자 위치 (좌우) | 0 | -10 ~ 10픽셀, + = 오른쪽. 막대는 그대로, 글자만 이동 |
| | 태그 글자 위치 (위아래) | 0 | -10 ~ 10픽셀, + = 위쪽 |
| 5. 태그 프리셋 | 태그 프리셋 버튼 | 켬 | |
| | 프리셋 목록 | `팔 것=1, 퀘템=3, 보관=6, 은신처=4, 수리=2` | 쉼표로 구분, `=색번호`는 선택(색번호 = F12 '색 01'이 1). 최대 10개 |
| | 누르면 바로 저장 | 끔 | 켜면 누르는 즉시 저장하고 창 닫힘 |
| | 버튼 위치 | 창 아래 | `창 아래` / `창 위` — 화면 밖으로 나가면 바꾸기 |
| 6. 태그 검색 | 태그로 창고 검색 | 켬 | 이름 또는 태그에 검색어가 있으면 찾음. `#검색어` = 태그만 |

- 태그 창이 열린 상태에서 한글 설정·프리셋 목록을 바꿔도 바로 적용됩니다. 색 선택 창의 색 목록은 태그 창을 다시 열면 바뀝니다.
- 검색 창이 열린 상태에서 "태그로 창고 검색"을 바꾸면 결과가 바로 다시 계산됩니다.
- 프리셋의 색번호가 지금 색 선택 창에 없는 번호면(예: 색상 확장을 끄고 8번 이상) 글자만 들어갑니다.

## 원본 모드와 같이 쓸 때

원본 모드를 따로 설치해도 충돌하지 않게 했습니다.

- **TagOverName이 설치되어 있으면** → 나랏말싸미의 "태그를 이름 위에"는 자동으로 꺼지고 원본이 처리합니다.
- **MoreTagColours가 설치되어 있으면** → 나랏말싸미의 "태그 색상 확장"은 자동으로 꺼지고 원본이 처리합니다.
- 꺼진 기능은 F12에 `(원본 모드 사용 중 — 꺼짐)`으로 표시되고 바꿀 수 없습니다. `0. 정보 → 원본 모드 감지`에서도 확인할 수 있습니다.
- 한글 입력·글꼴 보강·색 선택 창 안전장치·글자 모양·프리셋·태그 검색은 원본에 없는 기능이라 항상 동작합니다. 글자색 대비는 실제 막대 색을 보고 정하므로 MoreTagColours 색에도 맞게 동작합니다.
- 색 번호 순서와 기본 색을 MoreTagColours와 똑같이 맞춰서, 두 모드를 바꿔 써도 같은 태그가 같은 색으로 보입니다.

## 주의

- 태그 색은 프로필에 "번호"로 저장됩니다. 색상 확장을 끄거나 모드를 빼면 8번 이후 색으로 단 태그는 1번 색으로 보입니다(태그 글자와 번호는 그대로 남아 있어서, 다시 켜면 원래 색).
- 한글 태그는 프로필에 그대로 저장됩니다. 모드를 빼도 태그 글자는 남고 표시도 되지만, 그 태그 창을 다시 열면 게임 기본 규칙이 한글을 지울 수 있습니다.
- `모든 문자`에서 이모지처럼 글꼴에 없는 글자는 네모로 보일 수 있습니다.

## 검증 상태

- `dotnet build` 성공 (경고 0) — 리눅스 컨테이너, BepInEx 5.4.23.2 + Unity 2021.3 참조.
- 게임 클래스·멤버 이름은 SPT 4.1 `Assembly-CSharp.dll` 디컴파일로 대조.
- 허용 문자 정규식은 게임 플래그 조합 2,000가지로 패턴 오류 0건, 한글(입력 중 낱자 포함) 통과를 확인.
- 1.1.0 추가분: 게임 멤버 이름(저장 버튼·색 선택 칸·창고 검색 `CheckItem` 등) 디컴파일 대조, 프리셋 목록 해석·대비 기준 계산 테스트.
- 1.1.1 인게임 확인(사용자 테스트): 한글 입력·저장, 아이템 상세 창의 한글 태그, 나머지 기능은 정상 동작. 인벤토리 칸 태그의 한글만 안 보임 → 1.1.2 글꼴 교체로도 안 보임(사용자 확인) → 1.1.3 정밀 검사 로그 추가 → 1.1.2 로그로 글꼴 문제 아님 확인 → 1.1.4에서 칸 넘침 방식 변경 → **인게임 확인: 칸 태그 한글 정상 표시**(제작자 테스트, 짧은 태그·긴 태그 모두). 1.1.5 변경분(굵기 고정·모양·위치 설정)은 아직 인게임 미확인.

## 문제가 생겼을 때 (제보 방법)

1. F12 → `0. 정보` → **디버그 로그** 켜기
2. 문제를 한 번 재현(예: 태그 창 열고 한글 입력 → 저장, 프리셋 누르기, `#태그` 검색)
3. 태그 창을 연 채로 **지금 상태 기록 (1회)** 체크
4. `BepInEx/LogOutput.log`를 보내기 — `[디버그]`, `나랏말싸미 … 상태 기록` 줄이 들어 있습니다
5. 끝나면 디버그 로그 끄기(입력할 때마다 줄이 쌓입니다. 반복되는 종류는 자동으로 개수 제한)

## 직접 빌드

```
dotnet build -c Release            # 기본 SPT 경로: E:\SPT 4.1
dotnet build -c Release -p:SPTPath="D:\SPT"
```

빌드하면 `BepInEx\plugins\Nalasmalssami\`에 바로 복사되고 `release\Nalasmalssami-1.1.5.zip`이 만들어집니다.
게임 어셈블리(`Assembly-CSharp`, TextMeshPro)는 참조하지 않고 이름으로 찾습니다 — 게임 업데이트로 이름이 바뀌면
그 기능만 꺼지고 로그에 남습니다.

## 크레딧

- **FalconPilot** — [SPT Tag over name](https://github.com/FalconPilot/spt-tag-over-name) (MIT). `src/Features/TagOverName.cs`의 동작 원리와 코드.
- **acidphantasm** — [More Tag Colours](https://github.com/acidphantasm/acidphantasm-moretagcolours) (MIT). `src/Features/TagColours.cs`의 색상표 확장 방식과 기본 색상값.
- 나랏말싸미 — R_F
