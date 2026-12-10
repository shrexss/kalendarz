def obliczWyniki(n, raporty, szefowie):
    wyniki = [0] * n 
    for _ in range(raporty): 
        start, koniec = map(int, input().split()) 

        while start >= koniec: 
            wyniki[start - 1] += 1 

            if start == koniec:
                break     

            start = szefowie[start - 2] 
    
    return wyniki

# MAIN 
n, raporty = map(int, input().split())
szefowie = list(map(int, input().split()))

print(obliczWyniki(n, raporty, szefowie))


""" 
7 4 
1 1 2 2 3 5 
7 2 
4 1 
6 6 
5 1 
-- 
2 3 0 1 2 1 1 
""" 