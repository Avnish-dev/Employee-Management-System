USE [EmployeeDB]
GO

ALTER TABLE [dbo].[Employee] DROP CONSTRAINT [DF__Employee__Joinin__29221CFB]
GO

/****** Object:  Table [dbo].[Employee]    Script Date: 22-11-2026 18:24:16 ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Employee]') AND type in (N'U'))
DROP TABLE [dbo].[Employee]
GO

/****** Object:  Table [dbo].[Employee]    Script Date: 22-11-2026 18:24:16 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Employee](
	[empid] [int] IDENTITY(1,1) NOT NULL,
	[empname] [varchar](223) NULL,
	[empaddress] [varchar](44) NULL,
	[empage] [varchar](33) NULL,
	[JoiningDate] [date] NULL,
	[empsalary] [varchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[empid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Employee] ADD  DEFAULT (getdate()) FOR [JoiningDate]
GO


