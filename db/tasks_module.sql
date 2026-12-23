SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('TSK_PRIORITY','U') IS NULL
BEGIN
    CREATE TABLE TSK_PRIORITY
    (
        id        int          NOT NULL,
        name      nvarchar(50) NOT NULL,
        sortorder int          NOT NULL,
        CONSTRAINT PK_TSK_PRIORITY PRIMARY KEY CLUSTERED (id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM TSK_PRIORITY WHERE id = 1)
    INSERT TSK_PRIORITY (id, name, sortorder) VALUES (1, N'Low', 1);
IF NOT EXISTS (SELECT 1 FROM TSK_PRIORITY WHERE id = 2)
    INSERT TSK_PRIORITY (id, name, sortorder) VALUES (2, N'Normal', 2);
IF NOT EXISTS (SELECT 1 FROM TSK_PRIORITY WHERE id = 3)
    INSERT TSK_PRIORITY (id, name, sortorder) VALUES (3, N'High', 3);
IF NOT EXISTS (SELECT 1 FROM TSK_PRIORITY WHERE id = 4)
    INSERT TSK_PRIORITY (id, name, sortorder) VALUES (4, N'Critical', 4);
GO

IF OBJECT_ID('TSK_TASKS','U') IS NULL
BEGIN
    CREATE TABLE TSK_TASKS
    (
        id           int           IDENTITY(1,1) NOT NULL,
        subject      nvarchar(300) NOT NULL,
        description  nvarchar(max) NULL,
        priorityid   int           NOT NULL CONSTRAINT DF_TSK_TASKS_PRIORITY DEFAULT (2),
        authorid     int           NOT NULL,
        controllerid int           NULL,
        createdate   datetime      NOT NULL CONSTRAINT DF_TSK_TASKS_CREATEDATE DEFAULT (GETDATE()),
        duedate      datetime      NULL,
        canceldate   datetime      NULL,
        CONSTRAINT PK_TSK_TASKS PRIMARY KEY CLUSTERED (id)
    );
END;
GO

IF OBJECT_ID('TSK_ASSIGNEES','U') IS NULL
BEGIN
    CREATE TABLE TSK_ASSIGNEES
    (
        taskid    int      NOT NULL,
        userid    int      NOT NULL,
        addedby   int      NULL,
        addeddate datetime NOT NULL CONSTRAINT DF_TSK_ASSIGNEES_ADDEDDATE DEFAULT (GETDATE()),
        CONSTRAINT PK_TSK_ASSIGNEES PRIMARY KEY CLUSTERED (taskid, userid),
        CONSTRAINT FK_TSK_ASSIGNEES_TASKS FOREIGN KEY (taskid) REFERENCES TSK_TASKS (id)
    );
END;
GO

IF OBJECT_ID('TSK_STAGES','U') IS NULL
BEGIN
    CREATE TABLE TSK_STAGES
    (
        id           int            IDENTITY(1,1) NOT NULL,
        taskid       int            NOT NULL,
        seq          int            NOT NULL CONSTRAINT DF_TSK_STAGES_SEQ DEFAULT (1),
        name         nvarchar(200)  NOT NULL,
        description  nvarchar(max)  NULL,
        assigneeid   int            NULL,
        duedate      datetime       NULL,
        statusid     tinyint        NOT NULL CONSTRAINT DF_TSK_STAGES_STATUS DEFAULT (1),
        startdate    datetime       NULL,
        submitdate   datetime       NULL,
        approvedby   int            NULL,
        approveddate datetime       NULL,
        comment      nvarchar(1000) NULL,
        createdby    int            NULL,
        createdate   datetime       NOT NULL CONSTRAINT DF_TSK_STAGES_CREATEDATE DEFAULT (GETDATE()),
        CONSTRAINT PK_TSK_STAGES PRIMARY KEY CLUSTERED (id),
        CONSTRAINT FK_TSK_STAGES_TASKS FOREIGN KEY (taskid) REFERENCES TSK_TASKS (id)
    );
END;
GO

IF OBJECT_ID('TSK_COMMENTS','U') IS NULL
BEGIN
    CREATE TABLE TSK_COMMENTS
    (
        id         int           IDENTITY(1,1) NOT NULL,
        taskid     int           NOT NULL,
        stageid    int           NULL,
        userid     int           NOT NULL,
        comment    nvarchar(max) NOT NULL,
        createdate datetime      NOT NULL CONSTRAINT DF_TSK_COMMENTS_CREATEDATE DEFAULT (GETDATE()),
        CONSTRAINT PK_TSK_COMMENTS PRIMARY KEY CLUSTERED (id),
        CONSTRAINT FK_TSK_COMMENTS_TASKS FOREIGN KEY (taskid) REFERENCES TSK_TASKS (id)
    );
END;
GO

IF OBJECT_ID('fn_TaskUserName','FN') IS NOT NULL
    DROP FUNCTION fn_TaskUserName;
GO
CREATE FUNCTION fn_TaskUserName (@userid int)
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

IF OBJECT_ID('fn_TaskAssignees','FN') IS NOT NULL
    DROP FUNCTION fn_TaskAssignees;
GO
CREATE FUNCTION fn_TaskAssignees (@taskid int)
RETURNS nvarchar(max)
AS
BEGIN
    DECLARE @res nvarchar(max);

    SELECT @res = STUFF((
        SELECT ', ' + ISNULL(NULLIF(u.shortname, ''), ISNULL(u.name, '') + ' ' + ISNULL(u.surname, ''))
        FROM TSK_ASSIGNEES a
        JOIN bas_users u ON u.id = a.userid
        WHERE a.taskid = @taskid
        ORDER BY u.surname, u.name
        FOR XML PATH(''), TYPE
    ).value('.', 'nvarchar(max)'), 1, 2, '');

    RETURN ISNULL(@res, '');
END;
GO

IF OBJECT_ID('sp_TasksSelect','P') IS NOT NULL
    DROP PROCEDURE sp_TasksSelect;
GO
CREATE PROCEDURE sp_TasksSelect
    @userid   int,
    @scope    varchar(20)   = 'my',
    @state    int           = 0,
    @search   nvarchar(200) = NULL,
    @datefrom datetime      = NULL,
    @datetill datetime      = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @search = N''
        SET @search = NULL;

    ;WITH s AS (
        SELECT taskid,
               COUNT(*) AS cnt,
               SUM(CASE WHEN statusid = 4 THEN 1 ELSE 0 END) AS done,
               SUM(CASE WHEN statusid = 3 THEN 1 ELSE 0 END) AS pending,
               SUM(CASE WHEN statusid IN (2, 3) THEN 1 ELSE 0 END) AS active
        FROM TSK_STAGES
        GROUP BY taskid
    ),
    t AS (
        SELECT tk.id, tk.subject, tk.description, tk.priorityid, tk.authorid, tk.controllerid,
               tk.createdate, tk.duedate, tk.canceldate,
               ISNULL(s.cnt, 0) AS stagescnt,
               ISNULL(s.done, 0) AS stagesdone,
               ISNULL(s.pending, 0) AS stagespending,
               ISNULL(s.active, 0) AS stagesactive
        FROM TSK_TASKS tk
        LEFT JOIN s ON s.taskid = tk.id
    ),
    r AS (
        SELECT t.*,
               CASE WHEN t.canceldate IS NOT NULL THEN 5
                    WHEN t.stagescnt = 0 THEN 1
                    WHEN t.stagesdone = t.stagescnt THEN 4
                    WHEN t.stagespending > 0 THEN 3
                    WHEN t.stagesactive > 0 THEN 2
                    ELSE 1 END AS statusid
        FROM t
    )
    SELECT r.id,
           'T-' + RIGHT('00000' + CONVERT(varchar(10), r.id), 5) AS taskno,
           r.subject,
           r.description,
           r.priorityid,
           p.name AS priority,
           r.statusid,
           CASE r.statusid WHEN 1 THEN 'New' WHEN 2 THEN 'In progress' WHEN 3 THEN 'On approval'
                           WHEN 4 THEN 'Done' ELSE 'Cancelled' END AS status,
           r.authorid,
           dbo.fn_TaskUserName(r.authorid) AS author,
           r.controllerid,
           dbo.fn_TaskUserName(r.controllerid) AS controller,
           r.createdate,
           r.duedate,
           r.stagescnt,
           r.stagesdone,
           CASE WHEN r.stagescnt = 0 THEN 0 ELSE r.stagesdone * 100 / r.stagescnt END AS progress,
           dbo.fn_TaskAssignees(r.id) AS assignees,
           CASE WHEN r.duedate IS NOT NULL AND r.canceldate IS NULL AND r.statusid <> 4 AND r.duedate < GETDATE()
                THEN 1 ELSE 0 END AS isoverdue,
           CASE WHEN r.authorid = @userid OR r.controllerid = @userid
                THEN 1 ELSE 0 END AS icontrol
    FROM r
    JOIN TSK_PRIORITY p ON p.id = r.priorityid
    WHERE (
             @scope = 'all'
          OR (@scope = 'my' AND (EXISTS (SELECT 1 FROM TSK_ASSIGNEES a WHERE a.taskid = r.id AND a.userid = @userid)
                              OR EXISTS (SELECT 1 FROM TSK_STAGES g WHERE g.taskid = r.id AND g.assigneeid = @userid)))
          OR (@scope = 'byme' AND r.authorid = @userid)
          OR (@scope = 'toapprove' AND r.controllerid = @userid)
          OR (@scope = 'overdue' AND r.duedate IS NOT NULL AND r.canceldate IS NULL AND r.statusid <> 4 AND r.duedate < GETDATE())
          )
      AND (
             @state = 0
          OR (@state BETWEEN 1 AND 5 AND r.statusid = @state)
          OR (@state = 6 AND r.duedate IS NOT NULL AND r.canceldate IS NULL AND r.statusid <> 4 AND r.duedate < GETDATE())
          )
      AND (
             @search IS NULL
          OR r.subject LIKE N'%' + @search + N'%'
          OR r.description LIKE N'%' + @search + N'%'
          OR dbo.fn_TaskAssignees(r.id) LIKE N'%' + @search + N'%'
          OR 'T-' + RIGHT('00000' + CONVERT(varchar(10), r.id), 5) LIKE N'%' + @search + N'%'
          )
      AND (@datefrom IS NULL OR r.createdate >= @datefrom)
      AND (@datetill IS NULL OR r.createdate < DATEADD(day, 1, @datetill))
    ORDER BY CASE WHEN r.statusid = 4 THEN 1 ELSE 0 END,
             CASE WHEN r.duedate IS NULL THEN 1 ELSE 0 END,
             r.duedate,
             r.id DESC;
END;
GO

IF OBJECT_ID('sp_TaskSelect','P') IS NOT NULL
    DROP PROCEDURE sp_TaskSelect;
GO
CREATE PROCEDURE sp_TaskSelect
    @taskid int,
    @userid int
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH s AS (
        SELECT taskid,
               COUNT(*) AS cnt,
               SUM(CASE WHEN statusid = 4 THEN 1 ELSE 0 END) AS done,
               SUM(CASE WHEN statusid = 3 THEN 1 ELSE 0 END) AS pending,
               SUM(CASE WHEN statusid IN (2, 3) THEN 1 ELSE 0 END) AS active
        FROM TSK_STAGES
        WHERE taskid = @taskid
        GROUP BY taskid
    ),
    t AS (
        SELECT tk.id, tk.subject, tk.description, tk.priorityid, tk.authorid, tk.controllerid,
               tk.createdate, tk.duedate, tk.canceldate,
               ISNULL(s.cnt, 0) AS stagescnt,
               ISNULL(s.done, 0) AS stagesdone,
               ISNULL(s.pending, 0) AS stagespending,
               ISNULL(s.active, 0) AS stagesactive
        FROM TSK_TASKS tk
        LEFT JOIN s ON s.taskid = tk.id
        WHERE tk.id = @taskid
    )
    SELECT t.id,
           'T-' + RIGHT('00000' + CONVERT(varchar(10), t.id), 5) AS taskno,
           t.subject,
           t.description,
           t.priorityid,
           p.name AS priority,
           CASE WHEN t.canceldate IS NOT NULL THEN 5
                WHEN t.stagescnt = 0 THEN 1
                WHEN t.stagesdone = t.stagescnt THEN 4
                WHEN t.stagespending > 0 THEN 3
                WHEN t.stagesactive > 0 THEN 2
                ELSE 1 END AS statusid,
           CASE WHEN t.canceldate IS NOT NULL THEN 'Cancelled'
                WHEN t.stagescnt = 0 THEN 'New'
                WHEN t.stagesdone = t.stagescnt THEN 'Done'
                WHEN t.stagespending > 0 THEN 'On approval'
                WHEN t.stagesactive > 0 THEN 'In progress'
                ELSE 'New' END AS status,
           t.authorid,
           dbo.fn_TaskUserName(t.authorid) AS author,
           t.controllerid,
           dbo.fn_TaskUserName(t.controllerid) AS controller,
           dbo.fn_TaskAssignees(t.id) AS assignees,
           t.createdate,
           t.duedate,
           CASE WHEN t.canceldate IS NOT NULL THEN 0
                WHEN t.stagescnt = 0 THEN 0 ELSE t.stagesdone * 100 / t.stagescnt END AS progress,
           CASE WHEN t.duedate IS NOT NULL AND t.canceldate IS NULL AND t.stagesdone <> t.stagescnt AND t.stagescnt > 0
                     AND t.duedate < GETDATE()
                THEN 1 ELSE 0 END AS isoverdue
    FROM t
    JOIN TSK_PRIORITY p ON p.id = t.priorityid;
END;
GO

IF OBJECT_ID('sp_TaskCountersSelect','P') IS NOT NULL
    DROP PROCEDURE sp_TaskCountersSelect;
GO
CREATE PROCEDURE sp_TaskCountersSelect
    @userid int
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH s AS (
        SELECT taskid,
               COUNT(*) AS cnt,
               SUM(CASE WHEN statusid = 4 THEN 1 ELSE 0 END) AS done,
               SUM(CASE WHEN statusid = 3 THEN 1 ELSE 0 END) AS pending,
               SUM(CASE WHEN statusid IN (2, 3) THEN 1 ELSE 0 END) AS active
        FROM TSK_STAGES
        GROUP BY taskid
    ),
    t AS (
        SELECT tk.id, tk.authorid, tk.controllerid, tk.duedate, tk.canceldate,
               ISNULL(s.cnt, 0) AS stagescnt,
               ISNULL(s.done, 0) AS stagesdone,
               ISNULL(s.pending, 0) AS stagespending,
               ISNULL(s.active, 0) AS stagesactive
        FROM TSK_TASKS tk
        LEFT JOIN s ON s.taskid = tk.id
    ),
    r AS (
        SELECT t.*,
               CASE WHEN t.canceldate IS NOT NULL THEN 5
                    WHEN t.stagescnt = 0 THEN 1
                    WHEN t.stagesdone = t.stagescnt THEN 4
                    WHEN t.stagespending > 0 THEN 3
                    WHEN t.stagesactive > 0 THEN 2
                    ELSE 1 END AS statusid
        FROM t
    )
    SELECT
        (SELECT COUNT(*) FROM r
          WHERE r.statusid IN (1, 2, 3)
            AND (r.authorid = @userid OR r.controllerid = @userid
              OR EXISTS (SELECT 1 FROM TSK_ASSIGNEES a WHERE a.taskid = r.id AND a.userid = @userid)
              OR EXISTS (SELECT 1 FROM TSK_STAGES g WHERE g.taskid = r.id AND g.assigneeid = @userid))) AS myopen,
        (SELECT COUNT(*) FROM r
          WHERE r.statusid IN (1, 2, 3) AND r.authorid = @userid) AS bymeopen,
        (SELECT COUNT(*) FROM r
          WHERE r.statusid IN (1, 2, 3) AND r.controllerid = @userid AND r.stagespending > 0) AS toapprove,
        (SELECT COUNT(*) FROM r
          WHERE r.statusid NOT IN (4, 5) AND r.duedate IS NOT NULL AND r.duedate < GETDATE()) AS overdue;
END;
GO

IF OBJECT_ID('sp_TaskAdd','P') IS NOT NULL
    DROP PROCEDURE sp_TaskAdd;
GO
CREATE PROCEDURE sp_TaskAdd
    @subject      nvarchar(300),
    @authorid     int,
    @description  nvarchar(max) = NULL,
    @priorityid   int           = 2,
    @controllerid int           = NULL,
    @duedate      datetime      = NULL,
    @id           int           = 0 OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT TSK_TASKS (subject, description, priorityid, authorid, controllerid, duedate)
    VALUES (LTRIM(RTRIM(@subject)), @description, @priorityid, @authorid, @controllerid, @duedate);

    SET @id = SCOPE_IDENTITY();
END;
GO

IF OBJECT_ID('sp_TaskEdit','P') IS NOT NULL
    DROP PROCEDURE sp_TaskEdit;
GO
CREATE PROCEDURE sp_TaskEdit
    @id           int,
    @userid       int,
    @subject      nvarchar(300) = NULL,
    @description  nvarchar(max) = NULL,
    @priorityid   int           = 2,
    @controllerid int           = NULL,
    @duedate      datetime      = NULL,
    @cancel       bit           = 0
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM TSK_TASKS WHERE id = @id)
    BEGIN
        RAISERROR('Task not found.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM TSK_TASKS WHERE id = @id AND canceldate IS NOT NULL)
    BEGIN
        RAISERROR('The task is cancelled.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM TSK_STAGES WHERE taskid = @id)
       AND NOT EXISTS (SELECT 1 FROM TSK_STAGES WHERE taskid = @id AND statusid <> 4)
    BEGIN
        RAISERROR('The task is done.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM TSK_TASKS WHERE id = @id AND (authorid = @userid OR controllerid = @userid))
    BEGIN
        RAISERROR('Only the author or the approver can change the task.', 16, 1);
        RETURN;
    END;

    IF @cancel = 1
    BEGIN
        UPDATE TSK_TASKS
           SET canceldate = ISNULL(canceldate, GETDATE())
         WHERE id = @id;
    END
    ELSE
    BEGIN
        UPDATE TSK_TASKS
           SET subject      = LTRIM(RTRIM(@subject)),
               description  = @description,
               priorityid   = @priorityid,
               controllerid = @controllerid,
               duedate      = @duedate
         WHERE id = @id;
    END;
END;
GO

IF OBJECT_ID('sp_TaskDelete','P') IS NOT NULL
    DROP PROCEDURE sp_TaskDelete;
GO
CREATE PROCEDURE sp_TaskDelete
    @id     int,
    @userid int
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM TSK_TASKS WHERE id = @id AND (authorid = @userid OR controllerid = @userid))
    BEGIN
        RAISERROR('Only the author or the approver can delete the task.', 16, 1);
        RETURN;
    END;

    DELETE TSK_COMMENTS WHERE taskid = @id;
    DELETE TSK_ASSIGNEES WHERE taskid = @id;
    DELETE TSK_STAGES WHERE taskid = @id;
    DELETE TSK_TASKS WHERE id = @id;
END;
GO

IF OBJECT_ID('sp_TaskAssigneesSelect','P') IS NOT NULL
    DROP PROCEDURE sp_TaskAssigneesSelect;
GO
CREATE PROCEDURE sp_TaskAssigneesSelect
    @taskid int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.userid,
           dbo.fn_TaskUserName(a.userid) AS username,
           ISNULL(u.userlogin, '') AS userlogin
    FROM TSK_ASSIGNEES a
    LEFT JOIN bas_users u ON u.id = a.userid
    WHERE a.taskid = @taskid
    ORDER BY u.surname, u.name;
END;
GO

IF OBJECT_ID('sp_TaskAssigneeAdd','P') IS NOT NULL
    DROP PROCEDURE sp_TaskAssigneeAdd;
GO
CREATE PROCEDURE sp_TaskAssigneeAdd
    @taskid int,
    @userid int,
    @by     int
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM TSK_TASKS WHERE id = @taskid AND canceldate IS NULL
                     AND (authorid = @by OR controllerid = @by))
    BEGIN
        RAISERROR('Only the author or the approver can change the assignees.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM TSK_ASSIGNEES WHERE taskid = @taskid AND userid = @userid)
        INSERT TSK_ASSIGNEES (taskid, userid, addedby) VALUES (@taskid, @userid, @by);
END;
GO

IF OBJECT_ID('sp_TaskAssigneeDelete','P') IS NOT NULL
    DROP PROCEDURE sp_TaskAssigneeDelete;
GO
CREATE PROCEDURE sp_TaskAssigneeDelete
    @taskid int,
    @userid int,
    @by     int
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM TSK_TASKS WHERE id = @taskid AND (authorid = @by OR controllerid = @by))
    BEGIN
        RAISERROR('Only the author or the approver can change the assignees.', 16, 1);
        RETURN;
    END;

    DELETE TSK_ASSIGNEES WHERE taskid = @taskid AND userid = @userid;
END;
GO

IF OBJECT_ID('sp_TaskStagesSelect','P') IS NOT NULL
    DROP PROCEDURE sp_TaskStagesSelect;
GO
CREATE PROCEDURE sp_TaskStagesSelect
    @taskid int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT g.id,
           g.taskid,
           g.seq,
           g.name,
           ISNULL(g.description, '') AS description,
           g.assigneeid,
           dbo.fn_TaskUserName(g.assigneeid) AS assignee,
           g.duedate,
           g.statusid,
           CASE g.statusid WHEN 1 THEN 'New' WHEN 2 THEN 'In progress' WHEN 3 THEN 'On approval'
                           WHEN 4 THEN 'Approved' ELSE 'Returned' END AS status,
           g.startdate,
           g.submitdate,
           g.approvedby,
           dbo.fn_TaskUserName(g.approvedby) AS approvedby_name,
           g.approveddate,
           ISNULL(g.comment, '') AS comment,
           g.createdate
    FROM TSK_STAGES g
    WHERE g.taskid = @taskid
    ORDER BY g.seq, g.id;
END;
GO

IF OBJECT_ID('sp_TaskStageAdd','P') IS NOT NULL
    DROP PROCEDURE sp_TaskStageAdd;
GO
CREATE PROCEDURE sp_TaskStageAdd
    @taskid     int,
    @name       nvarchar(200),
    @userid     int,
    @assigneeid int           = NULL,
    @duedate    datetime      = NULL,
    @id         int           = 0 OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM TSK_TASKS WHERE id = @taskid AND canceldate IS NULL
                     AND (authorid = @userid OR controllerid = @userid))
    BEGIN
        RAISERROR('Only the author or the approver can change the stages.', 16, 1);
        RETURN;
    END;

    DECLARE @seq int;

    SELECT @seq = ISNULL(MAX(seq), 0) + 1 FROM TSK_STAGES WHERE taskid = @taskid;

    INSERT TSK_STAGES (taskid, seq, name, assigneeid, duedate, statusid, createdby)
    VALUES (@taskid, @seq, LTRIM(RTRIM(@name)), @assigneeid, @duedate, 1, @userid);

    SET @id = SCOPE_IDENTITY();
END;
GO

IF OBJECT_ID('sp_TaskStageEdit','P') IS NOT NULL
    DROP PROCEDURE sp_TaskStageEdit;
GO
CREATE PROCEDURE sp_TaskStageEdit
    @id      int,
    @userid  int,
    @status  tinyint,
    @comment nvarchar(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @taskid int, @statusid tinyint, @assigneeid int;

    SELECT @taskid = taskid, @statusid = statusid, @assigneeid = assigneeid
    FROM TSK_STAGES
    WHERE id = @id;

    IF @taskid IS NULL
    BEGIN
        RAISERROR('Stage not found.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM TSK_TASKS WHERE id = @taskid AND canceldate IS NOT NULL)
    BEGIN
        RAISERROR('The task is cancelled.', 16, 1);
        RETURN;
    END;

    IF @status = 2
    BEGIN
        IF @statusid NOT IN (1, 5) OR (ISNULL(@assigneeid, 0) <> @userid
           AND NOT EXISTS (SELECT 1 FROM TSK_TASKS WHERE id = @taskid AND (authorid = @userid OR controllerid = @userid)))
        BEGIN
            RAISERROR('This stage cannot be started by you.', 16, 1);
            RETURN;
        END;

        UPDATE TSK_STAGES
           SET statusid = 2, startdate = ISNULL(startdate, GETDATE())
         WHERE id = @id;
    END
    ELSE IF @status = 3
    BEGIN
        IF @statusid <> 2 OR (ISNULL(@assigneeid, 0) <> @userid
           AND NOT EXISTS (SELECT 1 FROM TSK_TASKS WHERE id = @taskid AND (authorid = @userid OR controllerid = @userid)))
        BEGIN
            RAISERROR('This stage cannot be submitted by you.', 16, 1);
            RETURN;
        END;

        UPDATE TSK_STAGES
           SET statusid = 3, submitdate = GETDATE(), comment = @comment
         WHERE id = @id;

        IF @comment IS NOT NULL AND @comment <> N''
            INSERT TSK_COMMENTS (taskid, stageid, userid, comment)
            VALUES (@taskid, @id, @userid, @comment);
    END
    ELSE IF @status = 4
    BEGIN
        IF @statusid <> 3
           OR NOT EXISTS (SELECT 1 FROM TSK_TASKS WHERE id = @taskid AND (authorid = @userid OR controllerid = @userid))
        BEGIN
            RAISERROR('This stage cannot be approved by you.', 16, 1);
            RETURN;
        END;

        UPDATE TSK_STAGES
           SET statusid = 4, approvedby = @userid, approveddate = GETDATE(),
               comment = ISNULL(NULLIF(@comment, N''), comment)
         WHERE id = @id;

        IF @comment IS NOT NULL AND @comment <> N''
            INSERT TSK_COMMENTS (taskid, stageid, userid, comment)
            VALUES (@taskid, @id, @userid, @comment);
    END
    ELSE IF @status = 5
    BEGIN
        IF @statusid NOT IN (3, 4) OR @comment IS NULL OR LTRIM(RTRIM(@comment)) = ''
           OR NOT EXISTS (SELECT 1 FROM TSK_TASKS WHERE id = @taskid AND (authorid = @userid OR controllerid = @userid))
        BEGIN
            RAISERROR('This stage cannot be returned by you.', 16, 1);
            RETURN;
        END;

        UPDATE TSK_STAGES
           SET statusid = 5, approvedby = NULL, approveddate = NULL, comment = @comment
         WHERE id = @id;

        INSERT TSK_COMMENTS (taskid, stageid, userid, comment)
        VALUES (@taskid, @id, @userid, @comment);
    END
    ELSE
    BEGIN
        RAISERROR('Unknown stage status.', 16, 1);
    END;
END;
GO

IF OBJECT_ID('sp_TaskStageDelete','P') IS NOT NULL
    DROP PROCEDURE sp_TaskStageDelete;
GO
CREATE PROCEDURE sp_TaskStageDelete
    @id     int,
    @userid int
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM TSK_STAGES g
                    JOIN TSK_TASKS t ON t.id = g.taskid
                   WHERE g.id = @id AND g.statusid IN (1, 5) AND t.canceldate IS NULL
                     AND (t.authorid = @userid OR t.controllerid = @userid))
    BEGIN
        RAISERROR('This stage cannot be deleted.', 16, 1);
        RETURN;
    END;

    DELETE TSK_STAGES WHERE id = @id;
END;
GO

IF OBJECT_ID('sp_TaskCommentsSelect','P') IS NOT NULL
    DROP PROCEDURE sp_TaskCommentsSelect;
GO
CREATE PROCEDURE sp_TaskCommentsSelect
    @taskid int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.id,
           c.stageid,
           ISNULL(g.name, '') AS stagename,
           c.userid,
           dbo.fn_TaskUserName(c.userid) AS username,
           c.comment,
           c.createdate
    FROM TSK_COMMENTS c
    LEFT JOIN TSK_STAGES g ON g.id = c.stageid
    WHERE c.taskid = @taskid
    ORDER BY c.createdate DESC, c.id DESC;
END;
GO

IF OBJECT_ID('sp_TaskCommentAdd','P') IS NOT NULL
    DROP PROCEDURE sp_TaskCommentAdd;
GO
CREATE PROCEDURE sp_TaskCommentAdd
    @taskid  int,
    @userid  int,
    @comment nvarchar(max),
    @stageid int = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM TSK_TASKS t
                    WHERE t.id = @taskid
                      AND (t.authorid = @userid OR t.controllerid = @userid))
       AND NOT EXISTS (SELECT 1 FROM TSK_ASSIGNEES a WHERE a.taskid = @taskid AND a.userid = @userid)
       AND NOT EXISTS (SELECT 1 FROM TSK_STAGES g WHERE g.taskid = @taskid AND g.assigneeid = @userid)
    BEGIN
        RAISERROR('Only the task participants can comment on this task.', 16, 1);
        RETURN;
    END;

    INSERT TSK_COMMENTS (taskid, stageid, userid, comment)
    VALUES (@taskid, NULLIF(@stageid, 0), @userid, @comment);
END;
GO
