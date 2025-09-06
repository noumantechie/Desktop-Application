CREATE TABLE [dbo].[TicketTbl] (
    [Tid]     INT          NOT NULL,
    [Fcode]   VARCHAR (50) NOT NULL,
    [Pid]     VARCHAR (50) NOT NULL,
    [PName]   VARCHAR (50) NOT NULL,
    [PPass]   VARCHAR (50) NOT NULL,
    [PNation] VARCHAR (50) NOT NULL,
    [Amt]     INT          NOT NULL,
    PRIMARY KEY CLUSTERED ([Tid] ASC)
);

