# Magazine Management System (MMS)

A desktop magazine-management system built with C# WinForms on top of an Oracle
database. Readers, magazines, issues, articles and subscriptions are stored in
relational tables; the forms read and write them through ODP.NET and stored
procedures.

Course project for the Software Engineering module at Ain Shams University,
Faculty of Computer and Information Sciences.

## What it does

Two WinForms projects live in the repo:

- **`MMS_SWE1`** - the full application. `MainForm` is a dashboard with quick
  actions into the working screens:
  - **Reader** - add a reader (id, first and last name, email, phone) and look a
    reader up by id through `SP_GetReaderByID`.
  - **Issues** - look up an issue by id: title, magazine, edition number and status.
  - **Articles** - list the articles of an issue with their authors, through
    `SP_GetArticlesByIssue`.
  - **Subscriptions** - list a magazine's subscriptions with reader, plan, dates,
    status and amount paid, through `SP_GetSubscriptionsByMagazine`.
  - **MagEditor** - magazine/category browser and editor over a `DataAdapter`
    bound to a grid, with `SP_GetCategoriesAndMagazines` for the category list.
  - **Form4** and two Crystal Reports definitions for printed output.
- **`MMS_SWE`** - the earlier single-screen prototype: add a reader and fetch one
  by id.

## Database

`p1,magazine_db_script.sql` creates the schema, the sequences and a set of sample
rows. Nine tables:

| Table | Holds |
| --- | --- |
| `MAGAZINES` | title, category, description, founded year, status |
| `SUBSCRIPTION_PLANS` | plan name, duration in months, price |
| `READERS` | name, email (unique), phone, password hash, gender, birth date, active flag |
| `AUTHORS` | full name, email, bio, specialty, join date, active flag |
| `ISSUES` | magazine, edition number, title, cover image, release date, status |
| `ARTICLES` | issue, title, content (CLOB), tags, read count, status |
| `ARTICLE_AUTHORS` | which authors wrote which article, and in what role |
| `SUBSCRIPTIONS` | reader, magazine, plan, start and end date, status, payment |
| `NOTIFICATIONS` | issue, reader, channel, send status, message |

`database/procedures.sql` adds the five stored procedures the forms call:
`SP_GetReaderByID`, `SP_GetIssueByID`, `SP_GetArticlesByIssue`,
`SP_GetCategoriesAndMagazines` and `SP_GetSubscriptionsByMagazine`.

## Running it

1. Windows with Visual Studio 2022 (the projects target .NET Framework 4.7.2 and
   4.8) and the Oracle Data Provider for .NET (`Oracle.DataAccess`).
2. Create the schema and the procedures:
   ```sql
   @p1,magazine_db_script.sql
   @database/procedures.sql
   ```
3. Set the connection string as an environment variable, then start the app:
   ```
   set MMS_ORACLE_CONNECTION=Data Source=orcl;User Id=mms;Password=<your password>;
   ```
   The code reads `MMS_ORACLE_CONNECTION` and shows a message if it is missing, so
   no credentials live in the source.
4. Open `MMS_SWE1.sln` and run `MMS_SWE1`.

`MagazineMS_Phase1_SRS.pdf.pdf` is the requirements document written for the
project.

## Known limitations

- The four dashboard cards on `MainForm` show fixed sample numbers
  ("1,284 articles" and so on); they are layout, not queries.
- Passwords in the sample data are placeholder strings (`hash_pw_1`), not real
  hashes. Nothing in the app hashes or checks a password yet.
- The two projects duplicate their connection handling and some queries.
- No automated tests; verification is manual through the forms.
- The `Oracle.DataAccess` and Crystal Reports DLLs that `MMS_SWE1/bin` used to
  carry are no longer in the repository: install ODP.NET and the Crystal Reports
  runtime on the machine instead. The project files reference ODP.NET by an
  absolute path from the machine it was written on, so that reference needs
  pointing at your own installation before it builds.
- The stored procedures were written to match the parameters the forms pass; they
  have not been run against a live Oracle instance in this environment.
