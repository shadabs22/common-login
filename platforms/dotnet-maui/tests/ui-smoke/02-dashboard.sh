#!/usr/bin/env bash
# Run from this folder with the sample app installed and an emulator/device attached.
cd "$(dirname "$0")"
ADB="${ADB:-adb}"
# Dashboard scenarios. Start: signed in, on Dashboard.
U="python ui.py"
echo "== D1 page 1: First/Prev disabled, Next/Last enabled (both bars) =="; $U has "Page 1 of 4"
$U enabled "«" false; $U enabled "‹ Prev" false; $U enabled "Next ›" true; $U enabled "»" true
echo "== D2 Next x3 via TOP bar -> page 4, Next disabled; bottom bar mirrors =="
for i in 1 2 3; do $U tap "Next ›" 0; sleep 1; done
$U texts | python -c "import sys; t=sys.stdin.read(); print('PASS: both bars show Page 4 of 4' if t.count('Page 4 of 4')==2 else 'FAIL: '+t)"
$U enabled "Next ›"; $U has "Sample item 19"; $U shot d2-last-page
echo "== D3 extra Next tap at last page does nothing =="; $U tap "Next ›" 1; sleep 1; $U has "Page 4 of 4"
echo "== D4 Prev via BOTTOM bar -> page 3 =="; $U tap "‹ Prev" 1; sleep 1; $U has "Page 3 of 4"; $U has "Sample item 13"
echo "== D4b Last » via TOP bar -> page 4; Next/Last disabled, First/Prev enabled =="; $U tap "»" 0; sleep 1
$U has "Page 4 of 4"; $U has "Sample item 19"; $U enabled "»" false; $U enabled "Next ›" false; $U enabled "«" true; $U enabled "‹ Prev" true
echo "== D4c First « via BOTTOM bar -> page 1, both bars =="; $U tap "«" 1; sleep 1
$U texts | python -c "import sys; t=sys.stdin.read(); print('PASS: both bars show Page 1 of 4' if t.count('Page 1 of 4')==2 else 'FAIL: '+t)"
$U has "Sample item 01"; $U enabled "«" false; $U shot d4c-first-page
echo "== D4d back to page 3 (Last then Prev) =="; $U tap "»" 0; sleep 1; $U tap "‹ Prev" 0; sleep 1; $U has "Page 3 of 4"
echo "== D5 List view keeps page =="; $U tap "☰ List"; sleep 1.2; $U has "Page 3 of 4"; $U has "Sample item 13"; $U shot d5-list-page3
echo "== D6 Grid view keeps page =="; $U tap "▦ Grid"; sleep 1.2; $U has "Page 3 of 4"
echo "== D7 landscape: grid span grows, page kept =="; adb_rot() { "$ADB" shell settings put system "$@"; }
adb_rot accelerometer_rotation 0; adb_rot user_rotation 1; sleep 3; $U has "Page 3 of 4"; $U shot d7-landscape
adb_rot user_rotation 0; sleep 3; $U has "Page 3 of 4"
echo "== D8 drawer: About page =="; $U tap "Open navigation drawer" 2>/dev/null || "$ADB" shell input tap 72 210; sleep 1.2
$U tap "About"; sleep 1.5; $U has "Version"; $U has "AuthWireframeKit.Maui"; $U shot d8-about
echo "== D9 drawer: host page Reports =="; "$ADB" shell input tap 72 210; sleep 1.2; $U tap "Reports"; sleep 1.5; $U has "This page lives in the sample app"
echo "== D10 back to Dashboard keeps page 3 =="; "$ADB" shell input tap 72 210; sleep 1.2; $U tap "Dashboard"; sleep 1.5; $U has "Page 3 of 4"
