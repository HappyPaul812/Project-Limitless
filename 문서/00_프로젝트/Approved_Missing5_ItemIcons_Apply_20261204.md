# 승인 아이템 아이콘 5종 제품 연결 · 2026-12-04

기준 `18ca8874`, 제품 `33e7d89a`, 로컬 브랜치 `codex/integrated-art-loot-20261204`. 대표 최종 승인 후 납품 ZIP `LIMITLESS_ItemIcons_Missing5_Original_20261204.zip`의 Art PNG 5장만 적용했습니다. ZIP SHA256 `98395ba9c3558ee669579636b18d309ae2757f800010d8349c4dcf82c42d59ad`. [승인 전 실물 검수](Missing5_Icons_North_Monster_Audit_20261204.md).

## 적용 대조

| ItemId | Sprite GUID · fileID 21300000 | 적용 PNG SHA256 |
| --- | --- | --- |
| `material_moss_beetle_shell` | `5709a4e706184a7da848d06053e534ca` | `9bed4a60ad5e4877a18a4610b68fe1263e02aa35564f0c4efce8a4abf14a8bac` |
| `material_shade_bat_wing` | `a79c36563ff5461ca23c0dc6024128bc` | `09bef0765ee483afb5943aa4d7eff18649f219048a79aee8f4238c31534008e5` |
| `material_grave_wight_fragment` | `059157de41ba482388c8b501ff976819` | `9d8c927d7cebaf762e19059ef9e11d36e7b9355fec9112c364a229938dcd3365` |
| `thaw_ointment` | `68f57e550010499abcf0952b65ad97e4` | `5f2827fd3ea83594e8eccd54e5712bef0b91ee7eeba9bd26bc437bed9b20957e` |
| `warm_fish_cake_soup` | `ef136443ffc34fe1bf10861f47226a37` | `ae51bb0e9085004d0866daa9f263c594589c57f024e13033e97c013dbe906565` |

제품 차이는 PNG·메타 5쌍 및 ItemDefinition의 참조 한 줄씩입니다. 기존 승인 아이콘과 동일한 단일 Sprite·알파·Bilinear·PPU 설정을 사용했습니다. 기존 흰 사각형은 Sprite가 비어 있을 때의 uGUI 표시였으며 참조 연결로 해당 행에서 사라집니다. 기존 흰색 틴트, 아이템 ID·가격·효과·수치·드롭률, 기존 아이콘과 탈렌트 자산을 보존했습니다.

## 화면 범위

- Unity 6000.6.5f1 격리 숨김 배치, 합성 슬롯, 표적 30 PASS, 종료 0, C# 컴파일 오류 0. 초기 Unity Search 예외는 로그에 남아 있습니다. 기존 제품 Canvas의 오프스크린 렌더이며 실제 GameView 창과 물리 입력은 미검증입니다.
- 인벤토리·판매에서 5종의 연결된 Sprite를 확인했습니다. 판매의 마지막 행은 QA에서만 목록을 한 행 옮겨 추가 캡처했습니다. 원정 쉼터 간이 보급의 실제 구매 카탈로그에는 해빙 연고가 있고 나머지 4종은 구매 품목이 아닙니다.
- 실제 승리 결과에서 확정 지급으로 구성한 합성 전투의 전리품 3종 이름·수량과 기존 탈렌트 아이콘을 확인했습니다. 승리 결과의 아이템 행은 기존 텍스트 표시입니다.
- 인벤토리 실제 렌더에서 50px·40px의 실루엣과 30px의 품목 구별을 확인했습니다. 30px에서 날개막 뼈대와 연고 장식의 세부는 줄었습니다. 20px는 참고용으로만 기록했습니다.
- 증거 위치 `Temp/ApprovedMissing5Apply20261204/`. `Inventory_ActualSizes_UnityOffscreen.png` SHA256 `b50aa455ea1a9663eb8b059814b5a79201d665cd4c4f113c445d1ca771a4c80f`, `Shop_Sell_Victory_UnityOffscreen.png` SHA256 `3d206833b9f3f8c37e56011fa877ee7987205cbdb36faab13794682bd6513c0d`, `Unity_ApprovedMissing5.log` SHA256 `e5bdf80671c23f5da8e4c986308eea6e27670dab2c883423604b12e884f24c8b`.
- 개인 Save/UserData, #85 HOLD, 서리들쥐 `295e2816` 보호. main 병합·원격 Push 없음.
