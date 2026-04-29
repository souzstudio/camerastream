@echo off
echo Pushing to GitHub...

git pull origin main --no-rebase --allow-unrelated-histories
git push origin main --force

echo Done!
pause
