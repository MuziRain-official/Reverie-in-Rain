"""
用户说 pivot 手动调到了「脖子位置」。验证一下这组 pivot 像素坐标对应角色的哪个部位。

做法：取一张图的前几帧，在每帧上标出 pivot 位置，输出放大图，看看是不是落在脖子上。
"""

import os
import sys

sys.path.insert(0, r"D:/py/Lib/site-packages")
from PIL import Image, ImageDraw

BASE = r"F:/UnityDemo/Reverie-in-Rain/Assets/Art/ThirdParty_PixelPacks/乔安娜/精灵图/06_攻击/轻攻击连段"
OUT = r"F:/UnityDemo/Reverie-in-Rain/Doc/tools"

# 用户报的 pivot（像素，左下原点）。这里转成「左上原点」= h - pivotY
PIVOTS = {
    "轻1": ([43.06, 42.73, 42.07, 43.39], 96),
    "轻3": ([46.87, 51.16, 59.36, 72.38], 128),
    "轻4": ([64.00, 56.95, 57.62, 64.00], 128),
}
PY = {"轻1": [35.29, 34.64, 35.29, 34.31], "轻3": [24.62, 23.55, 22.12, 21.20], "轻4": [32.00, 24.66, 28.54, 32.00]}

SCALE = 4
SHOW = 4

for name, (pxs, fw) in PIVOTS.items():
    im = Image.open(os.path.join(BASE, name + ".png")).convert("RGBA")
    h = im.size[1]
    tiles = []
    for i in range(SHOW):
        x0 = i * fw
        tile = im.crop((x0, 0, x0 + fw, h)).resize((fw * SCALE, h * SCALE), Image.NEAREST)
        d = ImageDraw.Draw(tile)
        cx = pxs[i] * SCALE
        cy = (h - PY[name][i]) * SCALE
        d.line([(cx - 8, cy), (cx + 8, cy)], fill=(255, 0, 0, 255), width=1)
        d.line([(cx, cy - 8), (cx, cy + 8)], fill=(255, 0, 0, 255), width=1)
        tiles.append(tile)

    ch = h * SCALE
    out = Image.new("RGBA", (fw * SCALE * SHOW, ch + 10), (40, 40, 40, 255))
    for i, t in enumerate(tiles):
        out.paste(t, (i * fw * SCALE, 0), t)
    out.save(os.path.join(OUT, f"pivot_{name}.png"))
    print(f"{name}: 已输出 pivot_{name}.png  (红十字 = pivot)")
