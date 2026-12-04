// Ported from Inform 6.45: objects.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>int no_objects</c></summary>
    internal int NoObjects;

    /// <summary>C: <c>static int no_embedded_routines</c></summary>
    internal int NoEmbeddedRoutines;

    /// <summary>C: <c>static fpropt full_object</c></summary>
    internal Fpropt FullObject = new();

    /// <summary>C: <c>static fproptg full_object_g</c></summary>
    internal Fproptg FullObjectG = new();

    /// <summary>C: <c>static char * shortname_buffer</c></summary>
    internal CStr ShortnameBuffer;

    /// <summary>C: <c>static memory_list shortname_buffer_memlist</c></summary>
    internal MemoryList ShortnameBufferMemlist = new();

    /// <summary>C: <c>static int parent_of_this_obj</c></summary>
    internal int ParentOfThisObj;

    /// <summary>C: <c>static memory_list current_object_name</c></summary>
    internal MemoryList CurrentObjectName = new();

    /// <summary>C: <c>static int current_classname_symbol</c></summary>
    internal int CurrentClassnameSymbol;

    /// <summary>C: <c>static memory_list embedded_function_name</c></summary>
    internal MemoryList EmbeddedFunctionName = new();

    /// <summary>C: <c>int no_classes</c></summary>
    internal int NoClasses;

    /// <summary>C: <c>static int current_defn_is_class</c></summary>
    internal int CurrentDefnIsClass;

    /// <summary>C: <c>static int no_classes_to_inherit_from</c></summary>
    internal int NoClassesToInheritFrom;

    /// <summary>C: <c>int no_attributes</c></summary>
    internal int NoAttributes;

    /// <summary>C: <c>int no_properties</c></summary>
    internal int NoProperties;

    /// <summary>C: <c>commonpropinfo * commonprops</c></summary>
    internal Commonpropinfo[] Commonprops = null!;

    /// <summary>C: <c>uchar * properties_table</c></summary>
    internal CStr PropertiesTable;

    /// <summary>C: <c>memory_list properties_table_memlist</c></summary>
    internal MemoryList PropertiesTableMemlist = new();

    /// <summary>C: <c>int properties_table_size</c></summary>
    internal int PropertiesTableSize;

    /// <summary>C: <c>int no_individual_properties</c></summary>
    internal int NoIndividualProperties;

    /// <summary>C: <c>static int individual_prop_table_size</c></summary>
    internal int IndividualPropTableSize;

    /// <summary>C: <c>uchar * individuals_table</c></summary>
    internal CStr IndividualsTable;

    /// <summary>C: <c>memory_list individuals_table_memlist</c></summary>
    internal MemoryList IndividualsTableMemlist = new();

    /// <summary>C: <c>int i_m</c></summary>
    internal int IM;

    /// <summary>C: <c>int individuals_length</c></summary>
    internal int IndividualsLength;

    /// <summary>C: <c>objecttz * objectsz</c></summary>
    internal Objecttz[] Objectsz = null!;

    /// <summary>C: <c>memory_list objectsz_memlist</c></summary>
    internal MemoryList ObjectszMemlist = new();

    /// <summary>C: <c>objecttg * objectsg</c></summary>
    internal Objecttg[] Objectsg = null!;

    /// <summary>C: <c>static memory_list objectsg_memlist</c></summary>
    internal MemoryList ObjectsgMemlist = new();

    /// <summary>C: <c>uchar * objectatts</c></summary>
    internal CStr Objectatts;

    /// <summary>C: <c>static memory_list objectatts_memlist</c></summary>
    internal MemoryList ObjectattsMemlist = new();

    /// <summary>C: <c>static int * classes_to_inherit_from</c></summary>
    internal int[] ClassesToInheritFrom = null!;

    /// <summary>C: <c>static memory_list classes_to_inherit_from_memlist</c></summary>
    internal MemoryList ClassesToInheritFromMemlist = new();

    /// <summary>C: <c>classinfo * class_info</c></summary>
    internal Classinfo[] ClassInfo = null!;

    /// <summary>C: <c>memory_list class_info_memlist</c></summary>
    internal MemoryList ClassInfoMemlist = new();

    /// <summary>C: <c>static int * defined_this_segment</c></summary>
    internal int[] DefinedThisSegment = null!;

    /// <summary>C: <c>static long defined_this_segment_size</c></summary>
    internal long DefinedThisSegmentSize;

    /// <summary>C: <c>static int def_t_s</c></summary>
    internal int DefTS;

    /// <summary>C: <c>static trace_s</c>: <c>void (char *, int32, int)</c></summary>
    internal void TraceS(CStr name, int number, int f) => throw Seam.NotPorted("objects.c", "trace_s");

    /// <summary>C: <c>make_attribute</c>: <c>void (void)</c></summary>
    internal void MakeAttribute() => throw Seam.NotPorted("objects.c", "make_attribute");

    /// <summary>C: <c>make_property</c>: <c>void (void)</c></summary>
    internal void MakeProperty() => throw Seam.NotPorted("objects.c", "make_property");

    /// <summary>C: <c>list_object_tree</c>: <c>void (void)</c></summary>
    internal void ListObjectTree() => throw Seam.NotPorted("objects.c", "list_object_tree");

    /// <summary>C: <c>static property_inheritance_z</c>: <c>void (void)</c></summary>
    internal void PropertyInheritanceZ() => throw Seam.NotPorted("objects.c", "property_inheritance_z");

    /// <summary>C: <c>static property_inheritance_g</c>: <c>void (void)</c></summary>
    internal void PropertyInheritanceG() => throw Seam.NotPorted("objects.c", "property_inheritance_g");

    /// <summary>C: <c>static write_properties_between</c>: <c>int (int, int, int)</c></summary>
    internal int WritePropertiesBetween(int mark, int from, int to) => throw Seam.NotPorted("objects.c", "write_properties_between");

    /// <summary>C: <c>static write_property_block_z</c>: <c>int (char *)</c></summary>
    internal int WritePropertyBlockZ(CStr shortname) => throw Seam.NotPorted("objects.c", "write_property_block_z");

    /// <summary>C: <c>static gpropsort</c>: <c>int (void *, void *)</c></summary>
    internal int Gpropsort(object ptr1, object ptr2) => throw Seam.NotPorted("objects.c", "gpropsort");

    /// <summary>C: <c>static write_property_block_g</c>: <c>int32 (void)</c></summary>
    internal int WritePropertyBlockG() => throw Seam.NotPorted("objects.c", "write_property_block_g");

    /// <summary>C: <c>static manufacture_object_z</c>: <c>void (void)</c></summary>
    internal void ManufactureObjectZ() => throw Seam.NotPorted("objects.c", "manufacture_object_z");

    /// <summary>C: <c>static manufacture_object_g</c>: <c>void (void)</c></summary>
    internal void ManufactureObjectG() => throw Seam.NotPorted("objects.c", "manufacture_object_g");

    /// <summary>C: <c>static ensure_defined_this_segment</c>: <c>void (int)</c></summary>
    internal void EnsureDefinedThisSegment(int newsize) => throw Seam.NotPorted("objects.c", "ensure_defined_this_segment");

    /// <summary>C: <c>static properties_segment_z</c>: <c>void (int)</c></summary>
    internal void PropertiesSegmentZ(int this_segment) => throw Seam.NotPorted("objects.c", "properties_segment_z");

    /// <summary>C: <c>static properties_segment_g</c>: <c>void (int)</c></summary>
    internal void PropertiesSegmentG(int this_segment) => throw Seam.NotPorted("objects.c", "properties_segment_g");

    /// <summary>C: <c>static properties_segment</c>: <c>void (int)</c></summary>
    internal void PropertiesSegment(int this_segment) => throw Seam.NotPorted("objects.c", "properties_segment");

    /// <summary>C: <c>static attributes_segment</c>: <c>void (void)</c></summary>
    internal void AttributesSegment() => throw Seam.NotPorted("objects.c", "attributes_segment");

    /// <summary>C: <c>static add_class_to_inheritance_list</c>: <c>void (int)</c></summary>
    internal void AddClassToInheritanceList(int class_number) => throw Seam.NotPorted("objects.c", "add_class_to_inheritance_list");

    /// <summary>C: <c>static classes_segment</c>: <c>void (void)</c></summary>
    internal void ClassesSegment() => throw Seam.NotPorted("objects.c", "classes_segment");

    /// <summary>C: <c>static parse_body_of_definition</c>: <c>void (void)</c></summary>
    internal void ParseBodyOfDefinition() => throw Seam.NotPorted("objects.c", "parse_body_of_definition");

    /// <summary>C: <c>static initialise_full_object</c>: <c>void (void)</c></summary>
    internal void InitialiseFullObject() => throw Seam.NotPorted("objects.c", "initialise_full_object");

    /// <summary>C: <c>make_class</c>: <c>void (char *)</c></summary>
    internal void MakeClass(CStr metaclass_name) => throw Seam.NotPorted("objects.c", "make_class");

    /// <summary>C: <c>static end_of_header</c>: <c>int (void)</c></summary>
    internal int EndOfHeader() => throw Seam.NotPorted("objects.c", "end_of_header");

    /// <summary>C: <c>make_object</c>: <c>void (int, char *, int, int, int)</c></summary>
    internal void MakeObject(int nearby_flag, CStr textual_name, int specified_parent, int specified_class, int instance_of) => throw Seam.NotPorted("objects.c", "make_object");

    /// <summary>C: <c>init_objects_vars</c>: <c>void (void)</c></summary>
    internal void InitObjectsVars() => throw Seam.NotPorted("objects.c", "init_objects_vars");

    /// <summary>C: <c>objects_begin_pass</c>: <c>void (void)</c></summary>
    internal void ObjectsBeginPass() => throw Seam.NotPorted("objects.c", "objects_begin_pass");

    /// <summary>C: <c>objects_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void ObjectsAllocateArrays() => throw Seam.NotPorted("objects.c", "objects_allocate_arrays");

    /// <summary>C: <c>objects_free_arrays</c>: <c>void (void)</c></summary>
    internal void ObjectsFreeArrays() => throw Seam.NotPorted("objects.c", "objects_free_arrays");

}
