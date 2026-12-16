-- Green Factory 3.3 | PostgreSQL cho thiết kế trong SDD.md.
-- Bản khởi tạo tham chiếu, chạy một lần trên CSDL thử nghiệm trống của ứng dụng.
-- Quy ước đặt tên: PascalCase theo EF Core, tên bảng/cột trong DB khớp 1-1 với C# và ERD (docs/ERD.puml).
-- PostgreSQL phân biệt hoa thường khi tên đặt trong dấu nháy kép, nên SQL viết tay phải ghi "UserSave", "UserId"...
-- EF Core tự thêm dấu nháy khi sinh SQL nên code C# không cần quan tâm.
-- Trước khi chạy, áp dụng migration ASP.NET Core Identity với IdentityUser<Guid> và cấu hình
-- builder.Entity<User>().ToTable("User") để bảng Identity tên "User" (đổi từ AspNetUsers mặc định).
-- Identity sở hữu public."User" ("Id" uuid PRIMARY KEY), mật khẩu và các bảng Identity khác.
-- Tài khoản chạy script phải có quyền tạo đối tượng trong public và tham chiếu bảng Identity.
-- Khi xây dựng backend, chuyển các đối tượng này vào migration EF Core/Npgsql và áp dụng theo thứ tự.
-- API giữ chuỗi kết nối và quyết định quyền truy cập. Script không tạo tài khoản, bí mật hay endpoint.

BEGIN;

CREATE TABLE public."Level" (
    "Id" text PRIMARY KEY,
    "DisplayName" text NOT NULL,
    CONSTRAINT "Level_Id_NonEmpty" CHECK (length("Id") BETWEEN 1 AND 80),
    CONSTRAINT "Level_DisplayName_NonEmpty" CHECK (length("DisplayName") BETWEEN 1 AND 120)
);

CREATE TABLE public."LevelConfig" (
    "LevelId" text NOT NULL REFERENCES public."Level" ("Id"),
    "ConfigVersion" text NOT NULL,
    "MaxDurationMs" integer NOT NULL CHECK ("MaxDurationMs" > 0),
    "MaxScore" integer NOT NULL CHECK ("MaxScore" >= 0),
    "OneStarMin" integer NOT NULL CHECK ("OneStarMin" >= 0),
    "TwoStarMin" integer NOT NULL,
    "ThreeStarMin" integer NOT NULL,
    PRIMARY KEY ("LevelId", "ConfigVersion"),
    CONSTRAINT "LevelConfig_ConfigVersion_NonEmpty" CHECK (length("ConfigVersion") BETWEEN 1 AND 80),
    CONSTRAINT "LevelConfig_StarThresholds" CHECK (
        "OneStarMin" <= "TwoStarMin" AND "TwoStarMin" <= "ThreeStarMin"
        AND "ThreeStarMin" <= "MaxScore"
    )
);

CREATE TABLE public."UserSave" (
    "UserId" uuid PRIMARY KEY REFERENCES public."User" ("Id") ON DELETE CASCADE,
    "FormatVersion" integer NOT NULL CHECK ("FormatVersion" > 0),
    "Revision" bigint NOT NULL CHECK ("Revision" > 0),
    "Checkpoint" jsonb NOT NULL,
    "UpdatedAt" timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT "UserSave_Checkpoint_Object" CHECK (jsonb_typeof("Checkpoint") = 'object'),
    CONSTRAINT "UserSave_Checkpoint_Size" CHECK (octet_length("Checkpoint"::text) <= 131072)
);

CREATE TABLE public."SaveReceipt" (
    "UserId" uuid NOT NULL REFERENCES public."UserSave" ("UserId") ON DELETE CASCADE,
    "RequestId" uuid NOT NULL,
    "PayloadHash" bytea NOT NULL CHECK (octet_length("PayloadHash") = 32),
    "Revision" bigint NOT NULL CHECK ("Revision" > 0),
    "CreatedAt" timestamptz NOT NULL DEFAULT now(),
    PRIMARY KEY ("UserId", "RequestId"),
    UNIQUE ("UserId", "Revision")
);

CREATE TABLE public."LevelResult" (
    "UserId" uuid NOT NULL REFERENCES public."User" ("Id") ON DELETE CASCADE,
    "AttemptId" uuid NOT NULL,
    "LevelId" text NOT NULL,
    "ConfigVersion" text NOT NULL,
    "PayloadHash" bytea NOT NULL CHECK (octet_length("PayloadHash") = 32),
    "Score" integer NOT NULL CHECK ("Score" >= 0),
    "Stars" smallint NOT NULL CHECK ("Stars" BETWEEN 1 AND 3),
    "DurationMs" integer NOT NULL CHECK ("DurationMs" > 0),
    "ValidationSummary" jsonb NOT NULL DEFAULT '{}'::jsonb,
    "IsRankEligible" boolean NOT NULL DEFAULT false,
    "ReceivedAt" timestamptz NOT NULL DEFAULT now(),
    PRIMARY KEY ("UserId", "AttemptId"),
    FOREIGN KEY ("LevelId", "ConfigVersion") REFERENCES public."LevelConfig" ("LevelId", "ConfigVersion"),
    CONSTRAINT "LevelResult_ValidationSummary_Object" CHECK (jsonb_typeof("ValidationSummary") = 'object'),
    CONSTRAINT "LevelResult_ValidationSummary_Size" CHECK (octet_length("ValidationSummary"::text) <= 16384)
    -- Lưu ý: SQL chỉ chặn kiểu object và kích thước <= 16384 byte; các ràng buộc biên nghiệp vụ
    -- (spawnedBales <= 60, canceledBales <= 4, correctByClosedBale <= 60, usedItems <= 1) do ResultValidationService (C#) kiểm tra.
);

CREATE TABLE public."UserSession" (
    "Id" uuid PRIMARY KEY,
    "UserId" uuid NOT NULL REFERENCES public."User" ("Id") ON DELETE CASCADE,
    "TokenHash" bytea NOT NULL UNIQUE CHECK (octet_length("TokenHash") = 32),
    "CreatedAt" timestamptz NOT NULL DEFAULT now(),
    "ExpiresAt" timestamptz NOT NULL,
    "RevokedAt" timestamptz,
    CONSTRAINT "UserSession_Expiry" CHECK ("ExpiresAt" > "CreatedAt"),
    CONSTRAINT "UserSession_Revocation" CHECK ("RevokedAt" IS NULL OR "RevokedAt" >= "CreatedAt")
);

CREATE TABLE public."UserCustomTrash" (
    "Id" uuid PRIMARY KEY,
    "UserId" uuid NOT NULL REFERENCES public."User" ("Id") ON DELETE CASCADE,
    "DisplayName" text NOT NULL,
    "Category" text NOT NULL,
    "ImageUrl" text NOT NULL,
    "StoragePath" text NOT NULL,
    "CreatedAt" timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT "UserCustomTrash_DisplayName_NonEmpty" CHECK (length("DisplayName") BETWEEN 1 AND 80),
    CONSTRAINT "UserCustomTrash_Category_Valid" CHECK ("Category" IN ('Organic', 'Recyclable', 'Hazardous')),
    CONSTRAINT "UserCustomTrash_ImageUrl_NonEmpty" CHECK (length("ImageUrl") BETWEEN 1 AND 1024),
    CONSTRAINT "UserCustomTrash_StoragePath_NonEmpty" CHECK (length("StoragePath") BETWEEN 1 AND 512)
);

CREATE TABLE public."UserAiDailyQuota" (
    "UserId" uuid NOT NULL REFERENCES public."User" ("Id") ON DELETE CASCADE,
    "UsageDateUtc" date NOT NULL,
    "UsedCount" integer NOT NULL DEFAULT 0 CHECK ("UsedCount" BETWEEN 0 AND 10),
    "UpdatedAt" timestamptz NOT NULL DEFAULT now(),
    PRIMARY KEY ("UserId", "UsageDateUtc")
);

CREATE INDEX "UserSession_UserId" ON public."UserSession" ("UserId");
CREATE INDEX "UserCustomTrash_UserId_CreatedAt" ON public."UserCustomTrash" ("UserId", "CreatedAt" DESC);

CREATE INDEX "LevelResult_BestEligible" ON public."LevelResult" (
    "LevelId", "UserId", "Stars" DESC, "DurationMs" ASC, "ReceivedAt" ASC, "AttemptId" ASC
) WHERE "IsRankEligible";

-- Chọn nguyên dòng: sao và thời gian luôn đến từ cùng một lượt thắng.
-- Khi phân trang API, lọc "LevelId" rồi ORDER BY "RankPosition".
CREATE VIEW public."LevelLeaderboard" AS
WITH "BestPerUser" AS (
    SELECT DISTINCT ON ("LevelId", "UserId")
        "LevelId", "UserId", "AttemptId", "ConfigVersion", "Stars", "DurationMs", "ReceivedAt"
    FROM public."LevelResult"
    WHERE "IsRankEligible"
    ORDER BY "LevelId", "UserId", "Stars" DESC, "DurationMs" ASC, "ReceivedAt" ASC, "AttemptId" ASC
)
SELECT "LevelId", "UserId", "AttemptId", "ConfigVersion", "Stars", "DurationMs",
       row_number() OVER (
           PARTITION BY "LevelId" ORDER BY "Stars" DESC, "DurationMs" ASC, "ReceivedAt" ASC, "UserId" ASC
       ) AS "RankPosition"
FROM "BestPerUser";

-- Chỉ seed định danh và giới hạn dùng khi thẩm định kết quả. Cấu hình gameplay nằm phía Unity.
-- Cùng bộ số thử trong GreenFactory_Balance.xlsx. Khi chốt bộ số mới, tạo ConfigVersion mới.
INSERT INTO public."Level" ("Id", "DisplayName")
VALUES ('cai_rang', 'Cái Răng, Cần Thơ');

INSERT INTO public."LevelConfig" (
    "LevelId", "ConfigVersion", "MaxDurationMs", "MaxScore",
    "OneStarMin", "TwoStarMin", "ThreeStarMin"
)
VALUES ('cai_rang', 'cai_rang_v3_3', 120000, 1000, 0, 700, 900);

COMMIT;

-- Hợp đồng ghi dữ liệu phía API (SDD.md).
--
-- 1. Lưu checkpoint: lấy UserId từ phiên xác thực. Dùng SHA-256 trên biểu diễn
--    chuẩn hóa của yêu cầu, gồm phiên bản gốc, phiên bản định dạng và checkpoint.
--    Trong một giao dịch, khóa dòng tài khoản Identity để tuần tự hóa lần tạo và
--    các lần ghi sau. Kiểm tra "SaveReceipt" trước khi so sánh "Revision".
--    Cùng RequestId và hash trả "Revision" cũ, hash khác trả xung đột.
--    Với yêu cầu mới, bản đầu tiên cần phiên bản gốc 0 (expectedRevision ở tầng API/DTO). Các bản sau sử dụng
--    UPDATE ... WHERE "UserId" = ... AND "Revision" = phiên_bản_gốc.
--    Nếu revision không khớp, trả xung đột. Ghi checkpoint và receipt cùng giao dịch.
--
-- 2. Kết quả: kiểm tra phiên bản cấu hình API chấp nhận, lượt thắng, số kiện, số
--    vật phẩm, sát thương, giới hạn điểm/thời gian theo "LevelConfig" và tính lại sao.
--    ResultValidationService (C#) phải kiểm tra biên ValidationSummary theo SDD §4.2.9
--    (spawnedBales <= 60 — dư an toàn so với mức ~36 kiện/120s, canceledBales <= 4,
--    correctByClosedBale <= 60, usedItems <= 1) trước INSERT. Chỉ lưu lượt thắng qua kiểm tra.
--    API đặt "IsRankEligible" theo chính sách đang áp dụng.
--    Dùng khóa ("UserId", "AttemptId") cùng SHA-256 của payload chuẩn hóa. Nếu hai
--    yêu cầu trùng nhau, dùng INSERT ... ON CONFLICT DO NOTHING rồi đọc lại hash
--    để phân biệt gửi lại với dữ liệu khác dùng cùng ID. Unity cung cấp verdict gameplay.
--
-- 3. Phiên: chỉ lưu hash của refresh token ngẫu nhiên. Làm mới phiên bằng cập nhật
--    "TokenHash" có điều kiện trên giá trị cũ, hạn dùng và "RevokedAt" IS NULL. Khi
--    đăng xuất, đặt "RevokedAt"; giữ hash phiên bị thu hồi để trả thành công khi gửi lại.
--    JWT access token ngắn hạn hết hiệu lực theo hạn đã cấp, theo SDD.
--    Client tuần tự hóa refresh và logout cho cùng phiên. Đánh dấu đang đăng xuất
--    trước khi chờ refresh đang chạy; nếu refresh đã xoay token, gửi logout bằng
--    token mới nhất của phiên đó. Bỏ mọi phản hồi refresh về muộn sau đăng xuất
--    hoặc sau khi đổi tài khoản để chúng không ghi lại thông tin phiên trong máy.
-- Bảo trì định kỳ: xóa "SaveReceipt" có "CreatedAt" cách hiện tại quá 30 ngày.
-- Xóa "UserSession" đã hết hạn hoặc bị thu hồi quá 30 ngày (theo "ExpiresAt" hoặc "RevokedAt").
