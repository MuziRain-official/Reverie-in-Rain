"""
比对 轻2 前 9 帧与 轻1 全部帧，确认是否为同一批图（轻1 的残留）。

做法：逐帧计算 alpha 掩码，两两算像素差，找出最小差值的配对。
"""

import os
import sys

sys.path.insert(0, r"D:/py/Lib/site-packages")
from PIL import Image, ImageChops

BASE = r"F:/UnityDemo/Reverie-in-Rain/Assets/Art/ThirdParty_PixelPacks/乔安娜/精灵图/06_攻击/轻攻击连段"


def load_frames(name, fw):
    im = Image.open(os.path.join(BASE, name + ".png")).convert("RGBA")
    w, h = im.size
    return [im.crop((i * fw, 0, (i + 1) * fw, h)) for i in range(w // fw)]


def diff(a, b):
    """alpha 掩码的差异像素数（对齐到同一画布）。"""
    w = max(a.width, b.width)
    h = max(a.height, b.height)
    ca = Image.new("L", (w, h), 0)
    cb = Image.new("L", (w, h), 0)
    ca.paste(a.split()[3], (0, 0))
    cb.paste(b.split()[3], (0, 0))
    d = ImageChops.difference(ca, cb)
    return sum(1 for p in d.getdata() if p > 40)


def main():
    l1 = load_frames("轻1", 96)
    l2 = load_frames("轻2", 128)

    print(f"轻1 共 {len(l1)} 帧, 轻2 共 {len(l2)} 帧")
    print()
    print("轻2 前 9 帧 与 轻1 各帧的最小差异:")
    print("-" * 60)

    for i in range(min(9, len(l2))):
        best = None
        for j in range(len(l1)):
            d = diff(l2[i], l1[j])
            if best is None or d < best[1]:
                best = (j, d)
        print(f"  轻2[{i}] 最像 轻1[{best[0]}]  差异像素 {best[1]}")

    print()
    print("轻2 后 6 帧 与 轻1 各帧的最小差异(作为对照):")
    print("-" * 60)
    for i in range(9, len(l2)):
        best = None
        for j in range(len(l1)):
            d = diff(l2[i], l1[j])
            if best is None or d < best[1]:
                best = (j, d)
        print(f"  轻2[{i}] 最像 轻1[{best[0]}]  差异像素 {best[1]}")


if __name__ == "__main__":
    main()
