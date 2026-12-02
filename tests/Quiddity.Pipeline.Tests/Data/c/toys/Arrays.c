#define DEBUG
#include "inform7_clib.h"
int main(int argc, char **argv) { return i7_default_main(argc, argv); }
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunused-value"
#pragma clang diagnostic ignored "-Wparentheses-equality"
i7word_t i7_fn_random(i7process_t *proc, i7word_t x) {
    i7word_t r; i7_opcode_random(proc, x, &r); return r+1;
}
#define i7_mgl_DICT_WORD_SIZE 9
#define i7_mgl_Class 1
#define i7_mgl_Object 2
#define i7_mgl_String 3
#define i7_mgl_Routine 4
#define i7_var_self 0
i7word_t i7_metaclass_of[] = {
    0
    , i7_mgl_Class
    , i7_mgl_Class
    , i7_mgl_Class
    , i7_mgl_Class
 };
#define I7VAL_STRINGS_BASE 5
#define I7VAL_FUNCTIONS_BASE 6
i7word_t i7_class_of[] = { 0, i7_mgl_Class, i7_mgl_Class, i7_mgl_Class, i7_mgl_Class };
#define i7_max_objects I7VAL_STRINGS_BASE
#define i7_no_property_ids 0
#define i7_no_variables 1
i7word_t i7_initial_variable_values[i7_no_variables];
#define i7_static_himem 172
#define i7_mgl_Main (I7VAL_FUNCTIONS_BASE + 0)
#include "inform7_clib.c"
i7word_t i7_fn_Main(i7process_t *proc);
#define i7_mgl_primes 64 /* = position in memory of word array primes */
#define i7_mgl_primes__xt 5
#define i7_mgl_twins 88 /* = position in memory of byte array twins */
#define i7_mgl_twins__xt 7
#define i7_mgl_carmichaels 96 /* = position in memory of table array carmichaels */
#define i7_mgl_carmichaels__xt 12
#define i7_mgl_mutable 148 /* = position in memory of word array mutable */
#define i7_mgl_mutable__xt 2
#define i7_ss_dictionary_table 160 /* = position in memory of byte array #dictionary_table */
#define i7_ss_dictionary_table__xt 3
#define i7_ss_grammar_table 164 /* = position in memory of table array #grammar_table */
#define i7_ss_grammar_table__xt 0
#define i7_ss_grammar_table_cont 168 /* = position in memory of byte array #grammar_table_cont */
#define i7_ss_grammar_table_cont__xt -1
#define i7_ss_actions_table 168 /* = position in memory of table array #actions_table */
#define i7_ss_actions_table__xt 0
#define i7_mgl_Grammar__Version 2
char *i7_texts[] = {
"seven", "" };
#define i7_mgl_thirteen 13
i7word_t i7_ifn_Main(i7process_t *proc) {
i7_debug_stack("Main");
{ i7word_t window_id = 0;
i7_opcode_setiosys(proc, 2, 0); // Set to use Glk
i7_push(proc, 201); // = GG_MAINWIN_ROCK;
i7_push(proc, 3); // = wintype_TextBuffer;
i7_push(proc, 0);
i7_push(proc, 0);
i7_push(proc, 0);
i7_opcode_glk(proc, 35, 5, &window_id); // glk_window_open, pushing a window ID
i7_push(proc, window_id);
i7_opcode_glk(proc, 47, 1, NULL); // glk_set_window to that window ID
}
;
i7_print_C_string(proc, "The third prime is: ");
i7_print_decimal(proc, i7_read_word(proc, i7_mgl_primes, 2));
i7_print_C_string(proc, ".\n");
i7_print_C_string(proc, "The fourth prime is: ");
i7_print_C_string(proc, i7_text_to_C_string(i7_read_word(proc, i7_mgl_primes, 3)));
i7_print_C_string(proc, ".\n");
i7_print_C_string(proc, "The sixth prime is: ");
i7_print_decimal(proc, i7_read_word(proc, i7_mgl_primes, 5));
i7_print_C_string(proc, ".\n");
i7_print_C_string(proc, "The second pair of twins is: ");
i7_print_decimal(proc, i7_read_byte(proc, i7_mgl_twins + 2));
i7_print_C_string(proc, ", ");
i7_print_decimal(proc, i7_read_byte(proc, i7_mgl_twins + 3));
i7_print_C_string(proc, ".\n");
i7_print_C_string(proc, "I knaw of ");
i7_print_decimal(proc, i7_read_word(proc, i7_mgl_carmichaels, 0));
i7_print_C_string(proc, " Carmichael numbers.\n");
(i7_change_word(proc, i7_mgl_mutable, 1, 666, i7_lvalue_SET));
i7_print_C_string(proc, "As mutated, middle entry is: ");
i7_print_decimal(proc, i7_read_word(proc, i7_mgl_mutable, 1));
i7_print_C_string(proc, ".\n");
(i7_change_word(proc, i7_mgl_mutable, 1, 777, i7_lvalue_SET));
i7_print_C_string(proc, "As mutated, middle entry is: ");
i7_print_decimal(proc, i7_read_word(proc, i7_mgl_mutable, 1));
i7_print_C_string(proc, ".\n");
i7_benign_exit(proc);
return 1;

}

i7word_t i7_fn_Main(i7process_t *proc) {
int ssp = proc->state.stack_pointer;
i7word_t rv = i7_ifn_Main(proc);
proc->state.stack_pointer = ssp;
return rv;

}

#ifdef i7_mgl_OBJECT_TY
int i7_provides_gprop(i7process_t *proc, i7word_t K, i7word_t obj, i7word_t p) {
    return i7_provides_gprop_inner(proc, K, obj, p, i7_mgl_OBJECT_TY,
         i7_mgl_value_ranges, i7_mgl_value_property_holders, i7_mgl_COL_HSIZE);
}
i7word_t i7_read_gprop_value(i7process_t *proc, i7word_t K, i7word_t obj, i7word_t p) {
    return i7_read_gprop_value_inner(proc, K, obj, p, i7_mgl_OBJECT_TY,
         i7_mgl_value_ranges, i7_mgl_value_property_holders, i7_mgl_COL_HSIZE);
}
void i7_write_gprop_value(i7process_t *proc, i7word_t K, i7word_t obj,
    i7word_t p, i7word_t val) {
    i7_write_gprop_value_inner(proc, K, obj, p, val, i7_mgl_OBJECT_TY,
         i7_mgl_value_ranges, i7_mgl_value_property_holders, i7_mgl_COL_HSIZE);
}
void i7_change_gprop_value(i7process_t *proc, i7word_t K, i7word_t obj,
    i7word_t p, i7word_t val, i7word_t form) {
    i7_change_gprop_value_inner(proc, K, obj, p, val, form, i7_mgl_OBJECT_TY,
         i7_mgl_value_ranges, i7_mgl_value_property_holders, i7_mgl_COL_HSIZE);
}
#endif
i7word_t i7_gen_call(
i7process_t *proc, i7word_t id, i7word_t *args, int argc) {
    i7word_t rv = 0;
    switch (id) {
        case 0: rv = 0; break;
        case i7_mgl_Main: rv = i7_fn_Main(proc); break;
        default: printf("function %d not found\n", id); i7_fatal_exit(proc); break;
    }
    return rv;
}
i7word_t i7_xfn_Main(i7process_t *proc) {
    return i7_fn_Main(proc);
}
i7byte_t i7_initial_memory[] = {
0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, /* header */
    I7BYTE_0(2), I7BYTE_1(2), I7BYTE_2(2), I7BYTE_3(2), /* 64 */
    I7BYTE_0(3), I7BYTE_1(3), I7BYTE_2(3), I7BYTE_3(3), /* 68 */
    I7BYTE_0(5), I7BYTE_1(5), I7BYTE_2(5), I7BYTE_3(5), /* 72 */
    I7BYTE_0((I7VAL_STRINGS_BASE + 0)), I7BYTE_1((I7VAL_STRINGS_BASE + 0)), I7BYTE_2((I7VAL_STRINGS_BASE + 0)), I7BYTE_3((I7VAL_STRINGS_BASE + 0)), /* 76 */
    I7BYTE_0(11), I7BYTE_1(11), I7BYTE_2(11), I7BYTE_3(11), /* 80 */
    I7BYTE_0(i7_mgl_thirteen), I7BYTE_1(i7_mgl_thirteen), I7BYTE_2(i7_mgl_thirteen), I7BYTE_3(i7_mgl_thirteen), /* 84 */
    (i7byte_t) 3, /* 88 */
    (i7byte_t) 5, /* 89 */
    (i7byte_t) 5, /* 90 */
    (i7byte_t) 7, /* 91 */
    (i7byte_t) 11, /* 92 */
    (i7byte_t) 13, /* 93 */
    (i7byte_t) 17, /* 94 */
    (i7byte_t) 19, /* 95 */
    I7BYTE_0(i7_mgl_carmichaels__xt), I7BYTE_1(i7_mgl_carmichaels__xt), I7BYTE_2(i7_mgl_carmichaels__xt), I7BYTE_3(i7_mgl_carmichaels__xt), /* 96 */
    I7BYTE_0(561), I7BYTE_1(561), I7BYTE_2(561), I7BYTE_3(561), /* 100 */
    I7BYTE_0(1105), I7BYTE_1(1105), I7BYTE_2(1105), I7BYTE_3(1105), /* 104 */
    I7BYTE_0(1729), I7BYTE_1(1729), I7BYTE_2(1729), I7BYTE_3(1729), /* 108 */
    I7BYTE_0(2465), I7BYTE_1(2465), I7BYTE_2(2465), I7BYTE_3(2465), /* 112 */
    I7BYTE_0(2821), I7BYTE_1(2821), I7BYTE_2(2821), I7BYTE_3(2821), /* 116 */
    I7BYTE_0(6601), I7BYTE_1(6601), I7BYTE_2(6601), I7BYTE_3(6601), /* 120 */
    I7BYTE_0(8911), I7BYTE_1(8911), I7BYTE_2(8911), I7BYTE_3(8911), /* 124 */
    I7BYTE_0(10585), I7BYTE_1(10585), I7BYTE_2(10585), I7BYTE_3(10585), /* 128 */
    I7BYTE_0(15841), I7BYTE_1(15841), I7BYTE_2(15841), I7BYTE_3(15841), /* 132 */
    I7BYTE_0(29341), I7BYTE_1(29341), I7BYTE_2(29341), I7BYTE_3(29341), /* 136 */
    I7BYTE_0(41041), I7BYTE_1(41041), I7BYTE_2(41041), I7BYTE_3(41041), /* 140 */
    I7BYTE_0(46657), I7BYTE_1(46657), I7BYTE_2(46657), I7BYTE_3(46657), /* 144 */
    I7BYTE_0(10), I7BYTE_1(10), I7BYTE_2(10), I7BYTE_3(10), /* 148 */
    I7BYTE_0(20), I7BYTE_1(20), I7BYTE_2(20), I7BYTE_3(20), /* 152 */
    I7BYTE_0(30), I7BYTE_1(30), I7BYTE_2(30), I7BYTE_3(30), /* 156 */
    (i7byte_t) 0, /* 160 */
    (i7byte_t) 0, /* 161 */
    (i7byte_t) 0, /* 162 */
    (i7byte_t) 0, /* 163 */
    I7BYTE_0(i7_ss_grammar_table__xt), I7BYTE_1(i7_ss_grammar_table__xt), I7BYTE_2(i7_ss_grammar_table__xt), I7BYTE_3(i7_ss_grammar_table__xt), /* 164 */
    I7BYTE_0(i7_ss_actions_table__xt), I7BYTE_1(i7_ss_actions_table__xt), I7BYTE_2(i7_ss_actions_table__xt), I7BYTE_3(i7_ss_actions_table__xt), /* 168 */
};
i7word_t i7_initial_variable_values[i7_no_variables] = {
  0 /* self */
};
void i7_initialiser(i7process_t *proc) {
    for (int id=0; id<i7_max_objects; id++) {
        for (int p=0; p<i7_no_property_ids; p++) {
            i7_properties[id].address[p] = 0;
            i7_properties[id].len[p] = 0;
        }
    }
}
void i7_initialise_object_tree(i7process_t *proc) {
}
#pragma clang diagnostic pop
