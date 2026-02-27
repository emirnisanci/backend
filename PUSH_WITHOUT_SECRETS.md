# Push to emirnisanci/backend (without secrets in history)

GitHub blocks push because old commits contain AWS/Mailjet/Expo secrets.
These steps push only a single clean commit (no history with secrets).

## 1. Backup your real config (optional)
```bash
cp PlanInAPI/appsettings.Production.json PlanInAPI/appsettings.Production.json.backup
cp PlanInAPI/appsettings.json PlanInAPI/appsettings.json.backup
```

## 2. Create a clean branch with no history
```bash
cd /Users/emirburgazli/Documents/GitHub/PlanIn.BackEnd
git checkout --orphan clean-main
git add -A
git commit -m "Initial commit (no secrets in repo)"
```

## 3. Force push to emirnisanci/backend (replace TOKEN with new token)
```bash
git push https://emirnisanci:TOKEN@github.com/emirnisanci/backend.git clean-main:main --force
```

## 4. Optional: use this as your main branch locally
```bash
git branch -D main
git branch -m clean-main main
git remote set-url emirnisanci https://github.com/emirnisanci/backend.git
```

## 5. Security
- **Rotate AWS keys** in AWS IAM (the old ones were exposed in terminal/chat).
- **Rotate Mailjet** and **Expo** keys if they were shared.
- `appsettings.Production.json` and `appsettings.json` are now in .gitignore; keep real values only locally or in a secret manager.
