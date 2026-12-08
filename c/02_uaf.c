#include <stdio.h>
#include <stdlib.h>
#include <string.h>

int main(void) {
    char *a = malloc(16);
    strcpy(a, "secret-A");
    printf("a = \"%s\"   (адрес %p)\n", a, (void *)a);

    free(a);

    char *b = malloc(16);
    strcpy(b, "data-B");
    printf("b = \"%s\"   (адрес %p)\n", b, (void *)b);

    printf("a = \"%s\"   <-- use-after-free: через 'a' видим чужие данные\n", a);

    free(b);
    return 0;
}
