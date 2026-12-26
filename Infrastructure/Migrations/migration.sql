CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;
ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `MoveTargets` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `PokemonMoveTargetId` int NOT NULL,
    `Name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Description` longtext CHARACTER SET utf8mb4 NOT NULL,
    `TargetDamage` int NOT NULL,
    `Created` datetime(6) NOT NULL,
    `Modified` datetime(6) NULL,
    `Deleted` datetime(6) NULL,
    CONSTRAINT `PK_MoveTargets` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `PokemonGenerations` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `PokemonGenerationId` int NOT NULL,
    `PokemonGenerationName` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Region` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Created` datetime(6) NOT NULL,
    `Modified` datetime(6) NULL,
    `Deleted` datetime(6) NULL,
    CONSTRAINT `PK_PokemonGenerations` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Types` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `PokemonTypeId` int NOT NULL,
    `PokemonTypeName` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Created` datetime(6) NOT NULL,
    `Modified` datetime(6) NULL,
    `Deleted` datetime(6) NULL,
    CONSTRAINT `PK_Types` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `PokemonSpecies` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `SpecieId` int NOT NULL,
    `Name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `OriginalName` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Back` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Front` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Artwork` longtext CHARACTER SET utf8mb4 NOT NULL,
    `HP` int NOT NULL,
    `Attack` int NOT NULL,
    `Special` int NOT NULL,
    `Defense` int NOT NULL,
    `SpecialDefense` int NOT NULL,
    `Speed` int NOT NULL,
    `isBaby` tinyint(1) NOT NULL,
    `isLegendary` tinyint(1) NOT NULL,
    `isMythical` tinyint(1) NOT NULL,
    `PreviousPokemonId` char(36) COLLATE ascii_general_ci NULL,
    `NextPokemonId` char(36) COLLATE ascii_general_ci NULL,
    `PokemonGenerationId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Created` datetime(6) NOT NULL,
    `Modified` datetime(6) NULL,
    `Deleted` datetime(6) NULL,
    CONSTRAINT `PK_PokemonSpecies` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_PokemonSpecies_PokemonGenerations_PokemonGenerationId` FOREIGN KEY (`PokemonGenerationId`) REFERENCES `PokemonGenerations` (`Id`),
    CONSTRAINT `FK_PokemonSpecies_PokemonSpecies_NextPokemonId` FOREIGN KEY (`NextPokemonId`) REFERENCES `PokemonSpecies` (`Id`),
    CONSTRAINT `FK_PokemonSpecies_PokemonSpecies_PreviousPokemonId` FOREIGN KEY (`PreviousPokemonId`) REFERENCES `PokemonSpecies` (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Moves` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `PokemonMoveId` int NOT NULL,
    `PokemonMoveName` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Accuracy` tinyint unsigned NULL,
    `Power` tinyint unsigned NULL,
    `PP` tinyint unsigned NOT NULL,
    `Priority` int NOT NULL,
    `ClassDamage` int NOT NULL,
    `MoveTargetId` char(36) COLLATE ascii_general_ci NOT NULL,
    `TypeId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Created` datetime(6) NOT NULL,
    `Modified` datetime(6) NULL,
    `Deleted` datetime(6) NULL,
    CONSTRAINT `PK_Moves` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Moves_MoveTargets_MoveTargetId` FOREIGN KEY (`MoveTargetId`) REFERENCES `MoveTargets` (`Id`),
    CONSTRAINT `FK_Moves_Types_TypeId` FOREIGN KEY (`TypeId`) REFERENCES `Types` (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `TypeDamages` (
    `PokemonTypeMainId` char(36) COLLATE ascii_general_ci NOT NULL,
    `PokemonTypeToId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Damage` int NOT NULL,
    `Created` datetime(6) NOT NULL,
    `Modified` datetime(6) NULL,
    `Deleted` datetime(6) NULL,
    CONSTRAINT `PK_TypeDamages` PRIMARY KEY (`PokemonTypeMainId`, `PokemonTypeToId`, `Damage`),
    CONSTRAINT `FK_TypeDamages_Types_PokemonTypeMainId` FOREIGN KEY (`PokemonTypeMainId`) REFERENCES `Types` (`Id`),
    CONSTRAINT `FK_TypeDamages_Types_PokemonTypeToId` FOREIGN KEY (`PokemonTypeToId`) REFERENCES `Types` (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `PokemonTypes` (
    `TypeId` char(36) COLLATE ascii_general_ci NOT NULL,
    `PokemonSpecieId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Created` datetime(6) NOT NULL,
    `Modified` datetime(6) NULL,
    `Deleted` datetime(6) NULL,
    CONSTRAINT `PK_PokemonTypes` PRIMARY KEY (`TypeId`, `PokemonSpecieId`),
    CONSTRAINT `FK_PokemonTypes_PokemonSpecies_PokemonSpecieId` FOREIGN KEY (`PokemonSpecieId`) REFERENCES `PokemonSpecies` (`Id`),
    CONSTRAINT `FK_PokemonTypes_Types_TypeId` FOREIGN KEY (`TypeId`) REFERENCES `Types` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `PokemonMoves` (
    `MoveId` char(36) COLLATE ascii_general_ci NOT NULL,
    `PokemonSpecieId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Created` datetime(6) NOT NULL,
    `Modified` datetime(6) NULL,
    `Deleted` datetime(6) NULL,
    CONSTRAINT `PK_PokemonMoves` PRIMARY KEY (`MoveId`, `PokemonSpecieId`),
    CONSTRAINT `FK_PokemonMoves_Moves_MoveId` FOREIGN KEY (`MoveId`) REFERENCES `Moves` (`Id`),
    CONSTRAINT `FK_PokemonMoves_PokemonSpecies_PokemonSpecieId` FOREIGN KEY (`PokemonSpecieId`) REFERENCES `PokemonSpecies` (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `StatChanges` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `Amount` int NOT NULL,
    `Stat` int NOT NULL,
    `MoveId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Created` datetime(6) NOT NULL,
    `Modified` datetime(6) NULL,
    `Deleted` datetime(6) NULL,
    CONSTRAINT `PK_StatChanges` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_StatChanges_Moves_MoveId` FOREIGN KEY (`MoveId`) REFERENCES `Moves` (`Id`)
) CHARACTER SET=utf8mb4;

CREATE INDEX `IX_Moves_MoveTargetId` ON `Moves` (`MoveTargetId`);

CREATE INDEX `IX_Moves_TypeId` ON `Moves` (`TypeId`);

CREATE INDEX `IX_PokemonMoves_PokemonSpecieId` ON `PokemonMoves` (`PokemonSpecieId`);

CREATE INDEX `IX_PokemonSpecies_NextPokemonId` ON `PokemonSpecies` (`NextPokemonId`);

CREATE INDEX `IX_PokemonSpecies_PokemonGenerationId` ON `PokemonSpecies` (`PokemonGenerationId`);

CREATE INDEX `IX_PokemonSpecies_PreviousPokemonId` ON `PokemonSpecies` (`PreviousPokemonId`);

CREATE INDEX `IX_PokemonTypes_PokemonSpecieId` ON `PokemonTypes` (`PokemonSpecieId`);

CREATE INDEX `IX_StatChanges_MoveId` ON `StatChanges` (`MoveId`);

CREATE INDEX `IX_TypeDamages_PokemonTypeToId` ON `TypeDamages` (`PokemonTypeToId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260304034523_1.0', '9.0.13');

ALTER TABLE `PokemonSpecies` DROP COLUMN `OriginalName`;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260304044619_2.0', '9.0.13');

ALTER TABLE `Types` ADD `Color` longtext CHARACTER SET utf8mb4 NULL;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260307054614_3.0', '9.0.13');

CREATE TABLE `AspNetRoles` (
    `Id` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedName` varchar(256) CHARACTER SET utf8mb4 NULL,
    `ConcurrencyStamp` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AspNetRoles` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUsers` (
    `Id` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `FirstName` longtext CHARACTER SET utf8mb4 NOT NULL,
    `LastName` longtext CHARACTER SET utf8mb4 NOT NULL,
    `UserName` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedUserName` varchar(256) CHARACTER SET utf8mb4 NULL,
    `Email` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedEmail` varchar(256) CHARACTER SET utf8mb4 NULL,
    `EmailConfirmed` tinyint(1) NOT NULL,
    `PasswordHash` longtext CHARACTER SET utf8mb4 NULL,
    `SecurityStamp` longtext CHARACTER SET utf8mb4 NULL,
    `ConcurrencyStamp` longtext CHARACTER SET utf8mb4 NULL,
    `PhoneNumber` longtext CHARACTER SET utf8mb4 NULL,
    `PhoneNumberConfirmed` tinyint(1) NOT NULL,
    `TwoFactorEnabled` tinyint(1) NOT NULL,
    `LockoutEnd` datetime(6) NULL,
    `LockoutEnabled` tinyint(1) NOT NULL,
    `AccessFailedCount` int NOT NULL,
    CONSTRAINT `PK_AspNetUsers` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetRoleClaims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `RoleId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `ClaimType` longtext CHARACTER SET utf8mb4 NULL,
    `ClaimValue` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AspNetRoleClaims` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserClaims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `UserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `ClaimType` longtext CHARACTER SET utf8mb4 NULL,
    `ClaimValue` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AspNetUserClaims` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AspNetUserClaims_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserLogins` (
    `LoginProvider` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `ProviderKey` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `ProviderDisplayName` longtext CHARACTER SET utf8mb4 NULL,
    `UserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_AspNetUserLogins` PRIMARY KEY (`LoginProvider`, `ProviderKey`),
    CONSTRAINT `FK_AspNetUserLogins_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserRoles` (
    `UserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `RoleId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `RoleId1` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `UserId1` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_AspNetUserRoles` PRIMARY KEY (`UserId`, `RoleId`),
    CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId1` FOREIGN KEY (`RoleId1`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_AspNetUserRoles_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_AspNetUserRoles_AspNetUsers_UserId1` FOREIGN KEY (`UserId1`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserTokens` (
    `UserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `LoginProvider` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Value` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AspNetUserTokens` PRIMARY KEY (`UserId`, `LoginProvider`, `Name`),
    CONSTRAINT `FK_AspNetUserTokens_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `Teams` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `Name` varchar(30) CHARACTER SET utf8mb4 NOT NULL,
    `isChosen` tinyint(1) NOT NULL,
    `IdentityUserId` longtext CHARACTER SET utf8mb4 NOT NULL,
    `ApplicationUserId` varchar(255) CHARACTER SET utf8mb4 NULL,
    `Created` datetime(6) NOT NULL,
    `Modified` datetime(6) NULL,
    `Deleted` datetime(6) NULL,
    CONSTRAINT `PK_Teams` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Teams_AspNetUsers_ApplicationUserId` FOREIGN KEY (`ApplicationUserId`) REFERENCES `AspNetUsers` (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `TeamPokemons` (
    `PokemonSpecieId` char(36) COLLATE ascii_general_ci NOT NULL,
    `TeamId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Order` tinyint unsigned NOT NULL,
    `Created` datetime(6) NOT NULL,
    `Modified` datetime(6) NULL,
    `Deleted` datetime(6) NULL,
    CONSTRAINT `PK_TeamPokemons` PRIMARY KEY (`TeamId`, `PokemonSpecieId`),
    CONSTRAINT `FK_TeamPokemons_PokemonSpecies_PokemonSpecieId` FOREIGN KEY (`PokemonSpecieId`) REFERENCES `PokemonSpecies` (`Id`),
    CONSTRAINT `FK_TeamPokemons_Teams_TeamId` FOREIGN KEY (`TeamId`) REFERENCES `Teams` (`Id`)
) CHARACTER SET=utf8mb4;

CREATE INDEX `IX_AspNetRoleClaims_RoleId` ON `AspNetRoleClaims` (`RoleId`);

CREATE UNIQUE INDEX `RoleNameIndex` ON `AspNetRoles` (`NormalizedName`);

CREATE INDEX `IX_AspNetUserClaims_UserId` ON `AspNetUserClaims` (`UserId`);

CREATE INDEX `IX_AspNetUserLogins_UserId` ON `AspNetUserLogins` (`UserId`);

CREATE INDEX `IX_AspNetUserRoles_RoleId` ON `AspNetUserRoles` (`RoleId`);

CREATE INDEX `IX_AspNetUserRoles_RoleId1` ON `AspNetUserRoles` (`RoleId1`);

CREATE INDEX `IX_AspNetUserRoles_UserId1` ON `AspNetUserRoles` (`UserId1`);

CREATE INDEX `EmailIndex` ON `AspNetUsers` (`NormalizedEmail`);

CREATE UNIQUE INDEX `UserNameIndex` ON `AspNetUsers` (`NormalizedUserName`);

CREATE INDEX `IX_TeamPokemons_PokemonSpecieId` ON `TeamPokemons` (`PokemonSpecieId`);

CREATE INDEX `IX_Teams_ApplicationUserId` ON `Teams` (`ApplicationUserId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260308215437_4.0', '9.0.13');

ALTER TABLE `Teams` DROP FOREIGN KEY `FK_Teams_AspNetUsers_ApplicationUserId`;

ALTER TABLE `Teams` DROP INDEX `IX_Teams_ApplicationUserId`;

ALTER TABLE `Teams` DROP COLUMN `ApplicationUserId`;

ALTER TABLE `Teams` MODIFY COLUMN `IdentityUserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL;

ALTER TABLE `TeamPokemons` DROP PRIMARY KEY, ADD PRIMARY KEY (`TeamId`, `Order`);

CREATE INDEX `IX_Teams_IdentityUserId` ON `Teams` (`IdentityUserId`);

ALTER TABLE `Teams` ADD CONSTRAINT `FK_Teams_AspNetUsers_IdentityUserId` FOREIGN KEY (`IdentityUserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261224225214_5.0', '9.0.13');

COMMIT;

