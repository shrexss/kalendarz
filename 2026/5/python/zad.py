def znajdzNajwieksze(dlugosc, szerokosc, plansza, startX, startY):
    X, Y = startX, startY
    wynik = plansza[startY][startX]

    if startY != 0:
        if wynik < plansza[startY - 1][startX]:
            X, Y = startX, startY - 1
            wynik = plansza[Y][X]

    if startX != szerokosc - 1:
        if wynik < plansza[startY][startX + 1]:
            X, Y = startX + 1, startY
            wynik = plansza[Y][X]

    if startY != dlugosc - 1:
        if wynik < plansza[startY + 1][startX]:
            X, Y = startX, startY + 1
            wynik = plansza[Y][X]

    if startX != 0:
        if wynik < plansza[startY][startX - 1]:
            X, Y = startX - 1, startY
            wynik = plansza[Y][X]

    return wynik, X, Y

def obliczWynik(dlugosc, szerokosc, plansza):
    X, Y = 0, 0
    wynik = plansza[Y][X]

    while True:
        wynik = plansza[Y][X]
        najwiekszePole, X, Y = znajdzNajwieksze(dlugosc, szerokosc, plansza, X, Y)

        if wynik >= najwiekszePole:
            break

    return wynik, X, Y

def wczytajPlansze(dlugosc):
    tab = []
    
    for _ in range(dlugosc):
        tab.append(list(map(int, input().split())))

    return tab

# MAIN
dlugosc, szerokosc = map(int, input().split())

plansza = wczytajPlansze(dlugosc)

wynik, X, Y = obliczWynik(dlugosc, szerokosc, plansza)

print(wynik)
print(f"X: {X}")
print(f"Y: {-Y}")

"""
8 8
0   1  50 55  60  21  1   2
20  10 41 2   70  35  3   10
30  35 40 4   74  75  27  199
20  39 39 20  78  79  19  100
17  21 42 90  91  99  20  22
211 32 99 102 101 100 71  77
21  9  3  7   103 114 155 225
35  47 41 125 123 147 152 200
--
225
X: 7
Y: -6
"""