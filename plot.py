import matplotlib.pyplot as plt

# читаем данные
densities = []
generations = []

with open("Data/data.txt", "r") as f:
    for line in f:
        d, g = line.split()
        densities.append(float(d))
        generations.append(float(g))

# строим график
plt.figure()
plt.plot(densities, generations, marker='o')

plt.xlabel("Плотность (density)")
plt.ylabel("Поколения до стабилизации")
plt.title("Зависимость стабилизации от плотности")

plt.grid()

# сохраняем
plt.savefig("Data/plot.png")

print("График сохранён в Data/plot.png")