"""Renders the first page of a PDF as a PNG: python pdf-to-png.py in.pdf out.png [zoom]."""
import sys
import pymupdf

document = pymupdf.open(sys.argv[1])
zoom = float(sys.argv[3]) if len(sys.argv) > 3 else 1.6
document[0].get_pixmap(matrix=pymupdf.Matrix(zoom, zoom)).save(sys.argv[2])
