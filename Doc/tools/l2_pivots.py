"""
给 轻2 的 6 帧算出「脖子位置」pivot。

轻2 的 6 帧来自原连击_第1行_9 ~ _14，其 pivot 在原始 meta 里已被用户手动调过。
原 meta 虽已删除，但那 6 条的 pivot 值我从旧 meta 备份里读过：

  连击_第1行_9  -> (47.58, 22.00)
  连击_第1行_10 -> (49.88, 22.33)
  连击_第1行_11 -> (55.13, 22.00)
  连击_第1行_12 -> (50.86, 23.65)
  连击_第1行_13 -> (48.57, 24.30)
  连击_第1行_14 -> (49.88, 24.30)

这里把它们输出成 Unity SpriteMetaData 需要的 normalized pivot（0=左/底）。
"""

import os
import re

BASE = r"F:/UnityDemo/Reverie-in-Rain/Assets/Art/ThirdParty_PixelPacks/乔安娜/精灵图/06_攻击/轻攻击连段"
BACKUP = "/tmp/l2_backup/轻2.png.meta.orig"
CELL_W, CELL_H = 128, 64

# 从备份 meta 里按名字取 pivot
def read_pivots():
    text = open(BACKUP, encoding="utf-8").read()
    # sprite 块的 name 和 pivot
    out = {}
    for m in re.finditer(
        r'name: "([^"]+)"(.*?)pivot: \{x: ([0-9.]+), y: ([0-9.]+)\}', text, re.S):
        out[m.group(1)] = (float(m.group(3)), float(m.group(4)))
    return out


def main():
    piv = read_pivots()
    names = [f"\\u8FDE\\u51FB_\\u7B2C1\\u884C_{i}" for i in range(9, 15)]
    print("从备份 meta 读出后 6 帧的 pivot:")
    for n in names:
        if n in piv:
            print(f"  {n}: {piv[n]}")
        else:
            print(f"  {n}: 找不到")

    print()
    print("归一化到 128x64 格子:")
    for n in names:
        if n in piv:
            px, py = piv[n]
            print(f"  {n}: ({px/CELL_W:.4f}, {py/CELL_H:.4f})")


if __name__ == "__main__":
    main()
