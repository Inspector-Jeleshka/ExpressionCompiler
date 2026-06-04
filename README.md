## Название работы и ФИО автора

Лабораторная работа 6. Создание внутренней формы представления программы  
Коченков А. А.

## Вариант задания

Язык: 9. Rust

$G = (V_T, V_N, P, S)$, где  
$V_T$ = {`0, 1, 2, 3, 4, 5, 6, 7, 8, 9, a, b, c, d, e, f, g, h, i, j, k, l, m, n, o, p, q, r, s, t, u, v, w, x, y, z,
A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W, X, Y, Z, _, +, -, /, %, *, _`}  
$V_N$ = {`E, A, T, B, F, id, num`}  
P = {
```
1) E → TA
2) A → ε | + TA | - TA
3) T → FB
4) B → ε | * FB | / FB | % FB
5) F → num | id | (E)
6) id → letter {letter | digit | _}
7) num → digit {digit}
8) letter = "a"|"A"|"b"|"B"|"c"|"C"|"d"|"D"|"e"|"E"|"f"|"F"|"g"|"G"|"h"|"H"|"i"|"I"|"j"|"J"|"k"|"K"|"l"|"L"|
  "m"|"M"|"n"|"N"|"o"|"O"|"p"|"P"|"q"|"Q"|"r"|"R"|"s"|"S"|"t"|"T"|"u"|"U"|"v"|"V"|"w"|"W"|"x"|"X"|"y"|"Y"|"z"|"Z"
9) digit = "0"|"1"|"2"|"3"|"4"|"5"|"6"|"7"|"8"|"9"
```  
S = {`E`}

Примеры строк:
- 3 + 4 - 15 * 23 % 5
- 3 + (4 - 15) * 23 / 5
- a2 + (b - 15 / 3) * 23 + 71

## Лексические и синтаксические ошибки

Диаграмма лексера:  
<img width="374" height="622" alt="Диаграмма лексера" src="https://github.com/user-attachments/assets/96e3c1c6-e01b-48d8-ae7e-ad378de80796" />

Схема рекурсивного спуска для парсера:  
<img width="192" height="506" alt="Схема рекурсивного спуска парсера" src="https://github.com/user-attachments/assets/b9afdf6c-be14-4e3a-886a-fb61340ae2e1" />

Тестовые примеры работы лексера и парсера:  
| <img width="1426" height="752" alt="Пример 1" src="https://github.com/user-attachments/assets/ff85d59f-8a9b-4b96-bf5d-ddd0f17922d0" /> |
| -- |
| <img width="1426" height="752" alt="Пример 2" src="https://github.com/user-attachments/assets/c3e9e6a0-9c1e-46eb-b5e6-91efc7a1e183" /> |
| <img width="1426" height="752" alt="Пример 3" src="https://github.com/user-attachments/assets/3f6c8d8e-1e56-4a95-9abc-38b46a3fc3c9" /> |

## Внутренняя форма представления программы

| <img width="1426" height="752" alt="Пример 1" src="https://github.com/user-attachments/assets/65833cf7-58a7-4cd6-bc2c-9eba64913c5e" /> |
| -- |
| <img width="1426" height="752" alt="Пример 2" src="https://github.com/user-attachments/assets/b4230799-625a-4a45-bebf-27a80fc14165" /> |

## ПОЛИЗ

| <img width="1426" height="752" alt="Пример 1" src="https://github.com/user-attachments/assets/d0590e98-c5da-437f-8889-f8983d01859c" /> |
| -- |
| <img width="1426" height="752" alt="Пример 2" src="https://github.com/user-attachments/assets/32955ab7-fcfd-46ef-93cb-1fa79759a6f5" /> |
