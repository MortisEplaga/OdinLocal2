# Модуль «Задачи»

Скрипт установки: `db/tasks_module.sql` — запускается вручную на рабочей базе.

## Объекты

Таблицы: `TSK_TASKS`, `TSK_ASSIGNEES`, `TSK_STAGES`, `TSK_COMMENTS`, `TSK_PRIORITY`.
Функции: `fn_TaskUserName`, `fn_TaskAssignees`.
Процедуры: `sp_TaskAdd`, `sp_TaskEdit`, `sp_TaskDelete`, `sp_TaskSelect`, `sp_TasksSelect`,
`sp_TaskCountersSelect`, `sp_TaskAssigneeAdd`, `sp_TaskAssigneeDelete`, `sp_TaskAssigneesSelect`,
`sp_TaskStageAdd`, `sp_TaskStageEdit`, `sp_TaskStageDelete`, `sp_TaskStagesSelect`,
`sp_TaskCommentAdd`, `sp_TaskCommentEdit`, `sp_TaskCommentsSelect`.

Скрипт идемпотентный: таблицы создаются при отсутствии, процедуры и функции пересоздаются.
Если на процедуры выданы права ролям — после повторного запуска их нужно выдать заново.

## Статусы

Задача: 1 New, 2 In progress, 3 On approval, 4 Done, 5 Cancelled. Статус не хранится,
а считается по этапам: все этапы подтверждены — Done, есть этап на подтверждении — On approval,
есть этап в работе — In progress, иначе New. Признак отмены — `TSK_TASKS.canceldate`.

Этап: 1 New → 2 In progress → 3 On approval → 4 Approved, из 3 или 4 можно вернуть в 5 Returned.

Права проверяются в процедурах: создавать, править и удалять задачу, менять исполнителей и этапы
может только автор; стартовать и отправлять на подтверждение — только исполнитель этапа;
подтверждать и возвращать — только контролёр; комментировать — любой участник задачи,
править свой комментарий — только его автор.

Контролёр обязателен: подтвердить этап может только он, поэтому без контролёра задача не закроется.

## Приложение

Вкладка Personnel → группа Tasks.

* `frm_Tasks` — список с фильтрами и счётчиками;
* `frm_TaskEdit` — создание и правка задачи, исполнители, этапы;
* `frm_TaskCard` — описание задачи, этапы с подтверждением, комментарии с правкой своего,
  отмена задачи, переход в правку.
