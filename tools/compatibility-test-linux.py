#!/usr/bin/env python3
"""Does the same things in the port as compatibility-test.ps1 of the MFC application, but on Linux, and compares the result
with the screenshots that the script took of the MFC application on Windows. Needs an X server with a window manager,
xdotool, and Pillow."""
import argparse
import os
import subprocess
import sys
import time
from pathlib import Path

from PIL import Image, ImageChops, ImageGrab

parser = argparse.ArgumentParser()
parser.add_argument('--port', type=Path, required=True, help='Buddhalow.dll of the port')
parser.add_argument('--mfc', type=Path, required=True, help='the results of compatibility-test.ps1')
parser.add_argument('--output', type=Path, required=True, help='the folder for screenshots')
options = parser.parse_args()
options.output.mkdir(parents=True, exist_ok=True)
WIDTH, HEIGHT = 240, 200
rows = []


def xdotool(*arguments):
    return subprocess.run(['xdotool', *map(str, arguments)], check=True, capture_output=True, text=True).stdout.strip()


def screen(name):
    image = ImageGrab.grab(xdisplay=os.environ['DISPLAY']).convert('RGB')
    image.save(options.output / f'{name}.png')
    return image


def drag(*points):
    xdotool('mousemove', *points[0])
    time.sleep(0.15)
    xdotool('mousedown', 1)
    for point in points:
        xdotool('mousemove', *point)
        time.sleep(0.15)
    xdotool('mouseup', 1)
    time.sleep(0.4)


def find_view(image, width, height):
    """Finds the active document by its top left corner, which is white in the given size."""
    white = image.convert('L').point(lambda value: 255 if value == 255 else 0)
    pixels = white.load()
    for y in range(1, image.height - height):
        for x in range(1, image.width - width):
            if pixels[x, y] and not pixels[x - 1, y] and not pixels[x, y - 1] \
                    and white.crop((x, y, x + width, y + height)).getextrema()[0] == 255:
                return x, y
    raise SystemExit('There is no document on the screen.')


def check(name, mfc, port):
    rows.append((name, mfc, port, mfc == port))


def check_drawing(name, file, image, origin, tolerance):
    """Counts the different pixels, at the position with the fewest."""
    reference = Image.open(options.mfc / f'mfc-{file}.png').convert('RGB')
    best = None
    for dx in range(-tolerance, tolerance + 1):
        for dy in range(-tolerance, tolerance + 1):
            left, top = origin[0] + dx, origin[1] + dy
            port = image.crop((left, top, left + WIDTH, top + HEIGHT))
            # The edge that a moved drawing does not have.
            inner = (tolerance, tolerance, WIDTH - tolerance, HEIGHT - tolerance)
            difference = ImageChops.difference(port.crop(inner), reference.crop(inner)).convert('L')
            count = sum(difference.point(lambda value: 1 if value else 0).tobytes())
            if best is None or count < best[0]:
                best = count, dx, dy
    count, dx, dy = best
    moved = f', moved by {dx}, {dy}' if dx or dy else ''
    rows.append((f'Drawing: {name}', 'reference', f'{count} pixels differ{moved}', count == 0))


def start(*arguments):
    log = open(options.output / 'port.log', 'a')
    process = subprocess.Popen(['dotnet', str(options.port), *arguments], stdout=log, stderr=log)
    window = xdotool('search', '--sync', '--onlyvisible', '--pid', process.pid, '--name', 'Buddhalow').split()[0]
    time.sleep(2)
    xdotool('windowmove', '--sync', window, 100, 50)
    xdotool('windowsize', window, 900, 600)
    xdotool('windowactivate', '--sync', window)
    time.sleep(1)
    if process.poll() is not None:
        raise SystemExit(f'The port stopped with exit code {process.returncode}.')
    return process, window


process, window = start()
try:
    check('Start: title bar', 'Buddhalow - Buddhalow1', xdotool('getwindowname', window))
    xdotool('key', 'ctrl+n')
    time.sleep(1.5)
    check('New: title bar', 'Buddhalow - Buddhalow2', xdotool('getwindowname', window))
    x, y = find_view(screen('port-new'), WIDTH, HEIGHT)

    # Two rectangles, and then a click on the second one with the pointer.
    left, top = [int(line.split('=')[1]) for line in xdotool('getwindowgeometry', '--shell', window).splitlines()[1:3]]
    drag((left + 14, top + 117))
    drag((x + 30, y + 30), (x + 60, y + 60), (x + 130, y + 110))
    drag((x + 90, y + 70), (x + 100, y + 90), (x + 200, y + 170))
    # Majorsilence.Forms draws one pixel away from the mouse in a window with a border.
    check_drawing('Two rectangles', 'drawn', screen('port-drawn'), (x, y), 1)
    xdotool('key', 'ctrl+1')
    time.sleep(0.4)
    drag((x + 150, y + 120), (x + 160, y + 125))
    check_drawing('A moved rectangle', 'moved', screen('port-moved'), (x, y), 1)
finally:
    process.kill()
    process.wait()

process, window = start(str((options.mfc / 'saved-by-mfc.buddhalow').resolve()))
try:
    check('File: title bar', 'Buddhalow - saved-by-mfc.buddhalow', xdotool('getwindowname', window))
    image = screen('port-opened')
    # Only the corner of this document is empty.
    check_drawing('The opened file', 'opened', image, find_view(image, 60, 30), 0)
finally:
    process.kill()
    process.wait()

table = ['| Check | MFC on Windows | Port on Linux | |', '| --- | --- | --- | --- |']
table += [f"| {name} | {mfc} | {port} | {'Same' if same else '**Different**'} |" for name, mfc, port, same in rows]
print('\n'.join(table))
if summary := os.environ.get('GITHUB_STEP_SUMMARY'):
    with open(summary, 'a') as file:
        file.write('\n'.join(table) + '\n')
if not all(row[3] for row in rows):
    sys.exit('The port on Linux differs from the MFC application.')
