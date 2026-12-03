def obliczTablice(ciagZnakow):
    nrKolejki = 1
    z, p, g = [], [], []

    for c in ciagZnakow:
        if c == "Z":
            z.append(nrKolejki)
            nrKolejki += 1
        elif c == "P":
            p.append(nrKolejki)
            nrKolejki += 1
        elif c == "G":
            g.append(nrKolejki)

    return z, p, g

def wypiszWynik(z, p, g):
    for nr in g:
        if p and p[0] < nr:
            print(p.pop(0))
        elif z and z[0] < nr:
            print(z.pop(0))

def obliczWynik(ciagZnakow):
    z, p, g = obliczTablice(ciagZnakow)
    # print(z, p, g)

    wypiszWynik(z, p, g)

# MAIN
ciagZnakow = input()

obliczWynik(ciagZnakow)

"""
ZPZGGPZPGGGG
--
2
1
4
6
3
5
"""