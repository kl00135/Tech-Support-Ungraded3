CREATE OR ALTER PROCEDURE usp_authenticate
    @username VARCHAR(50),
    @password VARCHAR(50)
AS
BEGIN
    SELECT COUNT(*)
    FROM login
    WHERE username = @username
      AND password = @password;
END;
