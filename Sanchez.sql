USE [rfid_atms_db]
GO

/****** Object:  StoredProcedure [dbo].[UpdateRecords]    Script Date: 10/18/2025 4:32:53 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

	ALTER PROCEDURE [dbo].[UpdateRecords]
		@id INT,
		@user_id VARCHAR(255),
		@first_name VARCHAR(100),
		@middle_name VARCHAR(100),
		@last_name VARCHAR(100)
	AS
	BEGIN
		UPDATE user_records 
			SET 
			user_id = @user_id,
			first_name = @first_name,
			middle_name = @middle_name,
			last_name = @last_name
		WHERE id = @id;

		EXEC GetAllRecords
	END;
GO


