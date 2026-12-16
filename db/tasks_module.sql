/* =====================================================================================
   Odin ERP - модуль ЗАДАЧИ  (префикс объектов: tsk_)
   -------------------------------------------------------------------------------------
   Что делает скрипт:
     1. Создаёт справочники статусов, приоритетов и статусов этапов.
     2. Создаёт таблицы: tsk_tasks, tsk_assignees, tsk_stages, tsk_comments, tsk_history.
     3. Создаёт скалярную функцию dbo.fn_TaskAssignees (список исполнителей строкой).
     4. Создаёт хранимые процедуры sp_Tasks* / sp_Task*.

   Совместимость: SQL Server 2008 и выше (без STRING_AGG / CONCAT / THROW / IIF).
   Скрипт идемпотентный: таблицы создаются только если их нет, процедуры пересоздаются.
   Внешние ключи на bas_users НЕ создаются намеренно (чтобы не зависеть от структуры
   базовых таблиц и не ломать установку на существующих базах).

   Запуск: целиком в SSMS на рабочей БД (в режиме, где разрешено создание объектов).
   ВАЖНО: после накатки нужно открыть вкладку "Personnel" у пользователей -
   она управляется таблицей прав меню (sp_SelectUserTabs), запись для вкладки
   Personnel должна быть включена тем, кому нужен доступ к задачам.
   ===================================================================================== */

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* =====================================================================================
   1. СПРАВОЧНИКИ
   ===================================================================================== */

IF OBJECT_ID('dbo.tsk_status','U') IS NULL
BEGIN
    CREATE TABLE dbo.tsk_status
    (
        id        int          NOT NULL,
        code      varchar(20)  NOT NULL,
        name      nvarchar(60) NOT NULL,
        sortorder int          NOT NULL,
        CONSTRAINT PK_tsk_status PRIMARY KEY CLUSTERED (id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.tsk_status WHERE id = 1)
    INSERT dbo.tsk_status (id, code, name, sortorder) VALUES (1, 'NEW',        'New',         1);
IF NOT EXISTS (SELECT 1 FROM dbo.tsk_status WHERE id = 2)
    INSERT dbo.tsk_status (id, code, name, sortorder) VALUES (2, 'INPROGRESS', 'In progress', 2);
IF NOT EXISTS (SELECT 1 FROM dbo.tsk_status WHERE id = 3)
    INSERT dbo.tsk_status (id, code, name, sortorder) VALUES (3, 'ONAPPROVAL', 'On approval', 3);
IF NOT EXISTS (SELECT 1 FROM dbo.tsk_status WHERE id = 4)
    INSERT dbo.tsk_status (id, code, name, sortorder) VALUES (4, 'DONE',       'Done',        4);
IF NOT EXISTS (SELECT 1 FROM dbo.tsk_status WHERE id = 5)
    INSERT dbo.tsk_status (id, code, name, sortorder) VALUES (5, 'CANCELLED',  'Cancelled',   5);
GO

IF OBJECT_ID('dbo.tsk_stagestatus','U') IS NULL
BEGIN
    CREATE TABLE dbo.tsk_stagestatus
    (
        id        int          NOT NULL,
        code      varchar(20)  NOT NULL,
        name      nvarchar(60) NOT NULL,
        sortorder int          NOT NULL,
        CONSTRAINT PK_tsk_stagestatus PRIMARY KEY CLUSTERED (id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.tsk_stagestatus WHERE id = 1)
    INSERT dbo.tsk_stagestatus (id, code, name, sortorder) VALUES (1, 'NEW',        'New',          1);
IF NOT EXISTS (SELECT 1 FROM dbo.tsk_stagestatus WHERE id = 2)
    INSERT dbo.tsk_stagestatus (id, code, name, sortorder) VALUES (2, 'INPROGRESS', 'In progress',  2);
IF NOT EXISTS (SELECT 1 FROM dbo.tsk_stagestatus WHERE id = 3)
    INSERT dbo.tsk_stagestatus (id, code, name, sortorder) VALUES (3, 'ONAPPROVAL', 'On approval',  3);
IF NOT EXISTS (SELECT 1 FROM dbo.tsk_stagestatus WHERE id = 4)
    INSERT dbo.tsk_stagestatus (id, code, name, sortorder) VALUES (4, 'APPROVED',   'Approved',     4);
IF NOT EXISTS (SELECT 1 FROM dbo.tsk_stagestatus WHERE id = 5)
    INSERT dbo.tsk_stagestatus (id, code, name, sortorder) VALUES (5, 'RETURNED',   'Returned',     5);
GO

IF OBJECT_ID('dbo.tsk_priority','U') IS NULL
BEGIN
    CREATE TABLE dbo.tsk_priority
    (
        id        int          NOT NULL,
        code      varchar(20)  NOT NULL,
        name      nvarchar(60) NOT NULL,
        colour    varchar(9)   NOT NULL,
        sortorder int          NOT NULL,
        CONSTRAINT PK_tsk_priority PRIMARY KEY CLUSTERED (id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.tsk_priority WHERE id = 1)
    INSERT dbo.tsk_priority (id, code, name, colour, sortorder) VALUES (1, 'LOW',      'Low',      '#8FA9C4', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.tsk_priority WHERE id = 2)
    INSERT dbo.tsk_priority (id, code, name, colour, sortorder) VALUES (2, 'NORMAL',   'Normal',   '#4F81BD', 2);
IF NOT EXISTS (SELECT 1 FROM dbo.tsk_priority WHERE id = 3)
    INSERT dbo.tsk_priority (id, code, name, colour, sortorder) VALUES (3, 'HIGH',     'High',     '#E3A21A', 3);
IF NOT EXISTS (SELECT 1 FROM dbo.tsk_priority WHERE id = 4)
    INSERT dbo.tsk_priority (id, code, name, colour, sortorder) VALUES (4, 'CRITICAL', 'Critical', '#C0504D', 4);
GO

/* =====================================================================================
   2. ТАБЛИЦЫ
   ===================================================================================== */

IF OBJECT_ID('dbo.tsk_tasks','U') IS NULL
BEGIN
    CREATE TABLE dbo.tsk_tasks
    (
        id           int           IDENTITY(1,1) NOT NULL,
        subject      nvarchar(300) NOT NULL,
        description  nvarchar(max) NULL,
        priorityid   int           NOT NULL CONSTRAINT DF_tsk_tasks_priority  DEFAULT (2),
        statusid     int           NOT NULL CONSTRAINT DF_tsk_tasks_status    DEFAULT (1),
        authorid     int           NOT NULL,
        controllerid int           NULL,
        createdate   datetime      NOT NULL CONSTRAINT DF_tsk_tasks_created   DEFAULT (GETDATE()),
        duedate      datetime      NULL,
        startdate    datetime      NULL,
        donedate     datetime      NULL,
        lastupdate   datetime      NULL,
        lastupdateby int           NULL,
        isdeleted    bit           NOT NULL CONSTRAINT DF_tsk_tasks_isdeleted DEFAULT (0),
        CONSTRAINT PK_tsk_tasks PRIMARY KEY CLUSTERED (id)
    );

    CREATE INDEX IX_tsk_tasks_status     ON dbo.tsk_tasks (statusid, duedate);
    CREATE INDEX IX_tsk_tasks_author     ON dbo.tsk_tasks (authorid);
    CREATE INDEX IX_tsk_tasks_controller ON dbo.tsk_tasks (controllerid);
END;
GO

IF OBJECT_ID('dbo.tsk_assignees','U') IS NULL
BEGIN
    CREATE TABLE dbo.tsk_assignees
    (
        taskid    int      NOT NULL,
        userid    int      NOT NULL,
        addedby   int      NULL,
        addeddate datetime NOT NULL CONSTRAINT DF_tsk_assignees_addeddate DEFAULT (GETDATE()),
        CONSTRAINT PK_tsk_assignees PRIMARY KEY CLUSTERED (taskid, userid),
        CONSTRAINT FK_tsk_assignees_task FOREIGN KEY (taskid) REFERENCES dbo.tsk_tasks (id)
    );

    CREATE INDEX IX_tsk_assignees_user ON dbo.tsk_assignees (userid);
END;
GO

IF OBJECT_ID('dbo.tsk_stages','U') IS NULL
BEGIN
    CREATE TABLE dbo.tsk_stages
    (
        id           int            IDENTITY(1,1) NOT NULL,
        taskid       int            NOT NULL,
        seq          int            NOT NULL CONSTRAINT DF_tsk_stages_seq DEFAULT (1),
        name         nvarchar(200)  NOT NULL,
        description  nvarchar(max)  NULL,
        assigneeid   int            NULL,
        duedate      datetime       NULL,
        statusid     int            NOT NULL CONSTRAINT DF_tsk_stages_status DEFAULT (1),
        startdate    datetime       NULL,
        submitdate   datetime       NULL,
        approvedby   int            NULL,
        approveddate datetime       NULL,
        comment      nvarchar(1000) NULL,
        createdby    int            NULL,
        createdate   datetime       NOT NULL CONSTRAINT DF_tsk_stages_createdate DEFAULT (GETDATE()),
        CONSTRAINT PK_tsk_stages PRIMARY KEY CLUSTERED (id),
        CONSTRAINT FK_tsk_stages_task FOREIGN KEY (taskid) REFERENCES dbo.tsk_tasks (id)
    );

    CREATE INDEX IX_tsk_stages_task     ON dbo.tsk_stages (taskid, seq);
    CREATE INDEX IX_tsk_stages_assignee ON dbo.tsk_stages (assigneeid);
    CREATE INDEX IX_tsk_stages_status   ON dbo.tsk_stages (statusid);
END;
GO

IF OBJECT_ID('dbo.tsk_comments','U') IS NULL
BEGIN
    CREATE TABLE dbo.tsk_comments
    (
        id         int           IDENTITY(1,1) NOT NULL,
        taskid     int           NOT NULL,
        stageid    int           NULL,
        userid     int           NOT NULL,
        comment    nvarchar(max) NOT NULL,
        createdate datetime      NOT NULL CONSTRAINT DF_tsk_comments_createdate DEFAULT (GETDATE()),
        isdeleted  bit           NOT NULL CONSTRAINT DF_tsk_comments_isdeleted DEFAULT (0),
        CONSTRAINT PK_tsk_comments PRIMARY KEY CLUSTERED (id),
        CONSTRAINT FK_tsk_comments_task FOREIGN KEY (taskid) REFERENCES dbo.tsk_tasks (id)
    );

    CREATE INDEX IX_tsk_comments_task ON dbo.tsk_comments (taskid, createdate);
END;
GO

IF OBJECT_ID('dbo.tsk_history','U') IS NULL
BEGIN
    CREATE TABLE dbo.tsk_history
    (
        id         int           IDENTITY(1,1) NOT NULL,
        taskid     int           NOT NULL,
        stageid    int           NULL,
        userid     int           NULL,
        action     varchar(30)   NOT NULL,
        comment    nvarchar(500) NULL,
        createdate datetime      NOT NULL CONSTRAINT DF_tsk_history_createdate DEFAULT (GETDATE()),
        CONSTRAINT PK_tsk_history PRIMARY KEY CLUSTERED (id),
        CONSTRAINT FK_tsk_history_task FOREIGN KEY (taskid) REFERENCES dbo.tsk_tasks (id)
    );

    CREATE INDEX IX_tsk_history_task ON dbo.tsk_history (taskid, createdate);
END;
GO

/* =====================================================================================
   3. ФУНКЦИИ
   ===================================================================================== */

IF OBJECT_ID('dbo.fn_TaskAssignees','FN') IS NOT NULL
    DROP FUNCTION dbo.fn_TaskAssignees;
GO
CREATE FUNCTION dbo.fn_TaskAssignees (@taskid int)
RETURNS nvarchar(max)
AS
BEGIN
    DECLARE @res nvarchar(max);

    SELECT @res = STUFF((
        SELECT ', ' + ISNULL(NULLIF(u.shortname, ''), ISNULL(u.name, '') + ' ' + ISNULL(u.surname, ''))
        FROM dbo.tsk_assignees a
        JOIN bas_users u ON u.id = a.userid
        WHERE a.taskid = @taskid
        ORDER BY u.surname, u.name
        FOR XML PATH(''), TYPE
    ).value('.', 'nvarchar(max)'), 1, 2, '');

    RETURN ISNULL(@res, '');
END;
GO

IF OBJECT_ID('dbo.fn_TaskUserName','FN') IS NOT NULL
    DROP FUNCTION dbo.fn_TaskUserName;
GO
CREATE FUNCTION dbo.fn_TaskUserName (@userid int)
RETURNS nvarchar(200)
AS
BEGIN
    DECLARE @res nvarchar(200);

    SELECT @res = ISNULL(NULLIF(u.shortname, ''), ISNULL(u.name, '') + ' ' + ISNULL(u.surname, ''))
    FROM bas_users u
    WHERE u.id = @userid;

    RETURN ISNULL(@res, '');
END;
GO

/* =====================================================================================
   4. ПЕРЕСЧЁТ СТАТУСА ЗАДАЧИ
   Статус задачи всегда выводится из этапов:
     все этапы подтверждены            -> Done (4)
     есть этап на подтверждении        -> On approval (3)
     есть этап в работе                -> In progress (2)
     иначе                             -> New (1)
   Отменённая задача (5) не меняется.
   ===================================================================================== */

IF OBJECT_ID('dbo.sp_TaskRecalcStatus','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaskRecalcStatus;
GO
CREATE PROCEDURE dbo.sp_TaskRecalcStatus
    @taskid int
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @status int, @cnt int, @done int, @pending int, @started int, @new int;
    DECLARE @taskstart datetime;

    SELECT @status = statusid, @taskstart = startdate
    FROM dbo.tsk_tasks
    WHERE id = @taskid AND isdeleted = 0;

    IF @status IS NULL OR @status = 5
        RETURN;

    SELECT @cnt     = COUNT(*),
           @done    = ISNULL(SUM(CASE WHEN statusid = 4 THEN 1 ELSE 0 END), 0),
           @pending = ISNULL(SUM(CASE WHEN statusid = 3 THEN 1 ELSE 0 END), 0),
           @started = ISNULL(SUM(CASE WHEN statusid IN (2, 3) THEN 1 ELSE 0 END), 0)
    FROM dbo.tsk_stages
    WHERE taskid = @taskid;

    IF @cnt = 0
        SET @new = CASE WHEN @taskstart IS NULL THEN 1 ELSE 2 END;
    ELSE IF @done = @cnt
        SET @new = 4;
    ELSE IF @pending > 0
        SET @new = 3;
    ELSE IF @started > 0
        SET @new = 2;
    ELSE IF @taskstart IS NOT NULL
        SET @new = 2;
    ELSE
        SET @new = 1;

    UPDATE dbo.tsk_tasks
       SET statusid   = @new,
           donedate   = CASE WHEN @new = 4 THEN ISNULL(donedate, GETDATE()) ELSE NULL END,
           startdate  = CASE WHEN @new >= 2 AND startdate IS NULL THEN GETDATE() ELSE startdate END,
           lastupdate = GETDATE()
     WHERE id = @taskid;
END;
GO

/* =====================================================================================
   5. СПИСОК ЗАДАЧ
   @scope: my | byme | toapprove | all | overdue
   @state: 0 - все, 1..5 - статус задачи, 6 - просроченные
   ===================================================================================== */

IF OBJECT_ID('dbo.sp_TasksList','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TasksList;
GO
CREATE PROCEDURE dbo.sp_TasksList
    @userid   int,
    @scope    varchar(20)   = 'my',
    @state    int           = 0,
    @search   nvarchar(200) = NULL,
    @datefrom datetime      = NULL,
    @datetill datetime      = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @scope IS NULL OR LTRIM(RTRIM(@scope)) = ''
        SET @scope = 'my';

    IF @search = N''
        SET @search = NULL;

    SELECT  t.id,
            'T-' + RIGHT('00000' + CONVERT(varchar(10), t.id), 5) AS taskno,
            t.subject,
            t.description,
            t.priorityid,
            p.name AS priority,
            p.colour AS prioritycolour,
            t.statusid,
            s.name AS status,
            s.code AS statuscode,
            t.authorid,
            dbo.fn_TaskUserName(t.authorid)     AS author,
            t.controllerid,
            dbo.fn_TaskUserName(t.controllerid) AS controller,
            t.createdate,
            t.duedate,
            t.startdate,
            t.donedate,
            (SELECT COUNT(*) FROM dbo.tsk_stages st WHERE st.taskid = t.id) AS stagescnt,
            (SELECT COUNT(*) FROM dbo.tsk_stages st WHERE st.taskid = t.id AND st.statusid = 4) AS stagesdone,
            (SELECT COUNT(*) FROM dbo.tsk_stages st WHERE st.taskid = t.id AND st.statusid = 3) AS stagespending,
            CAST(CASE WHEN (SELECT COUNT(*) FROM dbo.tsk_stages st WHERE st.taskid = t.id) = 0 THEN 0
                      ELSE (SELECT COUNT(*) FROM dbo.tsk_stages st WHERE st.taskid = t.id AND st.statusid = 4) * 100 /
                           (SELECT COUNT(*) FROM dbo.tsk_stages st WHERE st.taskid = t.id)
                 END AS int) AS progress,
            dbo.fn_TaskAssignees(t.id) AS assignees,
            CASE WHEN t.duedate IS NOT NULL AND t.statusid NOT IN (4, 5) AND t.duedate < GETDATE()
                 THEN 1 ELSE 0 END AS isoverdue,
            CASE WHEN EXISTS (SELECT 1 FROM dbo.tsk_assignees a WHERE a.taskid = t.id AND a.userid = @userid)
                 THEN 1 ELSE 0 END AS iamassignee,
            CASE WHEN EXISTS (SELECT 1 FROM dbo.tsk_stages st WHERE st.taskid = t.id AND st.assigneeid = @userid)
                 THEN 1 ELSE 0 END AS imstageassignee,
            CASE WHEN t.authorid = @userid OR t.controllerid = @userid
                 THEN 1 ELSE 0 END AS icontrol
    FROM dbo.tsk_tasks t
    JOIN dbo.tsk_status   s ON s.id = t.statusid
    JOIN dbo.tsk_priority p ON p.id = t.priorityid
    WHERE t.isdeleted = 0
      AND (
            @scope = 'all'
         OR (@scope = 'my' AND (
                 EXISTS (SELECT 1 FROM dbo.tsk_assignees a WHERE a.taskid = t.id AND a.userid = @userid)
              OR EXISTS (SELECT 1 FROM dbo.tsk_stages st WHERE st.taskid = t.id AND st.assigneeid = @userid)))
         OR (@scope = 'byme' AND t.authorid = @userid)
         OR (@scope = 'toapprove' AND t.controllerid = @userid)
         OR (@scope = 'overdue' AND t.duedate IS NOT NULL AND t.duedate < GETDATE() AND t.statusid NOT IN (4, 5))
          )
      AND (
            @state = 0
         OR (@state = 6 AND t.duedate IS NOT NULL AND t.duedate < GETDATE() AND t.statusid NOT IN (4, 5))
         OR (@state BETWEEN 1 AND 5 AND t.statusid = @state)
          )
      AND (
            @search IS NULL
         OR t.subject LIKE N'%' + @search + N'%'
         OR t.description LIKE N'%' + @search + N'%'
         OR dbo.fn_TaskAssignees(t.id) LIKE N'%' + @search + N'%'
         OR 'T-' + RIGHT('00000' + CONVERT(varchar(10), t.id), 5) LIKE N'%' + @search + N'%'
          )
      AND (@datefrom IS NULL OR t.createdate >= @datefrom)
      AND (@datetill IS NULL OR t.createdate < DATEADD(day, 1, @datetill))
    ORDER BY CASE WHEN t.statusid = 4 THEN 1 ELSE 0 END,
             CASE WHEN t.duedate IS NULL THEN 1 ELSE 0 END,
             t.duedate,
             t.id DESC;
END;
GO

/* =====================================================================================
   6. ОДНА ЗАДАЧА + СЧЁТЧИКИ
   ===================================================================================== */

IF OBJECT_ID('dbo.sp_TasksGet','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TasksGet;
GO
CREATE PROCEDURE dbo.sp_TasksGet
    @taskid int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  t.id,
            'T-' + RIGHT('00000' + CONVERT(varchar(10), t.id), 5) AS taskno,
            t.subject,
            t.description,
            t.priorityid,
            p.name   AS priority,
            p.colour AS prioritycolour,
            t.statusid,
            s.name   AS status,
            s.code   AS statuscode,
            t.authorid,
            dbo.fn_TaskUserName(t.authorid)     AS author,
            t.controllerid,
            dbo.fn_TaskUserName(t.controllerid) AS controller,
            t.createdate,
            t.duedate,
            t.startdate,
            t.donedate,
            dbo.fn_TaskAssignees(t.id) AS assignees,
            CASE WHEN t.duedate IS NOT NULL AND t.statusid NOT IN (4, 5) AND t.duedate < GETDATE()
                 THEN 1 ELSE 0 END AS isoverdue
    FROM dbo.tsk_tasks t
    JOIN dbo.tsk_status   s ON s.id = t.statusid
    JOIN dbo.tsk_priority p ON p.id = t.priorityid
    WHERE t.id = @taskid AND t.isdeleted = 0;
END;
GO

IF OBJECT_ID('dbo.sp_TaskCounters','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaskCounters;
GO
CREATE PROCEDURE dbo.sp_TaskCounters
    @userid int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        (SELECT COUNT(*)
           FROM dbo.tsk_tasks t
          WHERE t.isdeleted = 0 AND t.statusid IN (1, 2, 3)
            AND (EXISTS (SELECT 1 FROM dbo.tsk_assignees a WHERE a.taskid = t.id AND a.userid = @userid)
              OR EXISTS (SELECT 1 FROM dbo.tsk_stages st WHERE st.taskid = t.id AND st.assigneeid = @userid))
        ) AS myopen,
        (SELECT COUNT(*)
           FROM dbo.tsk_tasks t
          WHERE t.isdeleted = 0 AND t.statusid IN (1, 2, 3) AND t.authorid = @userid
        ) AS bymeopen,
        (SELECT COUNT(*)
           FROM dbo.tsk_tasks t
          WHERE t.isdeleted = 0 AND t.statusid IN (1, 2, 3) AND t.controllerid = @userid
            AND EXISTS (SELECT 1 FROM dbo.tsk_stages st WHERE st.taskid = t.id AND st.statusid = 3)
        ) AS toapprove,
        (SELECT COUNT(*)
           FROM dbo.tsk_tasks t
          WHERE t.isdeleted = 0 AND t.statusid NOT IN (4, 5)
            AND t.duedate IS NOT NULL AND t.duedate < GETDATE()
        ) AS overdue,
        (SELECT COUNT(*)
           FROM dbo.tsk_stages st
           JOIN dbo.tsk_tasks  t ON t.id = st.taskid
          WHERE st.assigneeid = @userid AND st.statusid IN (1, 2)
            AND t.isdeleted = 0 AND t.statusid NOT IN (4, 5)
        ) AS mystages;
END;
GO

/* =====================================================================================
   7. СОЗДАНИЕ / ИЗМЕНЕНИЕ / УДАЛЕНИЕ ЗАДАЧИ
   ===================================================================================== */

IF OBJECT_ID('dbo.sp_TasksSave','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TasksSave;
GO
CREATE PROCEDURE dbo.sp_TasksSave
    @id           int           = 0 OUTPUT,
    @subject      nvarchar(300),
    @description  nvarchar(max) = NULL,
    @priorityid   int           = 2,
    @controllerid int           = NULL,
    @duedate      datetime      = NULL,
    @userid       int
AS
BEGIN
    SET NOCOUNT ON;

    IF @userid IS NULL OR @userid = 0
    BEGIN
        RAISERROR('Cannot identify the current user.', 16, 1);
        RETURN;
    END;

    IF @subject IS NULL OR LTRIM(RTRIM(@subject)) = ''
    BEGIN
        RAISERROR('Task subject is required.', 16, 1);
        RETURN;
    END;

    IF @id IS NULL OR @id = 0
    BEGIN
        INSERT dbo.tsk_tasks (subject, description, priorityid, statusid, authorid, controllerid, createdate, duedate, lastupdate, lastupdateby)
        VALUES (LTRIM(RTRIM(@subject)), @description, @priorityid, 1, @userid, @controllerid, GETDATE(), @duedate, GETDATE(), @userid);

        SET @id = SCOPE_IDENTITY();

        INSERT dbo.tsk_history (taskid, userid, action, comment)
        VALUES (@id, @userid, 'CREATE', N'created the task');
    END
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @id AND isdeleted = 0)
        BEGIN
            RAISERROR('Task not found.', 16, 1);
            RETURN;
        END;

        IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @id AND (authorid = @userid OR controllerid = @userid))
        BEGIN
            RAISERROR('Only the author or the approver can change the task.', 16, 1);
            RETURN;
        END;

        IF EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @id AND statusid IN (4, 5))
        BEGIN
            RAISERROR('A completed or cancelled task cannot be changed.', 16, 1);
            RETURN;
        END;

        UPDATE dbo.tsk_tasks
           SET subject      = LTRIM(RTRIM(@subject)),
               description  = @description,
               priorityid   = @priorityid,
               controllerid = @controllerid,
               duedate      = @duedate,
               lastupdate   = GETDATE(),
               lastupdateby = @userid
         WHERE id = @id;

        INSERT dbo.tsk_history (taskid, userid, action, comment)
        VALUES (@id, @userid, 'EDIT', N'changed the task details');
    END;
END;
GO

IF OBJECT_ID('dbo.sp_TasksDelete','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TasksDelete;
GO
CREATE PROCEDURE dbo.sp_TasksDelete
    @id     int,
    @userid int
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @id AND isdeleted = 0)
    BEGIN
        RAISERROR('Task not found.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @id AND (authorid = @userid OR controllerid = @userid))
    BEGIN
        RAISERROR('Only the author or the approver can delete the task.', 16, 1);
        RETURN;
    END;

    UPDATE dbo.tsk_tasks
       SET isdeleted    = 1,
           lastupdate   = GETDATE(),
           lastupdateby = @userid
     WHERE id = @id;

    INSERT dbo.tsk_history (taskid, userid, action, comment)
    VALUES (@id, @userid, 'DELETE', N'deleted the task');
END;
GO

IF OBJECT_ID('dbo.sp_TasksTake','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TasksTake;
GO
CREATE PROCEDURE dbo.sp_TasksTake
    @id     int,
    @userid int
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @id AND isdeleted = 0)
    BEGIN
        RAISERROR('Task not found.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @id AND statusid IN (4, 5))
    BEGIN
        RAISERROR('The task is already closed.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_assignees a WHERE a.taskid = @id AND a.userid = @userid)
       AND NOT EXISTS (SELECT 1 FROM dbo.tsk_stages st WHERE st.taskid = @id AND st.assigneeid = @userid)
       AND NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks t WHERE t.id = @id AND (t.authorid = @userid OR t.controllerid = @userid))
    BEGIN
        RAISERROR('Only an assignee, the author or the approver can take the task into work.', 16, 1);
        RETURN;
    END;

    UPDATE dbo.tsk_tasks
       SET startdate    = ISNULL(startdate, GETDATE()),
           lastupdate   = GETDATE(),
           lastupdateby = @userid
     WHERE id = @id;

    INSERT dbo.tsk_history (taskid, userid, action, comment)
    VALUES (@id, @userid, 'TAKE', N'took the task into work');

    EXEC dbo.sp_TaskRecalcStatus @taskid = @id;
END;
GO

IF OBJECT_ID('dbo.sp_TasksCancel','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TasksCancel;
GO
CREATE PROCEDURE dbo.sp_TasksCancel
    @id      int,
    @userid  int,
    @comment nvarchar(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @id AND isdeleted = 0)
    BEGIN
        RAISERROR('Task not found.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @id AND (authorid = @userid OR controllerid = @userid))
    BEGIN
        RAISERROR('Only the author or the approver can cancel the task.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @id AND statusid = 4)
    BEGIN
        RAISERROR('A completed task cannot be cancelled.', 16, 1);
        RETURN;
    END;

    UPDATE dbo.tsk_tasks
       SET statusid     = 5,
           lastupdate   = GETDATE(),
           lastupdateby = @userid
     WHERE id = @id;

    INSERT dbo.tsk_history (taskid, userid, action, comment)
    VALUES (@id, @userid, 'CANCEL', ISNULL(NULLIF(@comment, N''), N'cancelled the task'));
END;
GO

/* =====================================================================================
   8. ИСПОЛНИТЕЛИ ЗАДАЧИ
   ===================================================================================== */

IF OBJECT_ID('dbo.sp_TaskAssigneesList','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaskAssigneesList;
GO
CREATE PROCEDURE dbo.sp_TaskAssigneesList
    @taskid int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  a.userid,
            ISNULL(NULLIF(u.shortname, ''), ISNULL(u.name, '') + ' ' + ISNULL(u.surname, '')) AS username,
            ISNULL(u.shortname, '') AS shortname,
            ISNULL(u.userlogin, '') AS userlogin,
            a.addeddate
    FROM dbo.tsk_assignees a
    LEFT JOIN bas_users u ON u.id = a.userid
    WHERE a.taskid = @taskid
    ORDER BY u.surname, u.name;
END;
GO

IF OBJECT_ID('dbo.sp_TaskAssigneeAdd','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaskAssigneeAdd;
GO
CREATE PROCEDURE dbo.sp_TaskAssigneeAdd
    @taskid int,
    @userid int,
    @by     int
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND isdeleted = 0)
    BEGIN
        RAISERROR('Task not found.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND (authorid = @by OR controllerid = @by))
    BEGIN
        RAISERROR('Only the author or the approver can change the assignees.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND statusid IN (4, 5))
    BEGIN
        RAISERROR('A completed or cancelled task cannot be changed.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_assignees WHERE taskid = @taskid AND userid = @userid)
    BEGIN
        INSERT dbo.tsk_assignees (taskid, userid, addedby) VALUES (@taskid, @userid, @by);

        INSERT dbo.tsk_history (taskid, userid, action, comment)
        VALUES (@taskid, @by, 'ASSIGNEEADD', N'added ' + dbo.fn_TaskUserName(@userid) + N' as an assignee');
    END;
END;
GO

IF OBJECT_ID('dbo.sp_TaskAssigneeRemove','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaskAssigneeRemove;
GO
CREATE PROCEDURE dbo.sp_TaskAssigneeRemove
    @taskid int,
    @userid int,
    @by     int
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND (authorid = @by OR controllerid = @by))
    BEGIN
        RAISERROR('Only the author or the approver can change the assignees.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND statusid IN (4, 5))
    BEGIN
        RAISERROR('A completed or cancelled task cannot be changed.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM dbo.tsk_assignees WHERE taskid = @taskid AND userid = @userid)
    BEGIN
        DELETE dbo.tsk_assignees WHERE taskid = @taskid AND userid = @userid;

        INSERT dbo.tsk_history (taskid, userid, action, comment)
        VALUES (@taskid, @by, 'ASSIGNEEREMOVE', N'removed ' + dbo.fn_TaskUserName(@userid) + N' from the assignees');
    END;
END;
GO

/* =====================================================================================
   9. ЭТАПЫ ЗАДАЧИ
   ===================================================================================== */

IF OBJECT_ID('dbo.sp_TaskStagesList','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaskStagesList;
GO
CREATE PROCEDURE dbo.sp_TaskStagesList
    @taskid int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  st.id,
            st.taskid,
            st.seq,
            st.name,
            ISNULL(st.description, '') AS description,
            st.assigneeid,
            ISNULL(dbo.fn_TaskUserName(st.assigneeid), '') AS assignee,
            st.duedate,
            st.statusid,
            sc.name AS status,
            sc.code AS statuscode,
            st.startdate,
            st.submitdate,
            st.approvedby,
            ISNULL(dbo.fn_TaskUserName(st.approvedby), '') AS approvedby_name,
            st.approveddate,
            ISNULL(st.comment, '') AS comment,
            st.createdate
    FROM dbo.tsk_stages st
    JOIN dbo.tsk_stagestatus sc ON sc.id = st.statusid
    WHERE st.taskid = @taskid
    ORDER BY st.seq, st.id;
END;
GO

IF OBJECT_ID('dbo.sp_TaskStageSave','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaskStageSave;
GO
CREATE PROCEDURE dbo.sp_TaskStageSave
    @id          int           = 0 OUTPUT,
    @taskid      int,
    @name        nvarchar(200),
    @description nvarchar(max) = NULL,
    @assigneeid  int           = NULL,
    @duedate     datetime      = NULL,
    @userid      int
AS
BEGIN
    SET NOCOUNT ON;

    IF @name IS NULL OR LTRIM(RTRIM(@name)) = ''
    BEGIN
        RAISERROR('Stage name is required.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND isdeleted = 0)
    BEGIN
        RAISERROR('Task not found.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND (authorid = @userid OR controllerid = @userid))
    BEGIN
        RAISERROR('Only the author or the approver can change the stages.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND statusid IN (4, 5))
    BEGIN
        RAISERROR('A completed or cancelled task cannot be changed.', 16, 1);
        RETURN;
    END;

    IF @id IS NULL OR @id = 0
    BEGIN
        DECLARE @seq int;

        SELECT @seq = ISNULL(MAX(seq), 0) + 1 FROM dbo.tsk_stages WHERE taskid = @taskid;

        INSERT dbo.tsk_stages (taskid, seq, name, description, assigneeid, duedate, statusid, createdby)
        VALUES (@taskid, @seq, LTRIM(RTRIM(@name)), @description, @assigneeid, @duedate, 1, @userid);

        SET @id = SCOPE_IDENTITY();

        INSERT dbo.tsk_history (taskid, stageid, userid, action, comment)
        VALUES (@taskid, @id, @userid, 'STAGEADD', N'added stage "' + LTRIM(RTRIM(@name)) + N'"');
    END
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.tsk_stages WHERE id = @id AND taskid = @taskid)
        BEGIN
            RAISERROR('Stage not found.', 16, 1);
            RETURN;
        END;

        IF EXISTS (SELECT 1 FROM dbo.tsk_stages WHERE id = @id AND statusid NOT IN (1, 5))
        BEGIN
            RAISERROR('Only stages that are not started yet can be changed.', 16, 1);
            RETURN;
        END;

        UPDATE dbo.tsk_stages
           SET name        = LTRIM(RTRIM(@name)),
               description = @description,
               assigneeid  = @assigneeid,
               duedate     = @duedate
         WHERE id = @id;

        INSERT dbo.tsk_history (taskid, stageid, userid, action, comment)
        VALUES (@taskid, @id, @userid, 'STAGEEDIT', N'changed stage "' + LTRIM(RTRIM(@name)) + N'"');
    END;

    EXEC dbo.sp_TaskRecalcStatus @taskid = @taskid;
END;
GO

IF OBJECT_ID('dbo.sp_TaskStageDelete','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaskStageDelete;
GO
CREATE PROCEDURE dbo.sp_TaskStageDelete
    @id     int,
    @userid int
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @taskid int, @name nvarchar(200);

    SELECT @taskid = taskid, @name = name
    FROM dbo.tsk_stages
    WHERE id = @id;

    IF @taskid IS NULL
    BEGIN
        RAISERROR('Stage not found.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND (authorid = @userid OR controllerid = @userid))
    BEGIN
        RAISERROR('Only the author or the approver can delete stages.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM dbo.tsk_stages WHERE id = @id AND statusid NOT IN (1, 5))
    BEGIN
        RAISERROR('Only stages that are not started yet can be deleted.', 16, 1);
        RETURN;
    END;

    DELETE dbo.tsk_stages WHERE id = @id;

    INSERT dbo.tsk_history (taskid, userid, action, comment)
    VALUES (@taskid, @userid, 'STAGEDELETE', N'deleted stage "' + ISNULL(@name, '') + N'"');

    EXEC dbo.sp_TaskRecalcStatus @taskid = @taskid;
END;
GO

IF OBJECT_ID('dbo.sp_TaskStageStart','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaskStageStart;
GO
CREATE PROCEDURE dbo.sp_TaskStageStart
    @id     int,
    @userid int
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @taskid int, @status int, @assignee int, @name nvarchar(200);

    SELECT @taskid = taskid, @status = statusid, @assignee = assigneeid, @name = name
    FROM dbo.tsk_stages
    WHERE id = @id;

    IF @taskid IS NULL
    BEGIN
        RAISERROR('Stage not found.', 16, 1);
        RETURN;
    END;

    IF @status NOT IN (1, 5)
    BEGIN
        RAISERROR('This stage is already in work or approved.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND statusid IN (4, 5))
    BEGIN
        RAISERROR('The task is already closed.', 16, 1);
        RETURN;
    END;

    IF ISNULL(@assignee, 0) <> @userid
       AND NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND (authorid = @userid OR controllerid = @userid))
    BEGIN
        RAISERROR('Only the stage assignee, the author or the approver can start this stage.', 16, 1);
        RETURN;
    END;

    UPDATE dbo.tsk_stages
       SET statusid  = 2,
           startdate = ISNULL(startdate, GETDATE())
     WHERE id = @id;

    INSERT dbo.tsk_history (taskid, stageid, userid, action, comment)
    VALUES (@taskid, @id, @userid, 'STAGESTART', N'started stage "' + ISNULL(@name, '') + N'"');

    EXEC dbo.sp_TaskRecalcStatus @taskid = @taskid;
END;
GO

IF OBJECT_ID('dbo.sp_TaskStageSubmit','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaskStageSubmit;
GO
CREATE PROCEDURE dbo.sp_TaskStageSubmit
    @id      int,
    @userid  int,
    @comment nvarchar(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @taskid int, @status int, @assignee int, @name nvarchar(200);

    SELECT @taskid = taskid, @status = statusid, @assignee = assigneeid, @name = name
    FROM dbo.tsk_stages
    WHERE id = @id;

    IF @taskid IS NULL
    BEGIN
        RAISERROR('Stage not found.', 16, 1);
        RETURN;
    END;

    IF @status <> 2
    BEGIN
        RAISERROR('Only a stage that is in progress can be submitted for approval.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND statusid IN (4, 5))
    BEGIN
        RAISERROR('The task is already closed.', 16, 1);
        RETURN;
    END;

    IF ISNULL(@assignee, 0) <> @userid
       AND NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND (authorid = @userid OR controllerid = @userid))
    BEGIN
        RAISERROR('Only the stage assignee, the author or the approver can submit this stage.', 16, 1);
        RETURN;
    END;

    UPDATE dbo.tsk_stages
       SET statusid   = 3,
           submitdate = GETDATE(),
           comment    = @comment
     WHERE id = @id;

    INSERT dbo.tsk_history (taskid, stageid, userid, action, comment)
    VALUES (@taskid, @id, @userid, 'STAGESUBMIT', N'submitted stage "' + ISNULL(@name, '') + N'" for approval');

    IF @comment IS NOT NULL AND @comment <> N''
    BEGIN
        INSERT dbo.tsk_comments (taskid, stageid, userid, comment)
        VALUES (@taskid, @id, @userid, @comment);
    END;

    EXEC dbo.sp_TaskRecalcStatus @taskid = @taskid;
END;
GO

IF OBJECT_ID('dbo.sp_TaskStageApprove','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaskStageApprove;
GO
CREATE PROCEDURE dbo.sp_TaskStageApprove
    @id      int,
    @userid  int,
    @comment nvarchar(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @taskid int, @status int, @name nvarchar(200);

    SELECT @taskid = taskid, @status = statusid, @name = name
    FROM dbo.tsk_stages
    WHERE id = @id;

    IF @taskid IS NULL
    BEGIN
        RAISERROR('Stage not found.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND (authorid = @userid OR controllerid = @userid))
    BEGIN
        RAISERROR('Only the author or the approver can approve stages.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND statusid = 5)
    BEGIN
        RAISERROR('The task is cancelled.', 16, 1);
        RETURN;
    END;

    IF @status <> 3
    BEGIN
        RAISERROR('Only a stage that waits for approval can be approved.', 16, 1);
        RETURN;
    END;

    UPDATE dbo.tsk_stages
       SET statusid     = 4,
           approvedby   = @userid,
           approveddate = GETDATE(),
           comment      = ISNULL(NULLIF(@comment, N''), comment)
     WHERE id = @id;

    INSERT dbo.tsk_history (taskid, stageid, userid, action, comment)
    VALUES (@taskid, @id, @userid, 'STAGEAPPROVE', N'approved stage "' + ISNULL(@name, '') + N'"');

    IF @comment IS NOT NULL AND @comment <> N''
    BEGIN
        INSERT dbo.tsk_comments (taskid, stageid, userid, comment)
        VALUES (@taskid, @id, @userid, @comment);
    END;

    EXEC dbo.sp_TaskRecalcStatus @taskid = @taskid;
END;
GO

IF OBJECT_ID('dbo.sp_TaskStageReturn','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaskStageReturn;
GO
CREATE PROCEDURE dbo.sp_TaskStageReturn
    @id      int,
    @userid  int,
    @comment nvarchar(1000)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @taskid int, @status int, @name nvarchar(200);

    SELECT @taskid = taskid, @status = statusid, @name = name
    FROM dbo.tsk_stages
    WHERE id = @id;

    IF @taskid IS NULL
    BEGIN
        RAISERROR('Stage not found.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND (authorid = @userid OR controllerid = @userid))
    BEGIN
        RAISERROR('Only the author or the approver can return a stage.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND statusid = 5)
    BEGIN
        RAISERROR('The task is cancelled.', 16, 1);
        RETURN;
    END;

    IF @comment IS NULL OR LTRIM(RTRIM(@comment)) = ''
    BEGIN
        RAISERROR('Please write a reason for returning the stage.', 16, 1);
        RETURN;
    END;

    IF @status NOT IN (3, 4)
    BEGIN
        RAISERROR('Only a stage that waits for approval or is approved can be returned.', 16, 1);
        RETURN;
    END;

    UPDATE dbo.tsk_stages
       SET statusid     = 5,
           approvedby   = NULL,
           approveddate = NULL,
           comment      = @comment
     WHERE id = @id;

    INSERT dbo.tsk_history (taskid, stageid, userid, action, comment)
    VALUES (@taskid, @id, @userid, 'STAGERETURN', N'returned stage "' + ISNULL(@name, '') + N'" for revision');

    INSERT dbo.tsk_comments (taskid, stageid, userid, comment)
    VALUES (@taskid, @id, @userid, @comment);

    EXEC dbo.sp_TaskRecalcStatus @taskid = @taskid;
END;
GO

/* =====================================================================================
   10. КОММЕНТАРИИ И ЛЕНТА СОБЫТИЙ
   ===================================================================================== */

IF OBJECT_ID('dbo.sp_TaskFeedList','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaskFeedList;
GO
CREATE PROCEDURE dbo.sp_TaskFeedList
    @taskid int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  x.id,
            x.kind,
            x.userid,
            x.username,
            x.stagename,
            x.message,
            x.createdate
    FROM (
        SELECT  c.id                       AS id,
                'comment'                  AS kind,
                c.userid                   AS userid,
                dbo.fn_TaskUserName(c.userid) AS username,
                ISNULL(st.name, '')        AS stagename,
                c.comment                  AS message,
                c.createdate               AS createdate
        FROM dbo.tsk_comments c
        LEFT JOIN dbo.tsk_stages st ON st.id = c.stageid
        WHERE c.taskid = @taskid AND c.isdeleted = 0

        UNION ALL

        SELECT  h.id,
                'event',
                ISNULL(h.userid, 0),
                ISNULL(dbo.fn_TaskUserName(h.userid), 'system'),
                ISNULL(st2.name, ''),
                ISNULL(h.comment, ''),
                h.createdate
        FROM dbo.tsk_history h
        LEFT JOIN dbo.tsk_stages st2 ON st2.id = h.stageid
        WHERE h.taskid = @taskid
    ) x
    ORDER BY x.createdate DESC, x.id DESC;
END;
GO

IF OBJECT_ID('dbo.sp_TaskAddComment','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaskAddComment;
GO
CREATE PROCEDURE dbo.sp_TaskAddComment
    @taskid  int,
    @stageid int           = NULL,
    @userid  int,
    @comment nvarchar(max)
AS
BEGIN
    SET NOCOUNT ON;

    IF @comment IS NULL OR LTRIM(RTRIM(@comment)) = ''
    BEGIN
        RAISERROR('Comment text is required.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks WHERE id = @taskid AND isdeleted = 0)
    BEGIN
        RAISERROR('Task not found.', 16, 1);
        RETURN;
    END;

    -- писать могут участники задачи: автор, контролёр, исполнители (задачи или этапа),
    -- а также любой, кому задача видна в общем списке
    IF NOT EXISTS (SELECT 1 FROM dbo.tsk_tasks t
                    WHERE t.id = @taskid
                      AND (t.authorid = @userid OR t.controllerid = @userid))
       AND NOT EXISTS (SELECT 1 FROM dbo.tsk_assignees a WHERE a.taskid = @taskid AND a.userid = @userid)
       AND NOT EXISTS (SELECT 1 FROM dbo.tsk_stages st WHERE st.taskid = @taskid AND st.assigneeid = @userid)
    BEGIN
        RAISERROR('Only the task participants can comment on this task.', 16, 1);
        RETURN;
    END;

    IF @comment IS NULL
        SET @comment = N'';

    INSERT dbo.tsk_comments (taskid, stageid, userid, comment)
    VALUES (@taskid, NULLIF(@stageid, 0), @userid, @comment);
END;
GO

/* =====================================================================================
   11. ПРОВЕРКА
   ===================================================================================== */

SELECT o.name AS objectname,
       o.type_desc
FROM sys.objects o
WHERE o.name LIKE 'tsk[_]%'
   OR o.name LIKE 'sp[_]Task%'
   OR o.name LIKE 'fn[_]Task%'
ORDER BY o.type_desc, o.name;
GO

PRINT 'Tasks module: installation finished.';
GO
