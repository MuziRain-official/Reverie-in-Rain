# Unity 项目教训

由 dsh-unity-context 维护；`已确认` 段会进入每轮提示词，`待确认` 段不会。

## 已确认

- （暂无）

## 待确认

- [2026-12-13] 新建 .cs 文件后 refresh_unity(scope="scripts") 不会触发 AssetDatabase 导入（refresh_triggered:false），新文件会被编译报 CS0246；必须用 scope="all"（或 force）刷新才会导入新文件。新文件写入后若编译报"类型找不到"，先做一次全量刷新再判断。  #compile #refresh #asmdef #mcp
- [2026-12-13] 给带非 1 缩放的节点加 BoxCollider2D 时，collider 的 size/offset 是本地值：世界尺寸 = 本地值 × 节点缩放。乔安娜根节点缩放为 3，之前按世界尺寸直接填导致碰撞盒悬挂在脚下 1.26 处；正确做法是世界目标值除以缩放再填入（或用 bounds 验证世界范围）。  #collider #scale #scene
- [2026-12-13] Unity 6000.3 单向平台（PlatformEffector2D）：平台勾 useOneWay+usedByEffector，移动体（玩家）不要勾 usedByEffector——玩家勾了会导致平台对它双向失效（穿模）；正确组合实测为"从上落下停住、从下方穿过"。  #physics #platform #oneway #collider
- [2026-12-13] 用碰撞回调（OnCollisionEnter/Stay/Exit）维护 grounded 布尔标志时，Exit 分支必须无条件置 false；按接触法线条件清除会残留脏值（侧向/边缘分离不清），导致空中误判为落地。  #physics #grounded #collider #fsm
