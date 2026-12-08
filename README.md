# GitHub Portfolio API

שרת ‎.NET 10 Web API שמציג את תיק העבודות (פורטפוליו) של מפתח מתוך חשבון ה-GitHub שלו, בעזרת הספרייה Octokit,
ומאפשר חיפוש כללי בכל ה-repositories הציבוריים ב-GitHub לפי שם, שפת פיתוח ושם משתמש.

## מבנה הפתרון

```
practicode5.slnx
├── GitHubPortfolio.Service      (Class Library) – כל הקוד שמתחבר ל-GitHub
│   ├── GitHubOptions.cs           הגדרות: UserName + Token (Options Pattern)
│   ├── IGitHubService.cs          הממשק: GetPortfolio, SearchRepositories
│   ├── GitHubService.cs           המימוש עם Octokit
│   ├── CachedGitHubService.cs     Decorator ששומר את GetPortfolio ב-Memory Cache ל-5 דקות
│   └── Models/
│       ├── RepositoryInfo.cs          repository בפורטפוליו
│       └── RepositorySearchResult.cs  תוצאת חיפוש
└── GitHubPortfolio.WebApi       (Web API) – חושף את הפונקציונליות ב-HTTP
    ├── Program.cs                 רישום השירותים (Dependency Injection)
    ├── Controllers/GitHubController.cs
    └── appsettings.json           שם המשתמש ב-GitHub
```

## API

| פעולה | כתובת | תיאור |
|---|---|---|
| `GetPortfolio` | `GET /api/github/portfolio` | רשימת ה-repositories שלי, ולכל אחד: שפות, תאריך commit אחרון, כוכבים, מספר pull requests וקישור לאתר |
| `SearchRepositories` | `GET /api/github/search?repositoryName=&language=&userName=` | חיפוש ב-repositories ציבוריים. כל הפרמטרים אופציונליים. שם השפה לפי Octokit, למשל `CSharp`, `JavaScript`, `Python` |

## הגדרות

- **שם משתמש** – ב-`GitHubPortfolio.WebApi/appsettings.json` תחת `GitHub:UserName`.
- **טוקן** – לעולם לא בקוד. בפיתוח נשמר ב-User Secrets (secrets.json):

```powershell
cd GitHubPortfolio.WebApi
dotnet user-secrets set "GitHub:Token" "<your-token>"
```

ב-production מגדירים משתנה סביבה בשם `GitHub__Token`.

## הרצה

```powershell
dotnet run --project GitHubPortfolio.WebApi
```

ואז לפתוח `http://localhost:5173/api/github/portfolio`, או להשתמש בקובץ `GitHubPortfolio.WebApi.http`.

## Caching

התוצאה של `GetPortfolio` נשמרת ב-In-Memory Cache דרך מחלקת Decorator (`CachedGitHubService`) ונמחקת אחרי 5 דקות,
כך שהנתונים נשארים טריים והקריאות החוזרות מהירות.
