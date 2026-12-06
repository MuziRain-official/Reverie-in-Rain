"""
修正 轻2.png.meta —— 图片已裁成 768x64（6 帧），meta 还是 15 帧的旧配置。

这次只改 meta，不碰图片。代码基于「只写一次、确认有效」修正了上一版：
  - 上一版 `l == "  - first:"` 因为 edit 没生效一直判错，改用显式二次校验
  - 新增对 nameFileIdTable 清理（它也是 15 帧的旧表）
"""

import os
import re

BASE = r"F:/UnityDemo/Reverie-in-Rain/Assets/Art/ThirdParty_PixelPacks/乔安娜/精灵图/06_攻击/轻攻击连段"
META = os.path.join(BASE, "轻2.png.meta")

TOTAL = 15
DROP = 9
CELL_W = 128
KEEP = TOTAL - DROP


def section(lines, title):
    """返回 (start, end) 行号：从 title 行到下一个「同缩进的键」（如 `  xxx:`）之前的最后一行。

    YAML 里序列条目（`  - first:`）与键同缩进，不能当成结束标志。
    结束标志限定为「同缩进的 `key:` 形式」。
    """
    start = None
    indent = None
    for i, l in enumerate(lines):
        if l.strip() == title:
            start = i
            indent = len(l) - len(l.lstrip())
            break
    if start is None:
        raise SystemExit(f"找不到 {title}")
    end = len(lines)
    for j in range(start + 1, len(lines)):
        s = lines[j]
        if not s.strip():
            continue
        ind = len(s) - len(s.lstrip())
        if ind < indent:
            end = j
            break
        # 同缩进但不是序列条目 → 下一个键
        if ind == indent and not s.lstrip().startswith("- "):
            end = j
            break
    return start, end


def main():
    raw = open(META, encoding="utf-8").read()
    lines = raw.split("\n")
    print(f"总行数 {len(lines)}")

    # ---------- 1. internalIDToNameTable ----------
    s1, e1 = section(lines, "internalIDToNameTable:")
    idx1 = [i for i in range(s1 + 1, e1) if lines[i].startswith("  - ")]
    print(f"internalIDToNameTable 范围 [{s1},{e1}) 条目 {len(idx1)}")
    if len(idx1) != TOTAL:
        raise SystemExit(f"nameTable 条目数 {len(idx1)} != {TOTAL}")

    # ---------- 2. spriteSheet.sprites ----------
    s2, e2 = section(lines, "spriteSheet:")
    idx2 = [i for i in range(s2, e2) if lines[i].startswith("    - ")]
    print(f"spriteSheet 范围 [{s2},{e2}) sprites 条目 {len(idx2)}")
    if len(idx2) != TOTAL:
        raise SystemExit(f"sprites 条目数 {len(idx2)} != {TOTAL}")

    # 把 15 个 sprite 块切开
    blocks = []
    for k, start in enumerate(idx2):
        end = idx2[k + 1] if k + 1 < len(idx2) else e2
        blocks.append(lines[start:end])
    kept_blocks = blocks[DROP:]
    print(f"保留块数 {len(kept_blocks)}")

    # 左移 rect.x
    for k in range(len(kept_blocks)):
        for n, l in enumerate(kept_blocks[k]):
            m = re.match(r"^(\s+x:\s+)(-?\d+)$", l)
            if m:
                old = int(m.group(2))
                new = old - DROP * CELL_W
                print(f"  sprites[{k}] x {old} -> {new}")
                kept_blocks[k][n] = f"{m.group(1)}{new}"

    # ---------- 3. nameFileIdTable ----------
    s3, e3 = section(lines, "nameFileIdTable:")
    idx3 = [i for i in range(s3 + 1, e3) if re.match(r"^\s+[\w\-]+:\s+-?\d+\s*$", lines[i])]
    print(f"nameFileIdTable 范围 [{s3},{e3}) 条目 {len(idx3)}")
    if len(idx3) != 30:
        raise SystemExit(f"nameFileIdTable 条目数 {len(idx3)} != 30 (预期 30 个)")

    # ---------- 组装 ----------
    # 从后往前替换，避免行号漂移
    out = list(lines)
    out[s3 + 1:e3] = []          # 清空 nameFileIdTable：让 Unity 按 sprite 名重建
    out[s2:e2] = [lines[s2], lines[s2 + 1], lines[s2 + 2]] + [l for b in kept_blocks for l in b]
    # nameTable：删掉前 DROP 条
    drop_start, drop_end = idx1[0], idx1[DROP]
    out[drop_start:drop_end] = []

    head = "\n".join(out[:out.index("    nameFileIdTable:") + 1])
    tail_marker = out.index("    nameFileIdTable:")
    # nameFileIdTable 之后可能还有 secondaryTextures 等，保持原样
    result = "\n".join(out)

    # 修正 width 设置：Unity 会自己重算，不需要改

    open(META, "w", encoding="utf-8").write(result)
    print("meta 已写入")

    # ---------- 自检 ----------
    chk = open(META, encoding="utf-8").read().split("\n")
    s, e = section(chk, "spriteSheet:")
    n = len([i for i in range(s, e) if chk[i].startswith("    - ")])
    print(f"自检: sprites 条目 {n} (预期 {KEEP})")
    xs = [int(re.match(r"^\s+x:\s+(\d+)$", l).group(1)) for l in chk[s:e]
          if re.match(r"^\s+x:\s+\d+$", l)]
    print(f"自检: rect.x = {xs}")


if __name__ == "__main__":
    main()
