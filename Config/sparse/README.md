# 稀疏配置 v1 · 美术资源文件夹

## 配置放哪

**放在仓库根 `Config/sparse/`，不要分散到各子工程目录。**

原因：

- 所有 Profile 集中维护，避免 Full / Lite 各写一份漂移
- 进 Git，任何人 clone 后都能用同一套策略
- 拉取时读 Profile 名，执行脚本即可，不是「打开某个文件夹自动生效」

可选：在仓库根放 `.sparse-profile`（一行 Profile 名），表示本机默认用哪个策略。示例见 `.sparse-profile.example`。

## 怎么用（Git 测试）

### 新 clone 后指定 Profile

```powershell
git clone git@github.com:775656141/FullLiteDemo.git
cd FullLiteDemo
.\tools\sparse\apply-profile.ps1 -Profile art-v1
```

### 已有仓库切换 Profile

```powershell
cd E:\UnityProject\TestProject\FullLiteDemo
.\tools\sparse\apply-profile.ps1 -Profile dev-no-art-v1
git pull
```

### 恢复全量检出

```powershell
.\tools\sparse\apply-profile.ps1 -Profile full-v1
```

## v1 Profile 说明

| Profile | 用途 |
|---|---|
| `full-v1` | 关闭 sparse，全量拉取 |
| `art-v1` | 美术：只拉 Art / Prefabs / Textures + 打开 Full 的最小骨架 |
| `dev-no-art-v1` | 程序：Full 工程但不拉美术源资源目录 |

## 美术资源目录（v1 固定）

```
FullProject/Assets/Art/
FullProject/Assets/Prefabs/
FullProject/Assets/Textures/
```

及其下所有 `.meta` 会随目录一并检出。

## 注意

- sparse 只影响 **工作区文件是否检出**，不影响远程仓库内容
- 切换 Profile 后未包含的路径会从工作区消失（仍可从 Git 恢复）
- **建议在单独 clone 里测试**，不要在唯一的工作副本上先试 `art-v1`
- Unity 的 `Library/` 不应提交；各 Profile 都不包含 Library
