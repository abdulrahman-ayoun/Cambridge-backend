-- Run on the seeded development database. All changes are rolled back.
BEGIN;
SELECT current_database(), current_user, rolsuper, pg_get_userbyid(datdba) AS owner
FROM pg_roles, pg_database WHERE rolname = current_user AND datname = current_database();
SELECT "MigrationId", "ProductVersion" FROM "__EFMigrationsHistory";
SELECT * FROM "PointsConfigurations";
SELECT "Status", count(*) FROM "Certificates" GROUP BY "Status" ORDER BY "Status";
DO $$
BEGIN
    IF (SELECT count(*) FROM "TrainingCenters") <> 6
        OR (SELECT count(*) FROM "Trainers") <> 7
        OR (SELECT count(*) FROM "Students") <> 10
        OR (SELECT count(*) FROM "Courses") <> 7
        OR (SELECT count(*) FROM "CertificateRequests") <> 3
        OR (SELECT count(*) FROM "Certificates") <> 6
        OR (SELECT count(*) FROM "CertificateStatusHistories") <> 15
        OR NOT EXISTS (SELECT 1 FROM "PointsConfigurations" WHERE "Id"=1 AND "CertificateWeight"=10 AND "HourWeight"=1)
        THEN RAISE EXCEPTION 'Unexpected dataset'; END IF;
    IF EXISTS (
        SELECT 1 FROM "Certificates" c JOIN "CertificateRequests" r ON r."Id"=c."CertificateRequestId"
        JOIN "Courses" k ON k."Id"=r."CourseId" JOIN "Students" s ON s."Id"=c."StudentId"
        JOIN "Trainers" t ON t."Id"=k."TrainerId"
        WHERE r."TrainingCenterId"<>k."TrainingCenterId" OR s."TrainingCenterId"<>k."TrainingCenterId"
           OR t."TrainingCenterId"<>k."TrainingCenterId")
        THEN RAISE EXCEPTION 'Inconsistent relationships'; END IF;
    BEGIN
        UPDATE "Courses" SET "TrainingHours"=0;
        RAISE EXCEPTION 'Invalid hours accepted';
    EXCEPTION WHEN check_violation THEN NULL; END;
    BEGIN
        UPDATE "Courses" SET "EndDate"="StartDate"-1;
        RAISE EXCEPTION 'Invalid date range accepted';
    EXCEPTION WHEN check_violation THEN NULL; END;
    BEGIN
        UPDATE "PointsConfigurations" SET "HourWeight"=-1;
        RAISE EXCEPTION 'Negative weight accepted';
    EXCEPTION WHEN check_violation THEN NULL; END;
    BEGIN
        UPDATE "PointsConfigurations" SET "Id"=2;
        RAISE EXCEPTION 'Invalid configuration ID accepted';
    EXCEPTION WHEN check_violation THEN NULL; END;
    BEGIN
        UPDATE "Certificates" SET "Status"='Invalid';
        RAISE EXCEPTION 'Invalid certificate status accepted';
    EXCEPTION WHEN check_violation THEN NULL; END;
    BEGIN
        UPDATE "Trainers" SET "AccreditationStatus"='Invalid';
        RAISE EXCEPTION 'Invalid accreditation accepted';
    EXCEPTION WHEN check_violation THEN NULL; END;
    BEGIN
        UPDATE "CertificateStatusHistories" SET "ActorType"='Invalid';
        RAISE EXCEPTION 'Invalid actor accepted';
    EXCEPTION WHEN check_violation THEN NULL; END;
    BEGIN
        UPDATE "Certificates" SET "StudentId"=(SELECT min("StudentId") FROM "Certificates" x
            WHERE x."CertificateRequestId"="Certificates"."CertificateRequestId");
        RAISE EXCEPTION 'Duplicate request/student accepted';
    EXCEPTION WHEN unique_violation THEN NULL; END;
    BEGIN
        DELETE FROM "TrainingCenters";
        RAISE EXCEPTION 'Referenced centers deleted';
    EXCEPTION WHEN foreign_key_violation THEN NULL; END;
    RAISE NOTICE 'All seed and constraint checks passed';
END $$;
ROLLBACK;
