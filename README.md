INSERT INTO dbo.CodingSessions (StartTime, EndTime, Description) VALUES ('2026-10-30'  , '2026-10-31', 'teste');

SELECT * FROM dbo.CodingSessions;

SELECT * FROM dbo.CodingSessions WHERE Id = 2;

DELETE FROM dbo.CodingSessions WHERE Id = 2;

UPDATE dbo.CodingSessions SET StartTime = '2026-01-01', EndTime = '2026-02-02', Description = 'novo teste editado' WHERE Id = 5;

SELECT * FROM dbo.CodingSessions ORDER BY StartTime ASC;

SELECT * FROM dbo.CodingSessions ORDER BY StartTime DESC;

SELECT TOP 2 * FROM dbo.CodingSessions ;

SELECT Duration, SUM(Duration) as total FROM dbo.CodingSessions GROUP BY Duration;

SELECT Duration, SUM(Duration) as total FROM dbo.CodingSessions GROUP BY Duration HAVING Duration > 50000;

SELECT * FROM dbo.Languages;

DROP TABLE dbo.CodingSessions;

DROP TABLE dbo.Languages;

SELECT dbo.CodingSessions.Id, dbo.CodingSessions.StartTime, dbo.CodingSessions.EndTime, dbo.CodingSessions.Duration, dbo.CodingSessions.Description, dbo.Languages.Name
FROM dbo.CodingSessions
INNER JOIN dbo.Languages ON dbo.CodingSessions.LanguageId = dbo.Languages.Id;

SELECT dbo.CodingSessions.Id, dbo.CodingSessions.StartTime, dbo.CodingSessions.EndTime, dbo.CodingSessions.Duration, dbo.CodingSessions.Description, dbo.Languages.Name
FROM dbo.CodingSessions
LEFT JOIN dbo.Languages ON dbo.CodingSessions.LanguageId = dbo.Languages.Id;

SELECT dbo.CodingSessions.Id, dbo.CodingSessions.StartTime, dbo.CodingSessions.EndTime, dbo.CodingSessions.Duration, dbo.CodingSessions.Description, dbo.Languages.Name
FROM dbo.CodingSessions
RIGHT JOIN dbo.Languages ON dbo.CodingSessions.LanguageId = dbo.Languages.Id;