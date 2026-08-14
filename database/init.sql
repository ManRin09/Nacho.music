-- ============================================================
-- Nacho.Music — DDL Inicial
-- ============================================================

CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- ── Users ────────────────────────────────────────────────────
CREATE TABLE "Users" (
    "Id"            UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "DisplayName"   VARCHAR(150)  NOT NULL,
    "Email"         VARCHAR(255)  NOT NULL UNIQUE,
    "AvatarUrl"     TEXT,
    "CreatedAt"     TIMESTAMPTZ   NOT NULL DEFAULT NOW(),
    "UpdatedAt"     TIMESTAMPTZ
);

-- ── Playlists ────────────────────────────────────────────────
CREATE TABLE "Playlists" (
    "Id"            UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "Name"          VARCHAR(200)  NOT NULL,
    "Description"   TEXT,
    "CoverUrl"      TEXT,
    "OwnerId"       UUID          NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "CreatedAt"     TIMESTAMPTZ   NOT NULL DEFAULT NOW(),
    "UpdatedAt"     TIMESTAMPTZ
);

-- ── Songs ────────────────────────────────────────────────────
CREATE TABLE "Songs" (
    "Id"            UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "Title"         VARCHAR(300)  NOT NULL,
    "Artist"        VARCHAR(300),
    "DurationSecs"  INT,
    "DriveFileId"   VARCHAR(500),
    "PlaylistId"    UUID          NOT NULL REFERENCES "Playlists"("Id") ON DELETE CASCADE,
    "TrackOrder"    INT           NOT NULL DEFAULT 0,
    "CreatedAt"     TIMESTAMPTZ   NOT NULL DEFAULT NOW()
);

-- ── JamRooms ─────────────────────────────────────────────────
CREATE TABLE "JamRooms" (
    "Id"            UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "Name"          VARCHAR(200)  NOT NULL,
    "HostId"        UUID          NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "IsActive"      BOOLEAN       NOT NULL DEFAULT TRUE,
    "CurrentSongId" UUID          REFERENCES "Songs"("Id") ON DELETE SET NULL,
    "CreatedAt"     TIMESTAMPTZ   NOT NULL DEFAULT NOW()
);

-- ── Índices ──────────────────────────────────────────────────
CREATE INDEX "IX_Playlists_OwnerId"   ON "Playlists"("OwnerId");
CREATE INDEX "IX_Songs_PlaylistId"    ON "Songs"("PlaylistId");
CREATE INDEX "IX_JamRooms_HostId"     ON "JamRooms"("HostId");
