# 重建 Light_1 ~ Light_4 动画片段

用 `06_攻击/轻攻击连段/轻1.png ~ 轻4.png` 重建四个 AnimationClip，帧率 12fps。

## 规格

| 片段 | 图集 | 帧数 | 时长 @12fps |
|---|---|---|---|
| Light_1 | 轻1.png (1152x64, 96px 格) | 12 | 0.9167s |
| Light_2 | 轻2.png (768x64, 128px 格) | 6 | 0.4167s |
| Light_3 | 轻3.png (1920x64, 128px 格) | 15 | 1.1667s |
| Light_4 | 轻4.png (2048x64, 128px 格) | 16 | 1.2500s |

## 要点

- 绑定路径：`Visual`（SpriteRenderer 所在子节点）
- 绑定属性：`m_Sprite`（ObjectReferenceCurve，不是普通 float curve）
- 每帧时间 = i / 12
- 片段不循环（`loopTime = false`）
- 用 Sprite 自带 pivot（脖子位置），不做统一对齐

## 注意

之前 Light_1/2/3 是空片段（0 关键帧），Light_4 有 16 帧。这次全部重建。
