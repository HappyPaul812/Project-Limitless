# Issue #124 공용 소형 HP·MP 물약 원화 — 2026-11-30

[외부 애셋 감사](https://github.com/HappyPaul812/Project-Limitless/issues/124#issuecomment-7276420934)와 기존 시작 마을 상점의 승인 Sprite를 대조했습니다. 브랜치 `codex/chapter3-integration-20261130`, 제품 `85fe616866bf69a46bf34f9549a664890fd19b67`.

- 공용 `HealingPotionSmall`·`ManaPotionSmall` ItemDefinition의 icon GUID와 tint만 변경했습니다. 각각 기존 승인 `StarterVillageShop_HP_Original128`·`StarterVillageShop_MP_Original128` Sprite를 원색으로 표시합니다. 두 PNG의 바이트와 GUID·메타는 유지했습니다.
- 공용 인벤토리와 상점 모두 `item.Icon`·`item.IconTint`를 사용합니다. 시작 마을 상점만 별도 표시하던 분기는 정리했습니다. 전투 획득 결과의 물약 행은 이름과 수량으로 표시됩니다. 기존 획득 서비스로 들어간 합성 물약을 실제 인벤토리에서 확인했습니다.
- Unity 6000.6.5f1 실제 GameView에서 공용 인벤토리 50px, 시작 마을 및 아르벨 카탈로그를 연 상점 UI 64px에서 같은 Sprite와 원색 확인. 종료 코드 0. 보조 정적 축소 24px에서도 둥근 HP 병과 뾰족한 MP 마개 형태가 구분됩니다. 로그와 화면은 `Temp/SharedPotions1241130`.
- 기존 외부 소형 HP·MP 물약 GUID의 제품 직렬화 참조가 사라졌습니다. 외부 PNG는 보관합니다. 아이템 ID·HP +30·MP +12·설명·가격·획득 및 사용 경로 유지. 초기 검증기는 상점 소유자 없이 열어 실패했으며 유효 소유자로 재검수했습니다.
- 기존 RockNorth/환경 감사 미커밋 작업은 이 커밋 범위 밖으로 보존했습니다. LOCAL_COMMITTED / REMOTE_NOT_PUSHED. main 병합 없음.
