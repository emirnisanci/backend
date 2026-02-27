-- ParticipantReviews tablosunu production DB'de oluşturmak için (sunucuda .NET yoksa bu script'i çalıştırın).
-- Çalıştırmadan önce: __EFMigrationsHistory'de bu migration'ların olmadığından emin olun.

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ParticipantReviews')
BEGIN
    CREATE TABLE [dbo].[ParticipantReviews] (
        [Id] int NOT NULL IDENTITY(1,1),
        [EventId] int NOT NULL,
        [ReviewerUserId] int NOT NULL,
        [ReviewedUserId] int NOT NULL,
        [Rating] int NOT NULL,
        [Comment] nvarchar(1000) NULL,
        [Created_at] datetime2 NOT NULL,
        [Created_user] int NULL,
        [Updated_at] datetime2 NULL,
        [Updated_user] int NULL,
        [Deleted_at] datetime2 NULL,
        [Deleted_user] int NULL,
        CONSTRAINT [PK_ParticipantReviews] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ParticipantReviews_Events_EventId] FOREIGN KEY ([EventId]) REFERENCES [Events] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ParticipantReviews_Users_ReviewedUserId] FOREIGN KEY ([ReviewedUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ParticipantReviews_Users_ReviewerUserId] FOREIGN KEY ([ReviewerUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );

    CREATE UNIQUE INDEX [IX_ParticipantReviews_EventId_ReviewerUserId_ReviewedUserId]
        ON [dbo].[ParticipantReviews] ([EventId], [ReviewerUserId], [ReviewedUserId]);
    CREATE INDEX [IX_ParticipantReviews_ReviewedUserId] ON [dbo].[ParticipantReviews] ([ReviewedUserId]);
    CREATE INDEX [IX_ParticipantReviews_ReviewerUserId] ON [dbo].[ParticipantReviews] ([ReviewerUserId]);
END
GO

-- EF Core'un bu migration'ı uygulandı sayması için
IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20260227180000_AddParticipantReview')
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20260227180000_AddParticipantReview', N'8.0.0');
GO
