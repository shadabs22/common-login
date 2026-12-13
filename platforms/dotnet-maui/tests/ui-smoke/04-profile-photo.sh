#!/usr/bin/env bash
# Run from this folder with the sample app installed and an emulator/device attached.
cd "$(dirname "$0")"
ADB="${ADB:-adb}"
# Profile photo on Register. Start: app freshly launched on Login, StyleOne.
# Uses the Android system photo picker (Android 13+): no storage permission is involved.
U="python ui.py"
$U pushphoto authkit-test.png 1200 900; sleep 2
echo "== P1 Register shows the optional photo row =="; $U tap "Create one"; sleep 1.5
$U has "Add photo"; $U has "＋"; $U has "Optional. JPG, PNG or WebP, up to 2 MB."; $U hasnot "Remove"
echo "== P2 cancelling the picker keeps the form unchanged, no error =="; $U tap "Add photo"; sleep 3; $U has "Photos"; $U key 4; sleep 2
$U has "Add photo"; $U hasnot "Remove"; $U hasnot "Something went wrong"
echo "== P3 pick a photo: preview, Change photo, Remove =="; $U tap "Add photo"; sleep 3; $U tap "Photo taken on"; sleep 3
$U has "Change photo"; $U has "Remove"; $U hasnot "＋"; $U shot p3-picked
echo "== P4 Remove returns to the empty state =="; $U tap "Remove"; sleep 1; $U has "Add photo"; $U hasnot "Remove"; $U has "＋"
echo "== P5 pick again via the preview box, switch style: photo kept =="; $U tap "Profile photo preview"; sleep 3; $U tap "Photo taken on"; sleep 3; $U has "Change photo"
$U tap "Choose a wireframe style"; sleep 1.5; $U tap "Style Two"; sleep 2; $U has "Change photo"; $U shot p5-styletwo-photo
echo "== P6 register with photo: dashboard shows the photo instead of initials =="
$U tap "Full name or username"; sleep 0.3; $U type "Jane Doe"; $U hidekb; $U tap "Email"; sleep 0.3; $U type "jane.doe@test.io"; $U hidekb
$U tap "Password"; sleep 0.3; $U type "secret1"; $U hidekb; $U tap "Confirm password"; sleep 0.3; $U type "secret1"; $U hidekb; sleep 0.3
$U tap "Create Account"; sleep 3; $U has "Hello, Jane Doe"; $U hasnot "JD"; $U shot p6-dashboard-photo
echo "== P7 drawer header shows the photo =="; "$ADB" shell input tap 72 210; sleep 1.5; $U has "jane.doe@test.io"; $U hasnot "JD"; $U shot p7-drawer-photo
echo "== P8 sign out, register WITHOUT photo: initials again =="; $U tap "Sign Out"; sleep 2; $U tap "Create one"; sleep 1.5; $U has "Add photo"
$U tap "Full name or username"; sleep 0.3; $U type "Sam Lee"; $U hidekb; $U tap "Email"; sleep 0.3; $U type "sam@test.io"; $U hidekb
$U tap "Password"; sleep 0.3; $U type "secret1"; $U hidekb; $U tap "Confirm password"; sleep 0.3; $U type "secret1"; $U hidekb; sleep 0.3
$U tap "Create Account"; sleep 3; $U has "Hello, Sam Lee"; $U has "SL"
