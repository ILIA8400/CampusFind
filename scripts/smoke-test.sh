#!/bin/bash
# Runtime smoke test for CampusFind using the SQLite demo mode.
# Exercises the complete business workflow end-to-end via curl.
# Assertions match the Persian (fa) RTL user interface.
set -u

# Git for Windows curl may encode Persian arguments using the system code page.
if [[ -x /c/Windows/System32/curl.exe ]]; then
  curl() { /c/Windows/System32/curl.exe "$@"; }
fi

BASE="${CF_BASE:-http://127.0.0.1:5099}"
JAR_ADMIN=/tmp/cf-admin.cookies
JAR_STUDENT=/tmp/cf-student.cookies
JAR_STUDENT2=/tmp/cf-student2.cookies
PASS=0
FAIL=0

check() {
  local description="$1"; local expected="$2"; local actual="$3"
  if echo "$actual" | grep -qi "$expected"; then
    PASS=$((PASS + 1))
    echo "PASS: $description"
  else
    FAIL=$((FAIL + 1))
    echo "FAIL: $description (expected to find '$expected')"
  fi
}

check_absent() {
  local description="$1"; local notexpected="$2"; local actual="$3"
  if echo "$actual" | grep -qi "$notexpected"; then
    FAIL=$((FAIL + 1))
    echo "FAIL: $description (did not expect '$notexpected')"
  else
    PASS=$((PASS + 1))
    echo "PASS: $description"
  fi
}

get() { # get <jar-or-empty> <url>
  local jar="$1"; local url="$2"
  if [ -z "$jar" ]; then
    curl -s "$BASE$url"
  else
    curl -s -L -b "$jar" -c "$jar" "$BASE$url"
  fi
}

get_utf8() { # get_utf8 <jar-or-empty> <url> <urlencode-arg>
  local jar="$1"; local url="$2"; local arg="$3"
  if [ -z "$jar" ]; then
    curl -s -G "$BASE$url" --data-urlencode "$arg"
  else
    curl -s -L -G -b "$jar" -c "$jar" "$BASE$url" --data-urlencode "$arg"
  fi
}

login() { # login <jar> <email> <password>
  local jar="$1"; local email="$2"; local password="$3"
  rm -f "$jar"
  local page token
  page=$(curl -s -c "$jar" "$BASE/Account/Login")
  token=$(echo "$page" | grep -o '__RequestVerificationToken[^>]*value="[^"]*"' | head -1 | sed 's/.*value="//;s/"$//')
  if [ -z "$token" ]; then echo "NO_TOKEN on login page" >&2; return 1; fi
  curl -s -o /dev/null -c "$jar" -b "$jar" -X POST "$BASE/Account/Login" \
    --data-urlencode "Email=$email" \
    --data-urlencode "Password=$password" \
    --data-urlencode "__RequestVerificationToken=$token"
}

post_with_token() { # post_with_token <jar> <url> <token-page-url> [form data args...]
  local jar="$1"; local url="$2"; local token_url="$3"; shift 3
  local page token
  page=$(curl -s -b "$jar" -c "$jar" "$BASE$token_url")
  token=$(echo "$page" | grep -o '__RequestVerificationToken[^>]*value="[^"]*"' | head -1 | sed 's/.*value="//;s/"$//')
  if [ -z "$token" ]; then echo "NO_TOKEN_AT:$token_url" >&2; echo "000"; return; fi
  curl -s -o /dev/null -w "%{http_code}" -b "$jar" -c "$jar" -X POST "$BASE$url" \
    --data-urlencode "__RequestVerificationToken=$token" "$@"
}

echo "=== 1. Public homepage ==="
HOME_HTML=$(curl -s "$BASE/")
check "homepage hero heading" "چیزی گم کرده‌اید" "$HOME_HTML"
check "homepage RTL direction" 'dir="rtl"' "$HOME_HTML"
check "homepage Vazirmatn font" "Vazirmatn" "$HOME_HTML"
check "homepage persian brand" "گمشده‌یاب" "$HOME_HTML"
check_absent "old finglish brand removed" "کمپوس" "$HOME_HTML"
check "homepage stats section" "آیتم منتشرشده" "$HOME_HTML"
check "homepage recent item (wallet)" "کیف پول چرم مشکی" "$HOME_HTML"
check "homepage how it works" "چطور کار می‌کند" "$HOME_HTML"

echo "=== 2. Browse and search ==="
check "browse page loads" "مرور آیتم‌ها" "$(get "" /Items/Browse)"
check "search finds wallet" "کیف پول چرم مشکی" "$(get_utf8 "" "/Items/Browse" "search=کیف پول")"
FILTERED=$(curl -s "$BASE/Items/Browse?type=Lost")
check "Lost filter shows lost iPhone" "آیفون ۱۳" "$FILTERED"
check_absent "Lost filter excludes found wallet" "کیف پول چرم مشکی" "$FILTERED"
CATEGORY=$(curl -s "$BASE/Items/Browse?categoryId=7")
check "category filter works (Keys)" "کلید خودرو" "$CATEGORY"
JANSPORT=$(get_utf8 "" "/Items/Browse" "search=جنسپورت")
check_absent "pending item hidden from browse" "کوله‌پشتی آبی جنسپورت" "$JANSPORT"

echo "=== 3. Details page ==="
check "wallet details shows claim CTA" "این وسیله مال شماست" "$(curl -s "$BASE/Items/Details/2")"
check "login prompt for anonymous" "ورود برای ثبت ادعا" "$(curl -s "$BASE/Items/Details/2")"
check "404 handled" "این صفحه گم شده است" "$(curl -s "$BASE/Items/Details/9999")"
check "closed item not public" "این صفحه گم شده است" "$(curl -s "$BASE/Items/Details/18")"
check "jalali date rendering" ' \(فروردین\|اردیبهشت\|خرداد\|تیر\|مرداد\|شهریور\|مهر\|آبان\|آذر\|دی\|بهمن\|اسفند\) ۱۴' "$(curl -s "$BASE/Items/Details/2")"

echo "=== 4. Admin login and moderation ==="
login "$JAR_ADMIN" "admin@campusfind.local" "Admin@12345"
ADMIN_HTML=$(get "$JAR_ADMIN" /Admin/Dashboard)
check "admin dashboard loads" "توزیع وضعیت آیتم‌ها" "$ADMIN_HTML"
check "admin stats show users" "کل کاربران" "$ADMIN_HTML"
ADMIN_ITEMS=$(get "$JAR_ADMIN" "/Admin/Items?status=Pending")
check "admin pending list shows backpack" "کوله‌پشتی آبی جنسپورت" "$ADMIN_ITEMS"
CODE=$(post_with_token "$JAR_ADMIN" "/Admin/Items/Approve/1" "/Admin/Items")
check "admin approves report (302)" "302" "$CODE"
check "backpack now public" "کوله‌پشتی آبی جنسپورت" "$(get_utf8 "" "/Items/Browse" "search=جنسپورت")"

echo "=== 5. Student login and claim ==="
login "$JAR_STUDENT" "david@campusfind.local" "Student@12345"
DASH=$(get "$JAR_STUDENT" /Dashboard)
check "student dashboard loads" "داشبورد شما" "$DASH"
check "student sees recent reports" "آخرین گزارش‌ها" "$DASH"
CODE=$(post_with_token "$JAR_STUDENT" "/Claims/Create" "/Items/Details/9" \
  --data-urlencode "ItemId=9" \
  --data-urlencode "ProofDescription=این ایرپادها مال من است؛ استیکرهای ستاره پشت محفظه را خودم از تزئینات لپ‌تاپم چسبانده‌ام.")
check "student submits claim on AirPods (302)" "302" "$CODE"
MYCLAIMS=$(get "$JAR_STUDENT" /Claims/MyClaims)
check "claim appears in My Claims" "ایرپاد" "$MYCLAIMS"
check "claim form page renders for eligible item" "توضیح مالکیت" "$(get "$JAR_STUDENT" "/Claims/Create?itemId=9")"

echo "=== 6. Duplicate claim prevention ==="
CODE=$(post_with_token "$JAR_STUDENT" "/Claims/Create" "/Items/Details/9" \
  --data-urlencode "ItemId=9" \
  --data-urlencode "ProofDescription=ارسال دوباره ادعا برای همان آیتم باید توسط سرویس مسدود شود و این متن نباید ذخیره شود.")
check "duplicate claim blocked (302)" "302" "$CODE"
check "details shows existing claim state" "شما یک ادعای" "$(get "$JAR_STUDENT" /Items/Details/9)"
CODE=$(post_with_token "$JAR_STUDENT" "/Claims/Create" "/Items/Details/7" \
  --data-urlencode "ItemId=7" \
  --data-urlencode "ProofDescription=ادعا برای آیتمی که قبلا ادعایش تایید شده است باید ناموفق باشد و ذخیره نشود.")
check "claim on non-published item blocked (302)" "302" "$CODE"
CODE=$(post_with_token "$JAR_STUDENT" "/Claims/Create" "/Items/3" \
  --data-urlencode "ItemId=3" \
  --data-urlencode "ProofDescription=ادعا برای گزارش گمشده خودم باید ناموفق باشد و این متن نباید ذخیره شود.")
check "claim on own/lost item blocked (302)" "302" "$CODE"
check_absent "blocked claim not stored" "باید ناموفق باشد" "$(get "$JAR_STUDENT" /Claims/MyClaims)"

echo "=== 7. Admin approves claim (workflow) ==="
CODE=$(post_with_token "$JAR_ADMIN" "/Admin/Claims/Approve/3" "/Admin/Claims/Details/3" --data-urlencode "adminNote=جزئیات مالکیت تایید شد.")
check "admin approves claim (302)" "302" "$CODE"
CLAIMS=$(get_utf8 "$JAR_ADMIN" "/Admin/Claims" "search=کیف پول")
check "wallet claim approved" "تأییدشده" "$CLAIMS"
check "wallet item now claimed" "مطالبه‌شده" "$(curl -s "$BASE/Items/Details/2")"
check "claimant notified of approval" "ادعای شما تأیید شد" "$(get "$JAR_STUDENT" /Notifications)"
login "$JAR_STUDENT2" "sarah@campusfind.local" "Student@12345"
check "reporter notified about claim on her item" "ادعایی روی وسیله شما تأیید شد" "$(get "$JAR_STUDENT2" /Notifications)"

echo "=== 8. Mark returned ==="
CODE=$(post_with_token "$JAR_ADMIN" "/Admin/Items/MarkReturned/2" "/Admin/Items/Details/2")
check "admin marks wallet returned (302)" "302" "$CODE"
check_absent "returned item removed from default browse" "کیف پول چرم مشکی" "$(curl -s "$BASE/Items/Browse")"
check "claimant notified of return" "بازگردانده" "$(get "$JAR_STUDENT" /Notifications)"

echo "=== 9. Security checks ==="
CODE=$(curl -s -o /dev/null -w "%{http_code}" -b "$JAR_ADMIN" -X POST "$BASE/Admin/Claims/Approve/99" --data "adminNote=x")
check "admin POST without antiforgery token rejected (400)" "400" "$CODE"
ADMIN_URL_CODE=$(curl -s -o /dev/null -w "%{http_code}" -b "$JAR_STUDENT" "$BASE/Admin/Dashboard")
check "student blocked from admin area (302)" "302" "$ADMIN_URL_CODE"
REDIRECT=$(curl -s -o /dev/null -w "%{redirect_url}" -b "$JAR_STUDENT" "$BASE/Admin/Dashboard")
check "redirect points to access denied" "AccessDenied" "$REDIRECT"
ANON_CODE=$(curl -s -o /dev/null -w "%{http_code}" "$BASE/Admin/Users")
check "anonymous blocked from admin area" "302" "$ANON_CODE"
EDIT_CODE=$(curl -s -o /dev/null -w "%{http_code}" -b "$JAR_STUDENT2" "$BASE/Items/Edit/3")
check "student cannot edit others' report (redirect)" "302" "$EDIT_CODE"
EDIT_REDIRECT=$(curl -s -o /dev/null -w "%{redirect_url}" -b "$JAR_STUDENT2" "$BASE/Items/Edit/3")
check "edit denial points to access denied" "AccessDenied" "$EDIT_REDIRECT"
DEL_CODE=$(post_with_token "$JAR_STUDENT2" "/Items/Delete/3" "/Items/MyReports")
check "unauthorized delete redirects (302)" "302" "$DEL_CODE"
check "item survived unauthorized delete" "آیفون ۱۳" "$(curl -s "$BASE/Items/Details/3")"

echo "=== 10. Registration flow ==="
rm -f /tmp/cf-new.cookies
REG_PAGE=$(curl -s -c /tmp/cf-new.cookies "$BASE/Account/Register")
TOKEN=$(echo "$REG_PAGE" | grep -o '__RequestVerificationToken[^>]*value="[^"]*"' | head -1 | sed 's/.*value="//;s/"$//')
CODE=$(curl -s -o /dev/null -w "%{http_code}" -b /tmp/cf-new.cookies -c /tmp/cf-new.cookies -X POST "$BASE/Account/Register" \
  --data-urlencode "FullName=دانشجو تستی تازه‌وارد" \
  --data-urlencode "StudentNumber=401999999" \
  --data-urlencode "Email=freshman@campusfind.local" \
  --data-urlencode "Password=Freshman@123" \
  --data-urlencode "ConfirmPassword=Freshman@123" \
  --data-urlencode "__RequestVerificationToken=$TOKEN")
check "registration succeeds (302)" "302" "$CODE"
check "new user reaches dashboard" "داشبورد شما" "$(get /tmp/cf-new.cookies /Dashboard)"
check "new user has zero reports" "گزارشی وجود ندارد" "$(get /tmp/cf-new.cookies /Dashboard)"

echo "=== Profile update in the same session ==="
check "own student number is allowed" "true" "$(get /tmp/cf-new.cookies '/Account/CheckStudentNumber?studentNumber=401999999')"
CODE=$(post_with_token /tmp/cf-new.cookies /Account/Profile /Account/Profile \
  --data-urlencode 'FullName=نیلوفر آزمایشی' --data-urlencode 'StudentNumber=401999999')
check "profile redirects after save" "302" "$CODE"
check "profile persists new name" 'value="نیلوفر آزمایشی"' "$(get /tmp/cf-new.cookies /Account/Profile)"
UPDATED_HOME=$(get /tmp/cf-new.cookies /)
check "homepage header shows new first name" '>نیلوفر</span>' "$UPDATED_HOME"
check "homepage menu shows new full name" '>نیلوفر آزمایشی</span>' "$UPDATED_HOME"
CODE=$(post_with_token /tmp/cf-new.cookies /Account/Profile /Account/Profile \
  --data-urlencode 'FullName=نام نامعتبر' --data-urlencode 'StudentNumber=STAFF-0001')
check "duplicate student number returns form" "200" "$CODE"
check "failed update preserves header" '>نیلوفر آزمایشی</span>' "$(get /tmp/cf-new.cookies /)"

echo "=== 11. Create report flow ==="
CREATE_PAGE=$(get /tmp/cf-new.cookies "/Items/Create")
TOKEN=$(echo "$CREATE_PAGE" | grep -o '__RequestVerificationToken[^>]*value="[^"]*"' | head -1 | sed 's/.*value="//;s/"$//')
CODE=$(curl -s -o /dev/null -w "%{http_code}" -b /tmp/cf-new.cookies -c /tmp/cf-new.cookies -X POST "$BASE/Items/Create" \
  --data-urlencode "Title=ماشین‌حساب علمی گمشده" \
  --data-urlencode "Description=ماشین‌حساب من امروز نزدیک آزمایشگاه‌ها گم شده است." \
  --data-urlencode "Type=Lost" \
  --data-urlencode "CategoryId=1" \
  --data-urlencode "Location=آزمایشگاه علوم" \
  --data-urlencode "EventDate=2026-11-25" \
  --data-urlencode "__RequestVerificationToken=$TOKEN")
check "report created (302)" "302" "$CODE"
check "new report pending in My Reports" "در انتظار تأیید" "$(get /tmp/cf-new.cookies /Items/MyReports)"
check_absent "new report hidden until approved" "ماشین‌حساب علمی گمشده" "$(get_utf8 "" "/Items/Browse" "search=ماشین‌حساب علمی")"

echo "=== 12. Admin pages and JSON endpoints ==="
check "my reports page" "گزارش‌های من" "$(get "$JAR_STUDENT" /Items/MyReports)"
check "category management lists categories" "کتاب و لوازم‌تحریر" "$(get "$JAR_ADMIN" /Admin/Categories)"
check "user search finds john" "john@campusfind.local" "$(get "$JAR_ADMIN" "/Admin/Users?search=john")"
check "unread count endpoint returns json" "count" "$(get "$JAR_STUDENT" "/Notifications/Count")"
check "admin claim management" "مدیریت ادعاهای مالکیت" "$(get "$JAR_ADMIN" /Admin/Claims)"
check "admin user management" "مدیریت کاربران" "$(get "$JAR_ADMIN" /Admin/Users)"
check "my claims page" "ادعاهای من" "$(get "$JAR_STUDENT" /Claims/MyClaims)"
check "notifications page" "اعلان‌ها" "$(get "$JAR_STUDENT" /Notifications)"
check "admin claim details shows claimant" "ادعاکننده" "$(get "$JAR_ADMIN" /Admin/Claims/Details/3)"

echo ""
echo "=== 13. Jalali (Shamsi) date picker ==="
CREATE_HTML=$(get /tmp/cf-new.cookies "/Items/Create")
check "create page has jalali picker" 'data-jalali-for="EventDate"' "$CREATE_HTML"
check "jalali day select present" 'data-jalali="day"' "$CREATE_HTML"
check "jalali month select present" 'data-jalali="month"' "$CREATE_HTML"
check "jalali year select present" 'data-jalali="year"' "$CREATE_HTML"
check_absent "gregorian date input removed" 'type="date"' "$CREATE_HTML"
EDIT_HTML=$(get /tmp/cf-new.cookies "/Items/Edit/19")
check "edit page has jalali picker" 'data-jalali-for="EventDate"' "$EDIT_HTML"
check "edit page prefills stored date" 'name="EventDate" value="2026-11-25"' "$EDIT_HTML"

echo "=== 14. Unpublished report preview (owner/admin only) ==="
check "owner sees own pending report" "هنوز برای عموم منتشر نشده" "$(get /tmp/cf-new.cookies /Items/Details/19)"
ANON_PENDING=$(curl -s -o /dev/null -w "%{http_code}" "$BASE/Items/Details/19")
check "anonymous gets 404 for pending report" "404" "$ANON_PENDING"
OTHER_PENDING=$(curl -s -o /dev/null -w "%{http_code}" -b "$JAR_STUDENT" "$BASE/Items/Details/19")
check "other student gets 404 for pending report" "404" "$OTHER_PENDING"
ADMIN_PENDING=$(curl -s -o /dev/null -w "%{http_code}" -b "$JAR_ADMIN" "$BASE/Items/Details/19")
check "admin can preview pending report" "200" "$ADMIN_PENDING"

echo "=== 15. Admin home route ==="
AH_CODE=$(curl -s -o /dev/null -w "%{http_code}" -b "$JAR_ADMIN" "$BASE/Admin/Home")
check "/Admin/Home is reachable (302)" "302" "$AH_CODE"
AH_REDIRECT=$(curl -s -o /dev/null -w "%{redirect_url}" -b "$JAR_ADMIN" "$BASE/Admin/Home")
check "/Admin/Home redirects to dashboard" "/Admin/Dashboard" "$AH_REDIRECT"

echo "=== 16. Category management CRUD ==="
CODE=$(post_with_token "$JAR_ADMIN" "/Admin/Categories/Create" "/Admin/Categories" \
  --data-urlencode "Name=لوازم آزمایشگاهی تست" \
  --data-urlencode "Description=وسایل ورزشی گمشده و یافته‌شده")
check "category created (302)" "302" "$CODE"
CAT_HTML=$(get "$JAR_ADMIN" /Admin/Categories)
check "new category listed" "لوازم آزمایشگاهی تست" "$CAT_HTML"
# Extract the edit-modal id that belongs to the row of the new category
# (the name appears before its own edit button inside the same <tr>).
CAT_ID=$(echo "$CAT_HTML" | sed -n '/لوازم آزمایشگاهی تست/,$p' | grep -o 'editCategoryModal-[0-9]*' | head -1 | cut -d- -f2)
if [ -z "$CAT_ID" ]; then
  echo "FAIL: could not locate new category id"; FAIL=$((FAIL + 1))
fi
CODE=$(post_with_token "$JAR_ADMIN" "/Admin/Categories/Delete/$CAT_ID" "/Admin/Categories")
check "empty category deleted (302)" "302" "$CODE"
check_absent "category removed from list" "لوازم آزمایشگاهی تست" "$(get "$JAR_ADMIN" /Admin/Categories)"
CODE=$(post_with_token "$JAR_ADMIN" "/Admin/Categories/Delete/1" "/Admin/Categories")
check "delete of used category redirected" "302" "$CODE"
check "used category delete shows error" "قابل حذف نیست" "$(get "$JAR_ADMIN" /Admin/Categories)"

echo "=== 17. Image upload ==="
echo 'iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=' | base64 -d > /tmp/test-upload.png
UPLOAD_FILE=$(realpath /tmp/test-upload.png)
if command -v cygpath >/dev/null; then UPLOAD_FILE=$(cygpath -m "$UPLOAD_FILE"); fi
CREATE_PAGE=$(get /tmp/cf-new.cookies "/Items/Create")
TOKEN=$(echo "$CREATE_PAGE" | grep -o '__RequestVerificationToken[^>]*value="[^"]*"' | head -1 | sed 's/.*value="//;s/"$//')
CODE=$(curl -s -o /dev/null -w "%{http_code}" -b /tmp/cf-new.cookies -c /tmp/cf-new.cookies -X POST "$BASE/Items/Create" \
  -F "__RequestVerificationToken=$TOKEN" \
  -F "Title=گوشی نویا با عکس آزمایشی" \
  -F "Description=تست بارگذاری تصویر در گزارش جدید برای اطمینان از کارکرد آپلود." \
  -F "Type=Found" \
  -F "CategoryId=1" \
  -F "Location=کتابخانه مرکزی" \
  -F "EventDate=2026-11-26" \
  -F "ImageFile=@$UPLOAD_FILE;type=image/png")
check "report with image created (302)" "302" "$CODE"
MYR_HTML=$(get /tmp/cf-new.cookies /Items/MyReports)
check "uploaded image referenced" "/uploads/items/" "$MYR_HTML"
if echo "$MYR_HTML" | grep -qE 'uploads/items/[0-9a-f]{32}\.png'; then
  PASS=$((PASS + 1)); echo "PASS: uploaded image has hashed png path"
else
  FAIL=$((FAIL + 1)); echo "FAIL: uploaded image has hashed png path"
fi
if ls "$(dirname "$0")/../CampusFind.Web/wwwroot/uploads/items/"*.png >/dev/null 2>&1; then
  PASS=$((PASS + 1)); echo "PASS: uploaded file stored on disk"
else
  FAIL=$((FAIL + 1)); echo "FAIL: uploaded file stored on disk"
fi

OLD_IMAGE=$(echo "$MYR_HTML" | grep -o '/uploads/items/[0-9a-f]*\.png' | head -1)
CODE=$(curl -s -o /dev/null -w '%{http_code}' -b /tmp/cf-new.cookies "$BASE/Items/Edit/20" \
  -F "__RequestVerificationToken=$TOKEN" -F 'Id=20' -F 'Title=تصویر جایگزین' \
  -F 'Description=گزارش آزمایشی برای بررسی جایگزینی عکس قبلی' -F 'Type=Found' \
  -F 'CategoryId=1' -F 'Location=کتابخانه مرکزی' -F 'EventDate=2026-11-26' \
  -F 'RemoveImage=true' -F "ImageFile=@$UPLOAD_FILE;type=image/png")
check "replace photo redirects" '302' "$CODE"
UPDATED_REPORTS=$(get /tmp/cf-new.cookies /Items/MyReports)
check "replacement photo visible" '/uploads/items/' "$UPDATED_REPORTS"
check_absent "old photo removed from report" "$OLD_IMAGE" "$UPDATED_REPORTS"
echo ""
echo "======================================"
echo "RESULTS: $PASS passed, $FAIL failed"
echo "======================================"
exit $([ "$FAIL" -eq 0 ] && echo 0 || echo 1)
