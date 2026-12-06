import sys
sys.path.insert(0, r"D:/py/Lib/site-packages")
from PIL import Image

BASE = r"F:/UnityDemo/Reverie-in-Rain/Assets/Art/ThirdParty_PixelPacks"
a = Image.open(BASE + "/沙罗曼蛇女巫/精灵图/连击_第1行.png")
b = Image.open(BASE + "/乔安娜/精灵图/06_攻击/轻攻击连段/轻2.png")
print("源 沙罗曼蛇女巫/连击_第1行:", a.size)
print("当前 轻2:", b.size)

restored = a.crop((1152, 0, a.size[0], a.size[1]))
print("源图裁掉左侧 1152 后:", restored.size)
print("与当前轻2 像素相同:", list(restored.getdata()) == list(b.getdata()))

# 另外看下 meta 里的 pivot，确认源图 pivot 也是 0.5/0.5
import re
meta = open(BASE + "/沙罗曼蛇女巫/精灵图/连击_第1行.png.meta", encoding="utf-8").read()
pivots = re.findall(r"pivot: \{x: ([0-9.]+), y: ([0-9.]+)\}", meta)
print("源图 pivot 前10个:", pivots[:10])

meta2 = open(BASE + "/乔安娜/精灵图/06_攻击/轻攻击连段/轻2.png.meta", encoding="utf-8").read()
pivots2 = re.findall(r"pivot: \{x: ([0-9.]+), y: ([0-9.]+)\}", meta2)
print("当前轻2 meta 的 pivot:", pivots2)
