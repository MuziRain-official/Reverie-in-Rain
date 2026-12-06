"""
测每张图集里角色的水平中心，用来定统一 pivot 的 x。

脚底对齐后，还要保证四段之间角色左右不跳。
取「脚底附近几行像素」的 x 中心作为锚点，脚是整段动画里最稳定的部位。
"""

import os
import sys

sys.path.insert(0, r"D:/py/Lib/site-packages")
from PIL import Image

BASE = r"F:/UnityDemo/Reverie-in-Rain/Assets/Art/ThirdParty_PixelPacks/乔安娜/精灵图/06_攻击/轻攻击连段"
SHEETS = {"轻1": 96, "轻2": 128, "轻3": 128, "轻4": 128}

FEET_ROWS = 6   # 从脚底往上取几行


def main():
    print("=" * 74)
    print("脚底附近像素的水平中心（相对格子中心）")
    print("=" * 74)

    results = {}
    for name, fw in SHEETS.items():
        im = Image.open(os.path.join(BASE, name + ".png")).convert("RGBA")
        w, h = im.size
        px = im.load()
        n = w // fw
        centers = []

        for i in range(n):
            x0 = i * fw
            bottom_y = None
            for y in range(h - 1, -1, -1):
                if any(px[x, y][3] > 8 for x in range(x0, x0 + fw)):
                    bottom_y = y
                    break
            if bottom_y is None:
                continue

            xs = [(x - x0)
                  for y in range(max(0, bottom_y - FEET_ROWS + 1), bottom_y + 1)
                  for x in range(x0, x0 + fw)
                  if px[x, y][3] > 8]
            if not xs:
                continue
            centers.append((min(xs) + max(xs)) / 2.0)

        avg = sum(centers) / len(centers)
        results[name] = (avg, fw, h)
        print(f"{name}: 脚中心平均 x = {avg:.2f}  格子宽 {fw}  "
              f"偏离格子中心 {avg - fw / 2.0:+.2f}px")
        print(f"  逐帧: [{', '.join('%.1f' % c for c in centers)}]")

    print()
    print("=" * 74)
    print("建议的统一 pivot（normalized，0=左/底，1=右/顶）")
    print("=" * 74)
    for name, (cx, fw, h) in results.items():
        px_ = cx / fw
        # y 用脚底：轻1=12 轻2=2 轻3=2 轻4=8 距底边
        py_map = {"轻1": 12, "轻2": 2, "轻3": 2, "轻4": 8}
        py = py_map[name] / h
        print(f"{name}: pivot = ({px_:.4f}, {py:.4f})   像素 ({cx:.2f}, {h - py_map[name]})")


if __name__ == "__main__":
    main()
