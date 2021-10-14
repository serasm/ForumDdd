CREATE SCHEMA forum AUTHORIZATION dbo
GO

CREATE TABLE forum.Users
(
	[Id] INT IDENTITY(1,1),
	[UniqueId] UNIQUEIDENTIFIER NOT NULL,
	[EmailAddress] VARCHAR(255) NOT NULL,
	[WelcomeEmailWasSend] BIT NOT NULL,
	CONSTRAINT [PK_users_Users_Id] PRIMARY KEY ([Id] ASC)
)
GO

CREATE TABLE forum.Credentials
(
	[Id] INT IDENTITY(1,1),
	[UserId] INT NOT NULL,
	[UserName] VARCHAR(255) NULL,
	[Password] VARCHAR(250) NULL,
	[PasswordExpirationDate] DATETIME2 NULL,
	CONSTRAINT [PK_credentials_Credentials_Id] PRIMARY KEY ([Id] ASC)
)
GO

CREATE TABLE forum.Details
(
	[Id] INT IDENTITY(1,1),
	[UserId] INT NOT NULL,
	[DateOfBirth] DATE NULL,
	[FirstName] VARCHAR(50) NULL,
	[MiddleName] VARCHAR(50) NULL,
	[LastName] VARCHAR(150) NULL,
	[BuildingNumber] VARCHAR(25) NULL,
	[FlatNumber] INT NULL,
	[PostCode] VARCHAR(25) NULL,
	[Street] VARCHAR(150) NULL,
	[Town] VARCHAR(150) NULL,
	CONSTRAINT [PK_details_Details_Id] PRIMARY KEY ([Id] ASC)
)
GO

CREATE SCHEMA app AUTHORIZATION dbo
GO

CREATE TABLE app.InternalCommands
(
	[Id] UNIQUEIDENTIFIER NOT NULL,
	[EnqueueDate] DATETIME2 NOT NULL,
	[Type] VARCHAR(255) NOT NULL,
	[Data] VARCHAR(MAX) NOT NULL,
	[ProcessedDate] DATETIME2 NULL,
	CONSTRAINT [PK_app_InternalCommands_Id] PRIMARY KEY ([Id] ASC)
)
GO

CREATE TABLE app.ExternalServiceMessages
(
	[Id] UNIQUEIDENTIFIER NOT NULL,
	[OccurredOn] DATETIME2 NOT NULL,
	[Type] VARCHAR(255) NOT NULL,
	[Data] VARCHAR(MAX) NOT NULL,
	[ProccessedDate] DATETIME2 NULL,
	CONSTRAINT [PK_app_ExternalServiceMessages_Id] PRIMARY KEY ([Id] ASC)
)