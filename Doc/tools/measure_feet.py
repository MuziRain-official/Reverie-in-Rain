"""
测量四张轻攻击图集的「脚底」位置，判断统一 pivot 时该取什么值。

问题：这四张图的 pivot 大部分是逐帧不同的自动对齐值，导致动画播放时
角色位置会随帧漂移。正确做法是把所有帧的 pivot 统一到同一个锚点（脚底）。

这里用 alpha 包围盒的最底部行作为脚底，统计每帧的「脚底相对格子左上角」位置。
"""

import os
import sys

sys.path.insert(0, r"D:/py/Lib/site-packages")
from PIL import Image

BASE = r"F:/UnityDemo/Reverie-in-Rain/Assets/Art/ThirdParty_PixelPacks/乔安娜/精灵图/06_攻击/轻攻击连段"

SHEETS = {
    "轻1": 96,
    "轻2": 128,
    "轻3": 128,
    "轻4": 128,
}


def bottom_of(px, x0, fw, h):
    """返回该帧最底部非透明像素所在的行号，没有则返回 None。"""
    for y in range(h - 1, -1, -1):
        for x in range(x0, x0 + fw):
            if px[x, y][3] > 8:
                return y
    return None


def main():
    print("=" * 70)
    print("每张图的「脚底行」统计（格子内像素坐标，y 从下往上算）")
    print("=" * 70)

    for name, fw in SHEETS.items():
        path = os.path.join(BASE, name + ".png")
        im = Image.open(path).convert("RGBA")
        w, h = im.size
        px = im.load()
        n = w // fw

        rows = []
        for i in range(n):
            x0 = i * fw
            # 从底部往上找第一行有内容的
            bottom_y = bottom_of(px, x0, fw, h)
            if bottom_y is None:
                continue
            # 转成「从底边往上数」的距离：0 表示贴底
            from_bottom = (h - 1) - bottom_y
            rows.append(from_bottom)

        if not rows:
            print(f"{name}: 无内容")
            continue

        lo, hi = min(rows), max(rows)
        avg = sum(rows) / len(rows)
        print(f"{name}: {n} 帧, 格子 {fw}x{h}")
        print(f"  脚底距底边: 最小 {lo}px, 最大 {hi}px, 平均 {avg:.1f}px")
        print(f"  逐帧: {rows}")
        # 统一 pivot 的 y（normalized，0=底边）
        pivot_y_unified = (hi + 0.5) / h
        print(f"  建议统一 pivot y = {pivot_y_unified:.4f}  (取最高脚底 {hi}px 处)")
        print()


if __name__ == "__main__":
    main()
