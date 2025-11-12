--CREATE DATABASE App_Plantilla;
--GO

USE App_Plantilla;
GO

CREATE TABLE App_Log (
  id int primary key identity(1,1)
, STP varchar(100)
, Params varchar(max)
, dateCreate datetime default getdate()
, userCreate varchar(25)
)
GO

CREATE TABLE App_Log_Errors(
  id int primary key identity(1,1)
, ErrorMessage varchar(500)
, ErrorProcedure varchar(100)
, Params varchar(max)
, ErrorLine int
, ErrorNumber int
, userCreate varchar(25)
, dateAlter datetime default getdate()
)
GO

CREATE TABLE Roles (
  idRol int primary key identity(1,1)
, Name varchar(50)
, Description varchar(150)
, Status bit default 1
, dateCreate datetime default getdate()
, userCreate varchar(25)
, dateAlter datetime 
, userAlter varchar(25)
, dateDelete datetime
, userDelete varchar(25)
, systemComments varchar(max)
)
GO

CREATE TABLE Users (
  idUser int primary key identity(1,1)
, idRol int foreign key REFERENCES Roles(idRol)
, Name varchar(150)
, loginUser varchar(25) UNIQUE
, PasswordHash varchar(255)
, Status bit default 1
, dateCreate datetime default getdate()
, userCreate varchar(25)
, dateAlter datetime 
, userAlter varchar(25)
, dateDelete datetime
, userDelete varchar(25)
, systemComments varchar(max)
)
GO

--CREATE NONCLUSTERED INDEX IX_Users_Roles
--ON Users(idRol ASC);
