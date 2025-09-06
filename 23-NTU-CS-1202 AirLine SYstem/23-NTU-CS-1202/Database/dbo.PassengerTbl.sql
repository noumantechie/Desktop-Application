CREATE TABLE [dbo].[PassengerTbl] (
    [PassId]    INT NOT NULL,
    [PassName]  VARCHAR (20) NOT NULL,
    [Passport]  VARCHAR (20) NOT NULL,
    [PassAd]    VARCHAR (50) NOT NULL,
    [PassNat]   VARCHAR (50) NOT NULL,
    [PassGend]  VARCHAR (20) NOT NULL,
    [PassPhone] VARCHAR (20) NOT NULL,
    PRIMARY KEY CLUSTERED ([PassId] ASC)
);

