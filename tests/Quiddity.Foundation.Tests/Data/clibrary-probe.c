/* Prints glibc's results for the C library calls that Quiddity's foundation
 * port emulates (printf integer and %g formatting, and atoi), as used by
 * CLibraryTests. Regenerate on Linux with:
 *   clang -o probe clibrary-probe.c && ./probe > clibrary-glibc.tsv
 * Keep the atoi inputs in step with CLibraryTests.AtoiInputs. */

#include <stdio.h>
#include <stdlib.h>
#include <limits.h>
int main(void) {
    const char *ispecs[] = {"%d","%i","%x","%02x","%02d","%08x","%04d","%3d","%-5d|","%+d","% d","%.3d","%.0d","%#x","%-08d|","%07d","%5.3d","%#08x","%ld","%hd",0};
    int ivals[] = {0,1,-1,7,42,-42,255,4096,123456,INT_MAX,INT_MIN};
    for (int s=0; ispecs[s]; s++) for (int v=0; v<11; v++) {
        char b[256]; snprintf(b, 255, ispecs[s], ivals[v]);
        printf("I\t%s\t%d\t%s\n", ispecs[s], ivals[v], b);
    }
    const char *gspecs[] = {"%g","% g","%.6g","%.3g","%.0g","%10g","%-10g|","%+g","%#g","%010g","%.10g","%.17g",0};
    double gvals[] = {0.0,-0.0,1.0,0.1,0.5,2.5,1e-5,1.5e-4,123456.0,1234567.0,1e21,3.14159265358979,-2.71828,100.0,0.0001,99999.95,1e100,5e-324,0.3};
    int ng = sizeof(gvals)/sizeof(gvals[0]);
    for (int s=0; gspecs[s]; s++) for (int v=0; v<ng; v++) {
        char b[256]; snprintf(b, 255, gspecs[s], gvals[v]);
        printf("G\t%s\t%.17g\t%s\n", gspecs[s], gvals[v], b);
    }
    const char *atois[] = {"0","42","-17","  12x","+5","\t\n 9","","abc","2147483647","2147483648","-2147483649","99999999999999999999","-99999999999999999999","4294967296","9223372036854775807","9223372036854775808",0};
    for (int s=0; atois[s]; s++) printf("A\t%d\n", atoi(atois[s]));
    return 0;
}
