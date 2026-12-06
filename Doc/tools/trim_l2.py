"""
修 轻2.png.meta：internalIDToNameTable 和 spriteSheet.sprites 各去掉前 9 条。

图片已经被裁成 768x64（正好是后 6 帧），这里只处理 meta，
并把剩下 6 条的 rect.x 左移 9*128=1152。
"""

import os
import re
import sys

BASE = r"F:/UnityDemo/Reverie-in-Rain/Assets/Art/ThirdParty_PixelPacks/乔安娜/精灵图/06_攻击/轻攻击连段"
META = os.path.join(BASE, "轻2.png.meta")
DROP = 9
CELL_W = 128


def main():
    with open(META, "r", encoding="utf-8") as f:
        lines = f.read().split("\n")

    sheet = [i for i, l in enumerate(lines) if l.strip() == "spriteSheet:"][0]
    name_table = [i for i, l in enumerate(lines) if l.strip() == "internalIDToNameTable:"][0]
    file_id = [i for i, l in enumerate(lines) if l.strip() == "nameFileIdTable:"][0]
    print(f"行号: nameTable={name_table} spriteSheet={sheet} nameFileIdTable={file_id}")

    # --- 1. internalIDToNameTable: 去掉前 9 条 ---- 形如 "  - first:"
    head, body = lines[:sheet], lines[sheet:]
    starts = [i for i, l in enumerate(head) if l == "  - first:"]
    print(f"internalIDToNameTable 条目数: {len(starts)}")
    if len(starts) != 15:
        raise SystemExit("nameTable 条目数异常")
    head = head[:starts[0]] + head[starts[DROP]:]

    # --- 2. spriteSheet.sprites: 去掉前 9 条 ---- 形如 "    - serializedVersion: 2"
    starts2 = [i for i, l in enumerate(body) if l == "    - serializedVersion:"]
    print(f"sprites 条目数: {len(starts2)}")
    if len(starts2) != 15:
        raise SystemExit("sprites 条目数异常")
    body = body[:starts2[0]] + body[starts2[DROP]:]

    # 左移 rect.x
    out = []
    for l in body:
        m = re.match(r"^(\s+x:\s+)(\d+)$", l)
        if m:
            out.append(f"{m.group(1)}{int(m.group(2)) - DROP * CELL_W}")
        else:
            out.append(l)

    text = "\n".join(head + out)
    with open(META, "w", encoding="utf-8") as f:
        f.write(text)
    print("meta 已改写")


if __name__ == "__main__":
    main()
