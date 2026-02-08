USE [TechSupport]
GO

DECLARE	@return_value Int

EXEC	@return_value = [dbo].[usp_authenticate]
		@username = N'jane',
		@password = N'test1234'

SELECT	@return_value as 'Return Value'

GO
