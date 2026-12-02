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
#define I7VAL_FUNCTIONS_BASE 5
i7word_t i7_class_of[] = { 0, i7_mgl_Class, i7_mgl_Class, i7_mgl_Class, i7_mgl_Class };
#define i7_max_objects I7VAL_STRINGS_BASE
#define i7_no_property_ids 0
#define i7_no_variables 1
i7word_t i7_initial_variable_values[i7_no_variables];
#define i7_static_himem 76
#define i7_mgl_OtherFunction (I7VAL_FUNCTIONS_BASE + 0)
#define i7_mgl_Main (I7VAL_FUNCTIONS_BASE + 1)
#define i7_mgl_OtherOtherFunction (I7VAL_FUNCTIONS_BASE + 2)
#include "inform7_clib.c"
i7word_t i7_fn_OtherFunction(i7process_t *proc);
i7word_t i7_fn_Main(i7process_t *proc);
i7word_t i7_fn_OtherOtherFunction(i7process_t *proc);
#define i7_ss_dictionary_table 64 /* = position in memory of byte array #dictionary_table */
#define i7_ss_dictionary_table__xt 3
#define i7_ss_grammar_table 68 /* = position in memory of table array #grammar_table */
#define i7_ss_grammar_table__xt 0
#define i7_ss_grammar_table_cont 72 /* = position in memory of byte array #grammar_table_cont */
#define i7_ss_grammar_table_cont__xt -1
#define i7_ss_actions_table 72 /* = position in memory of table array #actions_table */
#define i7_ss_actions_table__xt 0
#define i7_mgl_Grammar__Version 2
char *i7_texts[] = {
"" };
i7word_t i7_ifn_OtherFunction(i7process_t *proc) {
i7_debug_stack("OtherFunction");
i7_print_C_string(proc, "Hello from the OtherFunction.\n");
return 1;

}

i7word_t i7_fn_OtherFunction(i7process_t *proc) {
int ssp = proc->state.stack_pointer;
i7word_t rv = i7_ifn_OtherFunction(proc);
proc->state.stack_pointer = ssp;
return rv;

}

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
i7_fn_OtherFunction(proc);
i7_fn_OtherOtherFunction(proc);
return 1;

}

i7word_t i7_fn_Main(i7process_t *proc) {
int ssp = proc->state.stack_pointer;
i7word_t rv = i7_ifn_Main(proc);
proc->state.stack_pointer = ssp;
return rv;

}

i7word_t i7_ifn_OtherOtherFunction(i7process_t *proc) {
i7_debug_stack("OtherOtherFunction");
i7_print_C_string(proc, "Hello from the OtherOtherFunction.\n");
return 1;

}

i7word_t i7_fn_OtherOtherFunction(i7process_t *proc) {
int ssp = proc->state.stack_pointer;
i7word_t rv = i7_ifn_OtherOtherFunction(proc);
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
        case i7_mgl_OtherFunction: rv = i7_fn_OtherFunction(proc); break;
        case i7_mgl_Main: rv = i7_fn_Main(proc); break;
        case i7_mgl_OtherOtherFunction: rv = i7_fn_OtherOtherFunction(proc); break;
        default: printf("function %d not found\n", id); i7_fatal_exit(proc); break;
    }
    return rv;
}
i7word_t i7_xfn_OtherFunction(i7process_t *proc) {
    return i7_fn_OtherFunction(proc);
}
i7word_t i7_xfn_Main(i7process_t *proc) {
    return i7_fn_Main(proc);
}
i7word_t i7_xfn_OtherOtherFunction(i7process_t *proc) {
    return i7_fn_OtherOtherFunction(proc);
}
i7byte_t i7_initial_memory[] = {
0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, /* header */
    (i7byte_t) 0, /* 64 */
    (i7byte_t) 0, /* 65 */
    (i7byte_t) 0, /* 66 */
    (i7byte_t) 0, /* 67 */
    I7BYTE_0(i7_ss_grammar_table__xt), I7BYTE_1(i7_ss_grammar_table__xt), I7BYTE_2(i7_ss_grammar_table__xt), I7BYTE_3(i7_ss_grammar_table__xt), /* 68 */
    I7BYTE_0(i7_ss_actions_table__xt), I7BYTE_1(i7_ss_actions_table__xt), I7BYTE_2(i7_ss_actions_table__xt), I7BYTE_3(i7_ss_actions_table__xt), /* 72 */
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
