#include <time.h>
/* Fixes the time the reference inform6 sees, so that its serial number is reproducible. */
time_t time(time_t *t) { time_t v = 1735689600; if (t) *t = v; return v; }
