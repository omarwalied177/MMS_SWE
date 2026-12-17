-- Stored procedures the WinForms app calls.
-- Run this after the tables in "p1,magazine_db_script.sql" have been created.
--
--   sqlplus user/password@orcl @database/procedures.sql
--
-- Each procedure matches the parameters the forms pass in the C# code.

CREATE OR REPLACE PROCEDURE SP_GetReaderByID (
    p_Reader_ID  IN  NUMBER,
    p_First_Name OUT VARCHAR2,
    p_Last_Name  OUT VARCHAR2,
    p_Email      OUT VARCHAR2,
    p_Phone      OUT VARCHAR2,
    p_is_active  OUT NUMBER
) AS
BEGIN
    SELECT First_Name, Last_Name, Email, NVL(Phone, ' '), Is_Active
      INTO p_First_Name, p_Last_Name, p_Email, p_Phone, p_is_active
      FROM READERS
     WHERE Reader_ID = p_Reader_ID;
EXCEPTION
    WHEN NO_DATA_FOUND THEN
        p_First_Name := NULL;
        p_Last_Name  := NULL;
        p_Email      := NULL;
        p_Phone      := NULL;
        p_is_active  := 0;
END;
/

CREATE OR REPLACE PROCEDURE SP_GetIssueByID (
    p_Issue_ID    IN  NUMBER,
    p_Title       OUT VARCHAR2,
    p_Magazine_ID OUT NUMBER,
    p_Edition_Num OUT NUMBER,
    p_Status      OUT VARCHAR2
) AS
BEGIN
    SELECT Title, Magazine_ID, Edition_Number, Status
      INTO p_Title, p_Magazine_ID, p_Edition_Num, p_Status
      FROM ISSUES
     WHERE Issue_ID = p_Issue_ID;
EXCEPTION
    WHEN NO_DATA_FOUND THEN
        p_Title       := NULL;
        p_Magazine_ID := NULL;
        p_Edition_Num := NULL;
        p_Status      := NULL;
END;
/

CREATE OR REPLACE PROCEDURE SP_GetArticlesByIssue (
    p_Issue_ID IN  NUMBER,
    p_Cursor   OUT SYS_REFCURSOR
) AS
BEGIN
    OPEN p_Cursor FOR
        SELECT a.Article_ID,
               a.Title,
               a.Status,
               a.Read_Count,
               a.Created_Date,
               LISTAGG(au.Full_Name, ', ') WITHIN GROUP (ORDER BY au.Full_Name) AS Authors
          FROM ARTICLES a
          LEFT JOIN ARTICLE_AUTHORS aa ON aa.Article_ID = a.Article_ID
          LEFT JOIN AUTHORS au ON au.Author_ID = aa.Author_ID
         WHERE a.Issue_ID = p_Issue_ID
         GROUP BY a.Article_ID, a.Title, a.Status, a.Read_Count, a.Created_Date
         ORDER BY a.Article_ID;
END;
/

CREATE OR REPLACE PROCEDURE SP_GetCategoriesAndMagazines (
    p_cursor OUT SYS_REFCURSOR
) AS
BEGIN
    OPEN p_cursor FOR
        SELECT m.Magazine_ID,
               m.Title,
               m.Category,
               m.Status,
               COUNT(DISTINCT i.Issue_ID) AS Issue_Count
          FROM MAGAZINES m
          LEFT JOIN ISSUES i ON i.Magazine_ID = m.Magazine_ID
         GROUP BY m.Magazine_ID, m.Title, m.Category, m.Status
         ORDER BY m.Category, m.Title;
END;
/

CREATE OR REPLACE PROCEDURE SP_GetSubscriptionsByMagazine (
    p_Magazine_ID IN  NUMBER,
    p_Cursor      OUT SYS_REFCURSOR
) AS
BEGIN
    OPEN p_Cursor FOR
        SELECT s.Subscription_ID,
               r.First_Name || ' ' || r.Last_Name AS Reader_Name,
               p.Plan_Name,
               s.Start_Date,
               s.End_Date,
               s.Status,
               s.Total_Paid
          FROM SUBSCRIPTIONS s
          JOIN READERS r ON r.Reader_ID = s.Reader_ID
          JOIN SUBSCRIPTION_PLANS p ON p.Plan_ID = s.Plan_ID
         WHERE s.Magazine_ID = p_Magazine_ID
         ORDER BY s.Start_Date DESC;
END;
/
