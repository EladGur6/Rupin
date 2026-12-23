# דירוג לקוח, צוות 9

הפיצ'ר נותן לאלון ציון 1–5, הסבר והמלצה על כל לקוח לפני שלוקחים את העבודה.

הציון מבוסס על סיכומי הביקור של הטכנאים (70%) ועל חוות הדעת של אלון (30%). ביקורות ברשת קובעות את הציון רק כשאין אף אחת מהשתיים.
[מסמך האפיון](https://claude.ai/artifact/CwFjcSnCXYu48L8PzG6Gc6)

## התקנה (פעם אחת)

1. מתקינים [‎.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), ‏[Git](https://git-scm.com/downloads) ו-[VS Code](https://code.visualstudio.com/).
2. פותחים טרמינל ובודקים שהמספר מתחיל ב-10:

   ```
   dotnet --version
   ```

3. מורידים את הפרויקט ועוברים לבראנץ' שלנו:

   ```
   git clone https://github.com/Tanya777-cloud/Rupin.git
   cd Rupin
   git switch Team9
   ```

## הרצה

```
dotnet run --project Alonchik --launch-profile http
```

פותחים בדפדפן <http://localhost:5018/ClientScore>. המסך של הטכנאי נמצא ב-<http://localhost:5018/ClientScore/Technician>. עוצרים עם Ctrl+C.

## בדיקות

```
dotnet test Team9.Tests
```

בסוף צריך להופיע `Failed: 0`.

## איפה נמצא הקוד שלנו

| מה | איפה |
| --- | --- |
| קבלת בקשות מהדפדפן (Controller) | `Alonchik/Controllers/ClientScoreController.cs` |
| מסכים | `Alonchik/Views/ClientScore/` |
| עיצוב | `Alonchik/wwwroot/css/client-score.css` |
| מבנה הנתונים והטפסים | `Alonchik/Models/ClientScore/` |
| חישוב הציון, נתונים לדוגמה ושמירה | `Alonchik/Services/ClientScore/` |
| בדיקות | `Team9.Tests/` |

## מה חשוב לדעת על הנתונים

- כל הלקוחות והביקורות מומצאים. הם נמצאים ב-`SampleData.cs`.
- הנתונים נשמרים בזיכרון בלבד, ולכן מה שמוסיפים באתר נמחק כשעוצרים אותו. הקובץ היחיד שצריך להחליף כשמתחברים לבסיס הנתונים הוא `ClientScoreStore.cs`.
- עוד אין במערכת הכיתתית כניסה עם משתמש וסיסמה. לכן כל מי שיש לו את הכתובת יכול לראות את הציונים, גם טכנאי.
- כללי הניקוד נמצאים ב-`ScoreCalculator.cs`, והסיבות שמוצגות ב-`ScoreReasons.cs`.

תסריט הדגמה: [demo.md](demo.md)

## כללי עבודה

1. **לפני שמתחילים לעבוד** מושכים את מה שהחברים העלו:

   ```
   git switch Team9
   git pull
   ```

2. **שומרים בחלקים קטנים.** מריצים את הבדיקות, ואז:

   ```
   git status
   git add <הקבצים ששיניתם>
   git commit -m "תיאור קצר של השינוי"
   git pull
   git push
   ```

3. **פעם בשבוע, ולפני הגשה,** מביאים את העדכונים של הכיתה:

   ```
   git fetch origin
   git merge origin/main
   dotnet test Team9.Tests
   git push
   ```

4. **כדי לא להתנגש,** כל אחד עובד על הקבצים של המשימה שלו. אם שניים צריכים את אותו קובץ, מתאמים מראש.
5. **אם יש התנגשות (conflict),** פותחים את הקובץ ב-VS Code, בוחרים מה נשאר, מריצים בדיקות ושומרים. לא בטוחים? `git merge --abort` מחזיר את המצב שלפני המיזוג.
6. **לא משנים קבצים של צוותים אחרים,** וגם לא את `_Layout.cshtml`, `site.css` ו-`Program.cs`, בלי לתאם.
7. **ל-main ממזגים רק** אחרי שכל הצוות אישר והבדיקות עוברות.
8. **סיסמת בסיס הנתונים לא נכנסת לקוד,** גם לא ל-`appsettings.json`. המאגר פתוח לכולם.
