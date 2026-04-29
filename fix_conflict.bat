@echo off
echo Fixing conflicts...

git reset --hard HEAD
git pull origin main --no-rebase --strategy-option theirs
git push origin main --force

echo Done!
pause
