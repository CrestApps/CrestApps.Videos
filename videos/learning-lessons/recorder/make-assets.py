"""Makes the files the lessons video uploads (never downloaded): a 20 second video, its captions, and two PDFs.

    python make-assets.py <folder>

Needs ffmpeg on the path, Pillow and pymupdf. The folder is read by the recorder through LEARNING_ASSETS.
"""
import subprocess
import sys
from pathlib import Path

import pymupdf
from PIL import Image, ImageDraw, ImageFont

out = Path(sys.argv[1])
out.mkdir(parents=True, exist_ok=True)
font = lambda size: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", size)
slides = [("Lifting Safely", ""), ("Bend your knees", "Keep your back straight."), ("Keep the load close", "Hold it near your body."), ("Ask for help", "If it is too heavy, get a second person.")]
inputs = []

for i, (title, line) in enumerate(slides):
    image = Image.new("RGB", (1280, 720), (30, 70, 120))
    draw = ImageDraw.Draw(image)
    draw.text((640, 300), title, font=font(80), fill="white", anchor="mm")

    if line:
        draw.text((640, 420), line, font=font(44), fill=(220, 230, 245), anchor="mm")

    image.save(out / f"s{i}.png")
    inputs += ["-loop", "1", "-t", "5", "-i", str(out / f"s{i}.png")]

subprocess.run(["ffmpeg", "-y", *inputs, "-filter_complex", "[0][1][2][3]concat=n=4:v=1:a=0,format=yuv420p[v]", "-map", "[v]", "-r", "25", str(out / "lifting-safely.mp4")], capture_output=True, check=True)
(out / "lifting-safely.vtt").write_text("""WEBVTT

00:00:00.000 --> 00:00:05.000
Lifting Safely.

00:00:05.000 --> 00:00:10.000
Bend your knees and keep your back straight.

00:00:10.000 --> 00:00:15.000
Keep the load close to your body.

00:00:15.000 --> 00:00:20.000
If it is too heavy, ask for help.
""")


def pdf(name, title, lines):
    doc = pymupdf.open()
    page = doc.new_page()
    page.insert_text((72, 100), title, fontsize=24)
    y = 150

    for line in lines:
        page.insert_text((72, y), line, fontsize=12)
        y += 22

    doc.save(out / name)


pdf("safety-handbook.pdf", "Contoso Safety Handbook", ["Wear the protective equipment for your task.", "Report every hazard to your supervisor the same day.", "Keep walkways and exits clear at all times.", "Lift with your legs, and ask for help with heavy loads."])
pdf("floor-plan.pdf", "Warehouse floor plan", ["Dock doors 1 to 4 are on the north wall.", "Aisles A to F hold the racked stock.", "The break room is next to the main office.", "Exits and fire extinguishers are marked in red."])
