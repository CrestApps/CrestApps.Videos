"""Renders the first page of a PDF to a PNG: usage python pdf2png.py <pdf> <png>. The recorder shows the pay stub with it,
because a headless browser has no PDF viewer. Needs pypdfium2 (pip install pypdfium2)."""
import sys

import pypdfium2 as pdfium

pdf = pdfium.PdfDocument(sys.argv[1])
pdf[0].render(scale=2).to_pil().save(sys.argv[2])
