#!/usr/bin/env bash
# Run from this folder with the sample app installed and an emulator/device attached.
cd "$(dirname "$0")"
ADB="${ADB:-adb}"
# Auth-flow scenarios. Run from the scratchpad dir with the app freshly launched on Login.
U="python ui.py"
clearfield() { "$ADB" shell input keycombination 113 29; $U key 67; }
echo "== S1 fresh install starts on Login with default StyleOne =="; $U has "Sign in"; $U has "Style One"
echo "== S2 empty submit =="; $U tap "Sign In"; sleep 1.5; $U has "Enter your email or username."
echo "== S3 malformed email =="; $U tap "Email or username"; sleep 0.5; $U type "abc@"; $U hidekb; sleep 0.4; $U tap "Sign In"; sleep 1.5; $U has "Enter a valid email address."
echo "== S4 valid email, empty password =="; $U tap "Email or username"; sleep 0.3; clearfield; $U type "jo.smith@test.io"; $U hidekb; sleep 0.4; $U tap "Sign In"; sleep 1.5; $U has "Enter your password."
echo "== S5 short password rejected by demo service =="; $U tap "Password"; sleep 0.4; $U type "123"; $U hidekb; sleep 0.4; $U tap "Sign In"; sleep 2; $U has "at least 6 characters"; $U shot s5-short-password
echo "== S6 show/hide password =="; $U ispassword "Password" true; $U tap "Show"; sleep 0.6; $U ispassword "Password" false; $U has "Hide"; $U tap "Hide"; sleep 0.6; $U ispassword "Password" true
echo "== S7 Forgot password: invalid then valid =="; $U tap "Forgot password?"; sleep 1.5; $U has "Reset password"
$U tap "Send Reset Link"; sleep 1.5; $U has "Enter your email address."
$U tap "Email"; sleep 0.4; $U type "nobody@test.io"; $U hidekb; sleep 0.4; $U tap "Send Reset Link"; sleep 2; $U has "If an account exists for nobody@test.io"; $U shot s7-forgot-confirm
echo "== S8 Back to sign in link =="; $U tap "Back to sign in"; sleep 1.5; $U has "Welcome back"
echo "== S9 Register validation chain =="; $U tap "Create one"; sleep 1.5; $U has "Create account"
$U tap "Create Account"; sleep 1.5; $U has "Enter your name or username."
$U tap "Full name or username"; sleep 0.3; $U type "Jane Doe"; $U hidekb; sleep 0.3; $U tap "Create Account"; sleep 1.5; $U has "Enter your email address."
$U tap "Email"; sleep 0.3; $U type "jane@bad"; $U hidekb; sleep 0.3; $U tap "Create Account"; sleep 1.5; $U has "Enter a valid email address."
$U tap "Email"; sleep 0.3; clearfield; $U type "jane.doe@test.io"; $U hidekb; sleep 0.3; $U tap "Create Account"; sleep 1.5; $U has "Enter a password."
$U tap "Password"; sleep 0.3; $U type "secret1"; $U hidekb; sleep 0.3; $U tap "Confirm password"; sleep 0.3; $U type "secret2"; $U hidekb; sleep 0.3; $U tap "Create Account"; sleep 1.5; $U has "Passwords do not match."; $U shot s9-mismatch
echo "== S10 hardware Back on Register returns to Login =="; $U key 4; sleep 1.5; $U has "Welcome back"
echo "== S11 Register success -> Dashboard with name + initials =="; $U tap "Create one"; sleep 1.5
$U tap "Full name or username"; sleep 0.3; $U type "Jane Doe"; $U hidekb; $U tap "Email"; sleep 0.3; $U type "jane.doe@test.io"; $U hidekb
$U tap "Password"; sleep 0.3; $U type "secret1"; $U hidekb; $U tap "Confirm password"; sleep 0.3; $U type "secret1"; $U hidekb; sleep 0.3
$U tap "Create Account"; sleep 3; $U has "Hello, Jane Doe"; $U has "JD"; $U shot s11-register-dashboard
