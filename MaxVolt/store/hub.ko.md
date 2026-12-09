MaxVolt Mods는 EM26용으로 만드는 모든 모드의 기반입니다. 그 자체로는 게임을 바꾸지 않습니다. 모드 로더를 설치하고, 구독 중인 MaxVolt 모드를 모두 불러옵니다. 압축 파일이나 폴더를 만질 필요 없도록 만들었습니다. 한 번 설정하면, 그 뒤로는 모드마다 구독만 하면 됩니다.

## 설치

1. 이 아이템 구독.
2. 아래 한 줄을 Steam에 한 번만 붙여 넣기: Esports Manager 2026 → 속성 → 실행 옵션.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. 끝. 첫 실행은 조금 오래 걸리고, 그 뒤로는 평소와 같습니다.

## MaxVolt.cmd가 하는 일

1. 모드 로더(BepInEx)와 허브를 이 아이템 폴더에서 게임 폴더로 복사하거나 업데이트합니다.
2. 게임 버전을 확인합니다. 게임은 업데이트됐는데 모드가 아직이면, 모드 로더를 새 버전에 맞게 스스로 조정합니다. 한 번만, 약 1분 정도 걸리며 작은 창이 표시됩니다. 이 아이템에 포함된 도구(regen 폴더)만 사용하고 아무것도 다운로드하지 않습니다. 실패하면 모드가 업데이트될 때까지 튕기지 않도록 모드 없이 게임을 시작합니다.
3. 게임을 시작합니다.

인터넷에 접속하지 않으며 게임 폴더 밖은 아무것도 바꾸지 않습니다. 일반 텍스트 파일이라 우클릭 후 메모장으로 열면 모든 줄을 볼 수 있습니다. 같은 파일이 [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/MaxVolt.cmd)에도 있습니다. regen\regen.ps1도 마찬가지이며 [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/regen/regen.ps1)에 있습니다.

## 구성

- 메인 메뉴의 MAXVOLT MODS 항목: 모드 목록과 모드별 스위치, 설정.
- MaxVolt 모드는 구독에서 자동으로 불러오고, 업데이트도 자동입니다. 구독하면 다음 실행부터 작동합니다.
- 다른 모드의 BepInEx가 이미 설치돼 있으면 그대로 두며, 아무것도 망가지지 않습니다.
- 게임 언어로 표시되며, 20개 언어를 모두 지원합니다.

## MaxVolt 모드

- Auto Sponsors: 팀이 실제로 얻을 수 있는 최고의 스폰서와 계약하고, 퀘스트 보상을 받고, 더 좋은 장비를 장착합니다.
- Rewind: 언제든 커리어 저장(F5), 몇 초 만에 불러오기(F9), 매 경기 전 자동 사본. 경기 도중 게임이 꺼져도 '계속'이 몰수패 대신 경기 전으로 돌려줍니다.
- Player Forge: 커리어 안에서 원하는 선수를 만들고(F7), 기존 선수를 편집하고, 짧은 코드로 공유합니다.
- Auto Inbox: 스팸 메일과 스카우트 추천 없음, 항공권·호텔, 소송, 확인만 하는 메일, 남는 돈까지 모드가 처리합니다.
- Cash Menu: 돈 치트 메뉴(F2), 팀과 아카데미의 모든 예산을 추가하거나 설정합니다. MAXVOLT MODS에서 켜기 전까지는 꺼져 있습니다.

## 제거 방법

먼저 실행 옵션의 그 한 줄을 지우고, 그다음 구독을 해제합니다. 한 줄이 남은 채로 구독만 해제하면 Steam이 게임을 실행하지 못합니다. 로더까지 지우려면 게임 폴더에서 winhttp.dll, doorstop_config.ini, .doorstop_version과 BepInEx, dotnet 폴더를 삭제합니다.

## 후원

이 모드들 덕분에 신경 쓸 일이 줄었다면, [Ko-fi](https://ko-fi.com/maxvolt)에서 커피 한 잔 후원은 언제나 환영입니다 (우크라이나는 [Donatello](https://donatello.to/maksymtsapok)). 창작마당 페이지의 평가와 댓글도 큰 힘이 됩니다.

소스 코드는 [GitHub](https://github.com/maksymtsapok/maxvolt-mods)에 공개되어 있습니다.

MaxVolt
