#include <string.h>

int copy_and_check(const char *src) {
    struct { char buf[8]; int authorized; } s;
    s.authorized = 0;
    strcpy(s.buf, src);
    return s.authorized;
}
