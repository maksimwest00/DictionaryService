# Состояние проекта на конец сессии (29.11.2026)

## Исправлено в этой сессии
- Слэш в `deleteLocation` URL (`/locations/${id}`)
- Env переменная `API_PROXY_TARGET` для rewrites в next.config.ts
- Удалён `totalPages`, `isLoading`, `skeletonCount` из хука и DataState
- Удалена вся логика positions (entities/position, app/positions, features/positions-list, routes, sidebar)
- shadcn компоненты разделены на `shared/ui/shadcn/` и `shared/ui/custom/`
- Унифицирован `cn` — локальная утилита удалена, везде пакет `cn`
- `allowScripts` удалён из package.json (используется npm)
- Нарушение FSD исправлено: location-card импортирует DeleteLocation из публичного API, delete-location.tsx импортирует useDeleteLocation из локального пути
- Добавлен window.confirm для удаления локации

## Оставшиеся минусы (неисправленные)
1. **EnvelopeError** — потенциальный краш при пустых массивах (`errors[0].messages[0]` в src/shared/api/errors.ts:14)
2. **handleFormError** — хрупкий маппинг по тексту сообщения вместо `invalidField`/`code` (src/shared/lib/handle-form-error.ts)
3. **Нет обработки HTTP-ошибок вне конверта** — AxiosError не дифференцируется
4. **next: ^16.4.6** — caret-версия при запиненном React (package.json)
5. **float totalPages в queries.ts** — работает, но название путает (src/entities/location/queries.ts:17)
6. **Нет тестов** — ни unit, ни e2e

## Осознанно оставлено
- ESLint-ошибка в use-mobile.ts — registry-версия с eslint-disable

## Файлы документации
- ARCHITECTURE.md — подробное описание FSD архитектуры
- README.md — пустой по запросу пользователя
