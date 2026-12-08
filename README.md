# GitHub Portfolio API

שרת ‎.NET 10 Web API שמציג את תיק העבודות של מפתח מתוך חשבון ה-GitHub שלו (בעזרת Octokit),
ומאפשר חיפוש כללי ב-repositories ציבוריים לפי שם, שפה ומשתמש.

## מבנה
- `Service` – Class Library: התחברות ל-GitHub ושליפת נתונים.
- `WebApi` – ASP.NET Core Web API שחושף את הפונקציונליות.

## הגדרת טוקן (סביבת פיתוח)
הטוקן נשמר ב-User Secrets ולא בקוד.
