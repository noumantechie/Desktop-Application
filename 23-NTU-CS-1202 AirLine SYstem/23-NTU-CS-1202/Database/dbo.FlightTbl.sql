CREATE TABLE [dbo].[FlightTbl] (
    [Fcode]    VARCHAR (50) NOT NULL,
    [Fsrc]     VARCHAR (20) NOT NULL,
    [FDest]    VARCHAR (20) NOT NULL,
    [FDate]    VARCHAR (50) NOT NULL,
    [FSeatNum] INT          NOT NULL,
    PRIMARY KEY CLUSTERED ([Fcode] ASC)
);

