# UI smoke tests (Android)

Scripted end-to-end checks that drive the sample app through `adb` and UI Automator. No test framework needed.

## Run

```bash
# 1. Install the sample (Release is smaller and also exercises trimming)
dotnet build ../../samples/AuthWireframeKit.Maui.Sample -c Release -f net10.0-android -t:Install

# 2. Fresh state, launch, then run the suites in order
adb shell pm clear com.commonlogin.authwireframekit.sample
adb shell monkey -p com.commonlogin.authwireframekit.sample -c android.intent.category.LAUNCHER 1
bash 01-auth.sh          # S1–S11: validation, show/hide, forgot password, register, back navigation
bash 02-dashboard.sh     # D1–D10: First/Prev/Next/Last limits, top/bottom sync, grid/list, landscape, drawer pages
adb shell pm clear com.commonlogin.authwireframekit.sample && adb shell monkey -p com.commonlogin.authwireframekit.sample -c android.intent.category.LAUNCHER 1
bash 03-style-session.sh # T1–T11: style sync across pages, persistence, landscape, username login, sign-out
adb shell pm clear com.commonlogin.authwireframekit.sample && adb shell monkey -p com.commonlogin.authwireframekit.sample -c android.intent.category.LAUNCHER 1
bash 04-profile-photo.sh # P1–P8: photo picker cancel/pick/remove, style switch, photo on dashboard + drawer, initials without photo
```

Each check prints `PASS`/`FAIL`; a failure also prints the visible screen. Screenshots go to `screenshots/`.
`adb` is taken from `$ADB`, then `PATH`, then `$ANDROID_HOME/platform-tools`.

## Notes

* **Turn off autofill on the test device first.** Google Password Manager's "Save password?" sheet covers the app after a password is typed:
  `adb shell settings put secure autofill_service null` (restore it afterwards with your device's original value).
* Debug builds use Fast Deployment, so `pm clear` deletes their assemblies and the app aborts on launch. Use Release (or `-p:EmbedAssembliesIntoApk=true`) for fresh-install runs.
* `04-profile-photo.sh` puts a generated test image in `/sdcard/Pictures` (`python ui.py pushphoto <name.png> [w] [h]`) and picks it in the Android 13+ system photo picker.
* `python ui.py enabled <label> true|false` asserts the enabled state of every element with that label (both pagers at once).
* Tests that rotate the device turn auto-rotate off and set `user_rotation`.
