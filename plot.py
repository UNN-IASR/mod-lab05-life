import matplotlib.pyplot as plt
import numpy as np
import os
import locale

try:
    locale.setlocale(locale.LC_NUMERIC, 'en_US.UTF-8')
except:
    try:
        locale.setlocale(locale.LC_NUMERIC, 'C')
    except:
        pass

data_path = 'Data/data.txt'

if not os.path.exists(data_path):
    print(f"Файл {data_path} не найден!")
    exit(1)


densities = []
generations = []

with open(data_path, 'r', encoding='utf-8') as f:
    lines = f.readlines()
    for i, line in enumerate(lines):
        if i == 0:  
            continue
        line = line.strip()
        if line:
            parts = line.split('\t')
            if len(parts) >= 2:
                try:

                    density_str = parts[0].replace(',', '.')
                    density = float(density_str)
                    generation = int(parts[1])
                    densities.append(density)
                    generations.append(generation)
                except ValueError as e:
                    print(f"Ошибка в строке {i+1}: {line}")
                    print(f"Ошибка: {e}")

if len(densities) == 0:
    print("Содержимое файла data.txt:")
    with open(data_path, 'r', encoding='utf-8') as f:
        print(f.read())
    exit(1)

print(f"Загружено {len(densities)} точек данных")
print(f"Плотности: {densities}")
print(f"Поколения: {generations}")

plt.figure(figsize=(10, 6))
plt.plot(densities, generations, 'bo-', linewidth=2, markersize=8)
plt.xlabel('Initial Live Density')
plt.ylabel('Generations to Stable State')
plt.title("Conway's Game of Life")
plt.grid(True, alpha=0.3)


os.makedirs('Data', exist_ok=True)
plt.savefig('Data/plot.png', dpi=300, bbox_inches='tight')
print("График сохранен в Data/plot.png")

plt.show()