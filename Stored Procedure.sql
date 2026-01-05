
CREATE PROCEDURE dbo.sp_GetCoursesPaged
    @SearchText NVARCHAR(100) = NULL,
    @PageNo INT = 1,
    @PageSize INT = 5
AS
BEGIN
    SET NOCOUNT ON;

    -- Handle Empty String as NULL
    IF @SearchText = '' SET @SearchText = NULL;

    WITH FilteredData AS (
        SELECT 
            c.CourseID,
            c.CourseCode,
            c.CourseName,
            c.FacultyID,
            f.Name AS FacultyName
        FROM dbo.Courses c
        LEFT JOIN dbo.Faculty f ON c.FacultyID = f.FacultyID
        WHERE 
            (@SearchText IS NULL) -- If NULL, return everything
            OR 
            (c.CourseName LIKE '%' + @SearchText + '%') 
            OR 
            (CAST(c.CourseCode AS NVARCHAR) LIKE '%' + @SearchText + '%')
    )
    
    SELECT 
        *, 
        (SELECT COUNT(*) FROM FilteredData) AS TotalCount 
    FROM FilteredData
    ORDER BY CourseID DESC
    OFFSET (@PageNo - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END
GO


EXEC sp_GetCoursesPaged @SearchText = NULL;