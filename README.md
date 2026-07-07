# z7572.DesyncFixer

原名NaNFixer，用于修复地图/物体消失bug；现已改为修复更多不同步的bug（如果有）

~~仓库：z7572/NaNFixer~~

仓库：[z7572/DesyncFixer](https://github.com/z7572/DesyncFixer)

## 功能

- 修复地图/物体消失bug
  - 防止箱子、平台、炸药桶、激光等网络同步物体的位置变成NaN
  - 卡顿时，物体的位置也会卡顿而不是直接消失
  - 较为有效地防止了因为一直NaN运算而导致的游戏崩溃
- 修复Western4炸药桶不爆炸的bug
  - 只有房主装了该mod时，房员的炸药桶才会正常爆炸
  - 即：作为房员时，如果房主未装此mod，炸药桶仍不会爆炸
  
## 更新日志

### v1.1.0

1. 改名为DesyncFixer
2. 修复Western4炸药桶不爆炸的bug（仅房主对房员生效）

### v0.0.1

1. 修复地图/物体消失bug
