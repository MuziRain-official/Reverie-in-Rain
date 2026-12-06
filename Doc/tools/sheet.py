import sys, os

sys.path.insert(0, r"D:/py/Lib/site-packages")
try:
    from PIL import Image
except ImportError:
    import subprocess
    subprocess.check_call([r"D:/py/python.exe", "-m", "pip", "install", "pillow", "-q"])
    from PIL import Image


def sheet(src, dst, frame_w, frame_h, count, scale=3, cols=None):
    im = Image.open(src).convert("RGBA")
    cols = cols or count
    rows = (count + cols - 1) // cols
    ow, oh = frame_w * scale * cols, frame_h * scale * rows
    out = Image.new("RGBA", (ow, oh), (40, 40, 40, 255))
    for i in range(count):
        cx, cy = i % cols, i // cols
        box = (cx * frame_w, cy * frame_h, cx * frame_w + frame_w, cy * frame_h + frame_h)
        frame = im.crop(box).resize((frame_w * scale, frame_h * scale), Image.NEAREST)
        out.paste(frame, (cx * frame_w * scale, cy * frame_h * scale), frame)
    out.save(dst)
    print(dst, out.size)


if __name__ == "__main__":
    sheet(*sys.argv[1:3], *[int(x) for x in sys.argv[3:]])
