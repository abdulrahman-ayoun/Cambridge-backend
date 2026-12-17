# تشغيل الواجب السادس على ويندوز

هذا المشروع مستقل عن Angular. افتح المجلد الذي يحتوي على Cambridge.Api.csproj في VS Code. لا تحتاج إلى npm أو تشغيل المشروع السابق.

1. ثبّت .NET 8 SDK وPostgreSQL 16 أو 18 وإضافة C# في VS Code. افتح PowerShell ونفّذ `dotnet --list-sdks` وتأكد من وجود إصدار يبدأ بالرقم 8.
2. افتح SQL Shell (psql) واتصل محليًا بحساب postgres. نفّذ أوامر القسم الثاني من README.md لإنشاء الحساب وقاعدة البيانات مرة واحدة. عند ظهور طلب كلمة السر اكتب كلمة محلية خاصة بك.
3. من مجلد المشروع افتح Terminal بنوع PowerShell. انسخ كتلة PowerShell في القسم الثالث من README.md وأدخل كلمة السر التي اخترتها لحساب cambridge_user. لا تكتبها داخل ملفات المشروع.
4. نفّذ الأوامر التالية بالترتيب في نفس النافذة.

```powershell
dotnet tool restore
dotnet restore
dotnet build
dotnet ef database update
dotnet run
```

5. افتح [Swagger](http://localhost:5080/swagger) وجرّب كل رابط من خلال Try it out ثم Execute. قارِن النتائج بملف Verification/RESULTS.md.
6. لإيقاف المشروع اضغط Ctrl+C. عند تشغيله لاحقًا يكفي تنفيذ `dotnet run` إذا كانت خدمة PostgreSQL تعمل.

## التسليم

ارفع محتويات المشروع إلى مستودع مستقل مع المحافظة على المجلدات. تأكد خصوصًا من ظهور .config/dotnet-tools.json وMigrations وCambridge.Api.csproj. يفضّل استخدام GitHub Desktop أو Git لحفظ ترتيب المجلدات. لا ترفع بيانات الاتصال أو كلمة السر أو ملفات bin وobj. لا ترسل رابط localhost للدكتور لأنه يعمل على جهازك فقط.

توجد إجابة الجزء التاسع باللغة الإنجليزية في نهاية Verification/RESULTS.md. نتائج الفحص تخص بيئة الاختبار، ويمكنك تكرارها محليًا.
