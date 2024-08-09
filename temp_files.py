import os
import sys


base_dir = 'solutions'
temp_dirs = ['.idea', '.vscode', 'bin', 'cmake-build-debug', 'cmake-build-release', 'obj']
found = 0

for solution in sorted(next(os.walk(base_dir))[1]):
    for temp_dir in temp_dirs:
        if os.path.isdir(os.path.join(base_dir, solution, temp_dir)):
            found += 1

sys.exit(found)
