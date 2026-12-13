#!/usr/bin/env bash
# Run from this folder with the sample app installed and an emulator/device attached.
cd "$(dirname "$0")"
ADB="${ADB:-adb}"
# Style + session scenarios. Start: fresh install, on Login.
U="python ui.py"; PKG=com.commonlogin.authwireframekit.sample
pick() { $U tap "Wireframe style"; sleep 1.2; $U tap "$1"; sleep 1.5; }
drawer() { "$ADB" shell input tap 72 210; sleep 1.2; }
rot() { "$ADB" shell settings put system accelerometer_rotation 0; "$ADB" shell settings put system user_rotation $1; sleep 3; }
echo "== T1 pick Style Three on Login =="; pick "Style Three"; $U has "Wireframe style, Style Three"; $U shot t1-login-style3
echo "== T2 Register shows the same style (sync) =="; $U tap "Create one"; sleep 1.5; $U has "Wireframe style, Style Three"
echo "== T3 change to Style Two on Register, back to Login is synced =="; pick "Style Two"; $U key 4; sleep 1.5; $U has "Wireframe style, Style Two"
echo "== T4 re-pick the current style (no-op, no loop/crash) =="; pick "Style Two"; $U has "Wireframe style, Style Two"; "$ADB" shell pidof $PKG >/dev/null && echo "PASS: app alive"
echo "== T5 Login landscape: form scrolls, button reachable =="; rot 1; $U tap "Fill Demo User"; sleep 0.5; $U shot t5-login-landscape; $U tap "Sign In"; sleep 3; $U has "Hello, Demo"
echo "== T6 Dashboard landscape: items visible, single top + bottom pager =="; $U has "Sample item 01"; $U shot t6-dashboard-landscape
rot 0; $U has "Sample item 01"
echo "== T7 Settings shows current style; change to Style One updates dashboard =="; drawer; $U tap "Settings"; sleep 1.5; $U has "Wireframe style, Style Two"; pick "Style One"; $U has "Wireframe style, Style One"
echo "== T8 style persisted across app restart (PersistStyleSelection=true) =="; "$ADB" shell am force-stop $PKG; "$ADB" shell monkey -p $PKG -c android.intent.category.LAUNCHER 1 >/dev/null 2>&1; sleep 6
$U has "Sign in"; $U has "Wireframe style, Style One"
echo "   (session is in-memory: restart lands on Login, not Dashboard)"
echo "== T9 username login (no @) =="; $U tap "Email or username"; sleep 0.3; $U type "alex"; $U hidekb; $U tap "Password"; sleep 0.3; $U type "secret1"; $U hidekb; $U tap "Sign In"; sleep 3; $U has "Hello, alex"; $U has "alex@demo.local"
echo "== T10 Sign Out -> Login; Back exits app (no return to Dashboard) =="; drawer; $U tap "Sign Out"; sleep 2; $U has "Welcome back"; $U key 4; sleep 1.5
"$ADB" shell dumpsys activity activities | grep -q "topResumedActivity.*$PKG" && echo "FAIL: app still in front" || echo "PASS: Back left the app"
echo "== T11 relaunch after sign-out starts on Login =="; "$ADB" shell monkey -p $PKG -c android.intent.category.LAUNCHER 1 >/dev/null 2>&1; sleep 4; $U has "Welcome back"
