import os
import sys
from PIL import Image
import numpy as np

ROOT = os.path.dirname(os.path.abspath(__file__))
img_path = os.path.join(ROOT, 'detected_vehicles_v2', 'vehicle_32_68.jpg')

if not os.path.exists(img_path):
    print(f'Image not found at: {img_path}')
    sys.exit(1)

im = Image.open(img_path)
print(f'Image size: {im.size}')
print(f'Image mode: {im.mode}')
print(f'Image format: {im.format}')

arr = np.array(im)
print(f'Array shape: {arr.shape}')
print(f'Array dtype: {arr.dtype}')
print(f'Min pixel value: {arr.min()}')
print(f'Max pixel value: {arr.max()}')
print(f'Mean pixel value: {arr.mean()}')

if len(arr.shape) == 2:
    print('Image is grayscale')
elif arr.shape[2] == 3:
    print('Image is RGB')
elif arr.shape[2] == 4:
    print('Image is RGBA')
else:
    print(f'Unexpected array dimensions: {arr.shape}')
PYEOF