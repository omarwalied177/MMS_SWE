-- ??? ??????? ??? ???? ?? ?????? ???
--BEGIN
--  FOR t IN (
--      SELECT table_name from user_tables
--      WHERE table_name IN (
--            'NOTIFICATIONS','SUBSCRIPTIONS','ARTICLE_AUTHORS',
--            'ARTICLES','ISSUES','AUTHORS','READERS',
--            'MAGAZINES','SUBSCRIPTION_PLANS','ACTORS','COUNTRIES','DEPARTMENTS','EMPLOYEES','FILMACTORS','FILMCOPIES',
--            'JOBS','LOCATIONS','REGIONS','RENTALS','MEMBERS','JOB_HISTORY','FILMTITLES','FILMCATEGORY')
-- ??? ??????? ??? ???? ?? ??? ???
--      ) LOOP
--            EXECUTE IMMEDIATE 'DROP TABLE '||t.table_name||' CASCADE CONSTRAINTS';
--        END LOOP;
--END;
--/

-- ============================================================
-- ??? ???????? ?? ???? ??? ????? 
-- ============================================================
-- BEGIN
   -- FOR s IN (
     --   SELECT sequence_name FROM user_sequences
       -- WHERE sequence_name IN (
         --   'SEQ_MAGAZINE_ID','SEQ_PLAN_ID','SEQ_READER_ID',
           -- 'SEQ_AUTHOR_ID','SEQ_ISSUE_ID','SEQ_ARTICLE_ID',
            --'SEQ_SUBSCRIPTION_ID','SEQ_NOTIFICATION_ID'
        --)
    --) LOOP
      --  EXECUTE IMMEDIATE 'DROP SEQUENCE ' || s.sequence_name;
    --END LOOP;
--END;
/

-- ============================================================
-- SEQUENCES
-- ============================================================
CREATE SEQUENCE SEQ_MAGAZINE_ID       START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_PLAN_ID           START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_READER_ID         START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_AUTHOR_ID         START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_ISSUE_ID          START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_ARTICLE_ID        START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_SUBSCRIPTION_ID   START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_NOTIFICATION_ID   START WITH 1 INCREMENT BY 1 NOCACHE;

-- ============================================================
-- TABLE 1: MAGAZINES
-- ============================================================
CREATE TABLE MAGAZINES (
    Magazine_ID     NUMBER PRIMARY KEY,
    Title           VARCHAR2(150) NOT NULL,
    Category        VARCHAR2(80)  NOT NULL,
    Description     VARCHAR2(500),
    Founded_Year    NUMBER(4),
    Status          VARCHAR2(20) DEFAULT 'Active'
        CHECK (Status IN ('Active','Inactive')),
    Created_Date    DATE DEFAULT SYSDATE
);

-- ============================================================
-- TABLE 2: SUBSCRIPTION_PLANS
-- ============================================================
CREATE TABLE SUBSCRIPTION_PLANS (
    Plan_ID         NUMBER PRIMARY KEY,
    Plan_Name       VARCHAR2(50) NOT NULL,
    Duration_Months NUMBER(2)   NOT NULL,
    Price           NUMBER(8,2) NOT NULL,
    Description     VARCHAR2(200)
);

-- ============================================================
-- TABLE 3: READERS
-- ============================================================
CREATE TABLE READERS (
    Reader_ID       NUMBER PRIMARY KEY,
    First_Name      VARCHAR2(80)  NOT NULL,
    Last_Name       VARCHAR2(80)  NOT NULL,
    Email           VARCHAR2(150) NOT NULL UNIQUE,
    Phone           VARCHAR2(20),
    Password_Hash   VARCHAR2(256) NOT NULL,
    Gender          VARCHAR2(10)  CHECK (Gender IN ('Male','Female','Other')),
    Birth_Date      DATE,
    Registered_Date DATE DEFAULT SYSDATE,
    Is_Active       NUMBER(1) DEFAULT 1 CHECK (Is_Active IN (0,1))
);

-- ============================================================
-- TABLE 4: AUTHORS
-- ============================================================
CREATE TABLE AUTHORS (
    Author_ID       NUMBER PRIMARY KEY,
    Full_Name       VARCHAR2(150) NOT NULL,
    Email           VARCHAR2(150) UNIQUE,
    Bio             VARCHAR2(1000),
    Specialty       VARCHAR2(100),
    Join_Date       DATE DEFAULT SYSDATE,
    Is_Active       NUMBER(1) DEFAULT 1 CHECK (Is_Active IN (0,1))
);

-- ============================================================
-- TABLE 5: ISSUES
-- ============================================================
CREATE TABLE ISSUES (
    Issue_ID        NUMBER PRIMARY KEY,
    Magazine_ID     NUMBER        NOT NULL,
    Edition_Number  NUMBER(6)     NOT NULL,
    Title           VARCHAR2(200) NOT NULL,
    Cover_Image_URL VARCHAR2(300),
    Release_Date    DATE          NOT NULL,
    Status          VARCHAR2(20) DEFAULT 'Draft'
        CHECK (Status IN ('Draft','Approved','Published','Archived')),
    Published_By    VARCHAR2(100),
    Published_Date  DATE,
    CONSTRAINT FK_Issue_Magazine FOREIGN KEY (Magazine_ID) REFERENCES MAGAZINES(Magazine_ID),
    CONSTRAINT UQ_Issue_Edition  UNIQUE (Magazine_ID, Edition_Number)
);

-- ============================================================
-- TABLE 6: ARTICLES
-- ============================================================
CREATE TABLE ARTICLES (
    Article_ID      NUMBER PRIMARY KEY,
    Issue_ID        NUMBER        NOT NULL,
    Title           VARCHAR2(200) NOT NULL,
    Content         CLOB,
    Tags            VARCHAR2(300),
    Read_Count      NUMBER DEFAULT 0,
    Status          VARCHAR2(20) DEFAULT 'Draft'
        CHECK (Status IN ('Draft','Approved','Published')),
    Created_Date    DATE DEFAULT SYSDATE,
    CONSTRAINT FK_Article_Issue FOREIGN KEY (Issue_ID) REFERENCES ISSUES(Issue_ID)
);

-- ============================================================
-- TABLE 7: ARTICLE_AUTHORS (junction table)
-- ============================================================
CREATE TABLE ARTICLE_AUTHORS (
    Article_ID  NUMBER NOT NULL,
    Author_ID   NUMBER NOT NULL,
    Role        VARCHAR2(50) DEFAULT 'Author',
    CONSTRAINT PK_ArticleAuthors PRIMARY KEY (Article_ID, Author_ID),
    CONSTRAINT FK_AA_Article FOREIGN KEY (Article_ID) REFERENCES ARTICLES(Article_ID),
    CONSTRAINT FK_AA_Author  FOREIGN KEY (Author_ID)  REFERENCES AUTHORS(Author_ID)
);

-- ============================================================
-- TABLE 8: SUBSCRIPTIONS
-- ============================================================
CREATE TABLE SUBSCRIPTIONS (
    Subscription_ID NUMBER PRIMARY KEY,
    Reader_ID       NUMBER       NOT NULL,
    Magazine_ID     NUMBER       NOT NULL,
    Plan_ID         NUMBER       NOT NULL,
    Start_Date      DATE         NOT NULL,
    End_Date        DATE         NOT NULL,
    Status          VARCHAR2(20) DEFAULT 'Active'
        CHECK (Status IN ('Active','Expired','Cancelled')),
    Payment_Method  VARCHAR2(50),
    Total_Paid      NUMBER(8,2),
    Created_Date    DATE DEFAULT SYSDATE,
    CONSTRAINT FK_Sub_Reader   FOREIGN KEY (Reader_ID)  REFERENCES READERS(Reader_ID),
    CONSTRAINT FK_Sub_Magazine FOREIGN KEY (Magazine_ID) REFERENCES MAGAZINES(Magazine_ID),
    CONSTRAINT FK_Sub_Plan     FOREIGN KEY (Plan_ID)    REFERENCES SUBSCRIPTION_PLANS(Plan_ID)
);

-- ============================================================
-- TABLE 9: NOTIFICATIONS
-- ============================================================
CREATE TABLE NOTIFICATIONS (
    Notification_ID NUMBER PRIMARY KEY,
    Issue_ID        NUMBER        NOT NULL,
    Reader_ID       NUMBER        NOT NULL,
    Type            VARCHAR2(20) DEFAULT 'Email'
        CHECK (Type IN ('Email','Push','SMS')),
    Status          VARCHAR2(20) DEFAULT 'Pending'
        CHECK (Status IN ('Pending','Sent','Failed')),
    Sent_Date       DATE,
    Message         VARCHAR2(500),
    CONSTRAINT FK_Notif_Issue  FOREIGN KEY (Issue_ID)  REFERENCES ISSUES(Issue_ID),
    CONSTRAINT FK_Notif_Reader FOREIGN KEY (Reader_ID) REFERENCES READERS(Reader_ID)
);

-- ============================================================
-- SAMPLE DATA
-- ============================================================

-- Magazines
INSERT INTO MAGAZINES VALUES (SEQ_MAGAZINE_ID.NEXTVAL, 'Tech World',    'Technology', 'Latest in tech',        2010, 'Active', SYSDATE);
INSERT INTO MAGAZINES VALUES (SEQ_MAGAZINE_ID.NEXTVAL, 'Science Today', 'Science',    'Science news',          2005, 'Active', SYSDATE);
INSERT INTO MAGAZINES VALUES (SEQ_MAGAZINE_ID.NEXTVAL, 'Art & Design',  'Arts',       'Creative design trends',2015, 'Active', SYSDATE);

-- Subscription Plans
INSERT INTO SUBSCRIPTION_PLANS VALUES (SEQ_PLAN_ID.NEXTVAL, 'Monthly',  1,  9.99, 'Month-to-month access');
INSERT INTO SUBSCRIPTION_PLANS VALUES (SEQ_PLAN_ID.NEXTVAL, 'Quarterly', 3, 24.99, 'Save 16% vs monthly');
INSERT INTO SUBSCRIPTION_PLANS VALUES (SEQ_PLAN_ID.NEXTVAL, 'Annual',   12, 89.99, 'Save 25% vs monthly');

-- Readers
INSERT INTO READERS VALUES (SEQ_READER_ID.NEXTVAL, 'Omar',        'Walied',    'omar@email.com',    '01001234567', 'hash_pw_1','Male',   TO_DATE('2000-05-15','YYYY-MM-DD'), SYSDATE, 1);
INSERT INTO READERS VALUES (SEQ_READER_ID.NEXTVAL, 'Aly',         'Mohamed',   'aly@email.com',     '01012345678', 'hash_pw_2','Male',   TO_DATE('1999-08-20','YYYY-MM-DD'), SYSDATE, 1);
INSERT INTO READERS VALUES (SEQ_READER_ID.NEXTVAL, 'Ahmed',       'Tamer',     'ahmed@email.com',   '01023456789', 'hash_pw_3','Male',   TO_DATE('2001-03-10','YYYY-MM-DD'), SYSDATE, 1);
INSERT INTO READERS VALUES (SEQ_READER_ID.NEXTVAL, 'Sara',        'Hassan',    'sara@email.com',    '01034567890', 'hash_pw_4','Female', TO_DATE('1998-11-25','YYYY-MM-DD'), SYSDATE, 1);
INSERT INTO READERS VALUES (SEQ_READER_ID.NEXTVAL, 'Nour',        'Khaled',    'nour@email.com',    '01045678901', 'hash_pw_5','Female', TO_DATE('2002-07-04','YYYY-MM-DD'), SYSDATE, 1);

-- Authors
INSERT INTO AUTHORS VALUES (SEQ_AUTHOR_ID.NEXTVAL, 'Dr. Hamza Tarek',       'hamza@mag.com', 'AI & ML researcher with 10 years exp.',        'Artificial Intelligence', SYSDATE, 1);
INSERT INTO AUTHORS VALUES (SEQ_AUTHOR_ID.NEXTVAL, 'Anas Afify',             'anas@mag.com',  'Science journalist covering biology & physics.','Biology',                SYSDATE, 1);
INSERT INTO AUTHORS VALUES (SEQ_AUTHOR_ID.NEXTVAL, 'Abdelrahman Abdullah',  'abdo@mag.com',  'Tech writer and UX researcher.',                'UX Design',              SYSDATE, 1);
INSERT INTO AUTHORS VALUES (SEQ_AUTHOR_ID.NEXTVAL, 'Mohamed Emad',          'memad@mag.com', 'Investigative journalist covering science.',    'Science',                SYSDATE, 1);

-- Issues
INSERT INTO ISSUES VALUES (SEQ_ISSUE_ID.NEXTVAL, 1, 101, 'AI Revolution 2026',  NULL, TO_DATE('2026-01-01','YYYY-MM-DD'), 'Published', 'Admin', SYSDATE);
INSERT INTO ISSUES VALUES (SEQ_ISSUE_ID.NEXTVAL, 1, 102, 'Quantum Computing Era',NULL, TO_DATE('2026-02-01','YYYY-MM-DD'), 'Published', 'Admin', SYSDATE);
INSERT INTO ISSUES VALUES (SEQ_ISSUE_ID.NEXTVAL, 2, 201, 'Gene Editing Frontiers',NULL,TO_DATE('2026-01-15','YYYY-MM-DD'), 'Published', 'Admin', SYSDATE);
INSERT INTO ISSUES VALUES (SEQ_ISSUE_ID.NEXTVAL, 3, 301, 'Minimalism in 2026',  NULL, TO_DATE('2026-03-01','YYYY-MM-DD'), 'Draft',    NULL,    NULL);

-- Articles
INSERT INTO ARTICLES VALUES (SEQ_ARTICLE_ID.NEXTVAL, 1, 'The Rise of Large Language Models',     'Content about LLMs...', 'AI,LLM,GPT',      120, 'Published', SYSDATE);
INSERT INTO ARTICLES VALUES (SEQ_ARTICLE_ID.NEXTVAL, 1, 'Machine Learning in Healthcare',         'ML in medicine...',     'ML,Health',        85, 'Published', SYSDATE);
INSERT INTO ARTICLES VALUES (SEQ_ARTICLE_ID.NEXTVAL, 2, 'Quantum Supremacy Explained',            'Quantum bits...',       'Quantum,Computing', 60, 'Published', SYSDATE);
INSERT INTO ARTICLES VALUES (SEQ_ARTICLE_ID.NEXTVAL, 3, 'CRISPR: A New Era of Gene Therapy',     'CRISPR basics...',      'Gene,DNA,CRISPR',  200, 'Published', SYSDATE);
INSERT INTO ARTICLES VALUES (SEQ_ARTICLE_ID.NEXTVAL, 4, 'Minimalist UI Principles',               'Design theory...',      'UI,Design',         45, 'Draft',     SYSDATE);

-- Article-Author links
INSERT INTO ARTICLE_AUTHORS VALUES (1, 1, 'Author');
INSERT INTO ARTICLE_AUTHORS VALUES (2, 1, 'Author');
INSERT INTO ARTICLE_AUTHORS VALUES (2, 3, 'Co-Author');
INSERT INTO ARTICLE_AUTHORS VALUES (3, 3, 'Author');
INSERT INTO ARTICLE_AUTHORS VALUES (4, 2, 'Author');
INSERT INTO ARTICLE_AUTHORS VALUES (4, 4, 'Reviewer');
INSERT INTO ARTICLE_AUTHORS VALUES (5, 3, 'Author');

-- Subscriptions
INSERT INTO SUBSCRIPTIONS VALUES (SEQ_SUBSCRIPTION_ID.NEXTVAL, 1, 1, 3, SYSDATE, ADD_MONTHS(SYSDATE,12), 'Active',   'Credit Card', 89.99,  SYSDATE);
INSERT INTO SUBSCRIPTIONS VALUES (SEQ_SUBSCRIPTION_ID.NEXTVAL, 2, 1, 1, SYSDATE, ADD_MONTHS(SYSDATE, 1), 'Active',   'Wallet',       9.99,  SYSDATE);
INSERT INTO SUBSCRIPTIONS VALUES (SEQ_SUBSCRIPTION_ID.NEXTVAL, 3, 2, 2, SYSDATE, ADD_MONTHS(SYSDATE, 3), 'Active',   'Credit Card', 24.99,  SYSDATE);
INSERT INTO SUBSCRIPTIONS VALUES (SEQ_SUBSCRIPTION_ID.NEXTVAL, 4, 3, 3, SYSDATE, ADD_MONTHS(SYSDATE,12), 'Active',   'Credit Card', 89.99,  SYSDATE);
INSERT INTO SUBSCRIPTIONS VALUES (SEQ_SUBSCRIPTION_ID.NEXTVAL, 5, 1, 1, ADD_MONTHS(SYSDATE,-2), ADD_MONTHS(SYSDATE,-1), 'Expired','Cash', 9.99, SYSDATE);

-- Notifications
INSERT INTO NOTIFICATIONS VALUES (SEQ_NOTIFICATION_ID.NEXTVAL, 1, 1, 'Email', 'Sent',    SYSDATE, 'New issue published: AI Revolution 2026');
INSERT INTO NOTIFICATIONS VALUES (SEQ_NOTIFICATION_ID.NEXTVAL, 1, 2, 'Email', 'Sent',    SYSDATE, 'New issue published: AI Revolution 2026');
INSERT INTO NOTIFICATIONS VALUES (SEQ_NOTIFICATION_ID.NEXTVAL, 2, 1, 'Push',  'Pending', NULL,    'New issue available: Quantum Computing Era');

COMMIT;