CREATE DATABASE [PoshCollectionDb]
ON PRIMARY
(
    NAME = N'PoshCollectionDb',
    FILENAME = N'D:\SQLData\PoshCollectionDb.mdf',
    SIZE = 5MB,
    FILEGROWTH = 10MB
)
LOG ON
(
    NAME = N'PoshCollectionDb_log',
    FILENAME = N'D:\SQLData\PoshCollectionDb_log.ldf',
    SIZE = 5MB,
    FILEGROWTH = 10MB
);