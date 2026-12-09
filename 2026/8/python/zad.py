def czyMoznaPodzielic(kubelki, iloscReniferow, limit):
    kawalki = 1
    obecnaSuma = 0
    
    for kubelek in kubelki:
        if obecnaSuma + kubelek <= limit:
            obecnaSuma += kubelek
        else:
            kawalki += 1
            obecnaSuma = kubelek
            
        if kawalki > iloscReniferow:
            return False
            
    return True

def obliczWynik(kubelki, iloscReniferow):
    maks = max(kubelki)
    suma = sum(kubelki)
    wynik = suma

    while maks <= suma:
        limit = (maks + suma) // 2
        
        if czyMoznaPodzielic(kubelki, iloscReniferow, limit):
            wynik = limit
            suma = limit - 1
        else:
            maks = limit + 1

    return wynik

# MAIN
iloscKubelkow, iloscReniferow = map(int, input().split())
kubelki = list(map(int, input().split()))

print(obliczWynik(kubelki, iloscReniferow))
"""
5 3
2 4 7 3 5
--
8
"""