#include <stdio.h>
#include <string.h>

int main(int argc, char **argv) {
    struct {
        char buffer[8];
        int  authorized;
    } s;

    s.authorized = 0;

    if (argc < 2) {
        printf("Использование: %s <строка>\n", argv[0]);
        return 1;
    }
    
    strcpy(s.buffer, argv[1]);

    printf("buffer = \"%s\"\n", s.buffer);
    printf("authorized = %d\n", s.authorized);

    if (s.authorized) {
        printf(">>> Доступ разрешен!!\n");
    } else {
        printf(">>> Доступ запрещён\n");
    }
    return 0;
}
