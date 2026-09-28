
CREATE RULE Phone_Number
	AS @col BETWEEN 70000000000 AND 79999999999
go



CREATE RULE Not_Empty
	AS Not Empty
go



CREATE RULE PositiveOrZero
	AS @col >= 0
go



CREATE RULE Positive
	AS @col >= 1
go



CREATE RULE PacientCategory
	AS @col IN ('Взрослый', 'Ребёнок')
go



CREATE RULE Passport
	AS @col BETWEEN 0 AND 999999999
go



CREATE RULE OMC
	AS @col BETWEEN 0 AND 9999999999999999
go



CREATE RULE Grazdanstvo
	AS @col IN ('РФ', 'Иное')
go



CREATE RULE ObsledovanieType
	AS @col IN ('Лабораторное', 'Инструментальное')
go



CREATE TABLE Врач
( 
	ФИО                  varchar(60)  NOT NULL ,
	Категория            varchar(20)  NOT NULL ,
	Специальность        varchar(20)  NOT NULL ,
	Оклад                integer  NOT NULL ,
	Контактный_телефон   integer  NULL ,
	Врач_ИД              char(18)  NOT NULL 
)
go



ALTER TABLE Врач
	ADD CONSTRAINT XPKВрач PRIMARY KEY  NONCLUSTERED (Врач_ИД ASC)
go



CREATE TABLE Договор
( 
	Договор_ИД           integer  NOT NULL ,
	Пациент              integer  NOT NULL ,
	Оплата_страховой     bit  NOT NULL ,
	Дата_заключения      datetime  NOT NULL 
	CONSTRAINT CURRENT_TIMESTAMP_696838146
		 DEFAULT  CURRENT_TIMESTAMP
)
go



ALTER TABLE Договор
	ADD CONSTRAINT XPKДоговор PRIMARY KEY  NONCLUSTERED (Договор_ИД ASC)
go



CREATE TABLE Инструментальное
( 
	Аппарат              varchar(20)  NOT NULL ,
	Обследование_ИД      integer  NOT NULL 
)
go



ALTER TABLE Инструментальное
	ADD CONSTRAINT XPKИнструментальное PRIMARY KEY  NONCLUSTERED (Обследование_ИД ASC)
go



CREATE TABLE Лабораторное
( 
	Тип_биоматериала     varchar(20)  NOT NULL ,
	Обследование_ИД      integer  NOT NULL 
)
go



ALTER TABLE Лабораторное
	ADD CONSTRAINT XPKЛабораторное PRIMARY KEY  NONCLUSTERED (Обследование_ИД ASC)
go



CREATE TABLE Назначение_на_обследование
( 
	Назначение_ИД        integer  NOT NULL ,
	Фактическая_стоимость integer  NOT NULL ,
	Договор_ИД           integer  NOT NULL ,
	Обследование_ИД      integer  NOT NULL ,
	Дата_проведения      datetime  NOT NULL 
	CONSTRAINT CURRENT_TIMESTAMP_273237504
		 DEFAULT  CURRENT_TIMESTAMP,
	Врач_ИД              char(18)  NOT NULL 
)
go



ALTER TABLE Назначение_на_обследование
	ADD CONSTRAINT XPKНазначение_на_обследование PRIMARY KEY  NONCLUSTERED (Назначение_ИД ASC)
go



CREATE TABLE Обследование
( 
	Название             varchar(20)  NOT NULL ,
	Вид                  varchar(20)  NOT NULL ,
	Стоимость            integer  NOT NULL ,
	Обследование_ИД      integer  NOT NULL 
)
go



ALTER TABLE Обследование
	ADD CONSTRAINT XPKОбследование PRIMARY KEY  NONCLUSTERED (Обследование_ИД ASC)
go



CREATE TABLE Пациент
( 
	ФИО                  varchar(60)  NOT NULL ,
	Категория            varchar(20)  NOT NULL ,
	Паспорт              integer  NOT NULL ,
	ОМС                  integer  NOT NULL ,
	Гражданство          varchar(20)  NOT NULL ,
	Пациент_ИД           integer  NOT NULL ,
	Лечащий_врач         char(18)  NOT NULL ,
	Страховая_компания   integer  NOT NULL 
)
go



ALTER TABLE Пациент
	ADD CONSTRAINT XPKПациент PRIMARY KEY  NONCLUSTERED (Пациент_ИД ASC)
go



CREATE TABLE Страховая_компания
( 
	Название             varchar(20)  NOT NULL ,
	Номер_лицензии       integer  NOT NULL ,
	Руководитель         varchar(60)  NULL ,
	Контактный_телефон   integer  NULL ,
	Страховая_ИД         integer  NOT NULL 
)
go



ALTER TABLE Страховая_компания
	ADD CONSTRAINT XPKСтраховая_компания PRIMARY KEY  NONCLUSTERED (Страховая_ИД ASC)
go




exec sp_bindrule 'Not_Empty', 'Врач.ФИО'
go




exec sp_bindrule 'Not_Empty', 'Врач.Категория'
go




exec sp_bindrule 'Not_Empty', 'Врач.Специальность'
go




exec sp_bindrule 'Positive', 'Врач.Оклад'
go




exec sp_bindrule 'Phone_Number', 'Врач.Контактный_телефон'
go




exec sp_bindrule 'PositiveOrZero', 'Врач.Врач_ИД'
go




exec sp_bindrule 'PositiveOrZero', 'Договор.Договор_ИД'
go




exec sp_bindrule 'PositiveOrZero', 'Договор.Пациент'
go




exec sp_bindrule 'Not_Empty', 'Договор.Оплата_страховой'
go




exec sp_bindrule 'Not_Empty', 'Договор.Дата_заключения'
go




ALTER TABLE Договор
	ADD CONSTRAINT Пациент___Договоры FOREIGN KEY (Пациент) REFERENCES Пациент(Пациент_ИД)
go




exec sp_bindrule 'Not_Empty', 'Инструментальное.Аппарат'
go




exec sp_bindrule 'PositiveOrZero', 'Инструментальное.Обследование_ИД'
go




ALTER TABLE Инструментальное
	ADD CONSTRAINT Обследование_инструментальное FOREIGN KEY (Обследование_ИД) REFERENCES Обследование(Обследование_ИД)
		ON DELETE CASCADE
		ON UPDATE CASCADE
go




exec sp_bindrule 'Not_Empty', 'Лабораторное.Тип_биоматериала'
go




exec sp_bindrule 'PositiveOrZero', 'Лабораторное.Обследование_ИД'
go




ALTER TABLE Лабораторное
	ADD CONSTRAINT Обследование_лабораторное FOREIGN KEY (Обследование_ИД) REFERENCES Обследование(Обследование_ИД)
		ON DELETE CASCADE
		ON UPDATE CASCADE
go




exec sp_bindrule 'PositiveOrZero', 'Назначение_на_обследование.Назначение_ИД'
go




exec sp_bindrule 'PositiveOrZero', 'Назначение_на_обследование.Фактическая_стоимость'
go




exec sp_bindrule 'PositiveOrZero', 'Назначение_на_обследование.Договор_ИД'
go




exec sp_bindrule 'PositiveOrZero', 'Назначение_на_обследование.Обследование_ИД'
go




exec sp_bindrule 'Not_Empty', 'Назначение_на_обследование.Дата_проведения'
go




exec sp_bindrule 'PositiveOrZero', 'Назначение_на_обследование.Врач_ИД'
go




ALTER TABLE Назначение_на_обследование
	ADD CONSTRAINT Договор___Назначение FOREIGN KEY (Договор_ИД) REFERENCES Договор(Договор_ИД)
go




ALTER TABLE Назначение_на_обследование
	ADD CONSTRAINT Обследование___Назначение FOREIGN KEY (Обследование_ИД) REFERENCES Обследование(Обследование_ИД)
go




ALTER TABLE Назначение_на_обследование
	ADD CONSTRAINT Врач___Назначение FOREIGN KEY (Врач_ИД) REFERENCES Врач(Врач_ИД)
go




exec sp_bindrule 'Not_Empty', 'Обследование.Название'
go




exec sp_bindrule 'ObsledovanieType', 'Обследование.Вид'
go




exec sp_bindrule 'PositiveOrZero', 'Обследование.Стоимость'
go




exec sp_bindrule 'PositiveOrZero', 'Обследование.Обследование_ИД'
go




exec sp_bindrule 'Not_Empty', 'Пациент.ФИО'
go




exec sp_bindrule 'PacientCategory', 'Пациент.Категория'
go




exec sp_bindrule 'Passport', 'Пациент.Паспорт'
go




exec sp_bindrule 'OMC', 'Пациент.ОМС'
go




exec sp_bindrule 'Grazdanstvo', 'Пациент.Гражданство'
go




exec sp_bindrule 'PositiveOrZero', 'Пациент.Пациент_ИД'
go




exec sp_bindrule 'PositiveOrZero', 'Пациент.Лечащий_врач'
go




exec sp_bindrule 'PositiveOrZero', 'Пациент.Страховая_компания'
go




ALTER TABLE Пациент
	ADD CONSTRAINT Врач___Пациент FOREIGN KEY (Лечащий_врач) REFERENCES Врач(Врач_ИД)
go




ALTER TABLE Пациент
	ADD CONSTRAINT Страховая___Пациент FOREIGN KEY (Страховая_компания) REFERENCES Страховая_компания(Страховая_ИД)
go




exec sp_bindrule 'Not_Empty', 'Страховая_компания.Название'
go




exec sp_bindrule 'PositiveOrZero', 'Страховая_компания.Номер_лицензии'
go




exec sp_bindrule 'Not_Empty', 'Страховая_компания.Руководитель'
go




exec sp_bindrule 'Phone_Number', 'Страховая_компания.Контактный_телефон'
go




exec sp_bindrule 'PositiveOrZero', 'Страховая_компания.Страховая_ИД'
go




CREATE TRIGGER tD_Врач ON Врач FOR DELETE AS
/* ERwin Builtin Trigger */
/* DELETE trigger on Врач */
BEGIN
  DECLARE  @errno   int,
           @errmsg  varchar(255)
    /* ERwin Builtin Trigger */
    /* Врач лечит Пациент on parent delete restrict */
    /* ERWIN_RELATION:CHECKSUM="00022386", PARENT_OWNER="", PARENT_TABLE="Врач"
    CHILD_OWNER="", CHILD_TABLE="Пациент"
    P2C_VERB_PHRASE="лечит", C2P_VERB_PHRASE="лечится у", 
    FK_CONSTRAINT="Врач___Пациент", FK_COLUMNS="Лечащий_врач" */
    IF EXISTS (
      SELECT * FROM deleted,Пациент
      WHERE
        /*  %JoinFKPK(Пациент,deleted," = "," AND") */
        Пациент.Лечащий_врач = deleted.Врач_ИД
    )
    BEGIN
      SELECT @errno  = 30001,
             @errmsg = 'Cannot delete Врач because Пациент exists.'
      GOTO ERROR
    END

    /* ERwin Builtin Trigger */
    /* Врач проводит Назначение_на_обследование on parent delete restrict */
    /* ERWIN_RELATION:CHECKSUM="00000000", PARENT_OWNER="", PARENT_TABLE="Врач"
    CHILD_OWNER="", CHILD_TABLE="Назначение_на_обследование"
    P2C_VERB_PHRASE="проводит", C2P_VERB_PHRASE="проводится", 
    FK_CONSTRAINT="Врач___Назначение", FK_COLUMNS="Врач_ИД" */
    IF EXISTS (
      SELECT * FROM deleted,Назначение_на_обследование
      WHERE
        /*  %JoinFKPK(Назначение_на_обследование,deleted," = "," AND") */
        Назначение_на_обследование.Врач_ИД = deleted.Врач_ИД
    )
    BEGIN
      SELECT @errno  = 30001,
             @errmsg = 'Cannot delete Врач because Назначение_на_обследование exists.'
      GOTO ERROR
    END


    /* ERwin Builtin Trigger */
    RETURN
ERROR:
    raiserror @errno @errmsg
    rollback transaction
END

go


CREATE TRIGGER tU_Врач ON Врач FOR UPDATE AS
/* ERwin Builtin Trigger */
/* UPDATE trigger on Врач */
BEGIN
  DECLARE  @NUMROWS int,
           @nullcnt int,
           @validcnt int,
           @insВрач_ИД char(18),
           @errno   int,
           @errmsg  varchar(255)

  SELECT @NUMROWS = @@rowcount
  /* ERwin Builtin Trigger */
  /* Врач лечит Пациент on parent update restrict */
  /* ERWIN_RELATION:CHECKSUM="0002488b", PARENT_OWNER="", PARENT_TABLE="Врач"
    CHILD_OWNER="", CHILD_TABLE="Пациент"
    P2C_VERB_PHRASE="лечит", C2P_VERB_PHRASE="лечится у", 
    FK_CONSTRAINT="Врач___Пациент", FK_COLUMNS="Лечащий_врач" */
  IF
    /* %ParentPK(" OR",UPDATE) */
    UPDATE(Врач_ИД)
  BEGIN
    IF EXISTS (
      SELECT * FROM deleted,Пациент
      WHERE
        /*  %JoinFKPK(Пациент,deleted," = "," AND") */
        Пациент.Лечащий_врач = deleted.Врач_ИД
    )
    BEGIN
      SELECT @errno  = 30005,
             @errmsg = 'Cannot update Врач because Пациент exists.'
      GOTO ERROR
    END
  END

  /* ERwin Builtin Trigger */
  /* Врач проводит Назначение_на_обследование on parent update restrict */
  /* ERWIN_RELATION:CHECKSUM="00000000", PARENT_OWNER="", PARENT_TABLE="Врач"
    CHILD_OWNER="", CHILD_TABLE="Назначение_на_обследование"
    P2C_VERB_PHRASE="проводит", C2P_VERB_PHRASE="проводится", 
    FK_CONSTRAINT="Врач___Назначение", FK_COLUMNS="Врач_ИД" */
  IF
    /* %ParentPK(" OR",UPDATE) */
    UPDATE(Врач_ИД)
  BEGIN
    IF EXISTS (
      SELECT * FROM deleted,Назначение_на_обследование
      WHERE
        /*  %JoinFKPK(Назначение_на_обследование,deleted," = "," AND") */
        Назначение_на_обследование.Врач_ИД = deleted.Врач_ИД
    )
    BEGIN
      SELECT @errno  = 30005,
             @errmsg = 'Cannot update Врач because Назначение_на_обследование exists.'
      GOTO ERROR
    END
  END


  /* ERwin Builtin Trigger */
  RETURN
ERROR:
    raiserror @errno @errmsg
    rollback transaction
END

go




CREATE TRIGGER tD_Договор ON Договор FOR DELETE AS
/* ERwin Builtin Trigger */
/* DELETE trigger on Договор */
BEGIN
  DECLARE  @errno   int,
           @errmsg  varchar(255)
    /* ERwin Builtin Trigger */
    /* Договор содержит Назначение_на_обследование on parent delete restrict */
    /* ERWIN_RELATION:CHECKSUM="00012b77", PARENT_OWNER="", PARENT_TABLE="Договор"
    CHILD_OWNER="", CHILD_TABLE="Назначение_на_обследование"
    P2C_VERB_PHRASE="содержит", C2P_VERB_PHRASE="содержится в", 
    FK_CONSTRAINT="Договор___Назначение", FK_COLUMNS="Договор_ИД" */
    IF EXISTS (
      SELECT * FROM deleted,Назначение_на_обследование
      WHERE
        /*  %JoinFKPK(Назначение_на_обследование,deleted," = "," AND") */
        Назначение_на_обследование.Договор_ИД = deleted.Договор_ИД
    )
    BEGIN
      SELECT @errno  = 30001,
             @errmsg = 'Cannot delete Договор because Назначение_на_обследование exists.'
      GOTO ERROR
    END


    /* ERwin Builtin Trigger */
    RETURN
ERROR:
    raiserror @errno @errmsg
    rollback transaction
END

go


CREATE TRIGGER tU_Договор ON Договор FOR UPDATE AS
/* ERwin Builtin Trigger */
/* UPDATE trigger on Договор */
BEGIN
  DECLARE  @NUMROWS int,
           @nullcnt int,
           @validcnt int,
           @insДоговор_ИД integer,
           @errno   int,
           @errmsg  varchar(255)

  SELECT @NUMROWS = @@rowcount
  /* ERwin Builtin Trigger */
  /* Договор содержит Назначение_на_обследование on parent update restrict */
  /* ERWIN_RELATION:CHECKSUM="00014a7e", PARENT_OWNER="", PARENT_TABLE="Договор"
    CHILD_OWNER="", CHILD_TABLE="Назначение_на_обследование"
    P2C_VERB_PHRASE="содержит", C2P_VERB_PHRASE="содержится в", 
    FK_CONSTRAINT="Договор___Назначение", FK_COLUMNS="Договор_ИД" */
  IF
    /* %ParentPK(" OR",UPDATE) */
    UPDATE(Договор_ИД)
  BEGIN
    IF EXISTS (
      SELECT * FROM deleted,Назначение_на_обследование
      WHERE
        /*  %JoinFKPK(Назначение_на_обследование,deleted," = "," AND") */
        Назначение_на_обследование.Договор_ИД = deleted.Договор_ИД
    )
    BEGIN
      SELECT @errno  = 30005,
             @errmsg = 'Cannot update Договор because Назначение_на_обследование exists.'
      GOTO ERROR
    END
  END


  /* ERwin Builtin Trigger */
  RETURN
ERROR:
    raiserror @errno @errmsg
    rollback transaction
END

go




CREATE TRIGGER tD_Инструментальное ON Инструментальное FOR DELETE AS
/* ERwin Builtin Trigger */
/* DELETE trigger on Инструментальное */
BEGIN
  DECLARE  @errno   int,
           @errmsg  varchar(255)
    /* ERwin Builtin Trigger */
    /* Обследование  Инструментальное on child delete no action */
    /* ERWIN_RELATION:CHECKSUM="00016930", PARENT_OWNER="", PARENT_TABLE="Обследование"
    CHILD_OWNER="", CHILD_TABLE="Инструментальное"
    P2C_VERB_PHRASE="", C2P_VERB_PHRASE="", 
    FK_CONSTRAINT="Обследование_инструментальное", FK_COLUMNS="Обследование_ИД" */
    IF EXISTS (SELECT * FROM deleted,Обследование
      WHERE
        /* %JoinFKPK(deleted,Обследование," = "," AND") */
        deleted.Обследование_ИД = Обследование.Обследование_ИД AND
        NOT EXISTS (
          SELECT * FROM Инструментальное
          WHERE
            /* %JoinFKPK(Инструментальное,Обследование," = "," AND") */
            Инструментальное.Обследование_ИД = Обследование.Обследование_ИД
        )
    )
    BEGIN
      SELECT @errno  = 30010,
             @errmsg = 'Cannot delete last Инструментальное because Обследование exists.'
      GOTO ERROR
    END


    /* ERwin Builtin Trigger */
    RETURN
ERROR:
    raiserror @errno @errmsg
    rollback transaction
END

go


CREATE TRIGGER tU_Инструментальное ON Инструментальное FOR UPDATE AS
/* ERwin Builtin Trigger */
/* UPDATE trigger on Инструментальное */
BEGIN
  DECLARE  @NUMROWS int,
           @nullcnt int,
           @validcnt int,
           @insОбследование_ИД integer,
           @errno   int,
           @errmsg  varchar(255)

  SELECT @NUMROWS = @@rowcount
  /* ERwin Builtin Trigger */
  /* Обследование  Инструментальное on child update no action */
  /* ERWIN_RELATION:CHECKSUM="000180b0", PARENT_OWNER="", PARENT_TABLE="Обследование"
    CHILD_OWNER="", CHILD_TABLE="Инструментальное"
    P2C_VERB_PHRASE="", C2P_VERB_PHRASE="", 
    FK_CONSTRAINT="Обследование_инструментальное", FK_COLUMNS="Обследование_ИД" */
  IF
    /* %ChildFK(" OR",UPDATE) */
    UPDATE(Обследование_ИД)
  BEGIN
    SELECT @nullcnt = 0
    SELECT @validcnt = count(*)
      FROM inserted,Обследование
        WHERE
          /* %JoinFKPK(inserted,Обследование) */
          inserted.Обследование_ИД = Обследование.Обследование_ИД
    /* %NotnullFK(inserted," IS NULL","select @nullcnt = count(*) from inserted where"," AND") */
    
    IF @validcnt + @nullcnt != @NUMROWS
    BEGIN
      SELECT @errno  = 30007,
             @errmsg = 'Cannot update Инструментальное because Обследование does not exist.'
      GOTO ERROR
    END
  END


  /* ERwin Builtin Trigger */
  RETURN
ERROR:
    raiserror @errno @errmsg
    rollback transaction
END

go




CREATE TRIGGER tD_Лабораторное ON Лабораторное FOR DELETE AS
/* ERwin Builtin Trigger */
/* DELETE trigger on Лабораторное */
BEGIN
  DECLARE  @errno   int,
           @errmsg  varchar(255)
    /* ERwin Builtin Trigger */
    /* Обследование  Лабораторное on child delete no action */
    /* ERWIN_RELATION:CHECKSUM="00014f1c", PARENT_OWNER="", PARENT_TABLE="Обследование"
    CHILD_OWNER="", CHILD_TABLE="Лабораторное"
    P2C_VERB_PHRASE="", C2P_VERB_PHRASE="", 
    FK_CONSTRAINT="Обследование_лабораторное", FK_COLUMNS="Обследование_ИД" */
    IF EXISTS (SELECT * FROM deleted,Обследование
      WHERE
        /* %JoinFKPK(deleted,Обследование," = "," AND") */
        deleted.Обследование_ИД = Обследование.Обследование_ИД AND
        NOT EXISTS (
          SELECT * FROM Лабораторное
          WHERE
            /* %JoinFKPK(Лабораторное,Обследование," = "," AND") */
            Лабораторное.Обследование_ИД = Обследование.Обследование_ИД
        )
    )
    BEGIN
      SELECT @errno  = 30010,
             @errmsg = 'Cannot delete last Лабораторное because Обследование exists.'
      GOTO ERROR
    END


    /* ERwin Builtin Trigger */
    RETURN
ERROR:
    raiserror @errno @errmsg
    rollback transaction
END

go


CREATE TRIGGER tU_Лабораторное ON Лабораторное FOR UPDATE AS
/* ERwin Builtin Trigger */
/* UPDATE trigger on Лабораторное */
BEGIN
  DECLARE  @NUMROWS int,
           @nullcnt int,
           @validcnt int,
           @insОбследование_ИД integer,
           @errno   int,
           @errmsg  varchar(255)

  SELECT @NUMROWS = @@rowcount
  /* ERwin Builtin Trigger */
  /* Обследование  Лабораторное on child update no action */
  /* ERWIN_RELATION:CHECKSUM="00017173", PARENT_OWNER="", PARENT_TABLE="Обследование"
    CHILD_OWNER="", CHILD_TABLE="Лабораторное"
    P2C_VERB_PHRASE="", C2P_VERB_PHRASE="", 
    FK_CONSTRAINT="Обследование_лабораторное", FK_COLUMNS="Обследование_ИД" */
  IF
    /* %ChildFK(" OR",UPDATE) */
    UPDATE(Обследование_ИД)
  BEGIN
    SELECT @nullcnt = 0
    SELECT @validcnt = count(*)
      FROM inserted,Обследование
        WHERE
          /* %JoinFKPK(inserted,Обследование) */
          inserted.Обследование_ИД = Обследование.Обследование_ИД
    /* %NotnullFK(inserted," IS NULL","select @nullcnt = count(*) from inserted where"," AND") */
    
    IF @validcnt + @nullcnt != @NUMROWS
    BEGIN
      SELECT @errno  = 30007,
             @errmsg = 'Cannot update Лабораторное because Обследование does not exist.'
      GOTO ERROR
    END
  END


  /* ERwin Builtin Trigger */
  RETURN
ERROR:
    raiserror @errno @errmsg
    rollback transaction
END

go




CREATE TRIGGER tD_Обследование ON Обследование FOR DELETE AS
/* ERwin Builtin Trigger */
/* DELETE trigger on Обследование */
BEGIN
  DECLARE  @errno   int,
           @errmsg  varchar(255)
    /* ERwin Builtin Trigger */
    /* Обследование содержится в Назначение_на_обследование on parent delete restrict */
    /* ERWIN_RELATION:CHECKSUM="0003226e", PARENT_OWNER="", PARENT_TABLE="Обследование"
    CHILD_OWNER="", CHILD_TABLE="Назначение_на_обследование"
    P2C_VERB_PHRASE="содержится в", C2P_VERB_PHRASE="содержит", 
    FK_CONSTRAINT="Обследование___Назначение", FK_COLUMNS="Обследование_ИД" */
    IF EXISTS (
      SELECT * FROM deleted,Назначение_на_обследование
      WHERE
        /*  %JoinFKPK(Назначение_на_обследование,deleted," = "," AND") */
        Назначение_на_обследование.Обследование_ИД = deleted.Обследование_ИД
    )
    BEGIN
      SELECT @errno  = 30001,
             @errmsg = 'Cannot delete Обследование because Назначение_на_обследование exists.'
      GOTO ERROR
    END

    /* ERwin Builtin Trigger */
    /* Обследование  Лабораторное on parent delete cascade */
    /* ERWIN_RELATION:CHECKSUM="00000000", PARENT_OWNER="", PARENT_TABLE="Обследование"
    CHILD_OWNER="", CHILD_TABLE="Лабораторное"
    P2C_VERB_PHRASE="", C2P_VERB_PHRASE="", 
    FK_CONSTRAINT="Обследование_лабораторное", FK_COLUMNS="Обследование_ИД" */
    DELETE Лабораторное
      FROM Лабораторное,deleted
      WHERE
        /*  %JoinFKPK(Лабораторное,deleted," = "," AND") */
        Лабораторное.Обследование_ИД = deleted.Обследование_ИД

    /* ERwin Builtin Trigger */
    /* Обследование  Инструментальное on parent delete cascade */
    /* ERWIN_RELATION:CHECKSUM="00000000", PARENT_OWNER="", PARENT_TABLE="Обследование"
    CHILD_OWNER="", CHILD_TABLE="Инструментальное"
    P2C_VERB_PHRASE="", C2P_VERB_PHRASE="", 
    FK_CONSTRAINT="Обследование_инструментальное", FK_COLUMNS="Обследование_ИД" */
    DELETE Инструментальное
      FROM Инструментальное,deleted
      WHERE
        /*  %JoinFKPK(Инструментальное,deleted," = "," AND") */
        Инструментальное.Обследование_ИД = deleted.Обследование_ИД


    /* ERwin Builtin Trigger */
    RETURN
ERROR:
    raiserror @errno @errmsg
    rollback transaction
END

go


CREATE TRIGGER tU_Обследование ON Обследование FOR UPDATE AS
/* ERwin Builtin Trigger */
/* UPDATE trigger on Обследование */
BEGIN
  DECLARE  @NUMROWS int,
           @nullcnt int,
           @validcnt int,
           @insОбследование_ИД integer,
           @errno   int,
           @errmsg  varchar(255)

  SELECT @NUMROWS = @@rowcount
  /* ERwin Builtin Trigger */
  /* Обследование содержится в Назначение_на_обследование on parent update restrict */
  /* ERWIN_RELATION:CHECKSUM="00048b52", PARENT_OWNER="", PARENT_TABLE="Обследование"
    CHILD_OWNER="", CHILD_TABLE="Назначение_на_обследование"
    P2C_VERB_PHRASE="содержится в", C2P_VERB_PHRASE="содержит", 
    FK_CONSTRAINT="Обследование___Назначение", FK_COLUMNS="Обследование_ИД" */
  IF
    /* %ParentPK(" OR",UPDATE) */
    UPDATE(Обследование_ИД)
  BEGIN
    IF EXISTS (
      SELECT * FROM deleted,Назначение_на_обследование
      WHERE
        /*  %JoinFKPK(Назначение_на_обследование,deleted," = "," AND") */
        Назначение_на_обследование.Обследование_ИД = deleted.Обследование_ИД
    )
    BEGIN
      SELECT @errno  = 30005,
             @errmsg = 'Cannot update Обследование because Назначение_на_обследование exists.'
      GOTO ERROR
    END
  END

  /* ERwin Builtin Trigger */
  /* Обследование  Лабораторное on parent update cascade */
  /* ERWIN_RELATION:CHECKSUM="00000000", PARENT_OWNER="", PARENT_TABLE="Обследование"
    CHILD_OWNER="", CHILD_TABLE="Лабораторное"
    P2C_VERB_PHRASE="", C2P_VERB_PHRASE="", 
    FK_CONSTRAINT="Обследование_лабораторное", FK_COLUMNS="Обследование_ИД" */
  IF
    /* %ParentPK(" OR",UPDATE) */
    UPDATE(Обследование_ИД)
  BEGIN
    IF @NUMROWS = 1
    BEGIN
      SELECT @insОбследование_ИД = inserted.Обследование_ИД
        FROM inserted
      UPDATE Лабораторное
      SET
        /*  %JoinFKPK(Лабораторное,@ins," = ",",") */
        Лабораторное.Обследование_ИД = @insОбследование_ИД
      FROM Лабораторное,inserted,deleted
      WHERE
        /*  %JoinFKPK(Лабораторное,deleted," = "," AND") */
        Лабораторное.Обследование_ИД = deleted.Обследование_ИД
    END
    ELSE
    BEGIN
      SELECT @errno = 30006,
             @errmsg = 'Cannot cascade Обследование update because more than one row has been affected.'
      GOTO ERROR
    END
  END

  /* ERwin Builtin Trigger */
  /* Обследование  Инструментальное on parent update cascade */
  /* ERWIN_RELATION:CHECKSUM="00000000", PARENT_OWNER="", PARENT_TABLE="Обследование"
    CHILD_OWNER="", CHILD_TABLE="Инструментальное"
    P2C_VERB_PHRASE="", C2P_VERB_PHRASE="", 
    FK_CONSTRAINT="Обследование_инструментальное", FK_COLUMNS="Обследование_ИД" */
  IF
    /* %ParentPK(" OR",UPDATE) */
    UPDATE(Обследование_ИД)
  BEGIN
    IF @NUMROWS = 1
    BEGIN
      SELECT @insОбследование_ИД = inserted.Обследование_ИД
        FROM inserted
      UPDATE Инструментальное
      SET
        /*  %JoinFKPK(Инструментальное,@ins," = ",",") */
        Инструментальное.Обследование_ИД = @insОбследование_ИД
      FROM Инструментальное,inserted,deleted
      WHERE
        /*  %JoinFKPK(Инструментальное,deleted," = "," AND") */
        Инструментальное.Обследование_ИД = deleted.Обследование_ИД
    END
    ELSE
    BEGIN
      SELECT @errno = 30006,
             @errmsg = 'Cannot cascade Обследование update because more than one row has been affected.'
      GOTO ERROR
    END
  END


  /* ERwin Builtin Trigger */
  RETURN
ERROR:
    raiserror @errno @errmsg
    rollback transaction
END

go




CREATE TRIGGER tD_Пациент ON Пациент FOR DELETE AS
/* ERwin Builtin Trigger */
/* DELETE trigger on Пациент */
BEGIN
  DECLARE  @errno   int,
           @errmsg  varchar(255)
    /* ERwin Builtin Trigger */
    /* Пациент оформил Договор on parent delete restrict */
    /* ERWIN_RELATION:CHECKSUM="0000fc3a", PARENT_OWNER="", PARENT_TABLE="Пациент"
    CHILD_OWNER="", CHILD_TABLE="Договор"
    P2C_VERB_PHRASE="оформил", C2P_VERB_PHRASE="оформляется", 
    FK_CONSTRAINT="Пациент___Договоры", FK_COLUMNS="Пациент" */
    IF EXISTS (
      SELECT * FROM deleted,Договор
      WHERE
        /*  %JoinFKPK(Договор,deleted," = "," AND") */
        Договор.Пациент = deleted.Пациент_ИД
    )
    BEGIN
      SELECT @errno  = 30001,
             @errmsg = 'Cannot delete Пациент because Договор exists.'
      GOTO ERROR
    END


    /* ERwin Builtin Trigger */
    RETURN
ERROR:
    raiserror @errno @errmsg
    rollback transaction
END

go


CREATE TRIGGER tU_Пациент ON Пациент FOR UPDATE AS
/* ERwin Builtin Trigger */
/* UPDATE trigger on Пациент */
BEGIN
  DECLARE  @NUMROWS int,
           @nullcnt int,
           @validcnt int,
           @insПациент_ИД integer,
           @errno   int,
           @errmsg  varchar(255)

  SELECT @NUMROWS = @@rowcount
  /* ERwin Builtin Trigger */
  /* Пациент оформил Договор on parent update restrict */
  /* ERWIN_RELATION:CHECKSUM="00011cb2", PARENT_OWNER="", PARENT_TABLE="Пациент"
    CHILD_OWNER="", CHILD_TABLE="Договор"
    P2C_VERB_PHRASE="оформил", C2P_VERB_PHRASE="оформляется", 
    FK_CONSTRAINT="Пациент___Договоры", FK_COLUMNS="Пациент" */
  IF
    /* %ParentPK(" OR",UPDATE) */
    UPDATE(Пациент_ИД)
  BEGIN
    IF EXISTS (
      SELECT * FROM deleted,Договор
      WHERE
        /*  %JoinFKPK(Договор,deleted," = "," AND") */
        Договор.Пациент = deleted.Пациент_ИД
    )
    BEGIN
      SELECT @errno  = 30005,
             @errmsg = 'Cannot update Пациент because Договор exists.'
      GOTO ERROR
    END
  END


  /* ERwin Builtin Trigger */
  RETURN
ERROR:
    raiserror @errno @errmsg
    rollback transaction
END

go




CREATE TRIGGER tD_Страховая_компания ON Страховая_компания FOR DELETE AS
/* ERwin Builtin Trigger */
/* DELETE trigger on Страховая_компания */
BEGIN
  DECLARE  @errno   int,
           @errmsg  varchar(255)
    /* ERwin Builtin Trigger */
    /* Страховая_компания страхует Пациент on parent delete restrict */
    /* ERWIN_RELATION:CHECKSUM="00010efe", PARENT_OWNER="", PARENT_TABLE="Страховая_компания"
    CHILD_OWNER="", CHILD_TABLE="Пациент"
    P2C_VERB_PHRASE="страхует", C2P_VERB_PHRASE="страхуются", 
    FK_CONSTRAINT="Страховая___Пациент", FK_COLUMNS="Страховая_компания" */
    IF EXISTS (
      SELECT * FROM deleted,Пациент
      WHERE
        /*  %JoinFKPK(Пациент,deleted," = "," AND") */
        Пациент.Страховая_компания = deleted.Страховая_ИД
    )
    BEGIN
      SELECT @errno  = 30001,
             @errmsg = 'Cannot delete Страховая_компания because Пациент exists.'
      GOTO ERROR
    END


    /* ERwin Builtin Trigger */
    RETURN
ERROR:
    raiserror @errno @errmsg
    rollback transaction
END

go


CREATE TRIGGER tU_Страховая_компания ON Страховая_компания FOR UPDATE AS
/* ERwin Builtin Trigger */
/* UPDATE trigger on Страховая_компания */
BEGIN
  DECLARE  @NUMROWS int,
           @nullcnt int,
           @validcnt int,
           @insСтраховая_ИД integer,
           @errno   int,
           @errmsg  varchar(255)

  SELECT @NUMROWS = @@rowcount
  /* ERwin Builtin Trigger */
  /* Страховая_компания страхует Пациент on parent update restrict */
  /* ERWIN_RELATION:CHECKSUM="00013134", PARENT_OWNER="", PARENT_TABLE="Страховая_компания"
    CHILD_OWNER="", CHILD_TABLE="Пациент"
    P2C_VERB_PHRASE="страхует", C2P_VERB_PHRASE="страхуются", 
    FK_CONSTRAINT="Страховая___Пациент", FK_COLUMNS="Страховая_компания" */
  IF
    /* %ParentPK(" OR",UPDATE) */
    UPDATE(Страховая_ИД)
  BEGIN
    IF EXISTS (
      SELECT * FROM deleted,Пациент
      WHERE
        /*  %JoinFKPK(Пациент,deleted," = "," AND") */
        Пациент.Страховая_компания = deleted.Страховая_ИД
    )
    BEGIN
      SELECT @errno  = 30005,
             @errmsg = 'Cannot update Страховая_компания because Пациент exists.'
      GOTO ERROR
    END
  END


  /* ERwin Builtin Trigger */
  RETURN
ERROR:
    raiserror @errno @errmsg
    rollback transaction
END

go


